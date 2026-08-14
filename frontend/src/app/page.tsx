import Link from 'next/link';
import { QrCode, ChefHat, LayoutDashboard, Sparkles, ArrowRight, Bot, ShieldCheck, Zap } from 'lucide-react';

export default function HomePage() {
  return (
    <div className="min-h-screen bg-slate-950 text-slate-100 flex flex-col justify-between p-6 md:p-12 relative overflow-hidden">
      {/* Background Glow Accents */}
      <div className="absolute top-0 left-1/4 w-96 h-96 bg-amber-500/10 blur-3xl rounded-full pointer-events-none"></div>
      <div className="absolute bottom-0 right-1/4 w-96 h-96 bg-blue-500/10 blur-3xl rounded-full pointer-events-none"></div>

      {/* Header */}
      <header className="max-w-6xl mx-auto w-full flex items-center justify-between z-10">
        <div className="flex items-center gap-3">
          <div className="w-10 h-10 rounded-2xl bg-amber-500 text-slate-950 font-black flex items-center justify-center text-xl shadow-lg">
            Q
          </div>
          <div>
            <span className="font-bold text-white text-lg tracking-tight">QR Menu AI SaaS</span>
            <span className="text-[10px] text-amber-400 font-semibold block">Multi-Tenant Platform</span>
          </div>
        </div>

        <div className="flex items-center gap-4">
          <Link
            href="/admin"
            className="text-xs font-bold text-slate-300 hover:text-white bg-slate-900 border border-slate-800 px-4 py-2.5 rounded-xl transition-all"
          >
            Yönetim Girişi
          </Link>
        </div>
      </header>

      {/* Hero Content */}
      <main className="max-w-4xl mx-auto w-full text-center my-12 z-10 space-y-6">
        <div className="inline-flex items-center gap-2 bg-amber-500/10 border border-amber-500/20 text-amber-400 text-xs font-bold px-4 py-2 rounded-full backdrop-blur-md">
          <Sparkles className="w-4 h-4" /> Google Gemini Flash AI Asistan & SignalR KDS Entegre
        </div>

        <h1 className="text-4xl md:text-6xl font-black tracking-tight text-white leading-tight">
          Kafeler İçin Geleceğin <br />
          <span className="bg-clip-text text-transparent bg-gradient-to-r from-amber-400 via-amber-500 to-amber-600">
            Akıllı QR Menü & AI Asistanı
          </span>
        </h1>

        <p className="text-slate-400 text-base md:text-lg max-w-2xl mx-auto leading-relaxed">
          Çok kiracılı (Multi-Tenant) mimari, anlık SignalR mutfak ekranı, PayTR ödeme simülasyonu ve alerjen korumalı yapay zeka garsonu tek bir platformda.
        </p>

        {/* Demo Quick Portal Cards */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6 pt-8 text-left">
          {/* Card 1: Customer QR Menu */}
          <Link
            href="/lezzet-duragi/m/masa-1"
            className="group bg-slate-900/90 border border-slate-800 hover:border-amber-500/50 p-6 rounded-3xl transition-all hover:scale-[1.02] shadow-xl flex flex-col justify-between"
          >
            <div>
              <div className="w-12 h-12 rounded-2xl bg-amber-500/10 border border-amber-500/30 text-amber-400 flex items-center justify-center mb-4 group-hover:bg-amber-500 group-hover:text-slate-950 transition-colors">
                <QrCode className="w-6 h-6" />
              </div>
              <h3 className="font-bold text-white text-lg group-hover:text-amber-400 transition-colors">
                1. Müşteri QR Menüsü
              </h3>
              <p className="text-xs text-slate-400 mt-2 leading-relaxed">
                Masa 1 QR okuma simülasyonu. Alerjen etiketleri, online ödeme, canlı SignalR sipariş takibi ve AI chatbot.
              </p>
            </div>
            <div className="pt-4 flex items-center text-xs font-bold text-amber-400 gap-1 mt-4">
              Menüyü İncele <ArrowRight className="w-4 h-4 group-hover:translate-x-1 transition-transform" />
            </div>
          </Link>

          {/* Card 2: Kitchen Display System (KDS) */}
          <Link
            href="/kds"
            className="group bg-slate-900/90 border border-slate-800 hover:border-blue-500/50 p-6 rounded-3xl transition-all hover:scale-[1.02] shadow-xl flex flex-col justify-between"
          >
            <div>
              <div className="w-12 h-12 rounded-2xl bg-blue-500/10 border border-blue-500/30 text-blue-400 flex items-center justify-center mb-4 group-hover:bg-blue-500 group-hover:text-slate-950 transition-colors">
                <ChefHat className="w-6 h-6" />
              </div>
              <h3 className="font-bold text-white text-lg group-hover:text-blue-400 transition-colors">
                2. Mutfak Ekranı (KDS)
              </h3>
              <p className="text-xs text-slate-400 mt-2 leading-relaxed">
                SignalR ile anında sesli bildirim düşen mutfak sipariş kartları. Tek tıkla statü güncelleme.
              </p>
            </div>
            <div className="pt-4 flex items-center text-xs font-bold text-blue-400 gap-1 mt-4">
              KDS Ekranını Aç <ArrowRight className="w-4 h-4 group-hover:translate-x-1 transition-transform" />
            </div>
          </Link>

          {/* Card 3: Kafe Management Panel */}
          <Link
            href="/admin"
            className="group bg-slate-900/90 border border-slate-800 hover:border-emerald-500/50 p-6 rounded-3xl transition-all hover:scale-[1.02] shadow-xl flex flex-col justify-between"
          >
            <div>
              <div className="w-12 h-12 rounded-2xl bg-emerald-500/10 border border-emerald-500/30 text-emerald-400 flex items-center justify-center mb-4 group-hover:bg-emerald-500 group-hover:text-slate-950 transition-colors">
                <LayoutDashboard className="w-6 h-6" />
              </div>
              <h3 className="font-bold text-white text-lg group-hover:text-emerald-400 transition-colors">
                3. Yönetim Dashboard
              </h3>
              <p className="text-xs text-slate-400 mt-2 leading-relaxed">
                Menü CRUD, stok takibi, dinamik QR basımı, ciro raporları ve Hizmet Tipi (Self-Servis/Garson) ayarları.
              </p>
            </div>
            <div className="pt-4 flex items-center text-xs font-bold text-emerald-400 gap-1 mt-4">
              Panele Giriş Yap <ArrowRight className="w-4 h-4 group-hover:translate-x-1 transition-transform" />
            </div>
          </Link>
        </div>
      </main>

      {/* Footer */}
      <footer className="max-w-6xl mx-auto w-full text-center text-xs text-slate-600 border-t border-slate-900 pt-6 z-10 flex flex-col sm:flex-row items-center justify-between gap-4">
        <span>© 2026 Multi-Tenant QR Menu & AI Platform. All rights reserved.</span>
        <div className="flex items-center gap-4 text-slate-400">
          <span className="flex items-center gap-1"><ShieldCheck className="w-4 h-4 text-emerald-500" /> Multi-Tenant EF Core</span>
          <span className="flex items-center gap-1"><Zap className="w-4 h-4 text-amber-500" /> SignalR Hub</span>
          <span className="flex items-center gap-1"><Bot className="w-4 h-4 text-blue-500" /> Gemini Flash AI</span>
        </div>
      </footer>
    </div>
  );
}
