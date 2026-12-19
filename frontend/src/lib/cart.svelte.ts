import type { ProductType } from './types.js';

export interface CartItem {
	slug: string;
	name: string;
	/** Cena z chwili dodania – tylko do wyświetlania. Ostateczną cenę zawsze ustala serwer. */
	price: number;
	type: ProductType;
	quantity: number;
}

export const MAX_QUANTITY = 20;
const STORAGE_KEY = 'etherflower-cart';

const isCartItem = (value: unknown): value is CartItem => {
	const v = value as Partial<CartItem> | null;
	return (
		!!v &&
		typeof v.slug === 'string' &&
		typeof v.name === 'string' &&
		typeof v.price === 'number' &&
		(v.type === 'Physical' || v.type === 'Digital') &&
		Number.isInteger(v.quantity)
	);
};

const clamp = (quantity: number) => Math.min(MAX_QUANTITY, Math.max(1, Math.floor(quantity) || 1));

/** Koszyk po stronie klienta, zapamiętywany w localStorage przeglądarki. */
class Cart {
	items = $state<CartItem[]>([]);
	/** Prawda po wczytaniu koszyka z przeglądarki (na serwerze zawsze fałsz). */
	ready = $state(false);

	count = $derived(this.items.reduce((sum, item) => sum + item.quantity, 0));
	total = $derived(this.items.reduce((sum, item) => sum + item.price * item.quantity, 0));
	hasPhysical = $derived(this.items.some((item) => item.type === 'Physical'));

	/** Wczytuje koszyk. Wywoływane w onMount, więc nigdy podczas renderowania na serwerze. */
	load() {
		if (this.ready) return;
		try {
			const parsed: unknown = JSON.parse(localStorage.getItem(STORAGE_KEY) ?? '[]');
			this.items = Array.isArray(parsed) ? parsed.filter(isCartItem) : [];
		} catch {
			this.items = [];
		}
		this.ready = true;
	}

	add(item: Omit<CartItem, 'quantity'>, quantity = 1) {
		const existing = this.items.find((i) => i.slug === item.slug);
		if (existing) existing.quantity = clamp(existing.quantity + quantity);
		else this.items.push({ ...item, quantity: clamp(quantity) });
		this.#save();
	}

	setQuantity(slug: string, quantity: number) {
		const item = this.items.find((i) => i.slug === slug);
		if (item) item.quantity = clamp(quantity);
		this.#save();
	}

	remove(slug: string) {
		this.items = this.items.filter((i) => i.slug !== slug);
		this.#save();
	}

	clear() {
		this.items = [];
		this.#save();
	}

	#save() {
		try {
			localStorage.setItem(STORAGE_KEY, JSON.stringify(this.items));
		} catch {
			// brak dostępu do localStorage (np. tryb prywatny) – koszyk działa tylko do odświeżenia strony
		}
	}
}

export const cart = new Cart();
