import { apiGet } from '#lib/server/api.js';
import { orderStatuses } from '#lib/orders.js';
import type { AdminOrderListItem, PagedResult } from '#lib/types.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ url, fetch, locals }) => {
	const q = url.searchParams.get('q')?.trim() ?? '';
	const status = orderStatuses.find((s) => s === url.searchParams.get('status')) ?? '';
	const page = Math.max(1, Number.parseInt(url.searchParams.get('page') ?? '1', 10) || 1);

	const query = new URLSearchParams({ page: String(page), pageSize: '20' });
	if (q) query.set('search', q);
	if (status) query.set('status', status);

	return {
		filters: { q, status },
		orders: await apiGet<PagedResult<AdminOrderListItem>>(`/api/admin/orders?${query}`, fetch, locals.token)
	};
};
