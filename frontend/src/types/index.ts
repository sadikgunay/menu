export type ServiceType = 'WaiterService' | 'SelfService';
export type OrderStatus = 'Pending' | 'Preparing' | 'Ready' | 'Completed' | 'Cancelled';
export type PaymentStatus = 'Pending' | 'Paid' | 'Failed';
export type OrderType = 'DineIn' | 'Takeaway';

export interface TenantInfo {
  id: string;
  name: string;
  slug: string;
  logoUrl: string;
  serviceType: ServiceType;
}

export interface TableInfo {
  id: string;
  tableNumber: string;
  qrToken: string;
}

export interface Product {
  id: string;
  categoryId: string;
  categoryName: string;
  name: string;
  description: string;
  price: number;
  imageUrl: string;
  allergens: string[];
  isAvailable: boolean;
}

export interface Category {
  id: string;
  name: string;
  displayOrder: number;
  products: Product[];
}

export interface PublicMenu {
  tenant: TenantInfo;
  table: TableInfo;
  categories: Category[];
}

export interface CartItem {
  product: Product;
  quantity: number;
  note?: string;
}

export interface CreateOrderItem {
  productId: string;
  quantity: number;
  note?: string;
}

export interface CreateOrderRequest {
  tenantSlug: string;
  tableToken: string;
  orderType: OrderType;
  notes?: string;
  items: CreateOrderItem[];
}

export interface OrderItemResponse {
  id: string;
  productId: string;
  productName: string;
  productImageUrl: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
  note?: string;
}

export interface OrderResponse {
  id: string;
  tenantId: string;
  tenantName: string;
  serviceType: ServiceType;
  tableId: string;
  tableNumber: string;
  totalAmount: number;
  status: OrderStatus;
  paymentStatus: PaymentStatus;
  orderType: OrderType;
  createdAt: string;
  notes?: string;
  items: OrderItemResponse[];
}

export interface ChatMessage {
  id: string;
  sender: 'user' | 'assistant';
  content: string;
  suggestedProducts?: Product[];
}

export interface ChatResponse {
  reply: string;
  suggestedProductIds: string[];
  suggestedProducts: Product[];
}

export interface DashboardReport {
  totalRevenue: number;
  totalOrders: number;
  pendingOrders: number;
  completedOrders: number;
  popularProducts: {
    name: string;
    totalQuantity: number;
    totalRevenue: number;
  }[];
}
