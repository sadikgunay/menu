'use client';

import React from 'react';
import { TenantInfo, TableInfo } from '@/types';
import { BellRing, Utensils, ShoppingBag } from 'lucide-react';
import { useCartStore } from '@/lib/cartStore';

interface HeaderProps {
  tenant: TenantInfo;
  table: TableInfo;
  onOpenCart: () => void;
  onCallWaiter?: () => void;
}

export const Header: React.FC<HeaderProps> = ({ tenant, table, onOpenCart, onCallWaiter }) => {
  const itemCount = useCartStore((s) => s.getItemCount());

  return (
    <header className="sticky top-0 z-30 bg-white/90 backdrop-blur-md border-b border-slate-200 shadow-sm px-4 py-3">
      <div className="max-w-4xl mx-auto flex items-center justify-between">
        {/* Tenant branding */}
        <div className="flex items-center gap-3">
          {tenant.logoUrl ? (
            <img
              src={tenant.logoUrl}
              alt={tenant.name}
              className="w-10 h-10 rounded-full object-cover border border-amber-500/30 shadow-xs"
            />
          ) : (
            <div className="w-10 h-10 rounded-full bg-amber-500 text-white flex items-center justify-center font-bold text-lg">
              {tenant.name.charAt(0)}
            </div>
          )}
          <div>
            <h1 className="font-bold text-slate-900 text-base leading-tight">{tenant.name}</h1>
            <div className="flex items-center gap-2 text-xs text-slate-500">
              <span className="bg-amber-100 text-amber-800 font-semibold px-2 py-0.5 rounded-full">
                {table.tableNumber}
              </span>
              <span>•</span>
              <span className="text-slate-500 font-medium">
                {tenant.serviceType === 'SelfService' ? '⚡ Self-Servis Modu' : '🤵 Garson Servisi'}
              </span>
            </div>
          </div>
        </div>

        {/* Action Buttons */}
        <div className="flex items-center gap-2">
          {tenant.serviceType === 'WaiterService' && (
            <button
              onClick={onCallWaiter}
              className="p-2 text-slate-700 hover:text-amber-600 hover:bg-amber-50 rounded-full transition-colors relative"
              title="Garson Çağır"
            >
              <BellRing className="w-5 h-5" />
            </button>
          )}

          <button
            onClick={onOpenCart}
            className="relative bg-amber-500 hover:bg-amber-600 text-white font-medium px-3 py-2 rounded-xl flex items-center gap-2 transition-all shadow-md active:scale-95"
          >
            <ShoppingBag className="w-5 h-5" />
            <span className="hidden sm:inline font-semibold">Sepetim</span>
            {itemCount > 0 && (
              <span className="bg-white text-amber-600 font-bold text-xs px-2 py-0.5 rounded-full shadow-xs">
                {itemCount}
              </span>
            )}
          </button>
        </div>
      </div>
    </header>
  );
};
