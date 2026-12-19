import { apiGet } from '#lib/server/api.js';
import type { ProductDetail } from '#lib/types.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ params, fetch }) => ({
	product: await apiGet<ProductDetail>(`/api/products/${encodeURIComponent(params.slug)}`, fetch)
});
