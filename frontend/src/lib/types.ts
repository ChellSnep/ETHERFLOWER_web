// Typy odpowiadają obiektom DTO zwracanym przez API (backend/EtherFlower.Api/Contracts/Dtos.cs).

export type LoreSection = 'World' | 'Rules' | 'Classes';
export type ResourceType = 'Starter' | 'Rules' | 'CharacterSheet' | 'Adventure';

export interface LoreArticleListItem {
	slug: string;
	title: string;
	section: LoreSection;
	summary: string;
	sortOrder: number;
}

export interface LoreArticle {
	slug: string;
	title: string;
	section: LoreSection;
	summary: string;
	contentMd: string;
	updatedAt: string;
}

export interface Resource {
	slug: string;
	title: string;
	description: string;
	type: ResourceType;
	version: string;
	fileSizeBytes: number;
	publishedAt: string;
	isAvailable: boolean;
	downloadCount: number;
}

// --- Sklep ---

export type ProductType = 'Physical' | 'Digital';
export type OrderStatus = 'New' | 'Paid' | 'Shipped' | 'Completed' | 'Cancelled';

export interface PagedResult<T> {
	items: T[];
	page: number;
	pageSize: number;
	totalCount: number;
	totalPages: number;
}

export interface Category {
	name: string;
	slug: string;
	productCount: number;
}

export interface ProductListItem {
	slug: string;
	name: string;
	shortDescription: string;
	price: number;
	type: ProductType;
	inStock: boolean;
	categoryName: string;
	categorySlug: string;
	imageUrl: string | null;
}

export interface ProductImage {
	url: string;
	altText: string;
}

export interface ProductDetail {
	slug: string;
	name: string;
	shortDescription: string;
	description: string;
	price: number;
	type: ProductType;
	stock: number;
	inStock: boolean;
	categoryName: string;
	categorySlug: string;
	images: ProductImage[];
}

// --- Zamówienia ---

export interface OrderLine {
	productName: string;
	quantity: number;
	unitPrice: number;
	lineTotal: number;
}

export interface OrderConfirmation {
	id: number;
	status: OrderStatus;
	total: number;
	createdAt: string;
	email: string;
	customerName: string;
	shippingAddress: string | null;
	items: OrderLine[];
}

// --- Konta ---

export interface SessionUser {
	id: string;
	email: string;
	displayName: string;
	roles: string[];
}

export interface OrderSummary {
	id: number;
	status: OrderStatus;
	total: number;
	createdAt: string;
	itemCount: number;
}

// --- Panel administratora ---

export interface AdminProductListItem {
	id: number;
	slug: string;
	name: string;
	categoryName: string;
	price: number;
	stock: number;
	type: ProductType;
	isActive: boolean;
}

export interface AdminProduct {
	id: number;
	slug: string;
	name: string;
	shortDescription: string;
	description: string;
	price: number;
	stock: number;
	type: ProductType;
	isActive: boolean;
	categoryId: number;
	categoryName: string;
	images: ProductImage[];
	/** Wersja wiersza (xmin) do wykrywania równoczesnych zmian. */
	version: number;
}

export interface AdminCategory {
	id: number;
	name: string;
	slug: string;
	productCount: number;
}

export interface AdminLoreListItem {
	id: number;
	slug: string;
	title: string;
	section: LoreSection;
	sortOrder: number;
	updatedAt: string;
}

export interface AdminLore {
	id: number;
	slug: string;
	title: string;
	section: LoreSection;
	summary: string;
	contentMd: string;
	sortOrder: number;
	updatedAt: string;
}

export interface AdminResource {
	id: number;
	slug: string;
	title: string;
	description: string;
	type: ResourceType;
	fileName: string;
	fileSizeBytes: number;
	version: string;
	isPublished: boolean;
	publishedAt: string;
	downloadCount: number;
	fileAvailable: boolean;
}

export interface AdminOrderListItem {
	id: number;
	email: string;
	customerName: string;
	status: OrderStatus;
	total: number;
	createdAt: string;
	itemCount: number;
	hasAccount: boolean;
}

export interface AdminDashboard {
	ordersTotal: number;
	ordersByStatus: Record<string, number>;
	revenue: number;
	activeProducts: number;
	users: number;
	downloads: number;
	lowStock: { id: number; name: string; stock: number }[];
}
