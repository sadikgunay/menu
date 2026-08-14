# 🍽️ Multi-Tenant QR Menu & AI Waiter System

[![CI/CD Pipeline](https://github.com/username/qr-menu-system/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/username/qr-menu-system/actions)
[![Security Scan](https://github.com/username/qr-menu-system/actions/workflows/security.yml/badge.svg)](https://github.com/username/qr-menu-system/actions)
![NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![Next.js 14](https://img.shields.io/badge/Next.js-14.2-000000?logo=next.js)
![TailwindCSS](https://img.shields.io/badge/Tailwind-3.4-38B2AC?logo=tailwindcss)
![License](https://img.shields.io/badge/License-MIT-green.svg)

A modern, production-grade **Multi-Tenant SaaS QR Menu, Order Management, Real-Time Kitchen Display System (KDS)** and **AI Garson Assistant** powered by **Google Gemini 2.5/3.7 Flash LLM** and **SignalR WebSockets**.

---

## 🌟 Key Highlights & Features

### 📱 1. Interactive Customer QR Menu & PayTR Checkout
- **Table-Based Dynamic Routing**: `/lezzet-duragi/m/masa-1` tokenized access.
- **Dietary & Allergen Filters**: Instant filtering for Gluten, Lactose, Eggs, Nuts, Soy, Vegan/Vegetarian.
- **Cart & PayTR Payment Gateway Mock**: Instant online checkout with mock PayTR tokens.
- **Self-Service & Waiter Call Modes**: Adaptive notification routing based on tenant settings.

### 🤖 2. Google Gemini Live AI Waiter Assistant (RAG Engine)
- **Real-Time Menu RAG Ingestion**: Dynamic injection of 100+ menu items, prices, descriptions, and allergens into Gemini context.
- **Auto-Discovery Endpoint Engine**: Automatic model detection fallback across `gemini-3.7-flash`, `gemini-flash-latest`, and `gemini-flash-lite`.
- **Interactive UI Cards**: AI responses include clickable suggested product cards with instant "Add to Cart" buttons (`[SUGGESTED_IDS: ...]`).

### 👨‍🍳 3. Real-Time Kitchen Display System (KDS)
- **SignalR WebSocket Hub**: Instant order arrival with audio alert chimes and screen vibrations.
- **Status Lifecycle**: `Pending` ➔ `Preparing` ➔ `Ready` ➔ `Completed`.
- **Sound & Vibration Notifications**: Notifies customers when their self-service order is ready.

### 👑 4. Admin Management Dashboard & System Log Monitor
- **Revenue & Order Reports**: Analytics for total turnover, pending orders, and top-selling items.
- **Menu & Product Management**: CRUD operations for categories, products, allergens, and stock availability.
- **Dynamic QR Generator**: Generates and previews downloadable QR codes per table.
- **Live System Log Monitor**: KDS, SignalR, DbContext, and Gemini AI log terminal at `/admin` -> `Sistem & AI Log Takip`.

---

## 🏗️ Technical Architecture

```mermaid
graph TD
    Client[📱 Customer Phone / Admin Browser] -->|HTTP / JSON| Frontend[🎨 Next.js 14 Web App]
    Client -->|WebSocket| SignalR[📡 SignalR Real-Time Hub]
    Frontend -->|REST API| Backend[⚙️ .NET 8 Web API]
    Backend -->|ORM| EFCore[🗄️ EF Core In-Memory / SQL DB]
    Backend -->|RAG Prompt & JSON| Gemini[🤖 Google Gemini AI API]
```

---

## 🚀 Quick Start (Local Development)

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 20+ & npm](https://nodejs.org/)
- [Docker Desktop](https://www.docker.com/) (Optional)

### 1. Clone the Repository
```bash
git clone https://github.com/your-username/qr-menu-system.git
cd qr-menu-system
```

### 2. Start Backend Web API (.NET 8)
```powershell
cd backend
dotnet restore
dotnet run --project src/API/API.csproj
```
> The API server will start on **`http://localhost:5000`** with 108 seeded menu items.

### 3. Start Frontend Web App (Next.js 14)
```powershell
cd ../frontend
npm install
npm run dev
```
> The frontend server will start on **`http://localhost:3000`**.

---

## 🐳 Docker Deployment

To launch the complete stack with Docker Compose:

```bash
# Set your optional Gemini API Key
export GEMINI_API_KEY="YOUR_GEMINI_API_KEY"

# Build and start all services
docker-compose up --build -d
```

Access the endpoints:
- **Customer Menu**: `http://localhost:3000/lezzet-duragi/m/masa-1`
- **Kitchen KDS**: `http://localhost:3000/kds`
- **Admin Dashboard**: `http://localhost:3000/admin`
- **Backend Swagger API**: `http://localhost:5000/swagger`

---

## 📁 Repository Structure

```text
qr-menu-system/
├── .github/
│   └── workflows/
│       ├── ci-cd.yml          # GitHub Actions Automated CI/CD
│       └── security.yml       # CodeQL Security Scanner
├── backend/
│   ├── src/
│   │   ├── API/               # ASP.NET Core Controllers & SignalR Hubs
│   │   ├── Application/       # Use Cases, Gemini AI Service, RAG Engine
│   │   ├── Core/              # Domain Entities, DTOs & Interfaces
│   │   └── Infrastructure/   # EF Core DbContext, DataSeeder & Repositories
│   └── Dockerfile
├── frontend/
│   ├── src/
│   │   ├── app/               # Next.js 14 App Router Pages
│   │   ├── components/        # UI Components (AiChatbot, ProductCard, Admin)
│   │   └── lib/               # Axios API Client & SignalR Hub Helpers
│   └── Dockerfile
├── docker-compose.yml
├── menu_dataset.json          # 108-Item Enterprise Menu Dataset
└── README.md
```

---

## 🔒 Environment Variables

| Variable | Default Value | Description |
| :--- | :--- | :--- |
| `AI__GeminiApiKey` | `YOUR_GEMINI_API_KEY` | Google Generative AI Studio API Key |
| `NEXT_PUBLIC_API_URL` | `http://localhost:5000/api` | Backend API Endpoint URL |
| `ASPNETCORE_ENVIRONMENT` | `Development` | ASP.NET Core Runtime Environment |

---

## 📜 License
Distributed under the **MIT License**. See `LICENSE` for more details.
