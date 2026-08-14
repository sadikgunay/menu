'use client';

import React from 'react';
import { Product } from '@/types';
import { Plus, Info, AlertCircle } from 'lucide-react';
import { useCartStore } from '@/lib/cartStore';

interface ProductCardProps {
  product: Product;
  onOpenDetails: (product: Product) => void;
}

export const ProductCard: React.FC<ProductCardProps> = ({ product, onOpenDetails }) => {
  const addItem = useCartStore((s) => s.addItem);

  return (
    <div className="bg-white rounded-2xl border border-slate-200/80 shadow-sm hover:shadow-md transition-all overflow-hidden flex flex-col justify-between group">
      <div>
        {/* Image Container */}
        <div className="relative w-full h-44 bg-slate-100 overflow-hidden cursor-pointer" onClick={() => onOpenDetails(product)}>
          {product.imageUrl ? (
            <img
              src={product.imageUrl}
              alt={product.name}
              onError={(e) => {
                e.currentTarget.src = 'https://images.unsplash.com/photo-1546069901-ba9599a7e63c?w=600&fit=crop';
              }}
              className="w-full h-full object-cover group-hover:scale-105 transition-transform duration-300"
            />
          ) : (
            <div className="w-full h-full flex items-center justify-center text-slate-400 font-medium">
              Görsel Yok
            </div>
          )}

          {!product.isAvailable && (
            <div className="absolute inset-0 bg-black/60 backdrop-blur-xs flex items-center justify-center text-white font-bold text-sm">
              Tükendi / Stokta Yok
            </div>
          )}

          {/* Allergen Badges overlay */}
          {product.allergens && product.allergens.length > 0 && (
            <div className="absolute top-2 left-2 flex flex-wrap gap-1">
              {product.allergens.map((alg) => (
                <span
                  key={alg}
                  className="bg-red-500/90 backdrop-blur-xs text-white text-[10px] font-bold px-2 py-0.5 rounded-md flex items-center gap-1 shadow-xs"
                >
                  <AlertCircle className="w-3 h-3" />
                  {alg}
                </span>
              ))}
            </div>
          )}
        </div>

        {/* Content */}
        <div className="p-4 cursor-pointer" onClick={() => onOpenDetails(product)}>
          <h3 className="font-bold text-slate-900 text-base group-hover:text-amber-600 transition-colors line-clamp-1">
            {product.name}
          </h3>
          <p className="text-slate-500 text-xs mt-1 line-clamp-2 leading-relaxed">
            {product.description}
          </p>
        </div>
      </div>

      {/* Footer / Price & Add button */}
      <div className="p-4 pt-0 flex items-center justify-between">
        <div>
          <span className="text-xs text-slate-400 block font-medium">Fiyat</span>
          <span className="text-lg font-extrabold text-amber-600">
            {product.price.toLocaleString('tr-TR', { minimumFractionDigits: 2 })} ₺
          </span>
        </div>

        <div className="flex items-center gap-2">
          <button
            onClick={() => onOpenDetails(product)}
            className="p-2 text-slate-400 hover:text-slate-600 hover:bg-slate-100 rounded-lg transition-colors"
            title="Detay Gör"
          >
            <Info className="w-5 h-5" />
          </button>

          <button
            disabled={!product.isAvailable}
            onClick={() => addItem(product)}
            className={`px-3 py-2 rounded-xl text-sm font-bold flex items-center gap-1 transition-all shadow-xs ${
              product.isAvailable
                ? 'bg-amber-500 hover:bg-amber-600 active:scale-95 text-white'
                : 'bg-slate-200 text-slate-400 cursor-not-allowed'
            }`}
          >
            <Plus className="w-4 h-4" />
            Ekle
          </button>
        </div>
      </div>
    </div>
  );
};
