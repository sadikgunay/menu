'use client';

import React, { useEffect, useState } from 'react';
import { useParams } from 'next/navigation';
import { PublicMenu, Product, OrderResponse } from '@/types';
import { api } from '@/lib/api';
import { Header } from '@/components/customer/Header';
import { CategoryBar } from '@/components/customer/CategoryBar';
import { ProductCard } from '@/components/customer/ProductCard';
import { ProductModal } from '@/components/customer/ProductModal';
import { CartSheet } from '@/components/customer/CartSheet';
import { OrderTracker } from '@/components/customer/OrderTracker';
import { AiChatbot } from '@/components/customer/AiChatbot';
import { useCartStore } from '@/lib/cartStore';
import { Utensils, AlertCircle } from 'lucide-react';

export default function CustomerMenuPage() {
  const params = useParams();
  const tenantSlug = params.tenant as string;
  const tableToken = params.token as string;

  const [menu, setMenu] = useState<PublicMenu | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [selectedCategory, setSelectedCategory] = useState<string>('all');

  const [selectedProduct, setSelectedProduct] = useState<Product | null>(null);
  const [isCartOpen, setIsCartOpen] = useState(false);

  const { activeOrder, setActiveOrder } = useCartStore();

  useEffect(() => {
    async function fetchMenu() {
      try {
        setLoading(true);
        const res = await api.get<PublicMenu>(`/categories/public/${tenantSlug}/${tableToken}`);
        setMenu(res.data);
      } catch (err: any) {
        console.error('Menu load error:', err);
        setError('Geçersiz Kafe veya Masa QR Kodu! Lütfen QR kodunu tekrar okutunuz.');
      } finally {
        setLoading(false);
      }
    }

    if (tenantSlug && tableToken) {
      fetchMenu();
    }
  }, [tenantSlug, tableToken]);

  if (loading) {
    return (
      <div className="min-h-screen bg-slate-50 flex flex-col items-center justify-center p-4">
        <div className="w-12 h-12 border-4 border-amber-500 border-t-transparent rounded-full animate-spin"></div>
        <p className="mt-4 font-semibold text-slate-700 text-sm">Leziz menü yükleniyor...</p>
      </div>
    );
  }

  if (error || !menu) {
    return (
      <div className="min-h-screen bg-slate-50 flex flex-col items-center justify-center p-6 text-center max-w-md mx-auto">
        <div className="w-16 h-16 bg-red-100 text-red-600 rounded-full flex items-center justify-center mb-4">
          <AlertCircle className="w-8 h-8" />
        </div>
        <h2 className="text-xl font-bold text-slate-900">Menü Bulunamadı</h2>
        <p className="text-slate-600 text-sm mt-2">{error || 'İstenen masa veya kafe bilgisine ulaşılamadı.'}</p>
      </div>
    );
  }

  const allProducts = menu.categories.flatMap((c) => c.products);
  const filteredProducts =
    selectedCategory === 'all'
      ? allProducts
      : menu.categories.find((c) => c.id === selectedCategory)?.products || [];

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900 pb-28">
      {/* Top Header */}
      <Header
        tenant={menu.tenant}
        table={menu.table}
        onOpenCart={() => setIsCartOpen(true)}
        onCallWaiter={() => alert('Garson masanıza yönlendirildi! 🤵')}
      />

      {/* Category Scroll Bar */}
      <CategoryBar
        categories={menu.categories}
        activeCategoryId={selectedCategory}
        onSelectCategory={setSelectedCategory}
      />

      {/* Main Product Grid */}
      <main className="max-w-4xl mx-auto px-4 pt-6">
        <div className="flex items-center justify-between mb-4">
          <h2 className="text-lg font-bold text-slate-900 flex items-center gap-2">
            <Utensils className="w-5 h-5 text-amber-500" />
            {selectedCategory === 'all'
              ? 'Tüm Lezzetler'
              : menu.categories.find((c) => c.id === selectedCategory)?.name}
          </h2>
          <span className="text-xs text-slate-500 font-medium">{filteredProducts.length} Çeşit</span>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          {filteredProducts.map((prod) => (
            <ProductCard key={prod.id} product={prod} onOpenDetails={setSelectedProduct} />
          ))}
        </div>
      </main>

      {/* Product Detail Modal */}
      <ProductModal product={selectedProduct} onClose={() => setSelectedProduct(null)} />

      {/* Cart Sheet Drawer */}
      <CartSheet
        isOpen={isCartOpen}
        onClose={() => setIsCartOpen(false)}
        tenantSlug={tenantSlug}
        tableToken={tableToken}
        onOrderSubmitted={(order) => setActiveOrder(order)}
      />

      {/* Live Order Tracker */}
      {activeOrder && (
        <OrderTracker order={activeOrder} onClose={() => setActiveOrder(null)} />
      )}

      {/* Floating AI Chatbot Assistant */}
      <AiChatbot tenantSlug={tenantSlug} />
    </div>
  );
}
