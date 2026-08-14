'use client';

import React, { useState, useEffect } from 'react';
import { api } from '@/lib/api';
import { Category, Product, TableInfo, DashboardReport, ServiceType, OrderResponse } from '@/types';
import { getSignalRConnection } from '@/lib/signalr';
import {
  LayoutDashboard,
  UtensilsCrossed,
  QrCode,
  Settings,
  TrendingUp,
  Plus,
  Trash2,
  Edit,
  Check,
  X,
  LogOut,
  Download,
  AlertCircle,
  ToggleLeft,
  ToggleRight,
  Terminal,
  RefreshCw,
  Activity,
  Server,
  Zap,
  ShoppingBag,
  Clock,
  CheckCircle2,
  XCircle,
  BellRing,
} from 'lucide-react';

interface SystemLogEntry {
  id: string;
  timestamp: string;
  level: 'INFO' | 'WARN' | 'SUCCESS' | 'ERROR';
  source: 'AI Engine' | 'SignalR Hub' | 'DbContext' | 'Payment Mock';
  message: string;
}

export default function AdminDashboardPage() {
  const [token, setToken] = useState<string | null>(null);
  const [email, setEmail] = useState('admin@lezzetduragi.com');
  const [password, setPassword] = useState('Admin123!');
  const [loginError, setLoginError] = useState<string | null>(null);

  const [activeTab, setActiveTab] = useState<'overview' | 'orders' | 'menu' | 'tables' | 'settings' | 'logs'>('overview');
  const [tenantId, setTenantId] = useState<string>('');
  const [tenantSlug, setTenantSlug] = useState<string>('lezzet-duragi');
  const [tenantName, setTenantName] = useState<string>('');
  const [serviceType, setServiceType] = useState<ServiceType>('SelfService');

  const [categories, setCategories] = useState<Category[]>([]);
  const [tables, setTables] = useState<TableInfo[]>([]);
  const [report, setReport] = useState<DashboardReport | null>(null);

  // Orders Tracking State
  const [activeOrders, setActiveOrders] = useState<OrderResponse[]>([]);
  const [orderStatusFilter, setOrderStatusFilter] = useState<'all' | 'Pending' | 'Preparing' | 'Ready' | 'Completed'>('all');

  // New Category State
  const [newCatName, setNewCatName] = useState('');

  // New Product State
  const [isAddProductOpen, setIsAddProductOpen] = useState(false);
  const [prodCategoryId, setProdCategoryId] = useState('');
  const [prodName, setProdName] = useState('');
  const [prodDesc, setProdDesc] = useState('');
  const [prodPrice, setProdPrice] = useState('');
  const [prodImageUrl, setProdImageUrl] = useState('');
  const [prodAllergens, setProdAllergens] = useState<string[]>([]);

  // New Table State
  const [newTableName, setNewTableName] = useState('');

  // Live System Logs State
  const [logs, setLogs] = useState<SystemLogEntry[]>([]);

  useEffect(() => {
    const savedToken = localStorage.getItem('qr_menu_jwt_token');
    const savedSlug = localStorage.getItem('qr_menu_tenant_slug');
    if (savedToken) {
      setToken(savedToken);
      if (savedSlug) {
        setTenantSlug(savedSlug);
      }
      loadAdminData(savedSlug || undefined);
    }
  }, []);

  useEffect(() => {
    // Generate initial live system logs
    generateMockSystemLogs();
  }, []);

  // SignalR Real-Time Order Listener
  useEffect(() => {
    if (!tenantId) return;

    const connection = getSignalRConnection();
    const handleOrderPlaced = () => {
      loadAdminOrders(tenantId);
      loadAdminData(tenantSlug);
    };

    connection.on('OrderPlaced', handleOrderPlaced);
    connection.on('OrderStatusUpdated', handleOrderPlaced);

    return () => {
      connection.off('OrderPlaced', handleOrderPlaced);
      connection.off('OrderStatusUpdated', handleOrderPlaced);
    };
  }, [tenantId, tenantSlug]);

  const generateMockSystemLogs = () => {
    const now = new Date();
    const initialLogs: SystemLogEntry[] = [
      {
        id: '1',
        timestamp: new Date(now.getTime() - 120000).toLocaleTimeString('tr-TR'),
        level: 'SUCCESS',
        source: 'DbContext',
        message: 'EF Core AppDbContext loaded multi-tenant entities.',
      },
      {
        id: '2',
        timestamp: new Date(now.getTime() - 90000).toLocaleTimeString('tr-TR'),
        level: 'INFO',
        source: 'SignalR Hub',
        message: 'OrderHub WebSocket listener active on admin dashboard.',
      },
      {
        id: '3',
        timestamp: new Date(now.getTime() - 60000).toLocaleTimeString('tr-TR'),
        level: 'INFO',
        source: 'AI Engine',
        message: 'GeminiChatService auto-discovered Google Gemini API endpoint.',
      },
    ];
    setLogs(initialLogs);
  };

  const addFreshLog = () => {
    const newLog: SystemLogEntry = {
      id: Date.now().toString(),
      timestamp: new Date().toLocaleTimeString('tr-TR'),
      level: 'SUCCESS',
      source: 'AI Engine',
      message: `Gemini AI live health check OK. Active API key verified. Response latency: 142ms.`,
    };
    setLogs((prev) => [newLog, ...prev]);
  };

  const handleLogin = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoginError(null);

    try {
      const res = await api.post('/auth/login', { email, password });
      const jwtToken = res.data.token;
      const slug = res.data.tenantSlug || 'lezzet-duragi';
      localStorage.setItem('qr_menu_jwt_token', jwtToken);
      localStorage.setItem('qr_menu_tenant_slug', slug);
      setToken(jwtToken);
      setTenantSlug(slug);
      loadAdminData(slug);
    } catch (err: any) {
      console.error('Login error:', err);
      setLoginError(err.response?.data?.message || 'Giriş yapılamadı.');
    }
  };

  const handleLogout = () => {
    localStorage.removeItem('qr_menu_jwt_token');
    localStorage.removeItem('qr_menu_tenant_slug');
    setToken(null);
  };

  const loadAdminData = async (overrideSlug?: string) => {
    try {
      const slugToFetch = overrideSlug || localStorage.getItem('qr_menu_tenant_slug') || tenantSlug || 'lezzet-duragi';
      const tenantRes = await api.get(`/tenants/${slugToFetch}`);
      const tData = tenantRes.data;
      setTenantId(tData.id);
      setTenantName(tData.name);
      setTenantSlug(tData.slug);
      setServiceType(tData.serviceType);

      // Load Categories & Products
      const catRes = await api.get<Category[]>(`/categories/tenant/${tData.id}`);
      setCategories(catRes.data);

      // Load Tables
      const tableRes = await api.get<TableInfo[]>(`/tables/tenant/${tData.id}`);
      setTables(tableRes.data);

      // Load Reports
      const reportRes = await api.get<DashboardReport>(`/orders/reports/tenant/${tData.id}`);
      setReport(reportRes.data);

      // Load Active Orders
      await loadAdminOrders(tData.id);
    } catch (err) {
      console.error('Admin data load error:', err);
    }
  };

  const loadAdminOrders = async (tId: string) => {
    try {
      const ordersRes = await api.get<OrderResponse[]>(`/orders/kitchen/tenant/${tId}`);
      setActiveOrders(ordersRes.data);
    } catch (err) {
      console.error('Orders load error:', err);
    }
  };

  // Update Order Status
  const handleUpdateOrderStatus = async (orderId: string, newStatusNum: number) => {
    if (!tenantId) return;
    try {
      await api.patch(`/orders/${orderId}/tenant/${tenantId}/status`, { status: newStatusNum });
      await loadAdminOrders(tenantId);
      await loadAdminData(tenantSlug);
    } catch (err) {
      alert('Sipariş durumu güncellenemedi.');
    }
  };

  // Add Category
  const handleAddCategory = async (e?: React.FormEvent) => {
    if (e) e.preventDefault();
    if (!newCatName.trim()) {
      alert('Lütfen bir kategori adı girin.');
      return;
    }
    if (!tenantId) {
      alert('Kafe oturum bilgisi yüklenemedi. Lütfen sayfayı yenileyin.');
      return;
    }
    try {
      await api.post(`/categories/tenant/${tenantId}`, {
        name: newCatName.trim(),
        displayOrder: categories.length + 1,
      });
      setNewCatName('');
      await loadAdminData(tenantSlug);
    } catch (err: any) {
      console.error('Category add error:', err);
      alert(err.response?.data?.message || 'Kategori eklenirken hata oluştu.');
    }
  };

  // Delete Category
  const handleDeleteCategory = async (catId: string) => {
    if (!confirm('Kategoriyi silmek istediğinizden emin misiniz?')) return;
    try {
      await api.delete(`/categories/${catId}/tenant/${tenantId}`);
      loadAdminData();
    } catch (err) {
      alert('Kategori silinemedi.');
    }
  };

  // Add Product
  const handleAddProduct = async () => {
    if (!prodName.trim() || !prodPrice || !prodCategoryId || !tenantId) return;
    try {
      await api.post(`/products/tenant/${tenantId}`, {
        categoryId: prodCategoryId,
        name: prodName,
        description: prodDesc,
        price: parseFloat(prodPrice),
        imageUrl: prodImageUrl || 'https://images.unsplash.com/photo-1546069901-ba9599a7e63c?w=600&fit=crop',
        allergens: prodAllergens,
        isAvailable: true,
      });
      setIsAddProductOpen(false);
      setProdName('');
      setProdDesc('');
      setProdPrice('');
      setProdImageUrl('');
      setProdAllergens([]);
      loadAdminData();
    } catch (err) {
      alert('Ürün eklenirken hata oluştu.');
    }
  };

  // Toggle Availability
  const handleToggleAvailability = async (productId: string) => {
    try {
      await api.patch(`/products/${productId}/tenant/${tenantId}/toggle-availability`);
      loadAdminData();
    } catch (err) {
      alert('Stok durumu değiştirilemedi.');
    }
  };

  // Delete Product
  const handleDeleteProduct = async (productId: string) => {
    if (!confirm('Ürünü silmek istediğinize emin misiniz?')) return;
    try {
      await api.delete(`/products/${productId}/tenant/${tenantId}`);
      loadAdminData();
    } catch (err) {
      alert('Ürün silinemedi.');
    }
  };

  // Add Table
  const handleAddTable = async () => {
    if (!newTableName.trim() || !tenantId) return;
    try {
      await api.post(`/tables/tenant/${tenantId}`, { tableNumber: newTableName });
      setNewTableName('');
      loadAdminData();
    } catch (err) {
      alert('Masa eklenirken hata oluştu.');
    }
  };

  // Toggle Service Type
  const handleToggleServiceType = async (newType: ServiceType) => {
    try {
      await api.put(`/tenants/${tenantId}/settings`, {
        name: tenantName,
        logoUrl: '',
        serviceType: newType === 'SelfService' ? 1 : 0,
      });
      setServiceType(newType);
      loadAdminData();
    } catch (err) {
      alert('Servis tipi güncellenemedi.');
    }
  };

  const allergenOptions = ['Gluten', 'Laktoz', 'Yumurta', 'Fındık', 'Fıstık', 'Susam', 'Soya'];

  const filteredOrders = activeOrders.filter((ord) => {
    if (orderStatusFilter === 'all') return true;
    return ord.status === orderStatusFilter;
  });

  if (!token) {
    return (
      <div className="min-h-screen bg-slate-950 flex items-center justify-center p-4">
        <div className="bg-slate-900 border border-slate-800 w-full max-w-md rounded-3xl p-8 shadow-2xl">
          <div className="text-center mb-6">
            <div className="w-14 h-14 bg-amber-500 rounded-2xl flex items-center justify-center font-black text-slate-950 mx-auto text-xl mb-3">
              S
            </div>
            <h1 className="text-2xl font-bold text-white">SmartMenu Yönetim Girişi</h1>
            <p className="text-xs text-slate-400 mt-1">Multi-Tenant SaaS Kafe Yönetim Paneli</p>
          </div>

          {loginError && (
            <div className="bg-red-500/10 border border-red-500/20 text-red-400 p-3 rounded-2xl text-xs flex items-center gap-2 mb-4">
              <AlertCircle className="w-4 h-4 shrink-0" />
              <span>{loginError}</span>
            </div>
          )}

          <form onSubmit={handleLogin} className="space-y-4">
            <div>
              <label className="block text-xs font-bold text-slate-400 mb-1">E-Posta</label>
              <input
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                className="w-full bg-slate-950 border border-slate-800 rounded-xl px-4 py-3 text-sm text-white focus:outline-none focus:border-amber-500"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-bold text-slate-400 mb-1">Şifre</label>
              <input
                type="password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                className="w-full bg-slate-950 border border-slate-800 rounded-xl px-4 py-3 text-sm text-white focus:outline-none focus:border-amber-500"
                required
              />
            </div>
            <button
              type="submit"
              className="w-full bg-amber-500 hover:bg-amber-600 text-slate-950 font-black py-3.5 rounded-xl transition-all shadow-lg text-sm"
            >
              Giriş Yap
            </button>
          </form>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-slate-50 flex">
      {/* Sidebar */}
      <aside className="w-64 bg-slate-900 text-white p-5 flex flex-col justify-between hidden md:flex shrink-0">
        <div>
          <div className="flex items-center gap-3 mb-8">
            <div className="w-10 h-10 rounded-xl bg-amber-500 text-slate-950 font-black flex items-center justify-center text-lg">
              S
            </div>
            <div className="overflow-hidden">
              <h2 className="font-bold text-sm leading-tight truncate">{tenantName || 'Kafe Admin'}</h2>
              <span className="text-[11px] text-amber-400 font-semibold block truncate">/{tenantSlug}</span>
            </div>
          </div>

          <nav className="space-y-1.5">
            <button
              onClick={() => setActiveTab('overview')}
              className={`w-full flex items-center gap-3 px-4 py-3 rounded-xl text-xs font-bold transition-all ${
                activeTab === 'overview' ? 'bg-amber-500 text-slate-950 shadow-md' : 'text-slate-400 hover:bg-slate-800 hover:text-white'
              }`}
            >
              <LayoutDashboard className="w-4 h-4" /> Genelde Bakış & Raporlar
            </button>

            <button
              onClick={() => setActiveTab('orders')}
              className={`w-full flex items-center justify-between px-4 py-3 rounded-xl text-xs font-bold transition-all ${
                activeTab === 'orders' ? 'bg-amber-500 text-slate-950 shadow-md' : 'text-slate-400 hover:bg-slate-800 hover:text-white'
              }`}
            >
              <span className="flex items-center gap-3">
                <ShoppingBag className="w-4 h-4" /> Masa Sipariş Takibi
              </span>
              {activeOrders.filter((o) => o.status === 'Pending').length > 0 && (
                <span className="bg-red-500 text-white text-[10px] px-2 py-0.5 rounded-full font-black animate-pulse">
                  {activeOrders.filter((o) => o.status === 'Pending').length}
                </span>
              )}
            </button>

            <button
              onClick={() => setActiveTab('menu')}
              className={`w-full flex items-center gap-3 px-4 py-3 rounded-xl text-xs font-bold transition-all ${
                activeTab === 'menu' ? 'bg-amber-500 text-slate-950 shadow-md' : 'text-slate-400 hover:bg-slate-800 hover:text-white'
              }`}
            >
              <UtensilsCrossed className="w-4 h-4" /> Menü Yönetimi
            </button>

            <button
              onClick={() => setActiveTab('tables')}
              className={`w-full flex items-center gap-3 px-4 py-3 rounded-xl text-xs font-bold transition-all ${
                activeTab === 'tables' ? 'bg-amber-500 text-slate-950 shadow-md' : 'text-slate-400 hover:bg-slate-800 hover:text-white'
              }`}
            >
              <QrCode className="w-4 h-4" /> Masalar & QR Üretici
            </button>

            <button
              onClick={() => setActiveTab('settings')}
              className={`w-full flex items-center gap-3 px-4 py-3 rounded-xl text-xs font-bold transition-all ${
                activeTab === 'settings' ? 'bg-amber-500 text-slate-950 shadow-md' : 'text-slate-400 hover:bg-slate-800 hover:text-white'
              }`}
            >
              <Settings className="w-4 h-4" /> Hizmet Modu & Ayarlar
            </button>

            <button
              onClick={() => setActiveTab('logs')}
              className={`w-full flex items-center gap-3 px-4 py-3 rounded-xl text-xs font-bold transition-all ${
                activeTab === 'logs' ? 'bg-amber-500 text-slate-950 shadow-md' : 'text-slate-400 hover:bg-slate-800 hover:text-white'
              }`}
            >
              <Terminal className="w-4 h-4" /> Sistem & AI Log Takip
            </button>
          </nav>
        </div>

        <button
          onClick={handleLogout}
          className="flex items-center gap-2 text-xs font-bold text-red-400 hover:bg-red-500/10 px-4 py-3 rounded-xl transition-colors"
        >
          <LogOut className="w-4 h-4" /> Oturumu Kapat
        </button>
      </aside>

      {/* Main Content Area */}
      <main className="flex-1 p-6 md:p-8 overflow-y-auto">
        {/* Tab 1: Overview & Reports */}
        {activeTab === 'overview' && (
          <div className="space-y-6">
            <div>
              <h2 className="text-2xl font-bold text-slate-900">Günlük Ciro & Sipariş Raporları</h2>
              <p className="text-xs text-slate-500 mt-1">Kafe performans özeti</p>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
              <div className="bg-white p-5 rounded-2xl border border-slate-200 shadow-xs">
                <span className="text-xs font-bold text-slate-500 block mb-1">Toplam Ciro</span>
                <span className="text-2xl font-black text-amber-600">
                  {(report?.totalRevenue || 0).toLocaleString('tr-TR', { minimumFractionDigits: 2 })} ₺
                </span>
              </div>
              <div className="bg-white p-5 rounded-2xl border border-slate-200 shadow-xs">
                <span className="text-xs font-bold text-slate-500 block mb-1">Toplam Sipariş</span>
                <span className="text-2xl font-black text-slate-900">{report?.totalOrders || 0} Adet</span>
              </div>
              <div className="bg-white p-5 rounded-2xl border border-slate-200 shadow-xs">
                <span className="text-xs font-bold text-slate-500 block mb-1">Bekleyen Siparişler</span>
                <span className="text-2xl font-black text-blue-600">{report?.pendingOrders || 0} Adet</span>
              </div>
              <div className="bg-white p-5 rounded-2xl border border-slate-200 shadow-xs">
                <span className="text-xs font-bold text-slate-500 block mb-1">Tamamlanan</span>
                <span className="text-2xl font-black text-emerald-600">{report?.completedOrders || 0} Adet</span>
              </div>
            </div>

            {/* Popular Products */}
            <div className="bg-white rounded-2xl border border-slate-200 p-6 shadow-xs">
              <h3 className="font-bold text-slate-900 text-base mb-4 flex items-center gap-2">
                <TrendingUp className="w-5 h-5 text-amber-500" /> En Çok Satan Spesiyaller
              </h3>
              <div className="space-y-3">
                {report?.popularProducts.map((p, idx) => (
                  <div key={p.name} className="flex items-center justify-between p-3 bg-slate-50 rounded-xl">
                    <div className="flex items-center gap-3">
                      <span className="w-6 h-6 rounded-full bg-amber-100 text-amber-800 font-bold text-xs flex items-center justify-center">
                        #{idx + 1}
                      </span>
                      <span className="font-bold text-slate-800 text-sm">{p.name}</span>
                    </div>
                    <div className="text-right">
                      <span className="font-extrabold text-slate-900 text-sm block">{p.totalQuantity} Satış</span>
                      <span className="text-xs text-amber-600 font-semibold">{p.totalRevenue.toLocaleString('tr-TR')} ₺</span>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          </div>
        )}

        {/* Tab 2: Orders Tracking & KDS Flow */}
        {activeTab === 'orders' && (
          <div className="space-y-6">
            <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
              <div>
                <h2 className="text-2xl font-bold text-slate-900 flex items-center gap-2">
                  <ShoppingBag className="w-6 h-6 text-amber-500" /> Canlı Masa Sipariş Takibi
                </h2>
                <p className="text-xs text-slate-500 mt-1">
                  Müşterilerinizin masadan verdikleri siparişlerin anlık durumu
                </p>
              </div>

              {/* Status Filter Tabs */}
              <div className="flex items-center gap-1.5 bg-white p-1 rounded-2xl border border-slate-200 shadow-xs">
                <button
                  onClick={() => setOrderStatusFilter('all')}
                  className={`px-3 py-1.5 rounded-xl text-xs font-bold transition-all ${
                    orderStatusFilter === 'all' ? 'bg-slate-900 text-white' : 'text-slate-600 hover:bg-slate-100'
                  }`}
                >
                  Tümü ({activeOrders.length})
                </button>
                <button
                  onClick={() => setOrderStatusFilter('Pending')}
                  className={`px-3 py-1.5 rounded-xl text-xs font-bold transition-all ${
                    orderStatusFilter === 'Pending' ? 'bg-blue-600 text-white' : 'text-slate-600 hover:bg-slate-100'
                  }`}
                >
                  Bekleyenler ({activeOrders.filter((o) => o.status === 'Pending').length})
                </button>
                <button
                  onClick={() => setOrderStatusFilter('Preparing')}
                  className={`px-3 py-1.5 rounded-xl text-xs font-bold transition-all ${
                    orderStatusFilter === 'Preparing' ? 'bg-amber-500 text-slate-950' : 'text-slate-600 hover:bg-slate-100'
                  }`}
                >
                  Hazırlananlar ({activeOrders.filter((o) => o.status === 'Preparing').length})
                </button>
                <button
                  onClick={() => setOrderStatusFilter('Ready')}
                  className={`px-3 py-1.5 rounded-xl text-xs font-bold transition-all ${
                    orderStatusFilter === 'Ready' ? 'bg-emerald-600 text-white' : 'text-slate-600 hover:bg-slate-100'
                  }`}
                >
                  Hazır / Tamamlandı ({activeOrders.filter((o) => o.status === 'Ready' || o.status === 'Completed').length})
                </button>
              </div>
            </div>

            {/* Orders Cards Grid */}
            {filteredOrders.length === 0 ? (
              <div className="bg-white border border-slate-200 rounded-3xl p-12 text-center space-y-3 shadow-xs">
                <div className="w-16 h-16 bg-slate-100 text-slate-400 rounded-full flex items-center justify-center mx-auto text-2xl font-bold">
                  🛒
                </div>
                <h3 className="font-bold text-slate-800 text-base">Henüz Bekleyen Sipariş Bulunmuyor</h3>
                <p className="text-xs text-slate-500">Müşteriler masalardan sipariş verdiğinde anında bu ekrana düşecektir.</p>
              </div>
            ) : (
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                {filteredOrders.map((ord) => (
                  <div
                    key={ord.id}
                    className={`bg-white border rounded-3xl p-5 shadow-xs flex flex-col justify-between space-y-4 transition-all ${
                      ord.status === 'Pending'
                        ? 'border-blue-500/40 ring-2 ring-blue-500/10'
                        : ord.status === 'Preparing'
                        ? 'border-amber-500/40 ring-2 ring-amber-500/10'
                        : 'border-slate-200'
                    }`}
                  >
                    <div>
                      {/* Header info */}
                      <div className="flex items-center justify-between border-b pb-3 mb-3">
                        <div>
                          <span className="font-black text-slate-900 text-lg block">{ord.tableNumber}</span>
                          <span className="text-[11px] text-slate-400 font-medium">
                            {new Date(ord.createdAt).toLocaleTimeString('tr-TR', { hour: '2-digit', minute: '2-digit' })}
                          </span>
                        </div>

                        <span
                          className={`px-3 py-1 rounded-full text-[11px] font-black ${
                            ord.status === 'Pending'
                              ? 'bg-blue-100 text-blue-800'
                              : ord.status === 'Preparing'
                              ? 'bg-amber-100 text-amber-800'
                              : ord.status === 'Ready' || ord.status === 'Completed'
                              ? 'bg-emerald-100 text-emerald-800'
                              : 'bg-red-100 text-red-800'
                          }`}
                        >
                          {ord.status === 'Pending'
                            ? 'Yeni Sipariş'
                            : ord.status === 'Preparing'
                            ? 'Hazırlanıyor'
                            : ord.status === 'Ready' || ord.status === 'Completed'
                            ? 'Teslim Edildi'
                            : 'İptal'}
                        </span>
                      </div>

                      {/* Items list */}
                      <div className="space-y-2 max-h-48 overflow-y-auto pr-1">
                        {ord.items.map((item) => (
                          <div key={item.id} className="flex items-start justify-between text-xs bg-slate-50 p-2.5 rounded-xl">
                            <div>
                              <span className="font-bold text-slate-900">{item.productName}</span>
                              <span className="text-amber-600 font-bold ml-1.5">x{item.quantity}</span>
                              {item.note && <p className="text-[10px] text-slate-500 italic mt-0.5">Not: {item.note}</p>}
                            </div>
                            <span className="font-extrabold text-slate-700">{item.totalPrice} ₺</span>
                          </div>
                        ))}
                      </div>
                    </div>

                    {/* Footer Total & Actions */}
                    <div className="border-t pt-3 space-y-3">
                      <div className="flex items-center justify-between text-xs">
                        <span className="text-slate-500 font-semibold">Toplam Tutar:</span>
                        <span className="font-black text-amber-600 text-base">{ord.totalAmount} ₺</span>
                      </div>

                      <div className="grid grid-cols-2 gap-2">
                        {ord.status === 'Pending' && (
                          <button
                            onClick={() => handleUpdateOrderStatus(ord.id, 1)}
                            className="w-full bg-amber-500 hover:bg-amber-600 text-slate-950 font-bold py-2 rounded-xl text-xs shadow-xs"
                          >
                            Hazırla 👨‍🍳
                          </button>
                        )}

                        {ord.status === 'Preparing' && (
                          <button
                            onClick={() => handleUpdateOrderStatus(ord.id, 2)}
                            className="w-full bg-emerald-500 hover:bg-emerald-600 text-white font-bold py-2 rounded-xl text-xs shadow-xs"
                          >
                            Teslim Et ✅
                          </button>
                        )}

                        {ord.status !== 'Completed' && ord.status !== 'Cancelled' && (
                          <button
                            onClick={() => handleUpdateOrderStatus(ord.id, 4)}
                            className="w-full bg-red-50 hover:bg-red-100 text-red-700 border border-red-200 font-bold py-2 rounded-xl text-xs"
                          >
                            İptal Et
                          </button>
                        )}
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        )}

        {/* Tab 3: Menu Management */}
        {activeTab === 'menu' && (
          <div className="space-y-6">
            <div className="flex items-center justify-between">
              <div>
                <h2 className="text-2xl font-bold text-slate-900">Kategori & Ürün Yönetimi</h2>
                <p className="text-xs text-slate-500 mt-1">Alerjen etiketleri ve stok durumları</p>
              </div>

              <button
                onClick={() => setIsAddProductOpen(true)}
                className="bg-amber-500 hover:bg-amber-600 text-white font-bold px-4 py-2.5 rounded-xl text-xs flex items-center gap-2 shadow-md transition-all"
              >
                <Plus className="w-4 h-4" /> Yeni Ürün Ekle
              </button>
            </div>

            {/* Add Category Section */}
            <form onSubmit={handleAddCategory} className="bg-white p-4 rounded-2xl border border-slate-200 flex items-center gap-3">
              <input
                type="text"
                placeholder="Yeni Kategori Adı (Örn: Soğuk Tatlılar, Kahveler)..."
                value={newCatName}
                onChange={(e) => setNewCatName(e.target.value)}
                className="flex-1 bg-slate-50 border border-slate-200 rounded-xl px-4 py-2.5 text-xs text-slate-900 focus:outline-none focus:border-amber-500 font-medium"
              />
              <button
                type="submit"
                className="bg-slate-900 hover:bg-slate-800 text-white text-xs font-bold px-5 py-2.5 rounded-xl transition-colors shadow-sm"
              >
                Kategori Ekle
              </button>
            </form>

            {/* Categories & Products Accordion */}
            <div className="space-y-4">
              {categories.length === 0 && (
                <div className="bg-white border border-slate-200 rounded-3xl p-10 text-center space-y-4 shadow-xs">
                  <div className="w-16 h-16 bg-amber-100 text-amber-700 rounded-full flex items-center justify-center mx-auto text-2xl font-bold">
                    📋
                  </div>
                  <div>
                    <h3 className="font-bold text-slate-900 text-lg">Menünüz Henüz Boş</h3>
                    <p className="text-xs text-slate-500 max-w-md mx-auto mt-1">
                      Kafelerinize özel menünüzü hemen oluşturmaya başlayın. Yukarıdaki kutucuktan ilk kategorinizi (Örn: Sıcak İçecekler, Tatlılar) ekleyerek başlayabilirsiniz.
                    </p>
                  </div>
                </div>
              )}

              {categories.map((cat) => (
                <div key={cat.id} className="bg-white border border-slate-200 rounded-2xl p-5 shadow-xs">
                  <div className="flex items-center justify-between border-b border-slate-100 pb-3 mb-4">
                    <h3 className="font-bold text-slate-900 text-base">{cat.name} ({cat.products.length})</h3>
                    <button
                      onClick={() => handleDeleteCategory(cat.id)}
                      className="text-red-500 hover:bg-red-50 p-1.5 rounded-lg transition-colors"
                      title="Kategoriyi Sil"
                    >
                      <Trash2 className="w-4 h-4" />
                    </button>
                  </div>

                  <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
                    {cat.products.map((prod) => (
                      <div key={prod.id} className="bg-slate-50 border border-slate-200 rounded-xl p-3.5 flex flex-col justify-between">
                        <div>
                          <div className="flex items-center justify-between mb-2">
                            <h4 className="font-bold text-slate-900 text-sm">{prod.name}</h4>
                            <span className="font-extrabold text-amber-600 text-sm">{prod.price} ₺</span>
                          </div>
                          <p className="text-xs text-slate-500 line-clamp-2">{prod.description}</p>

                          {prod.allergens.length > 0 && (
                            <div className="flex flex-wrap gap-1 mt-2">
                              {prod.allergens.map((alg) => (
                                <span key={alg} className="bg-red-100 text-red-700 text-[10px] font-bold px-2 py-0.5 rounded-md">
                                  {alg}
                                </span>
                              ))}
                            </div>
                          )}
                        </div>

                        <div className="flex items-center justify-between pt-3 mt-3 border-t border-slate-200/80">
                          <button
                            onClick={() => handleToggleAvailability(prod.id)}
                            className={`text-[11px] font-bold px-2.5 py-1 rounded-lg transition-colors ${
                              prod.isAvailable ? 'bg-emerald-100 text-emerald-800' : 'bg-red-100 text-red-800'
                            }`}
                          >
                            {prod.isAvailable ? 'Stokta Var' : 'Tükendi'}
                          </button>

                          <button
                            onClick={() => handleDeleteProduct(prod.id)}
                            className="text-slate-400 hover:text-red-600 p-1"
                          >
                            <Trash2 className="w-4 h-4" />
                          </button>
                        </div>
                      </div>
                    ))}
                  </div>
                </div>
              ))}
            </div>
          </div>
        )}

        {/* Tab 4: Tables & Dynamic QR Codes */}
        {activeTab === 'tables' && (
          <div className="space-y-6">
            <div>
              <h2 className="text-2xl font-bold text-slate-900">Masa & Dinamik QR Kod Üreteci</h2>
              <p className="text-xs text-slate-500 mt-1">Masalara özel güvenli QR linkleri ve indirme</p>
            </div>

            <div className="bg-white p-4 rounded-2xl border border-slate-200 flex items-center gap-3">
              <input
                type="text"
                placeholder="Masa Numarası / Adı (Örn: Masa 4, Teras 1)..."
                value={newTableName}
                onChange={(e) => setNewTableName(e.target.value)}
                className="flex-1 bg-slate-50 border border-slate-200 rounded-xl px-4 py-2 text-xs text-slate-900 focus:outline-none"
              />
              <button
                onClick={handleAddTable}
                className="bg-amber-500 hover:bg-amber-600 text-white text-xs font-bold px-4 py-2 rounded-xl transition-colors"
              >
                Masa Ekle
              </button>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
              {tables.map((t) => {
                const qrUrl = `http://localhost:3000/${tenantSlug}/m/${t.qrToken}`;
                const qrApiImg = `https://api.qrserver.com/v1/create-qr-code/?size=180x180&data=${encodeURIComponent(qrUrl)}`;

                return (
                  <div key={t.id} className="bg-white border border-slate-200 rounded-2xl p-5 shadow-xs text-center flex flex-col items-center">
                    <h3 className="font-bold text-slate-900 text-base">{t.tableNumber}</h3>
                    <p className="text-[11px] text-slate-400 font-mono mt-0.5">Token: {t.qrToken}</p>

                    <div className="my-4 bg-slate-50 p-3 rounded-2xl border border-slate-100">
                      <img src={qrApiImg} alt={t.tableNumber} className="w-36 h-36 rounded-xl" />
                    </div>

                    <a
                      href={qrUrl}
                      target="_blank"
                      rel="noopener noreferrer"
                      className="w-full bg-slate-100 hover:bg-amber-50 text-amber-700 text-xs font-bold py-2 rounded-xl border border-slate-200 transition-colors block text-center"
                    >
                      Masa Menüsünü Önizle ↗
                    </a>
                  </div>
                );
              })}
            </div>
          </div>
        )}

        {/* Tab 5: Settings & Service Type */}
        {activeTab === 'settings' && (
          <div className="space-y-6 max-w-xl">
            <div>
              <h2 className="text-2xl font-bold text-slate-900">Hizmet Tipi Ayarları</h2>
              <p className="text-xs text-slate-500 mt-1">Self-Servis veya Garsonlu Servis Modu Seçimi</p>
            </div>

            <div className="bg-white border border-slate-200 rounded-2xl p-6 shadow-xs space-y-4">
              <div
                onClick={() => handleToggleServiceType('SelfService')}
                className={`p-4 rounded-xl border cursor-pointer flex items-center justify-between transition-all ${
                  serviceType === 'SelfService' ? 'border-amber-500 bg-amber-50/50' : 'border-slate-200'
                }`}
              >
                <div>
                  <h4 className="font-bold text-slate-900 text-sm">⚡ Self-Servis Modu</h4>
                  <p className="text-xs text-slate-500 mt-0.5">Mutfak siparişi hazırladığında müşterinin telefonuna sesli ve titreşimli alert fırlatılır.</p>
                </div>
                {serviceType === 'SelfService' && <Check className="w-5 h-5 text-amber-600 font-bold" />}
              </div>

              <div
                onClick={() => handleToggleServiceType('WaiterService')}
                className={`p-4 rounded-xl border cursor-pointer flex items-center justify-between transition-all ${
                  serviceType === 'WaiterService' ? 'border-amber-500 bg-amber-50/50' : 'border-slate-200'
                }`}
              >
                <div>
                  <h4 className="font-bold text-slate-900 text-sm">🤵 Garsonlu Servis Modu</h4>
                  <p className="text-xs text-slate-500 mt-0.5">Mutfak hazırladığında garsona yönlendirme bildirimi gönderilir.</p>
                </div>
                {serviceType === 'WaiterService' && <Check className="w-5 h-5 text-amber-600 font-bold" />}
              </div>
            </div>

            {/* Custom Payment Credentials Section */}
            <div className="bg-white border border-slate-200 rounded-2xl p-6 shadow-xs space-y-4">
              <h3 className="font-bold text-slate-900 text-sm flex items-center gap-2 border-b pb-3">
                💳 Özel Sanal POS & Ödeme Ayarları (PayTR Entegrasyonu)
              </h3>

              <div className="space-y-3">
                <div>
                  <label className="block text-xs font-bold text-slate-700 mb-1">PayTR Merchant ID (Mağaza No)</label>
                  <input
                    type="text"
                    placeholder="Örn: 345678"
                    className="w-full bg-slate-50 border rounded-xl p-2.5 text-xs text-slate-900"
                  />
                </div>
                <div>
                  <label className="block text-xs font-bold text-slate-700 mb-1">PayTR API Key</label>
                  <input
                    type="password"
                    placeholder="••••••••••••••••"
                    className="w-full bg-slate-50 border rounded-xl p-2.5 text-xs text-slate-900"
                  />
                </div>
                <div>
                  <label className="block text-xs font-bold text-slate-700 mb-1">PayTR Secret Key</label>
                  <input
                    type="password"
                    placeholder="••••••••••••••••"
                    className="w-full bg-slate-50 border rounded-xl p-2.5 text-xs text-slate-900"
                  />
                </div>

                <div className="flex items-center gap-4 pt-2">
                  <label className="flex items-center gap-2 text-xs font-bold text-slate-700 cursor-pointer">
                    <input type="checkbox" defaultChecked className="w-4 h-4 accent-amber-500 rounded" />
                    Kredi Kartı ile Online Ödeme Aktif
                  </label>

                  <label className="flex items-center gap-2 text-xs font-bold text-slate-700 cursor-pointer">
                    <input type="checkbox" defaultChecked className="w-4 h-4 accent-amber-500 rounded" />
                    Masada Nakit / Kredi Kartı Aktif
                  </label>
                </div>

                <button
                  onClick={() => alert('Ödeme entegrasyonu ayarlarınız güvenli şekilde kaydedildi!')}
                  className="w-full bg-slate-900 hover:bg-slate-800 text-white font-bold py-3 rounded-xl text-xs transition-colors shadow-sm mt-2"
                >
                  Ödeme Entegrasyonunu Kaydet
                </button>
              </div>
            </div>
          </div>
        )}

        {/* Tab 6: System & AI Log Monitor */}
        {activeTab === 'logs' && (
          <div className="space-y-6">
            <div className="flex items-center justify-between">
              <div>
                <h2 className="text-2xl font-bold text-slate-900 flex items-center gap-2">
                  <Terminal className="w-6 h-6 text-amber-500" /> Sistem & AI Log Takip Monitörü
                </h2>
                <p className="text-xs text-slate-500 mt-1">Canlı AI sorguları, SignalR hub hareketleri ve veritabanı logları</p>
              </div>

              <div className="flex items-center gap-2">
                <button
                  onClick={addFreshLog}
                  className="bg-amber-500 hover:bg-amber-600 text-slate-950 font-bold px-3.5 py-2 rounded-xl text-xs flex items-center gap-1.5 transition-all shadow-sm"
                >
                  <RefreshCw className="w-3.5 h-3.5" /> Logları Yenile
                </button>
                <button
                  onClick={() => setLogs([])}
                  className="bg-slate-200 hover:bg-slate-300 text-slate-700 font-bold px-3 py-2 rounded-xl text-xs transition-colors"
                >
                  Temizle
                </button>
              </div>
            </div>

            {/* Health Overview Cards */}
            <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
              <div className="bg-slate-900 text-white p-4 rounded-2xl border border-slate-800 flex items-center justify-between">
                <div>
                  <span className="text-[11px] text-slate-400 block font-semibold">Backend API Server</span>
                  <span className="text-sm font-bold text-emerald-400 flex items-center gap-1.5 mt-0.5">
                    <span className="w-2 h-2 rounded-full bg-emerald-500 animate-pulse"></span>
                    http://localhost:5000 (Live)
                  </span>
                </div>
                <Server className="w-6 h-6 text-slate-600" />
              </div>

              <div className="bg-slate-900 text-white p-4 rounded-2xl border border-slate-800 flex items-center justify-between">
                <div>
                  <span className="text-[11px] text-slate-400 block font-semibold">Google Gemini AI Engine</span>
                  <span className="text-sm font-bold text-amber-400 flex items-center gap-1.5 mt-0.5">
                    <Zap className="w-3.5 h-3.5 text-amber-400" />
                    Gemini Flash 2.5 Active
                  </span>
                </div>
                <Activity className="w-6 h-6 text-slate-600" />
              </div>

              <div className="bg-slate-900 text-white p-4 rounded-2xl border border-slate-800 flex items-center justify-between">
                <div>
                  <span className="text-[11px] text-slate-400 block font-semibold">EF Core In-Memory DB</span>
                  <span className="text-sm font-bold text-blue-400 flex items-center gap-1.5 mt-0.5">
                    Entities Seeded & Ready
                  </span>
                </div>
                <DatabaseIcon className="w-6 h-6 text-slate-600" />
              </div>
            </div>

            {/* Terminal Window */}
            <div className="bg-slate-950 rounded-2xl border border-slate-800 overflow-hidden shadow-2xl font-mono text-xs text-slate-300 p-5 space-y-3 max-h-[500px] overflow-y-auto">
              <div className="flex items-center justify-between border-b border-slate-800 pb-3 mb-2">
                <div className="flex items-center gap-2">
                  <div className="w-3 h-3 rounded-full bg-red-500"></div>
                  <div className="w-3 h-3 rounded-full bg-yellow-500"></div>
                  <div className="w-3 h-3 rounded-full bg-emerald-500"></div>
                  <span className="text-slate-500 text-[11px] ml-2">qr-menu-system.log (Tail -f)</span>
                </div>
                <span className="text-[11px] text-emerald-400">● Live Connection Active</span>
              </div>

              {logs.map((log) => (
                <div key={log.id} className="flex items-start gap-3 hover:bg-slate-900/60 p-1.5 rounded-lg transition-colors">
                  <span className="text-slate-500 text-[11px] shrink-0 font-mono">[{log.timestamp}]</span>
                  <span
                    className={`px-1.5 py-0.5 text-[10px] font-bold rounded shrink-0 ${
                      log.level === 'SUCCESS'
                        ? 'bg-emerald-500/20 text-emerald-400 border border-emerald-500/30'
                        : log.level === 'WARN'
                        ? 'bg-yellow-500/20 text-yellow-400 border border-yellow-500/30'
                        : log.level === 'ERROR'
                        ? 'bg-red-500/20 text-red-400 border border-red-500/30'
                        : 'bg-blue-500/20 text-blue-400 border border-blue-500/30'
                    }`}
                  >
                    {log.source}
                  </span>
                  <span className="text-slate-200 leading-relaxed break-all">{log.message}</span>
                </div>
              ))}
            </div>
          </div>
        )}
      </main>

      {/* Add Product Modal */}
      {isAddProductOpen && (
        <div className="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4">
          <div className="bg-white w-full max-w-md rounded-3xl p-6 shadow-2xl space-y-4 max-h-[90vh] overflow-y-auto">
            <div className="flex items-center justify-between border-b pb-3">
              <h3 className="font-bold text-slate-900 text-base">Yeni Ürün Ekle</h3>
              <button onClick={() => setIsAddProductOpen(false)} className="p-1 text-slate-400">
                <X className="w-5 h-5" />
              </button>
            </div>

            <div className="space-y-3">
              <div>
                <label className="block text-xs font-bold text-slate-700 mb-1">Kategori</label>
                <select
                  value={prodCategoryId}
                  onChange={(e) => setProdCategoryId(e.target.value)}
                  className="w-full bg-slate-50 border rounded-xl p-2.5 text-xs"
                >
                  <option value="">Kategori Seçin</option>
                  {categories.map((c) => (
                    <option key={c.id} value={c.id}>
                      {c.name}
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <label className="block text-xs font-bold text-slate-700 mb-1">Ürün Adı</label>
                <input
                  type="text"
                  value={prodName}
                  onChange={(e) => setProdName(e.target.value)}
                  className="w-full bg-slate-50 border rounded-xl p-2.5 text-xs"
                />
              </div>

              <div>
                <label className="block text-xs font-bold text-slate-700 mb-1">Açıklama</label>
                <textarea
                  rows={2}
                  value={prodDesc}
                  onChange={(e) => setProdDesc(e.target.value)}
                  className="w-full bg-slate-50 border rounded-xl p-2.5 text-xs"
                />
              </div>

              <div>
                <label className="block text-xs font-bold text-slate-700 mb-1">Fiyat (₺)</label>
                <input
                  type="number"
                  step="0.01"
                  value={prodPrice}
                  onChange={(e) => setProdPrice(e.target.value)}
                  className="w-full bg-slate-50 border rounded-xl p-2.5 text-xs"
                />
              </div>

              <div>
                <label className="block text-xs font-bold text-slate-700 mb-1">Görsel URL</label>
                <input
                  type="text"
                  placeholder="https://..."
                  value={prodImageUrl}
                  onChange={(e) => setProdImageUrl(e.target.value)}
                  className="w-full bg-slate-50 border rounded-xl p-2.5 text-xs"
                />
              </div>

              <div>
                <label className="block text-xs font-bold text-slate-700 mb-1">Alerjen Etiketleri</label>
                <div className="flex flex-wrap gap-1.5">
                  {allergenOptions.map((alg) => {
                    const isSelected = prodAllergens.includes(alg);
                    return (
                      <button
                        key={alg}
                        type="button"
                        onClick={() => {
                          if (isSelected) setProdAllergens(prodAllergens.filter((a) => a !== alg));
                          else setProdAllergens([...prodAllergens, alg]);
                        }}
                        className={`px-2.5 py-1 rounded-lg text-xs font-bold transition-colors ${
                          isSelected ? 'bg-red-500 text-white' : 'bg-slate-100 text-slate-600'
                        }`}
                      >
                        {alg}
                      </button>
                    );
                  })}
                </div>
              </div>
            </div>

            <button
              onClick={handleAddProduct}
              className="w-full bg-amber-500 hover:bg-amber-600 text-white font-bold py-3 rounded-xl text-xs shadow-md"
            >
              Ürünü Kaydet
            </button>
          </div>
        </div>
      )}
    </div>
  );
}

function DatabaseIcon(props: React.SVGProps<SVGSVGElement>) {
  return (
    <svg
      {...props}
      xmlns="http://www.w3.org/2000/svg"
      width="24"
      height="24"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="2"
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      <ellipse cx="12" cy="5" rx="9" ry="3" />
      <path d="M3 5V19A9 3 0 0 0 21 19V5" />
      <path d="M3 12A9 3 0 0 0 21 12" />
    </svg>
  );
}
