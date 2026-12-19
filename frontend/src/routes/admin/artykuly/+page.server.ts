import { apiGet } from '#lib/server/api.js';
import type { AdminLoreListItem } from '#lib/types.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ fetch, locals }) => ({
	articles: await apiGet<AdminLoreListItem[]>('/api/admin/lore', fetch, locals.token)
});
