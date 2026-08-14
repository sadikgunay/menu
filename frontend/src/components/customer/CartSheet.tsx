'use client';

import React, { useState } from 'react';
import { useCartStore } from '@/lib/cartStore';
import { X, Trash2, Plus, Minus, CreditCard, ShoppingBag, CheckCircle2, Loader2 } from 'lucide-react';
import { api } from '@/lib/api';
import { OrderResponse } from '@/types';

interface CartSheetProps {
  isOpen: boolean;
  onClose: () => void;
  tenantSlug: string;
  tableToken: string;
  onOrderSubmitted: (order: OrderResponse) => void;
}

export const CartSheet: React.FC<CartSheetProps> = ({
  isOpen,
  onClose,
  tenantSlug,
  tableToken,
  onOrderSubmitted,
}) => {
  const { items, updateQuantity, removeItem, clearCart, getTotal } = useCartStore();
  const [orderNotes, setOrderNotes] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [paymentStep, setPaymentStep] = useState(false);

  if (!isOpen) return null;

  const total = getTotal();

  const handleCheckout = async () => {
    if (items.length === 0) return;
    setIsSubmitting(true);

    try {
      const payload = {
        tenantSlug,
        tableToken,
        orderType: 0, // DineIn
        notes: orderNotes,
        items: items.map((i) => ({
          productId: i.product.id,
          quantity: i.quantity,
          note: i.note,
        })),
      };

      const res = await api.post<OrderResponse>('/orders', payload);
      clearCart();
      setIsSubmitting(false);
      setPaymentStep(false);
      onClose();
      onOrderSubmitted(res.data);
    } catch (err) {
      console.error('Sipariş oluşturma hatası:', err);
      setIsSubmitting(false);
      alert('Sipariş gönderilirken bir hata oluştu. Lütfen tekrar deneyiniz.');
    }
  };

  return (
    <div className="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex justify-end animate-in fade-in duration-200">
      <div className="bg-white w-full max-w-md h-full flex flex-col shadow-2xl animate-in slide-in-from-right duration-300">
        {/* Header */}
        <div className="p-4 border-b border-slate-200 flex items-center justify-between bg-slate-50">
          <div className="flex items-center gap-2">
            <ShoppingBag className="w-5 h-5 text-amber-600" />
            <h2 className="font-bold text-slate-900 text-lg">Sipariş Sepetim</h2>
          </div>
          <button
            onClick={onClose}
            className="p-1.5 text-slate-400 hover:text-slate-700 rounded-lg transition-colors"
          >
            <X className="w-6 h-6" />
          </button>
        </div>

        {/* Cart Items List */}
        <div className="flex-1 overflow-y-auto p-4 space-y-4">
          {items.length === 0 ? (
            <div className="h-full flex flex-col items-center justify-center text-slate-400 py-12">
              <ShoppingBag className="w-16 h-16 stroke-1 mb-3 text-slate-300" />
              <p className="font-semibold text-slate-600">Sepetiniz Boş</p>
              <p className="text-xs text-slate-400 mt-1">Lezzetli ürünlerimizden eklemeye başlayın!</p>
            </div>
          ) : (
            items.map((item) => (
              <div
                key={item.product.id}
                className="bg-slate-50 border border-slate-200/80 rounded-2xl p-3.5 flex items-center justify-between gap-3 shadow-2xs"
              >
                <div className="flex items-center gap-3 min-w-0">
                  {item.product.imageUrl && (
                    <img
                      src={item.product.imageUrl}
                      alt={item.product.name}
                      className="w-14 h-14 rounded-xl object-cover shrink-0"
                    />
                  )}
                  <div className="min-w-0">
                    <h4 className="font-bold text-slate-900 text-sm truncate">{item.product.name}</h4>
                    <p className="text-xs text-amber-600 font-extrabold mt-0.5">
                      {item.product.price.toLocaleString('tr-TR', { minimumFractionDigits: 2 })} ₺
                    </p>
                    {item.note && (
                      <p className="text-[11px] text-slate-500 italic mt-0.5 truncate">Not: {item.note}</p>
                    )}
                  </div>
                </div>

                {/* Quantity Controls */}
                <div className="flex items-center gap-1.5 bg-white border border-slate-200 rounded-xl p-1 shrink-0">
                  <button
                    onClick={() => updateQuantity(item.product.id, item.quantity - 1)}
                    className="p-1 text-slate-600 hover:text-slate-900 hover:bg-slate-100 rounded-md transition-colors"
                  >
                    <Minus className="w-3.5 h-3.5" />
                  </button>
                  <span className="w-5 text-center font-bold text-xs text-slate-900">{item.quantity}</span>
                  <button
                    onClick={() => updateQuantity(item.product.id, item.quantity + 1)}
                    className="p-1 text-slate-600 hover:text-slate-900 hover:bg-slate-100 rounded-md transition-colors"
                  >
                    <Plus className="w-3.5 h-3.5" />
                  </button>
                </div>
              </div>
            ))
          )}

          {items.length > 0 && (
            <div>
              <label className="block text-xs font-bold text-slate-700 uppercase tracking-wider mb-1.5">
                Genel Sipariş Notu
              </label>
              <textarea
                rows={2}
                placeholder="Masaya peçete, ketçap-mayonez isteği vb..."
                value={orderNotes}
                onChange={(e) => setOrderNotes(e.target.value)}
                className="w-full bg-slate-50 border border-slate-200 rounded-xl p-3 text-xs text-slate-900 focus:outline-none focus:ring-2 focus:ring-amber-500/20 focus:border-amber-500 transition-all resize-none"
              />
            </div>
          )}
        </div>

        {/* Footer Checkout Box */}
        {items.length > 0 && (
          <div className="p-4 bg-slate-50 border-t border-slate-200 space-y-3">
            <div className="flex items-center justify-between text-sm">
              <span className="text-slate-600 font-medium">Toplam Tutar</span>
              <span className="text-xl font-black text-amber-600">
                {total.toLocaleString('tr-TR', { minimumFractionDigits: 2 })} ₺
              </span>
            </div>

            {paymentStep ? (
              <div className="bg-amber-50 border border-amber-200 rounded-2xl p-4 space-y-3">
                <div className="flex items-center justify-between text-xs text-amber-900 font-bold">
                  <span>PayTR / İyzico Güvenli Ödeme</span>
                  <CreditCard className="w-4 h-4" />
                </div>
                <div className="bg-white p-3 rounded-xl border border-slate-200 text-xs space-y-1.5">
                  <div className="flex justify-between text-slate-600">
                    <span>Test Kartı:</span>
                    <span className="font-mono font-bold">4000 0000 0000 0000</span>
                  </div>
                  <div className="flex justify-between text-slate-600">
                    <span>Durum:</span>
                    <span className="text-emerald-600 font-semibold flex items-center gap-1">
                      <CheckCircle2 className="w-3.5 h-3.5" /> Doğrulandı (Mock)
                    </span>
                  </div>
                </div>

                <div className="flex gap-2">
                  <button
                    onClick={() => setPaymentStep(false)}
                    className="w-1/3 bg-slate-200 text-slate-700 font-bold py-2.5 rounded-xl text-xs"
                  >
                    Geri
                  </button>
                  <button
                    disabled={isSubmitting}
                    onClick={handleCheckout}
                    className="w-2/3 bg-emerald-600 hover:bg-emerald-700 text-white font-bold py-2.5 rounded-xl text-xs flex items-center justify-center gap-1.5 shadow-md"
                  >
                    {isSubmitting ? (
                      <Loader2 className="w-4 h-4 animate-spin" />
                    ) : (
                      <>
                        <CheckCircle2 className="w-4 h-4" /> Öde & Onayla
                      </>
                    )}
                  </button>
                </div>
              </div>
            ) : (
              <button
                onClick={() => setPaymentStep(true)}
                className="w-full bg-amber-500 hover:bg-amber-600 text-white font-bold py-3.5 rounded-xl flex items-center justify-center gap-2 transition-all shadow-md active:scale-95 text-sm"
              >
                <CreditCard className="w-5 h-5" />
                <span>Online Ödemeye Geç ({total.toLocaleString('tr-TR', { minimumFractionDigits: 2 })} ₺)</span>
              </button>
            )}
          </div>
        )}
      </div>
    </div>
  );
};
