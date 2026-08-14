'use client';

import React, { useState } from 'react';
import { Product } from '@/types';
import { X, Plus, Minus, AlertTriangle, ShoppingBag } from 'lucide-react';
import { useCartStore } from '@/lib/cartStore';

interface ProductModalProps {
  product: Product | null;
  onClose: () => void;
}

export const ProductModal: React.FC<ProductModalProps> = ({ product, onClose }) => {
  const [quantity, setQuantity] = useState(1);
  const [note, setNote] = useState('');
  const addItem = useCartStore((s) => s.addItem);

  if (!product) return null;

  const handleAddToCart = () => {
    addItem(product, quantity, note);
    setQuantity(1);
    setNote('');
    onClose();
  };

  return (
    <div className="fixed inset-0 z-50 bg-black/60 backdrop-blur-xs flex items-center justify-center p-4 animate-in fade-in duration-200">
      <div className="bg-white w-full max-w-md rounded-3xl overflow-hidden shadow-2xl flex flex-col max-h-[90vh]">
        {/* Header Image */}
        <div className="relative h-56 bg-slate-100">
          {product.imageUrl ? (
            <img src={product.imageUrl} alt={product.name} className="w-full h-full object-cover" />
          ) : (
            <div className="w-full h-full flex items-center justify-center text-slate-400 font-semibold">
              Görsel Bulunmuyor
            </div>
          )}
          <button
            onClick={onClose}
            className="absolute top-3 right-3 bg-black/50 text-white p-2 rounded-full hover:bg-black/70 transition-colors"
          >
            <X className="w-5 h-5" />
          </button>
        </div>

        {/* Content Body */}
        <div className="p-6 overflow-y-auto space-y-4 flex-1">
          <div>
            <span className="text-xs font-bold uppercase tracking-wider text-amber-600 bg-amber-50 px-2.5 py-1 rounded-md">
              {product.categoryName}
            </span>
            <h2 className="text-2xl font-bold text-slate-900 mt-2">{product.name}</h2>
            <p className="text-slate-600 text-sm mt-1 leading-relaxed">{product.description}</p>
          </div>

          {/* Allergens Warning Box */}
          {product.allergens && product.allergens.length > 0 && (
            <div className="bg-red-50 border border-red-200 rounded-2xl p-3.5 flex items-start gap-3">
              <AlertTriangle className="w-5 h-5 text-red-600 shrink-0 mt-0.5" />
              <div>
                <h4 className="text-xs font-bold text-red-900 uppercase tracking-wide">Alerjen Uyarısı</h4>
                <p className="text-xs text-red-700 mt-0.5">
                  Bu ürün şu alerjen maddeleri barındırmaktadır:{' '}
                  <span className="font-semibold">{product.allergens.join(', ')}</span>
                </p>
              </div>
            </div>
          )}

          {/* Special Order Note */}
          <div>
            <label className="block text-xs font-bold text-slate-700 uppercase tracking-wider mb-1.5">
              Sipariş Notunuz (İsteğe Bağlı)
            </label>
            <input
              type="text"
              placeholder="Örn: Az pişmiş olsun, sosu ayrı gelsin..."
              value={note}
              onChange={(e) => setNote(e.target.value)}
              className="w-full bg-slate-50 border border-slate-200 rounded-xl px-3.5 py-2.5 text-sm text-slate-900 focus:outline-none focus:ring-2 focus:ring-amber-500/20 focus:border-amber-500 transition-all"
            />
          </div>
        </div>

        {/* Footer Actions */}
        <div className="p-4 bg-slate-50 border-t border-slate-200 flex items-center justify-between gap-4">
          {/* Quantity Selector */}
          <div className="flex items-center bg-white border border-slate-200 rounded-xl px-2 py-1 shadow-xs">
            <button
              onClick={() => setQuantity(Math.max(1, quantity - 1))}
              className="p-1 text-slate-600 hover:text-slate-900 hover:bg-slate-100 rounded-lg transition-colors"
            >
              <Minus className="w-4 h-4" />
            </button>
            <span className="w-8 text-center font-extrabold text-slate-900 text-sm">{quantity}</span>
            <button
              onClick={() => setQuantity(quantity + 1)}
              className="p-1 text-slate-600 hover:text-slate-900 hover:bg-slate-100 rounded-lg transition-colors"
            >
              <Plus className="w-4 h-4" />
            </button>
          </div>

          {/* Add Button */}
          <button
            onClick={handleAddToCart}
            className="flex-1 bg-amber-500 hover:bg-amber-600 text-white font-bold py-3 px-4 rounded-xl flex items-center justify-center gap-2 transition-all shadow-md active:scale-95"
          >
            <ShoppingBag className="w-5 h-5" />
            <span>{(product.price * quantity).toLocaleString('tr-TR', { minimumFractionDigits: 2 })} ₺ • Ekle</span>
          </button>
        </div>
      </div>
    </div>
  );
};
