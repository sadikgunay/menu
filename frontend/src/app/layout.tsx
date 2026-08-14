import './globals.css';
import type { Metadata } from 'next';

export const metadata: Metadata = {
  title: 'SmartMenu — Akıllı QR Menü, KDS & AI Garson Platformu',
  description: 'SmartMenu: Kafeler için Akıllı QR Menü, Mutfak Ekranı (KDS) ve Gemini AI Garson Asistan SaaS Platformu',
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="tr">
      <body>{children}</body>
    </html>
  );
}
