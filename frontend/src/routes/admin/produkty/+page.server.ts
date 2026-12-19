import { apiGet } from '#lib/server/api.js';
import type { AdminProductListItem, PagedResult } from '#lib/types.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ url, fetch, locals }) => {
	const q = url.searchParams.get('q')?.trim() ?? '';
	const page = Math.max(1, Number.parseInt(url.searchParams.get('page') ?? '1', 10) || 1);

	const query = new URLSearchParams({ page: String(page), pageSize: '20' });
	if (q) query.set('search', q);

	return {
		q,
		products: await apiGet<PagedResult<AdminProductListItem>>(`/api/admin/products?${query}`, fetch, locals.token)
	};
};
