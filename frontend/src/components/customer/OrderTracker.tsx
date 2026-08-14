'use client';

import React, { useEffect, useState } from 'react';
import { OrderResponse, OrderStatus } from '@/types';
import { Clock, ChefHat, CheckCircle2, Sparkles, Volume2, X } from 'lucide-react';
import { startSignalR, safeInvoke } from '@/lib/signalr';

interface OrderTrackerProps {
  order: OrderResponse;
  onClose: () => void;
}

export const OrderTracker: React.FC<OrderTrackerProps> = ({ order: initialOrder, onClose }) => {
  const [order, setOrder] = useState<OrderResponse>(initialOrder);
  const [notificationBanner, setNotificationBanner] = useState<string | null>(null);

  useEffect(() => {
    let isSubscribed = true;

    const setupSignalR = async () => {
      const conn = await startSignalR();
      if (!conn) return;

      // Join table group for live updates using safeInvoke helper
      await safeInvoke(conn, 'JoinTableGroup', order.tenantId, order.tableId);

      conn.on('OrderStatusUpdated', (updatedOrder: OrderResponse) => {
        if (!isSubscribed) return;
        if (updatedOrder.id === order.id) {
          setOrder(updatedOrder);

          // Audio/Vibration notification for Ready status in Self-Service mode
          if (updatedOrder.status === 'Ready' || updatedOrder.status === (2 as any)) {
            triggerNotification(updatedOrder.serviceType);
          }
        }
      });
    };

    setupSignalR();

    return () => {
      isSubscribed = false;
    };
  }, [order.id, order.tenantId, order.tableId]);

  const triggerNotification = (serviceType: string) => {
    // Web Audio Chime Sound
    try {
      const audioCtx = new (window.AudioContext || (window as any).webkitAudioContext)();
      const osc = audioCtx.createOscillator();
      const gain = audioCtx.createGain();
      osc.type = 'sine';
      osc.frequency.setValueAtTime(587.33, audioCtx.currentTime); // D5
      osc.frequency.exponentialRampToValueAtTime(880, audioCtx.currentTime + 0.3); // A5
      gain.gain.setValueAtTime(0.5, audioCtx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.01, audioCtx.currentTime + 0.8);
      osc.connect(gain);
      gain.connect(audioCtx.destination);
      osc.start();
      osc.stop(audioCtx.currentTime + 0.8);
    } catch (e) {
      console.warn('Audio playback failed', e);
    }

    // Vibration API
    if (typeof window !== 'undefined' && 'vibrate' in navigator) {
      navigator.vibrate([200, 100, 200, 100, 400]);
    }

    if (serviceType === 'SelfService') {
      setNotificationBanner('🔔 SİPARİŞİNİZ HAZIR! Lütfen bardan/tezgahtan teslim alınız.');
    } else {
      setNotificationBanner('🤵 Siparişiniz mutfakta hazırlandı, garsonumuz masanıza getirmektedir.');
    }
  };

  const steps = [
    { key: 'Pending', label: 'Sipariş Alındı', icon: Clock, color: 'text-amber-500 bg-amber-100' },
    { key: 'Preparing', label: 'Mutfakta Hazırlanıyor', icon: ChefHat, color: 'text-blue-500 bg-blue-100' },
    { key: 'Ready', label: 'Barda Hazır!', icon: Sparkles, color: 'text-emerald-500 bg-emerald-100' },
    { key: 'Completed', label: 'Teslim Edildi', icon: CheckCircle2, color: 'text-slate-500 bg-slate-100' },
  ];

  const getStepIndex = (status: OrderStatus) => {
    switch (status) {
      case 'Pending':
        return 0;
      case 'Preparing':
        return 1;
      case 'Ready':
        return 2;
      case 'Completed':
        return 3;
      default:
        return 0;
    }
  };

  const currentIndex = getStepIndex(order.status);

  return (
    <div className="fixed inset-x-4 bottom-4 z-40 max-w-xl mx-auto bg-slate-900 text-white rounded-3xl p-5 shadow-2xl border border-slate-800 animate-in slide-in-from-bottom duration-300">
      <div className="flex items-center justify-between border-b border-slate-800 pb-3">
        <div className="flex items-center gap-2">
          <span className="relative flex h-3 w-3">
            <span className="animate-ping absolute inline-flex h-full w-full rounded-full bg-emerald-400 opacity-75"></span>
            <span className="relative inline-flex rounded-full h-3 w-3 bg-emerald-500"></span>
          </span>
          <h3 className="font-bold text-sm">Canlı Sipariş Takibi #{order.id.slice(0, 6)}</h3>
        </div>
        <button onClick={onClose} className="text-slate-400 hover:text-white p-1">
          <X className="w-5 h-5" />
        </button>
      </div>

      {/* Self-Service Sound / Vibration Notification Banner */}
      {notificationBanner && (
        <div className="mt-3 bg-gradient-to-r from-amber-500 to-amber-600 text-slate-950 font-black p-3.5 rounded-2xl flex items-center gap-3 animate-pulse shadow-lg">
          <Volume2 className="w-6 h-6 shrink-0" />
          <p className="text-xs leading-snug">{notificationBanner}</p>
        </div>
      )}

      {/* Step Progress Bar */}
      <div className="mt-4 grid grid-cols-4 gap-2 text-center">
        {steps.map((step, idx) => {
          const Icon = step.icon;
          const isActive = idx <= currentIndex;
          const isCurrent = idx === currentIndex;

          return (
            <div key={step.key} className="flex flex-col items-center">
              <div
                className={`w-10 h-10 rounded-2xl flex items-center justify-center transition-all ${
                  isActive ? step.color : 'bg-slate-800 text-slate-600'
                } ${isCurrent ? 'ring-2 ring-amber-400 scale-110 shadow-md' : ''}`}
              >
                <Icon className="w-5 h-5" />
              </div>
              <span
                className={`text-[10px] font-bold mt-2 leading-tight ${
                  isActive ? 'text-slate-200' : 'text-slate-600'
                }`}
              >
                {step.label}
              </span>
            </div>
          );
        })}
      </div>

      {/* Summary info */}
      <div className="mt-4 pt-3 border-t border-slate-800 flex items-center justify-between text-xs text-slate-400">
        <span>{order.items.length} Ürün • Masa {order.tableNumber}</span>
        <span className="font-bold text-amber-400 text-sm">
          {order.totalAmount.toLocaleString('tr-TR', { minimumFractionDigits: 2 })} ₺
        </span>
      </div>
    </div>
  );
};
