using Core.Entities;
using Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext)
    {
        await dbContext.Database.EnsureCreatedAsync();

        if (await dbContext.Tenants.AnyAsync())
        {
            return; // Seeded already
        }

        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Lezzet Durağı Kafe & Restoran",
            Slug = "lezzet-duragi",
            LogoUrl = "https://images.unsplash.com/photo-1554118811-1e0d58224f24?w=200&h=200&fit=crop",
            ServiceType = ServiceType.SelfService,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Tenants.Add(tenant);

        var table1 = new Table { Id = Guid.NewGuid(), TenantId = tenant.Id, TableNumber = "Masa 1", QrToken = "masa-1", Status = "Available" };
        var table2 = new Table { Id = Guid.NewGuid(), TenantId = tenant.Id, TableNumber = "Masa 2", QrToken = "masa-2", Status = "Available" };
        var table3 = new Table { Id = Guid.NewGuid(), TenantId = tenant.Id, TableNumber = "Masa 3", QrToken = "masa-3", Status = "Available" };
        var table4 = new Table { Id = Guid.NewGuid(), TenantId = tenant.Id, TableNumber = "Masa 4 (Teras)", QrToken = "masa-4", Status = "Available" };
        var table5 = new Table { Id = Guid.NewGuid(), TenantId = tenant.Id, TableNumber = "Masa 5 (Teras)", QrToken = "masa-5", Status = "Available" };

        dbContext.Tables.AddRange(table1, table2, table3, table4, table5);

        // 10 Distinct Categories
        var catHotCoffee = new Category { Id = Guid.NewGuid(), TenantId = tenant.Id, Name = "Sıcak Kahveler & Espresso Bar", DisplayOrder = 1, IsActive = true };
        var catColdCoffee = new Category { Id = Guid.NewGuid(), TenantId = tenant.Id, Name = "Soğuk Kahveler & İced Bar", DisplayOrder = 2, IsActive = true };
        var catLemonades = new Category { Id = Guid.NewGuid(), TenantId = tenant.Id, Name = "Limonata & Soğuk Çaylar", DisplayOrder = 3, IsActive = true };
        var catSmoothies = new Category { Id = Guid.NewGuid(), TenantId = tenant.Id, Name = "Smoothie, Milkshake & Frozen", DisplayOrder = 4, IsActive = true };
        var catJuices = new Category { Id = Guid.NewGuid(), TenantId = tenant.Id, Name = "Taze Sıkılmış Detoks & Meyve Suları", DisplayOrder = 5, IsActive = true };
        var catTeas = new Category { Id = Guid.NewGuid(), TenantId = tenant.Id, Name = "Bitki Çayları & Demlemeler", DisplayOrder = 6, IsActive = true };
        var catBreakfast = new Category { Id = Guid.NewGuid(), TenantId = tenant.Id, Name = "Kahvaltılıklar & Brunch", DisplayOrder = 7, IsActive = true };
        var catMains = new Category { Id = Guid.NewGuid(), TenantId = tenant.Id, Name = "Gurme Burger & Ana Yemekler", DisplayOrder = 8, IsActive = true };
        var catItalian = new Category { Id = Guid.NewGuid(), TenantId = tenant.Id, Name = "İtalyan Pizza & Makarna", DisplayOrder = 9, IsActive = true };
        var catDesserts = new Category { Id = Guid.NewGuid(), TenantId = tenant.Id, Name = "Gurme Tatlılar", DisplayOrder = 10, IsActive = true };

        dbContext.Categories.AddRange(catHotCoffee, catColdCoffee, catLemonades, catSmoothies, catJuices, catTeas, catBreakfast, catMains, catItalian, catDesserts);

        var products = new List<Product>();

        // ---------------- 1. SICAK KAHVELER (15 Ürün) ----------------
        var hotCoffees = new[]
        {
            ("Geleneksel Közde Türk Kahvesi", "Közde pişen taze çekim Türk kahvesi, çikolatalı fıstıklı lokum ve su ile.", 80m, "https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?w=600&fit=crop", new string[]{}),
            ("Ege Dibek Kahvesi", "Damla sakızı ve 7 çeşit baharat aromalı yumuşak içimli Dibek kahvesi.", 85m, "https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?w=600&fit=crop", new string[]{}),
            ("Gaziantep Menengiç Kahvesi", "Çitlembik meyvesinden hazırlanan kafeinsiz ve sütlü geleneksel lezzet.", 90m, "https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?w=600&fit=crop", new[]{"Laktoz"}),
            ("Espresso Single", "%100 Arabica çekirdeklerinden taze çekilmiş yoğun kıvamlı İtalyan espresso.", 65m, "https://images.unsplash.com/photo-1510591509098-f4fdc6d0ff04?w=600&fit=crop", new string[]{}),
            ("Espresso Double", "İki ölçek yoğun aromalı Arabica espresso shots.", 85m, "https://images.unsplash.com/photo-1510591509098-f4fdc6d0ff04?w=600&fit=crop", new string[]{}),
            ("Caffe Americano", "Double shot espresso üzerine eklenen sıcak su ile hazırlanan dengeli kahve.", 95m, "https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?w=600&fit=crop", new string[]{}),
            ("Klasik Cappuccino", "Espresso, kadifemsi sıcak süt ve bol süt köpüğü dokunuşu.", 110m, "https://images.unsplash.com/photo-1572442388796-11668602093f?w=600&fit=crop", new[]{"Laktoz"}),
            ("Caffe Latte", "Double shot espresso üzerine eklenen bol sıcak süt ve hafif köpük.", 115m, "https://images.unsplash.com/photo-1570968915860-54d5c301fa9f?w=600&fit=crop", new[]{"Laktoz"}),
            ("Flat White", "Double shot ristretto espresso ve ince mikro köpüklü sıcak süt.", 120m, "https://images.unsplash.com/photo-1577968897966-3d4325b36b61?w=600&fit=crop", new[]{"Laktoz"}),
            ("Cortado İtalyano", "Eşit oranda espresso ve buğulanmış sıcak süt karışımı.", 105m, "https://images.unsplash.com/photo-1510591509098-f4fdc6d0ff04?w=600&fit=crop", new[]{"Laktoz"}),
            ("Caramel Macchiato", "Espresso, sıcak süt, vanilya şurubu ve üzerinde gezdirilen karamel sosu.", 130m, "https://images.unsplash.com/photo-1572442388796-11668602093f?w=600&fit=crop", new[]{"Laktoz"}),
            ("Caffe Mocha", "Espresso, zengin Belçika çikolatası sosu, sıcak süt ve krem şanti.", 135m, "https://images.unsplash.com/photo-1578314675249-a6910f80cc4e?w=600&fit=crop", new[]{"Laktoz"}),
            ("White Chocolate Mocha", "Beyaz Belçika çikolatası sosu, espresso ve kadifemsi sıcak süt.", 140m, "https://images.unsplash.com/photo-1578314675249-a6910f80cc4e?w=600&fit=crop", new[]{"Laktoz"}),
            ("Chai Tea Latte", "Hindistan baharatları, siyah çay özü ve buğulanmış sıcak süt lezzeti.", 125m, "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=600&fit=crop", new[]{"Laktoz"}),
            ("Sıcak Belçika Çikolatası", "Eritilmiş hakiki çikolata, çubuk tarçın ve köpüklü sıcak süt.", 130m, "https://images.unsplash.com/photo-1542990253-0d0f5be5f0ed?w=600&fit=crop", new[]{"Laktoz"})
        };
        foreach (var p in hotCoffees)
        {
            products.Add(new Product { Id = Guid.NewGuid(), TenantId = tenant.Id, CategoryId = catHotCoffee.Id, Name = p.Item1, Description = p.Item2, Price = p.Item3, ImageUrl = p.Item4, Allergens = p.Item5.ToList(), IsAvailable = true });
        }

        // ---------------- 2. SOĞUK KAHVELER (15 Ürün) ----------------
        var coldCoffees = new[]
        {
            ("Iced Americano", "Double shot espresso, soğuk su ve bol kırık buz karışımı.", 100m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new string[]{}),
            ("Iced Caffe Latte", "Espresso, soğuk süt ve buz küpleri eşliğinde ferahlatıcı lezzet.", 120m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new[]{"Laktoz"}),
            ("Iced Caramel Macchiato", "Espresso, soğuk süt, vanilya şurubu ve karamel sosu gezdirilmiş buzlu kahve.", 135m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new[]{"Laktoz"}),
            ("Iced Vanilla Latte", "Taze vanilya çubuğu aroması, soğuk süt ve espresso.", 130m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new[]{"Laktoz"}),
            ("Cold Brew Demleme Kahve", "24 saat soğuk suda demlenmiş yumuşak içimli zengin kafeinli özel kahve.", 125m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new string[]{}),
            ("Nitro Cold Brew", "Azot gazı ile basılmış ipeksi köpüklü ve fıçı soğuk demleme kahve.", 145m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new string[]{}),
            ("Iced Caffe Mocha", "Zengin Belçika çikolatası sosu, espresso, soğuk süt ve buz.", 140m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new[]{"Laktoz"}),
            ("Iced White Chocolate Mocha", "Beyaz çikolata sosu, espresso, soğuk süt ve krem şanti dokunuşu.", 145m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new[]{"Laktoz"}),
            ("Affogato al Caffe", "Vanilyalı dondurma topu üzerine dökülen sıcak double shot espresso.", 130m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new[]{"Laktoz"}),
            ("Espresso Tonic Ferahlığı", "Double shot espresso, buzlu tonik ve taze limon dilimi karışımı.", 125m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new string[]{}),
            ("Iced Chai Tea Latte", "Baharatlı Chai özü, soğuk süt ve buz küpleri.", 130m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new[]{"Laktoz"}),
            ("Caramel Coffee Frappe", "Buz, espresso, süt ve karamelin blendar'da çekilmesiyle hazırlanan frozen kahve.", 145m, "https://images.unsplash.com/photo-1572442388796-11668602093f?w=600&fit=crop", new[]{"Laktoz"}),
            ("Chocolate Cookie Frappe", "Kakaolu bisküvi parçaları, çikolata sosu, espresso ve soğuk süt frappe.", 150m, "https://images.unsplash.com/photo-1572442388796-11668602093f?w=600&fit=crop", new[]{"Gluten", "Laktoz"}),
            ("Coconut Cold Brew", "Hindistan cevizi sütü aromasıyla harmanlanmış ferahlatıcı Cold Brew.", 140m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new string[]{}),
            ("Iced Hazelnut Latte", "Kavrulmuş fındık şurubu, espresso ve buzlu süt lezzeti.", 135m, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=600&fit=crop", new[]{"Laktoz", "Fındık"})
        };
        foreach (var p in coldCoffees)
        {
            products.Add(new Product { Id = Guid.NewGuid(), TenantId = tenant.Id, CategoryId = catColdCoffee.Id, Name = p.Item1, Description = p.Item2, Price = p.Item3, ImageUrl = p.Item4, Allergens = p.Item5.ToList(), IsAvailable = true });
        }

        // ---------------- 3. LİMONATA & SOĞUK ÇAYLAR (10 Ürün) ----------------
        var lemonades = new[]
        {
            ("Ev Yapımı Çilekli Nane Limonata", "Taze sıkılmış limon suyu, ezilmiş çilek püresi, taze nane yaprakları ve kırık buz.", 115m, "https://images.unsplash.com/photo-1513558161293-cdaf765ed2fd?w=600&fit=crop", new string[]{}),
            ("Klasik Nane & Zencefil Limonata", "Taze nane yaprakları ve zencefil özü ile demlenmiş buz gibi ev limonatası.", 105m, "https://images.unsplash.com/photo-1513558161293-cdaf765ed2fd?w=600&fit=crop", new string[]{}),
            ("Karadutlu & Fesleğenli Limonata", "Ege karadut püresi, taze fesleğen ve sıkma limon ferahlığı.", 120m, "https://images.unsplash.com/photo-1513558161293-cdaf765ed2fd?w=600&fit=crop", new string[]{}),
            ("Mango & Tutku Meyveli Limonata", "Tropikal mango parçaları ve çarkıfelek meyvesi aromalı özel limonata.", 125m, "https://images.unsplash.com/photo-1513558161293-cdaf765ed2fd?w=600&fit=crop", new string[]{}),
            ("Ev Yapımı Şeftalili Soğuk Çay", "Taze demlenmiş siyah çay, doğal şeftali püresi ve buz dilimleri.", 110m, "https://images.unsplash.com/photo-1556679343-c7306c1976bc?w=600&fit=crop", new string[]{}),
            ("Mango & Portakal Iced Tea", "Yeşil çay özü, mango parçaları ve taze portakal dilimleriyle soğuk çay.", 115m, "https://images.unsplash.com/photo-1556679343-c7306c1976bc?w=600&fit=crop", new string[]{}),
            ("Karpuzlu & Naneli Soğuk Çay", "Yaz karpuzu özü, taze nane ve demlenmiş soğuk çay ferahlığı.", 120m, "https://images.unsplash.com/photo-1556679343-c7306c1976bc?w=600&fit=crop", new string[]{}),
            ("Hibiskus & Gül Aromalı Iced Tea", "Kırmızı hibiskus çiçeği, gül yaprakları ve buzlu limon karışımı.", 115m, "https://images.unsplash.com/photo-1556679343-c7306c1976bc?w=600&fit=crop", new string[]{}),
            ("Yeşil Çaylı & Limonlu Detoks Iced Tea", "Taze demlenmiş yeşil çay, dilimlenmiş salatalık ve limonlu buz çayı.", 110m, "https://images.unsplash.com/photo-1556679343-c7306c1976bc?w=600&fit=crop", new string[]{}),
            ("Ejder Meyveli & Çilekli Cool Lime", "Narenciye özleri, ejder meyvesi püresi ve bol kırık buzlu ferahlık.", 130m, "https://images.unsplash.com/photo-1513558161293-cdaf765ed2fd?w=600&fit=crop", new string[]{})
        };
        foreach (var p in lemonades)
        {
            products.Add(new Product { Id = Guid.NewGuid(), TenantId = tenant.Id, CategoryId = catLemonades.Id, Name = p.Item1, Description = p.Item2, Price = p.Item3, ImageUrl = p.Item4, Allergens = p.Item5.ToList(), IsAvailable = true });
        }

        // ---------------- 4. SMOOTHIE, MILKSHAKE & FROZEN (10 Ürün) ----------------
        var smoothies = new[]
        {
            ("Mango & Çarkıfelek Smoothie", "Taze mango püresi, çarkıfelek meyvesi, portakal suyu ve süzme yoğurt dokunuşu.", 140m, "https://images.unsplash.com/photo-1553530666-ba11a7da3888?w=600&fit=crop", new[]{"Laktoz"}),
            ("Çilek & Muz Smoothie", "Taze çilek, muz, badem sütü ve bal ile blend edilen sağlıklı içecek.", 135m, "https://images.unsplash.com/photo-1553530666-ba11a7da3888?w=600&fit=crop", new string[]{}),
            ("Orman Meyveli Protein Smoothie", "Böğürtlen, frambuaz, yulaf ezmesi, chia tohumu ve süzme yoğurt.", 150m, "https://images.unsplash.com/photo-1553530666-ba11a7da3888?w=600&fit=crop", new[]{"Laktoz", "Gluten"}),
            ("Avokadolu & Muzlu Detoks Smoothie", "Taze avokado, muz, ıspanak yaprakları, elma suyu ve Hindistan cevizi.", 145m, "https://images.unsplash.com/photo-1553530666-ba11a7da3888?w=600&fit=crop", new string[]{}),
            ("Klasik Vanilyalı Milkshake", "Vanilya çubuklu dondurma, soğuk süt ve üzerinde krem şanti lezzeti.", 135m, "https://images.unsplash.com/photo-1572490122747-3968b75cc699?w=600&fit=crop", new[]{"Laktoz"}),
            ("Belçika Çikolatalı Milkshake", "Kakaolu gurme dondurma, Belçika çikolatası sosu ve soğuk süt.", 140m, "https://images.unsplash.com/photo-1572490122747-3968b75cc699?w=600&fit=crop", new[]{"Laktoz"}),
            ("Oreo Bisküvili Milkshake", "Çıtır Oreo bisküvi parçaları, vanilyalı dondurma ve süt karışımı.", 145m, "https://images.unsplash.com/photo-1572490122747-3968b75cc699?w=600&fit=crop", new[]{"Gluten", "Laktoz"}),
            ("Antep Fıstıklı Gurme Milkshake", "Hakiki Antep fıstığı ezmesi, Maraş dondurması ve soğuk süt.", 160m, "https://images.unsplash.com/photo-1572490122747-3968b75cc699?w=600&fit=crop", new[]{"Laktoz", "Fıstık"}),
            ("Çilekli & Beyaz Çikolatalı Milkshake", "Taze çilekler, beyaz çikolata parçaları ve soğuk süt milkshake.", 140m, "https://images.unsplash.com/photo-1572490122747-3968b75cc699?w=600&fit=crop", new[]{"Laktoz"}),
            ("Karpuz & Kavunlu Frozen", "Taze kavun ve karpuz dilimlerinin kırık buzla karıştırılmasıyla hazırlanan frozen.", 130m, "https://images.unsplash.com/photo-1553530666-ba11a7da3888?w=600&fit=crop", new string[]{})
        };
        foreach (var p in smoothies)
        {
            products.Add(new Product { Id = Guid.NewGuid(), TenantId = tenant.Id, CategoryId = catSmoothies.Id, Name = p.Item1, Description = p.Item2, Price = p.Item3, ImageUrl = p.Item4, Allergens = p.Item5.ToList(), IsAvailable = true });
        }

        // ---------------- 5. TAZE SIKILMIŞ DETOKS & MEYVE SULARI (10 Ürün) ----------------
        var juices = new[]
        {
            ("Taze Sıkılmış Sıkma Portakal Suyu", "Günlük taze sıkılan %100 doğal C vitamini deposu portakal suyu.", 90m, "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=600&fit=crop", new string[]{}),
            ("Nar & Portakal Karışımı", "Taze taze sıkılmış nar ve portakal meyve sularının dengeli lezzeti.", 105m, "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=600&fit=crop", new string[]{}),
            ("Yeşil Detoks Meyve Suyu", "Yeşil elma, salatalık, taze maydanoz, zencefil ve limon sıkımı.", 115m, "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=600&fit=crop", new string[]{}),
            ("Havuç & Portakal enerjisi", "Taze sıkılmış havuç ve portakal suyu, A vitamini deposu.", 95m, "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=600&fit=crop", new string[]{}),
            ("Kırmızı Detoks (Pancar & Elma)", "Kırmızı pancar, ekşi yeşil elma, havuç ve taze zencefil özü.", 115m, "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=600&fit=crop", new string[]{}),
            ("Taze Sıkılmış Greyfurt Suyu", "Ferahlatıcı ve hafif acımsı %100 taze greyfurt suyu.", 95m, "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=600&fit=crop", new string[]{}),
            ("Elma, Kivi & Zencefil Karışımı", "Taze sıkılmış kivi, yeşil elma ve zencefil dokunuşu.", 110m, "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=600&fit=crop", new string[]{}),
            ("Zencefilli Atom Meyve Suyu", "Portakal, elma, havuç, zencefil ve bal karışımı enerji iksiri.", 120m, "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=600&fit=crop", new string[]{}),
            ("Karpuz & Taze Nane Suyu", "Taze sıkılmış karpuz suyu ve serinletici nane yaprakları.", 100m, "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=600&fit=crop", new string[]{}),
            ("Ananas & Çilek Nektarı", "Taze ananas dilimleri ve çileklerin sıkımı ile hazırlanan meyve suyu.", 125m, "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=600&fit=crop", new string[]{})
        };
        foreach (var p in juices)
        {
            products.Add(new Product { Id = Guid.NewGuid(), TenantId = tenant.Id, CategoryId = catJuices.Id, Name = p.Item1, Description = p.Item2, Price = p.Item3, ImageUrl = p.Item4, Allergens = p.Item5.ToList(), IsAvailable = true });
        }

        // ---------------- 6. BİTKİ ÇAYLARI & DEMLEMELER (10 Ürün) ----------------
        var teas = new[]
        {
            ("Sıcak Ihlamur & Ballı Bitki Çayı", "Taze demlenmiş mis kokulu ıhlamur, çubuk tarçın, süzme bal ve taze limon dilimi ile (Kafeinsiz).", 85m, "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=600&fit=crop", new string[]{}),
            ("Taze Nane & Adaçayı Demlemesi", "Ege adaçayı yaprakları, taze nane ve limon dilimleriyle demlenen şifa çayı.", 80m, "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=600&fit=crop", new string[]{}),
            ("Melisa & Papatya Rahatlama Çayı", "Sakinleştirici kurutulmuş papatya çiçekleri ve organik melisa yaprakları.", 85m, "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=600&fit=crop", new string[]{}),
            ("Yaseminli Yeşil Çay", "Çin yasemin çiçekleriyle aromalandırılmış antioksidan deposu yeşil çay.", 85m, "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=600&fit=crop", new string[]{}),
            ("Atom Kış Çayı", "Zencefil, zerdeçal, havlıcan, karanfil, çubuk tarçın, elma kurusu ve bal.", 95m, "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=600&fit=crop", new string[]{}),
            ("Hibiskus & Kuşburnu Çayı", "Kırmızı hibiskus yaprakları ve C vitamini deposu kuşburnu meyvesi.", 85m, "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=600&fit=crop", new string[]{}),
            ("Rooibos Vanilya Çayı", "Güney Afrika kafeinsiz rooibos çayı ve doğal vanilya aroması.", 90m, "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=600&fit=crop", new string[]{}),
            ("Earl Grey Bergamotlu Siyah Çay", "Doğal bergamot aromalı premium yaprak siyah çay demlemesi.", 75m, "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=600&fit=crop", new string[]{}),
            ("Geleneksel Demlik Türk Çayı", "Rize yaylalarından harmanlanmış tavşan kanı taze demlik çay.", 35m, "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=600&fit=crop", new string[]{}),
            ("Yeşil Çay & Biberiye Demlemesi", "Taze biberiye dalları, limon kabukları ve yeşil çay yaprakları.", 85m, "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=600&fit=crop", new string[]{})
        };
        foreach (var p in teas)
        {
            products.Add(new Product { Id = Guid.NewGuid(), TenantId = tenant.Id, CategoryId = catTeas.Id, Name = p.Item1, Description = p.Item2, Price = p.Item3, ImageUrl = p.Item4, Allergens = p.Item5.ToList(), IsAvailable = true });
        }

        // ---------------- 7. KAHVALTILIKLAR & BRUNCH (8 Ürün) ----------------
        var breakfasts = new[]
        {
            ("Serpme Krallık Kahvaltısı (2 Kişilik)", "Ezine peyniri, Kars gravyeri, vişne reçeli, organik bal-kaymak, sahanda sucuklu yumurta, taze simit, boyoz ve demlik çay.", 540m, "https://images.unsplash.com/photo-1533089860892-a7c6f0a88666?w=600&fit=crop", new[]{"Gluten", "Laktoz", "Yumurta"}),
            ("Avokadolu & Poşe Yumurtalı Tost", "Ekşi mayalı tam buğday ekmeği üzerinde ezilmiş avokado, poşe yumurta ve çeri domates.", 230m, "https://images.unsplash.com/photo-1525351484163-7529414344d8?w=600&fit=crop", new[]{"Gluten", "Yumurta"}),
            ("Geleneksel Tereyağlı Çılbır", "Sarımsaklı süzme yoğurt yatağında akışkan poşe yumurta ve nane aromalı tereyağı sosu.", 190m, "https://images.unsplash.com/photo-1509722747041-616f39b57569?w=600&fit=crop", new[]{"Gluten", "Laktoz", "Yumurta"}),
            ("Ege Otlu & Peynirli Gözleme", "El açması çıtır yufkadan lor peyniri ve taze Ege otları dolgulu gözleme.", 175m, "https://images.unsplash.com/photo-1565299585323-38d6b0865b47?w=600&fit=crop", new[]{"Gluten", "Laktoz"}),
            ("Sahanda Sucuklu & Kaşarlı Yumurta", "Bakır sahanda erimiş Kars kaşarı ve taze dana sucuk ile pişirilmiş yumurta.", 160m, "https://images.unsplash.com/photo-1525351484163-7529414344d8?w=600&fit=crop", new[]{"Laktoz", "Yumurta"}),
            ("Geleneksel Bol Domatesli Menemen", "Taze domates, yeşil biber, tereyağı ve isteğe bağlı kaşar peynirli menemen.", 150m, "https://images.unsplash.com/photo-1525351484163-7529414344d8?w=600&fit=crop", new[]{"Yumurta", "Laktoz"}),
            ("Çikolatalı & Meyveli Pankek Kulesi", "Kat kat sıcak pankekler, Nutella sosu, taze muz ve çilek dilimleri.", 180m, "https://images.unsplash.com/photo-1567620905732-2d1ec7ab7445?w=600&fit=crop", new[]{"Gluten", "Laktoz", "Yumurta"}),
            ("Fransız Usulü Sebzeli Frittata Omlet", "Mantar, renkli biberler, parmesan peyniri ve taze otlu kabarık Fransız omleti.", 170m, "https://images.unsplash.com/photo-1525351484163-7529414344d8?w=600&fit=crop", new[]{"Yumurta", "Laktoz"})
        };
        foreach (var p in breakfasts)
        {
            products.Add(new Product { Id = Guid.NewGuid(), TenantId = tenant.Id, CategoryId = catBreakfast.Id, Name = p.Item1, Description = p.Item2, Price = p.Item3, ImageUrl = p.Item4, Allergens = p.Item5.ToList(), IsAvailable = true });
        }

        // ---------------- 8. GURME BURGER & ANA YEMEKLER (8 Ürün) ----------------
        var mains = new[]
        {
            ("Spesiyal Kasap Burger (180gr)", "180gr dana köfte, karamelize soğan, eritilmiş cheddar, füme kaburga, BBQ sos ve patates.", 340m, "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?w=600&fit=crop", new[]{"Gluten", "Laktoz", "Susam"}),
            ("Izgara Özel Kasap Köfte", "Taze baharatlı ızgara köfteler, köz biber-domates, süzme yoğurt ve pirinç pilavı.", 310m, "https://images.unsplash.com/photo-1529042410759-befb1204b468?w=600&fit=crop", new[]{"Gluten", "Laktoz"}),
            ("Çıtır Piliç Schnitzel", "Özel panelenmiş incecik tavuk göğsü, ılık patates salatası ve roka yaprakları.", 280m, "https://images.unsplash.com/photo-1532550907401-a500c9a57435?w=600&fit=crop", new[]{"Gluten", "Yumurta"}),
            ("Kestane Mantarlı Külbastı Bonfile", "Izgarada pişirilmiş 200gr dana bonfile, kestane mantarı sosu ve fırın patates.", 490m, "https://images.unsplash.com/photo-1544025162-d76694265947?w=600&fit=crop", new[]{"Laktoz"}),
            ("Mexican Jalapeño Burger", "Jalapeño biberler, guacamole sos, acı mısır gevreği kaplı köfte ve cheddar.", 350m, "https://images.unsplash.com/photo-1586190848861-99aa4a171e90?w=600&fit=crop", new[]{"Gluten", "Laktoz", "Susam"}),
            ("Izgara Taze Somon Fileto", "Izgarada pişmiş somon fileto, sotelenmiş kuşkonmaz, fırın patates ve limon sos.", 460m, "https://images.unsplash.com/photo-1519708227418-c8fd9a32b7a2?w=600&fit=crop", new[]{"Deniz Ürünleri"}),
            ("Kremalı & Mantarlı Tavuk Külbastı", "Izgara tavuk külbastı dilimleri, fesleğenli krema sosu ve taze sebzeler.", 295m, "https://images.unsplash.com/photo-1532550907401-a500c9a57435?w=600&fit=crop", new[]{"Laktoz"}),
            ("Barbekü Soslu Çıtır Tavuk Tabağı", "Özel marinede beklemiş barbekü soslu tavuk parçaları ve çıtır patates.", 285m, "https://images.unsplash.com/photo-1562967914-608f82629710?w=600&fit=crop", new[]{"Gluten"})
        };
        foreach (var p in mains)
        {
            products.Add(new Product { Id = Guid.NewGuid(), TenantId = tenant.Id, CategoryId = catMains.Id, Name = p.Item1, Description = p.Item2, Price = p.Item3, ImageUrl = p.Item4, Allergens = p.Item5.ToList(), IsAvailable = true });
        }

        // ---------------- 9. İTALYAN PİZZA & MAKARNA (8 Ürün) ----------------
        var italian = new[]
        {
            ("Neapolitan Margherita Pizza", "San Marzano domates sosu, taze fesleğen, sızma zeytinyağı ve taze mozzarella.", 270m, "https://images.unsplash.com/photo-1604382354936-07c5d9983bd3?w=600&fit=crop", new[]{"Gluten", "Laktoz"}),
            ("Dört Peynirli Quattro Formaggi", "Mozzarella, gorgonzola, parmesan, ezine peyniri ve ceviz içi.", 295m, "https://images.unsplash.com/photo-1573821663912-569905455b1c?w=600&fit=crop", new[]{"Gluten", "Laktoz", "Ceviz"}),
            ("Truffle & Mantarlı Fettuccine", "El yapımı fettuccine, dağ mantarları, trüf yağı sosu ve parmesan.", 290m, "https://images.unsplash.com/photo-1551183053-bf91a1d81141?w=600&fit=crop", new[]{"Gluten", "Laktoz"}),
            ("Deniz Mahsüllü Penne Arrabbiata", "Karides, kalamar, acılı domates sosu, sarımsak ve taze fesleğen.", 330m, "https://images.unsplash.com/photo-1563379091339-03b21ab4a4f8?w=600&fit=crop", new[]{"Gluten", "Deniz Ürünleri"}),
            ("Ev Yapımı Kayseri Mantısı", "Kıyma dolgulu el yapımı mantı, sarımsaklı süzme yoğurt ve nane tereyağı.", 265m, "https://images.unsplash.com/photo-1621996346565-e3d5d6281270?w=600&fit=crop", new[]{"Gluten", "Laktoz", "Yumurta"}),
            ("Füme Kaburga & İsli Çerkes Pizzası", "Füme dana kaburga, isli çerkes peyniri, mantar ve özel domates sos.", 320m, "https://images.unsplash.com/photo-1604382354936-07c5d9983bd3?w=600&fit=crop", new[]{"Gluten", "Laktoz"}),
            ("Bolognese Soslu İtalyan Rigatoni", "Ağır ağır demlenmiş kıymalı Bolognese sosu ve taze parmesan peyniri.", 280m, "https://images.unsplash.com/photo-1551183053-bf91a1d81141?w=600&fit=crop", new[]{"Gluten", "Laktoz"}),
            ("Vejetaryen Taş Fırın Pizzası", "Enginar kalbi, köz biber, mısır, zeytin, taze fesleğen ve mozzarella.", 260m, "https://images.unsplash.com/photo-1604382354936-07c5d9983bd3?w=600&fit=crop", new[]{"Gluten", "Laktoz"})
        };
        foreach (var p in italian)
        {
            products.Add(new Product { Id = Guid.NewGuid(), TenantId = tenant.Id, CategoryId = catItalian.Id, Name = p.Item1, Description = p.Item2, Price = p.Item3, ImageUrl = p.Item4, Allergens = p.Item5.ToList(), IsAvailable = true });
        }

        // ---------------- 10. GURME TATLILAR (8 Ürün) ----------------
        var desserts = new[]
        {
            ("San Sebastian Cheesecake", "Akışkan kıvamlı karamelize San Sebastian cheesecake, taze sıcak Belçika çikolatası ile.", 205m, "https://images.unsplash.com/photo-1533134242443-d4fd215305ad?w=600&fit=crop", new[]{"Gluten", "Laktoz", "Yumurta"}),
            ("Antep Fıstıklı Çıtır Baklava", "Gaziantep boz fıstıklı baklava (3 dilim) ve hakiki Maraş dondurması.", 220m, "https://images.unsplash.com/photo-1519676867240-f03562e64548?w=600&fit=crop", new[]{"Gluten", "Fıstık", "Laktoz"}),
            ("Sıcak Çikolatalı Sufle", "Fırından yeni çıkmış içi akışkan sıcak sufle ve vanilyalı ılık dondurma.", 185m, "https://images.unsplash.com/photo-1606313564200-e75d5e30476c?w=600&fit=crop", new[]{"Gluten", "Laktoz", "Yumurta"}),
            ("Klasik İtalyan Tiramisu", "Mascarpone peyniri, espresso ve kahlua aromalı kedi dili bisküvileri.", 195m, "https://images.unsplash.com/photo-1571877227200-a0d98ea607e9?w=600&fit=crop", new[]{"Gluten", "Laktoz", "Yumurta"}),
            ("Çilekli & Muzlu Gurme Magnolia", "Taze çilek, muz parçaları, bisküvi kırıntıları ve ipeksi fırın süt kreması.", 175m, "https://images.unsplash.com/photo-1533134242443-d4fd215305ad?w=600&fit=crop", new[]{"Gluten", "Laktoz"}),
            ("Geleneksel Fırın Sütlaç", "Fırınlanmış üzeri karamelize pirinç sütlacı ve kavrulmuş fındık parçaları.", 140m, "https://images.unsplash.com/photo-1533134242443-d4fd215305ad?w=600&fit=crop", new[]{"Laktoz", "Fındık"}),
            ("Belçika Çikolatalı Islak Brownie", "Sıcak ıslak çikolatalı brownie, ceviz içi ve cevizli dondurma.", 180m, "https://images.unsplash.com/photo-1606313564200-e75d5e30476c?w=600&fit=crop", new[]{"Gluten", "Laktoz", "Ceviz"}),
            ("İspanyol Churros & Çikolata Dip", "Çıtır kızarmış taze İspanyol churros çubukları ve eritilmiş Belçika çikolatası.", 190m, "https://images.unsplash.com/photo-1606313564200-e75d5e30476c?w=600&fit=crop", new[]{"Gluten", "Laktoz", "Yumurta"})
        };
        foreach (var p in desserts)
        {
            products.Add(new Product { Id = Guid.NewGuid(), TenantId = tenant.Id, CategoryId = catDesserts.Id, Name = p.Item1, Description = p.Item2, Price = p.Item3, ImageUrl = p.Item4, Allergens = p.Item5.ToList(), IsAvailable = true });
        }

        dbContext.Products.AddRange(products);
        await dbContext.SaveChangesAsync();
    }
}
