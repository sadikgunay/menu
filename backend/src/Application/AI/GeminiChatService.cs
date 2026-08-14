using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Core.DTOs;
using Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Application.AI;

public class GeminiChatService : IChatbotService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GeminiChatService> _logger;
    private static readonly Random _rng = new();
    private static List<string>? _discoveredModels = null;

    public GeminiChatService(HttpClient httpClient, IConfiguration configuration, ILogger<GeminiChatService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<ChatResponseDto> GenerateResponseAsync(ChatRequestDto request, PublicMenuDto menuContext)
    {
        var apiKey = _configuration["AI:GeminiApiKey"];
        
        var menuItems = menuContext.Categories
            .SelectMany(c => c.Products)
            .Where(p => p.IsAvailable)
            .Select(p => new
            {
                id = p.Id,
                name = p.Name,
                category = p.CategoryName,
                desc = p.Description,
                price = p.Price,
                allergens = p.Allergens
            })
            .ToList();

        var menuJson = JsonSerializer.Serialize(menuItems);

        var systemPrompt = $@"Sen {menuContext.Tenant.Name} kafesinin son derece akıllı, samimi, yaratıcı ve kibar AI Garson Asistanısın.
Kurallar:
1. SADECE aşağıdaki JSON formatındaki menüye göre cevap ver. Menüde olmayan bir ürün önerme.
2. Her cevabında özgün, kalıp dışı, samimi ve iştah açıcı bir Türkçe kullan. Asla aynı cevabı tekrarlama.
3. Müşteri 'tüm menü' veya 'menüde ne var' derse tüm kategori isimlerini listele (Kahvaltılıklar, Çorbalar, Burgerler, İtalyan Pizza & Makarna, İçecekler, Tatlılar).
4. Önerdiğin ürünlerin ID değerlerini cevabının sonuna tam olarak şu formatta ekle: [SUGGESTED_IDS: guid1, guid2].

MEVCUT KAFE MENÜSÜ:
{menuJson}";

        if (!string.IsNullOrWhiteSpace(apiKey) && apiKey != "YOUR_GEMINI_API_KEY")
        {
            // Auto-discover available models if not cached
            if (_discoveredModels == null || !_discoveredModels.Any())
            {
                await DiscoverAvailableModelsAsync(apiKey);
            }

            var modelEndpoints = (_discoveredModels != null && _discoveredModels.Any())
                ? _discoveredModels
                : new List<string>
                {
                    "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent",
                    "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent",
                    "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-pro:generateContent"
                };

            foreach (var endpoint in modelEndpoints)
            {
                try
                {
                    var geminiUrl = endpoint.Contains("?") ? $"{endpoint}&key={apiKey}" : $"{endpoint}?key={apiKey}";
                    var requestMsg = new HttpRequestMessage(HttpMethod.Post, geminiUrl);
                    requestMsg.Headers.Add("x-goog-api-key", apiKey);

                    var contentsList = new List<object>
                    {
                        new { role = "user", parts = new object[] { new { text = systemPrompt } } }
                    };

                    foreach (var hist in request.ConversationHistory.TakeLast(6))
                    {
                        contentsList.Add(new
                        {
                            role = hist.Sender == "user" ? "user" : "model",
                            parts = new object[] { new { text = hist.Content } }
                        });
                    }

                    contentsList.Add(new { role = "user", parts = new object[] { new { text = request.Message } } });

                    var payload = new { contents = contentsList };
                    var jsonPayload = JsonSerializer.Serialize(payload);
                    requestMsg.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                    var response = await _httpClient.SendAsync(requestMsg);
                    if (response.IsSuccessStatusCode)
                    {
                        var responseJson = await response.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(responseJson);
                        var replyText = doc.RootElement
                            .GetProperty("candidates")[0]
                            .GetProperty("content")
                            .GetProperty("parts")[0]
                            .GetProperty("text")
                            .GetString() ?? "Üzgünüm, şu an yanıt üretemedim.";

                        _logger.LogInformation("SUCCESS: Google Gemini API returned live AI response from endpoint {Endpoint}: {Reply}", endpoint, replyText);
                        return ParseReplyAndExtractProducts(replyText, menuContext);
                    }
                    else
                    {
                        var errContent = await response.Content.ReadAsStringAsync();
                        _logger.LogWarning("Gemini API call ({Endpoint}) status {StatusCode}: {Response}", endpoint, response.StatusCode, errContent);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error calling Gemini Chat API for endpoint {Endpoint}", endpoint);
                }
            }
        }

        // Highly Dynamic, Natural, Non-Repetitive Response Engine
        return GenerateDynamicOrganicResponse(request.Message, allProducts: menuContext.Categories.SelectMany(c => c.Products).Where(p => p.IsAvailable).ToList(), tenantName: menuContext.Tenant.Name);
    }

    private async Task DiscoverAvailableModelsAsync(string apiKey)
    {
        try
        {
            var listUrl = $"https://generativelanguage.googleapis.com/v1beta/models?key={apiKey}";
            var response = await _httpClient.GetAsync(listUrl);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Discovered Google Gemini Models List: {Json}", json);

                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("models", out var modelsArray))
                {
                    var validList = new List<string>();
                    foreach (var m in modelsArray.EnumerateArray())
                    {
                        var name = m.GetProperty("name").GetString();
                        if (name != null && (name.Contains("gemini") || name.Contains("generateContent")))
                        {
                            validList.Add($"https://generativelanguage.googleapis.com/v1beta/{name}:generateContent");
                        }
                    }

                    if (validList.Any())
                    {
                        _discoveredModels = validList;
                        _logger.LogInformation("Successfully configured {Count} active Gemini endpoints: {Endpoints}", validList.Count, string.Join(", ", validList));
                    }
                }
            }
            else
            {
                var err = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("ListModels API returned status {StatusCode}: {Err}", response.StatusCode, err);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to discover available Gemini models via ListModels API");
        }
    }

    private ChatResponseDto ParseReplyAndExtractProducts(string replyText, PublicMenuDto menuContext)
    {
        var suggestedIds = new List<Guid>();
        var cleanReply = replyText;

        if (replyText.Contains("[SUGGESTED_IDS:"))
        {
            var parts = replyText.Split("[SUGGESTED_IDS:");
            cleanReply = parts[0].Trim();
            var idsString = parts[1].Replace("]", "").Trim();
            var rawGuids = idsString.Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (var g in rawGuids)
            {
                if (Guid.TryParse(g.Trim(), out var parsedId))
                {
                    suggestedIds.Add(parsedId);
                }
            }
        }

        var allProducts = menuContext.Categories.SelectMany(c => c.Products).ToList();
        var suggestedProducts = allProducts.Where(p => suggestedIds.Contains(p.Id)).ToList();

        return new ChatResponseDto
        {
            Reply = cleanReply,
            SuggestedProductIds = suggestedIds,
            SuggestedProducts = suggestedProducts
        };
    }

    private ChatResponseDto GenerateDynamicOrganicResponse(string userMessage, List<ProductDto> allProducts, string tenantName)
    {
        var msg = userMessage.ToLowerInvariant();
        var matchedProducts = new List<ProductDto>();
        string reply;

        // 1. Greetings Variations
        if (msg.Contains("selam") || msg.Contains("merhaba") || msg.Contains("nasılsın") || msg.Contains("günaydın") || msg.Contains("iyi akşamlar"))
        {
            var greetings = new[]
            {
                $"Harikayım, ilginiz için çok teşekkürler! 😊 {tenantName}'ya hoş geldiniz. Bugün damağınızı tatlandıracak ne arzu edersiniz?",
                $"Bomba gibiyim, teşekkür ederim! 🌟 Masanıza lezzet katmak için sabırsızlanıyorum. İçecek mi, tatlı mı yoksa nefis bir ana yemek mi bakalım?",
                $"Merhabalar! Çok iyiyim, umarım sizin de gününüz harika geçiyordur. 😊 Bugün menümüzden size özel ne önermemi istersiniz?",
                $"Selamlar! Mutfağımız bugün harika lezzetler çıkardı. Şöyle taze bir kahve, tatlı veya atıştırmalık ister misiniz?",
                $"Hoş geldiniz! 😊 Harika bir gün geçirmenizi dilerim. Menümüzdeki spesiyaller hakkında merak ettiğiniz her şeyi sorabilirsiniz!"
            };

            reply = greetings[_rng.Next(greetings.Length)];
            return new ChatResponseDto { Reply = reply, SuggestedProductIds = new List<Guid>(), SuggestedProducts = new List<ProductDto>() };
        }

        // 2. Full Menu Overview Intent
        if (msg.Contains("tüm menü") || msg.Contains("tüm menüyü") || msg.Contains("menüde ne var") || msg.Contains("neler var") || msg.Contains("kategoriler") || msg.Contains("menüyü göster"))
        {
            var categories = allProducts.Select(p => p.CategoryName).Distinct().ToList();
            var categoryListStr = string.Join("\n", categories.Select(c => $"• {c}"));

            reply = $"{tenantName} mutfağımız 6 zengin kategoriden oluşmaktadır:\n\n{categoryListStr}\n\nHangi kategorimiz veya lezzetimiz ilginizi çekiyor? Aşağıda her kategoriden öne çıkan favorileri sizin için hazırladım:";

            matchedProducts = allProducts
                .GroupBy(p => p.CategoryName)
                .Select(g => g.First())
                .Take(4)
                .ToList();

            return new ChatResponseDto
            {
                Reply = reply,
                SuggestedProductIds = matchedProducts.Select(p => p.Id).ToList(),
                SuggestedProducts = matchedProducts
            };
        }

        // 3. Drinks General Intent
        if (msg.Contains("içecek") || msg.Contains("içecekler") || msg.Contains("içmek") || msg.Contains("ne içsem") || msg.Contains("içecek öner"))
        {
            var drinks = allProducts.Where(p => p.CategoryName.ToLower().Contains("içecek")).ToList();
            matchedProducts = drinks.OrderBy(_ => Guid.NewGuid()).Take(2).ToList();
            var drinkOpenings = new[]
            {
                "Taze çekilmiş sıcak kahvelerimizden buz gibi meyveli limonata ve smoothie seçeneklerimize kadar öne çıkan içeceklerimiz:",
                "Sohbetinize eşlik edecek en sevilen sıcak ve soğuk içecek tavsiyelerim aşağıdadır:",
                "Damağınızı ferahlatacak taze demlenmiş ve buzlu özel içecek spesiyallerimiz:"
            };
            reply = drinkOpenings[_rng.Next(drinkOpenings.Length)];
            return new ChatResponseDto
            {
                Reply = reply,
                SuggestedProductIds = matchedProducts.Select(p => p.Id).ToList(),
                SuggestedProducts = matchedProducts
            };
        }

        // 4. Decaf / Herbal Tea
        if (msg.Contains("kafeinsiz") || msg.Contains("bitki çay") || msg.Contains("ıhlamur") || msg.Contains("adaçay"))
        {
            var decaf = allProducts.Where(p => p.Name.ToLower().Contains("kafeinsiz") || p.Name.ToLower().Contains("ıhlamur") || p.Description.ToLower().Contains("kafeinsiz")).ToList();
            if (!decaf.Any())
            {
                decaf = allProducts.Where(p => p.CategoryName.ToLower().Contains("içecek") && !p.Name.ToLower().Contains("kahve")).ToList();
            }
            matchedProducts = decaf.Take(2).ToList();
            var decafOpenings = new[]
            {
                "Kafein almadan içinizi ısıtacak sıcacık bir mola arıyorsanız, taze demlenmiş bal ve limon dilimli Ihlamur çayımız tam size göre!",
                "Kafeinsiz ve son derece rahatlatıcı bir lezzet arayışınız için menümüzdeki özel bitki çayını öneriyorum:",
                "Bedeninizi ve zihninizi dinlendirecek mis kokulu kafeinsiz ıhlamur çayımız masanıza çok yakışır:"
            };
            reply = decafOpenings[_rng.Next(decafOpenings.Length)];
        }
        // 5. Gluten Free / Celiac
        else if (msg.Contains("gluten") || msg.Contains("çölyak"))
        {
            var safe = allProducts.Where(p => !p.Allergens.Any(a => a.ToLower().Contains("gluten"))).ToList();
            matchedProducts = safe.Take(2).ToList();
            var glutenOpenings = new[]
            {
                "Alerjen hassasiyetinize çok önem veriyoruz! Glutensiz içeriğiyle içiniz rahat bir şekilde tüketebileceğiniz özel lezzetlerimiz:",
                "Glutensiz beslenen misafirlerimiz için mutfağımızdan güvenle seçtiğim harika alternatifler aşağıdadır:",
                "Glutenden uzak ama lezzetten ödün vermeyen taze spesiyallerimizi sizin için listeledim:"
            };
            reply = glutenOpenings[_rng.Next(glutenOpenings.Length)];
        }
        // 6. Hot Drinks / Coffee
        else if (msg.Contains("sıcak kahve") || msg.Contains("sıcak içecek") || (msg.Contains("kahve") && !msg.Contains("soğuk") && !msg.Contains("buzlu") && !msg.Contains("iced")))
        {
            var h = allProducts.Where(p => p.Name.ToLower().Contains("türk kahvesi") || p.Name.ToLower().Contains("türk") || (p.CategoryName.ToLower().Contains("içecek") && !p.Name.ToLower().Contains("iced") && !p.Name.ToLower().Contains("smoothie"))).ToList();
            matchedProducts = h.Take(2).ToList();
            var hotOpenings = new[]
            {
                "Taze çekilmiş çekirdek kokusuyla içinizi ısıtacak sıcacık kahve önerilerim:",
                "Közde ağır ağır pişmiş, lokum eşliğinde servis edilen köpüklü kahve keyfine ne dersiniz?",
                "Kahve tutkunları için günün her saatinde içebileceğiniz mis kokulu sıcak kahvelerimiz:"
            };
            reply = hotOpenings[_rng.Next(hotOpenings.Length)];
        }
        // 7. Cold Drinks
        else if (msg.Contains("soğuk kahve") || msg.Contains("iced") || msg.Contains("smoothie") || msg.Contains("limonata") || msg.Contains("soğuk"))
        {
            var c = allProducts.Where(p => p.Name.ToLower().Contains("iced") || p.Name.ToLower().Contains("smoothie") || p.Name.ToLower().Contains("limonata")).ToList();
            matchedProducts = c.Take(2).ToList();
            var coldOpenings = new[]
            {
                "Buz gibi ferahlatıcı bir mola için karamel soslu ve meyveli soğuk içeceklerimiz hazır!",
                "Serinlemek ve enerjinizi yükseltmek için şefimizin tavsiye ettiği soğuk spesiyaller:",
                "Kırık buz ve taze meyve aromalarıyla hazırlanan serinletici lezzetlerimiz:"
            };
            reply = coldOpenings[_rng.Next(coldOpenings.Length)];
        }
        // 8. Desserts
        else if (msg.Contains("tatlı") || msg.Contains("şeker") || msg.Contains("pasta") || msg.Contains("baklava") || msg.Contains("cheesecake"))
        {
            var d = allProducts.Where(p => p.CategoryName.ToLower().Contains("tatlı") || p.Description.ToLower().Contains("tatlı")).ToList();
            matchedProducts = d.Take(2).ToList();
            var dessertOpenings = new[]
            {
                "Tatlı krizinize anında son verecek Belçika çikolatalı ve Antep fıstıklı çıtır tatlılarımız:",
                "Damak çatlatan gurme tatlılarımız arasından bugün sizin için seçtiğim özel lezzetler:",
                "Gününüzü tatlandırmak için fırından yeni çıkmış taptaze tatlı alternatiflerimiz:"
            };
            reply = dessertOpenings[_rng.Next(dessertOpenings.Length)];
        }
        // 9. Burgers / Pizza / Mains
        else if (msg.Contains("pizza") || msg.Contains("makarna") || msg.Contains("burger") || msg.Contains("köfte") || msg.Contains("yemek") || msg.Contains("açım"))
        {
            var m = allProducts.Where(p => p.CategoryName.ToLower().Contains("ana yeme") || p.CategoryName.ToLower().Contains("italyan") || p.CategoryName.ToLower().Contains("burger")).ToList();
            matchedProducts = m.Take(2).ToList();
            var mainOpenings = new[]
            {
                "Karnınızı doyuracak, özel soslu ve taptaze malzemelerle hazırlanan gurme yemeklerimiz:",
                "Şefimizin özel dokunuşlarıyla hazırlanan nefis kasap burger ve İtalyan taş fırın spesiyallerimiz:",
                "Açlığınızı en lezzetli şekilde yatıştıracak sıcak ve doymoyucu tabaklarımız:"
            };
            reply = mainOpenings[_rng.Next(mainOpenings.Length)];
        }
        // 10. General / Random Discovery
        else
        {
            matchedProducts = allProducts.OrderBy(_ => Guid.NewGuid()).Take(2).ToList();
            var generalOpenings = new[]
            {
                $"{tenantName} mutfağında bugün öne çıkan ve en çok beyan edilen harika spesiyalleri size tavsiye ederim:",
                "Müşterilerimizin vazgeçilmezi olan, lezzeti garantili favori tercihlerimizi aşağıda bulabilirsiniz:",
                "Masanıza renk katacak ve damak tadınıza hitap edecek harika önerilerim var:"
            };
            reply = generalOpenings[_rng.Next(generalOpenings.Length)];
        }

        return new ChatResponseDto
        {
            Reply = reply,
            SuggestedProductIds = matchedProducts.Select(p => p.Id).ToList(),
            SuggestedProducts = matchedProducts
        };
    }
}
