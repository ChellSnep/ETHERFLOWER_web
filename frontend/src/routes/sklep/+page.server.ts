import { apiGet } from '#lib/server/api.js';
import type { Category, PagedResult, ProductListItem } from '#lib/types.js';
import type { PageServerLoad } from './$types';

const SORTS = ['Newest', 'PriceAsc', 'PriceDesc', 'Name'] as const;

export const load: PageServerLoad = async ({ url, fetch }) => {
	// Parametry z adresu (?q=...&category=...&sort=...&page=...) przechodzą do API po sprawdzeniu.
	const q = url.searchParams.get('q')?.trim() ?? '';
	const category = url.searchParams.get('category') ?? '';
	const sort = SORTS.find((s) => s === url.searchParams.get('sort')) ?? 'Newest';
	const page = Math.max(1, Number.parseInt(url.searchParams.get('page') ?? '1', 10) || 1);

	const query = new URLSearchParams({ sort, page: String(page), pageSize: '12' });
	if (q) query.set('search', q);
	if (category) query.set('category', category);

	const [products, categories] = await Promise.all([
		apiGet<PagedResult<ProductListItem>>(`/api/products?${query}`, fetch),
		apiGet<Category[]>('/api/categories', fetch)
	]);

	return { products, categories, filters: { q, category, sort, page } };
};
