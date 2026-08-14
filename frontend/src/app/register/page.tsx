'use client';

import React, { useState } from 'react';
import Link from 'next/link';
import { api } from '@/lib/api';
import { Check, Sparkles, Utensils, ArrowRight, ShieldCheck, Zap } from 'lucide-react';

export default function CafeRegisterPage() {
  const [cafeName, setCafeName] = useState('');
  const [slug, setSlug] = useState('');
  const [adminEmail, setAdminEmail] = useState('');
  const [password, setPassword] = useState('');
  const [serviceType, setServiceType] = useState<'SelfService' | 'WaiterService'>('SelfService');

  const [isLoading, setIsLoading] = useState(false);
  const [successData, setSuccessData] = useState<{ slug: string; name: string } | null>(null);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);

  const handleSlugAutoFill = (name: string) => {
    setCafeName(name);
    const generatedSlug = name
      .toLowerCase()
      .trim()
      .replace(/ğ/g, 'g')
      .replace(/ü/g, 'u')
      .replace(/ş/g, 's')
      .replace(/ı/g, 'i')
      .replace(/ö/g, 'o')
      .replace(/ç/g, 'c')
      .replace(/[^a-z0-9 -]/g, '')
      .replace(/\s+/g, '-')
      .replace(/-+/g, '-');
    setSlug(generatedSlug);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsLoading(true);
    setErrorMsg(null);

    try {
      const res = await api.post('/tenants/register', {
        cafeName,
        slug,
        adminEmail,
        password,
        serviceType: serviceType === 'SelfService' ? 1 : 0,
      });

      if (res.data.token && res.data.tenantSlug) {
        localStorage.setItem('qr_menu_jwt_token', res.data.token);
        localStorage.setItem('qr_menu_tenant_slug', res.data.tenantSlug);
      }

      setSuccessData({
        slug: res.data.tenantSlug || slug,
        name: res.data.tenantName || cafeName,
      });
    } catch (err: any) {
      console.error('Registration error:', err);
      setErrorMsg(err.response?.data?.message || 'Kayıt sırasında bir hata oluştu.');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="min-h-screen bg-slate-950 text-white flex flex-col justify-between p-4 sm:p-8">
      {/* Header Bar */}
      <header className="max-w-6xl w-full mx-auto flex items-center justify-between py-4">
        <Link href="/" className="flex items-center gap-3">
          <div className="w-10 h-10 rounded-2xl bg-amber-500 text-slate-950 font-black flex items-center justify-center text-xl shadow-lg">
            S
          </div>
          <span className="font-extrabold text-xl tracking-tight text-white">SmartMenu</span>
        </Link>
        <Link
          href="/admin"
          className="text-xs font-bold bg-slate-900 hover:bg-slate-800 text-slate-300 px-4 py-2.5 rounded-xl border border-slate-800 transition-colors"
        >
          Yönetici Girişi ➔
        </Link>
      </header>

      {/* Main Registration Form Container */}
      <main className="max-w-xl w-full mx-auto my-8">
        {successData ? (
          <div className="bg-slate-900 border border-emerald-500/30 rounded-3xl p-8 shadow-2xl text-center space-y-6 animate-fadeIn">
            <div className="w-16 h-16 bg-emerald-500/20 text-emerald-400 rounded-full flex items-center justify-center mx-auto border border-emerald-500/40">
              <Check className="w-8 h-8" />
            </div>
            <div>
              <h2 className="text-2xl font-black text-white">Tebrikler! Kafe Profiliniz Hazır! 🎉</h2>
              <p className="text-slate-400 text-xs mt-2 leading-relaxed">
                <strong className="text-amber-400">{successData.name}</strong> için 14 günlük ücretsiz SmartMenu SaaS denemeniz başlatıldı. Masalarınız ve örnek menünüz otomatik oluşturuldu.
              </p>
            </div>

            <div className="bg-slate-950 p-4 rounded-2xl border border-slate-800 text-left space-y-2">
              <span className="text-[11px] text-slate-500 font-semibold block">Müşteri QR Menü Linkiniz:</span>
              <a
                href={`/${successData.slug}/m/masa-1`}
                target="_blank"
                rel="noreferrer"
                className="text-amber-400 font-bold text-xs hover:underline break-all block"
              >
                http://localhost:3000/{successData.slug}/m/masa-1 ↗
              </a>
            </div>

            <Link
              href="/admin"
              className="w-full bg-amber-500 hover:bg-amber-600 text-slate-950 font-black py-4 rounded-xl shadow-lg transition-all text-sm block"
            >
              Yönetim Paneline Git 🚀
            </Link>
          </div>
        ) : (
          <div className="bg-slate-900 border border-slate-800 rounded-3xl p-6 sm:p-8 shadow-2xl space-y-6">
            <div className="text-center space-y-1">
              <span className="bg-amber-500/10 text-amber-400 border border-amber-500/20 px-3 py-1 rounded-full text-[11px] font-bold inline-flex items-center gap-1.5 mb-2">
                <Sparkles className="w-3.5 h-3.5" /> 14 Gün Ücretsiz Deneme
              </span>
              <h1 className="text-2xl sm:text-3xl font-black text-white">SmartMenu'ya Katılın</h1>
              <p className="text-xs text-slate-400">
                Kafeler ve Restoranlar için Akıllı QR Menü, KDS & AI Garson Platformu
              </p>
            </div>

            {errorMsg && (
              <div className="bg-red-500/10 border border-red-500/20 text-red-400 p-3 rounded-2xl text-xs">
                {errorMsg}
              </div>
            )}

            <form onSubmit={handleSubmit} className="space-y-4">
              <div>
                <label className="block text-xs font-bold text-slate-300 mb-1">Kafe / Restoran Adı</label>
                <input
                  type="text"
                  placeholder="Örn: Espresso Lab & Kafe"
                  value={cafeName}
                  onChange={(e) => handleSlugAutoFill(e.target.value)}
                  className="w-full bg-slate-950 border border-slate-800 rounded-xl px-4 py-3 text-xs text-white focus:outline-none focus:border-amber-500"
                  required
                />
              </div>

              <div>
                <label className="block text-xs font-bold text-slate-300 mb-1">Özel Menü URL Slug</label>
                <div className="flex items-center bg-slate-950 border border-slate-800 rounded-xl px-3 py-2 text-xs text-slate-400">
                  <span className="shrink-0 text-slate-500">smartmenu.com/</span>
                  <input
                    type="text"
                    value={slug}
                    onChange={(e) => setSlug(e.target.value)}
                    className="w-full bg-transparent text-amber-400 font-bold focus:outline-none ml-1"
                    required
                  />
                </div>
              </div>

              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                <div>
                  <label className="block text-xs font-bold text-slate-300 mb-1">Yönetici E-Posta</label>
                  <input
                    type="email"
                    placeholder="admin@kafe.com"
                    value={adminEmail}
                    onChange={(e) => setAdminEmail(e.target.value)}
                    className="w-full bg-slate-950 border border-slate-800 rounded-xl px-4 py-3 text-xs text-white focus:outline-none focus:border-amber-500"
                    required
                  />
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-300 mb-1">Şifre</label>
                  <input
                    type="password"
                    placeholder="••••••••"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    className="w-full bg-slate-950 border border-slate-800 rounded-xl px-4 py-3 text-xs text-white focus:outline-none focus:border-amber-500"
                    required
                  />
                </div>
              </div>

              <div>
                <label className="block text-xs font-bold text-slate-300 mb-2">Servis Modu Tercihi</label>
                <div className="grid grid-cols-2 gap-3">
                  <button
                    type="button"
                    onClick={() => setServiceType('SelfService')}
                    className={`p-3 rounded-xl border text-left transition-all ${
                      serviceType === 'SelfService'
                        ? 'border-amber-500 bg-amber-500/10 text-white'
                        : 'border-slate-800 bg-slate-950 text-slate-400'
                    }`}
                  >
                    <div className="font-bold text-xs flex items-center justify-between">
                      ⚡ Self-Servis Modu
                      {serviceType === 'SelfService' && <Check className="w-4 h-4 text-amber-400" />}
                    </div>
                    <span className="text-[10px] text-slate-400 block mt-1 leading-tight">
                      Mutfak hazır uyarısı müşteriye iletilir.
                    </span>
                  </button>

                  <button
                    type="button"
                    onClick={() => setServiceType('WaiterService')}
                    className={`p-3 rounded-xl border text-left transition-all ${
                      serviceType === 'WaiterService'
                        ? 'border-amber-500 bg-amber-500/10 text-white'
                        : 'border-slate-800 bg-slate-950 text-slate-400'
                    }`}
                  >
                    <div className="font-bold text-xs flex items-center justify-between">
                      🤵 Garsonlu Servis
                      {serviceType === 'WaiterService' && <Check className="w-4 h-4 text-amber-400" />}
                    </div>
                    <span className="text-[10px] text-slate-400 block mt-1 leading-tight">
                      Mutfak uyarısı garsona iletilir.
                    </span>
                  </button>
                </div>
              </div>

              <div className="pt-2">
                <button
                  type="submit"
                  disabled={isLoading}
                  className="w-full bg-amber-500 hover:bg-amber-600 text-slate-950 font-black py-4 rounded-xl shadow-lg transition-all text-xs flex items-center justify-center gap-2"
                >
                  {isLoading ? 'Hesabınız Hazırlanıyor...' : 'Kafemi Ücretsiz Kaydet (14 Gün Deneme)'}
                  <ArrowRight className="w-4 h-4" />
                </button>
              </div>
            </form>
          </div>
        )}
      </main>

      {/* Footer Features */}
      <footer className="max-w-4xl w-full mx-auto grid grid-cols-1 sm:grid-cols-3 gap-4 pt-4 border-t border-slate-900 text-center text-xs text-slate-500">
        <div className="flex items-center justify-center gap-2">
          <ShieldCheck className="w-4 h-4 text-emerald-400" /> Tam Veri İzolasyonu (Tenant Privacy)
        </div>
        <div className="flex items-center justify-center gap-2">
          <Zap className="w-4 h-4 text-amber-400" /> Google Gemini AI Entegrasyonu
        </div>
        <div className="flex items-center justify-center gap-2">
          <Utensils className="w-4 h-4 text-blue-400" /> Sınırsız Masa & QR Üretimi
        </div>
      </footer>
    </div>
  );
}
