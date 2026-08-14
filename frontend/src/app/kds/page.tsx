'use client';

import React, { useEffect, useState } from 'react';
import { OrderResponse, OrderStatus } from '@/types';
import { api } from '@/lib/api';
import { startSignalR, safeInvoke } from '@/lib/signalr';
import { ChefHat, Bell, Clock, CheckCircle2, AlertCircle, RefreshCw, Volume2 } from 'lucide-react';

export default function KdsPage() {
  const [orders, setOrders] = useState<OrderResponse[]>([]);
  const [loading, setLoading] = useState(true);

  const fetchActiveOrders = async () => {
    try {
      setLoading(true);
      const tenantRes = await api.get('/tenants/lezzet-duragi');
      const actualTenantId = tenantRes.data.id;
      const res = await api.get<OrderResponse[]>(`/orders/kitchen/tenant/${actualTenantId}`);
      setOrders(res.data);
    } catch (err) {
      console.error('KDS Order load error:', err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchActiveOrders();

    const setupSignalR = async () => {
      try {
        const tenantRes = await api.get('/tenants/lezzet-duragi');
        const actualTenantId = tenantRes.data.id;

        const conn = await startSignalR();
        if (!conn) return;

        await safeInvoke(conn, 'JoinKitchenGroup', actualTenantId);

        conn.on('ReceiveNewOrder', (newOrder: OrderResponse) => {
          setOrders((prev) => [newOrder, ...prev]);
          playChime();
        });

        conn.on('OrderStatusUpdated', (updatedOrder: OrderResponse) => {
          setOrders((prev) =>
            prev
              .map((o) => (o.id === updatedOrder.id ? updatedOrder : o))
              .filter((o) => o.status !== 'Completed' && o.status !== (3 as any))
          );
        });
      } catch (err) {
        console.error('KDS SignalR setup error:', err);
      }
    };

    setupSignalR();
  }, []);

  const playChime = () => {
    try {
      const ctx = new (window.AudioContext || (window as any).webkitAudioContext)();
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.type = 'triangle';
      osc.frequency.setValueAtTime(440, ctx.currentTime);
      osc.frequency.setValueAtTime(880, ctx.currentTime + 0.15);
      gain.gain.setValueAtTime(0.8, ctx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.01, ctx.currentTime + 0.6);
      osc.connect(gain);
      gain.connect(ctx.destination);
      osc.start();
      osc.stop(ctx.currentTime + 0.6);
    } catch (e) {
      console.warn('Sound play error', e);
    }
  };

  const getOrderStatusNumeric = (status: OrderStatus): number => {
    switch (status) {
      case 'Pending':
        return 0;
      case 'Preparing':
        return 1;
      case 'Ready':
        return 2;
      case 'Completed':
        return 3;
      case 'Cancelled':
        return 4;
      default:
        return 0;
    }
  };

  const handleUpdateStatus = async (order: OrderResponse, newStatus: OrderStatus) => {
    try {
      const statusValue = getOrderStatusNumeric(newStatus);
      const res = await api.patch(`/orders/${order.id}/tenant/${order.tenantId}/status`, {
        status: statusValue,
      });

      if (newStatus === 'Completed' || statusValue === 3) {
        setOrders((prev) => prev.filter((o) => o.id !== order.id));
      } else {
        setOrders((prev) => prev.map((o) => (o.id === order.id ? res.data : o)));
      }
    } catch (err) {
      console.error('Status update failed:', err);
      alert('Statü güncellenirken hata oluştu!');
    }
  };

  const getStatusBadge = (status: OrderStatus | number) => {
    if (status === 'Pending' || status === 0) {
      return <span className="bg-amber-500/20 text-amber-400 border border-amber-500/30 px-3 py-1 rounded-lg text-xs font-bold">Yeni Sipariş</span>;
    }
    if (status === 'Preparing' || status === 1) {
      return <span className="bg-blue-500/20 text-blue-400 border border-blue-500/30 px-3 py-1 rounded-lg text-xs font-bold">Hazırlanıyor</span>;
    }
    if (status === 'Ready' || status === 2) {
      return <span className="bg-emerald-500/20 text-emerald-400 border border-emerald-500/30 px-3 py-1 rounded-lg text-xs font-bold">Barda Hazır!</span>;
    }
    return null;
  };

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100 p-6">
      {/* KDS Header */}
      <header className="flex items-center justify-between border-b border-slate-800 pb-5 mb-6">
        <div className="flex items-center gap-3">
          <div className="w-12 h-12 rounded-2xl bg-amber-500 text-slate-950 flex items-center justify-center font-black">
            <ChefHat className="w-7 h-7" />
          </div>
          <div>
            <h1 className="text-2xl font-black tracking-tight text-white flex items-center gap-2">
              Mutfak Canlı Sipariş Ekranı (KDS)
              <span className="bg-emerald-500/20 text-emerald-400 text-xs px-2.5 py-0.5 rounded-full border border-emerald-500/30">
                SignalR Canlı Bağlantı
              </span>
            </h1>
            <p className="text-xs text-slate-400 mt-0.5">Lezzet Durağı Kafe & Restoran • Otomatik Sesli Bildirim</p>
          </div>
        </div>

        <div className="flex items-center gap-3">
          <button
            onClick={fetchActiveOrders}
            className="bg-slate-900 hover:bg-slate-800 text-slate-300 px-4 py-2.5 rounded-xl border border-slate-800 text-xs font-bold flex items-center gap-2 transition-all"
          >
            <RefreshCw className={`w-4 h-4 ${loading ? 'animate-spin' : ''}`} />
            Yenile
          </button>
          <button
            onClick={playChime}
            className="bg-amber-500 hover:bg-amber-600 text-slate-950 px-4 py-2.5 rounded-xl text-xs font-black flex items-center gap-2 transition-all shadow-lg"
          >
            <Volume2 className="w-4 h-4" />
            Zil Test Et
          </button>
        </div>
      </header>

      {/* Orders Grid */}
      {loading && orders.length === 0 ? (
        <div className="h-64 flex items-center justify-center text-slate-500">
          <div className="w-8 h-8 border-4 border-amber-500 border-t-transparent rounded-full animate-spin"></div>
        </div>
      ) : orders.length === 0 ? (
        <div className="h-96 border-2 border-dashed border-slate-800 rounded-3xl flex flex-col items-center justify-center text-slate-500 p-8 text-center">
          <ChefHat className="w-16 h-16 stroke-1 mb-3 text-slate-700" />
          <h3 className="text-lg font-bold text-slate-400">Bekleyen Sipariş Yok</h3>
          <p className="text-xs text-slate-600 mt-1 max-w-xs">Yeni müşteri siparişleri anında bu ekrana sesli uyarı ile düşecektir.</p>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {orders.map((order) => (
            <div
              key={order.id}
              className={`bg-slate-900 border rounded-3xl p-5 shadow-xl flex flex-col justify-between transition-all ${
                order.status === 'Pending' || order.status === (0 as any)
                  ? 'border-amber-500/50 ring-2 ring-amber-500/20'
                  : order.status === 'Preparing' || order.status === (1 as any)
                  ? 'border-blue-500/50'
                  : 'border-emerald-500/50'
              }`}
            >
              <div>
                {/* Order Top Bar */}
                <div className="flex items-center justify-between border-b border-slate-800 pb-3 mb-4">
                  <div className="flex items-center gap-2">
                    <span className="bg-amber-500 text-slate-950 font-black text-sm px-3 py-1 rounded-xl">
                      {order.tableNumber}
                    </span>
                    <span className="text-xs text-slate-400 font-mono">#{order.id.slice(0, 6)}</span>
                  </div>
                  {getStatusBadge(order.status)}
                </div>

                {/* Items List */}
                <div className="space-y-3 mb-4">
                  {order.items.map((item) => (
                    <div key={item.id} className="flex items-start justify-between bg-slate-950/60 p-3 rounded-2xl border border-slate-800/80">
                      <div>
                        <h4 className="font-bold text-slate-100 text-sm">
                          <span className="text-amber-400 font-extrabold text-base mr-1.5">{item.quantity}x</span>
                          {item.productName}
                        </h4>
                        {item.note && (
                          <p className="text-xs text-amber-300/80 italic mt-0.5 bg-amber-500/10 px-2 py-0.5 rounded-md inline-block">
                            Not: {item.note}
                          </p>
                        )}
                      </div>
                    </div>
                  ))}

                  {order.notes && (
                    <div className="bg-red-500/10 border border-red-500/20 p-3 rounded-2xl text-xs text-red-300">
                      <span className="font-bold block uppercase tracking-wider text-[10px] text-red-400">Masa Sipariş Notu:</span>
                      {order.notes}
                    </div>
                  )}
                </div>
              </div>

              {/* Status Action Buttons */}
              <div className="pt-3 border-t border-slate-800 flex gap-2">
                {(order.status === 'Pending' || order.status === (0 as any)) && (
                  <button
                    onClick={() => handleUpdateStatus(order, 'Preparing' as OrderStatus)}
                    className="w-full bg-blue-600 hover:bg-blue-700 text-white font-bold py-3 rounded-2xl text-xs flex items-center justify-center gap-2 transition-all shadow-md active:scale-95"
                  >
                    <ChefHat className="w-4 h-4" /> Hazırlamaya Başla
                  </button>
                )}

                {(order.status === 'Preparing' || order.status === (1 as any)) && (
                  <button
                    onClick={() => handleUpdateStatus(order, 'Ready' as OrderStatus)}
                    className="w-full bg-emerald-600 hover:bg-emerald-700 text-white font-bold py-3 rounded-2xl text-xs flex items-center justify-center gap-2 transition-all shadow-md active:scale-95 animate-pulse"
                  >
                    <CheckCircle2 className="w-4 h-4" /> Hazır İşaretle!
                  </button>
                )}

                {(order.status === 'Ready' || order.status === (2 as any)) && (
                  <button
                    onClick={() => handleUpdateStatus(order, 'Completed' as OrderStatus)}
                    className="w-full bg-slate-800 hover:bg-slate-700 text-slate-300 font-bold py-3 rounded-2xl text-xs flex items-center justify-center gap-2 transition-all"
                  >
                    <CheckCircle2 className="w-4 h-4 text-emerald-400" /> Teslim Edildi & Kapat
                  </button>
                )}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
