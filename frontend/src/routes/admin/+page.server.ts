import { apiGet } from '#lib/server/api.js';
import type { AdminDashboard } from '#lib/types.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ fetch, locals }) => ({
	dashboard: await apiGet<AdminDashboard>('/api/admin/dashboard', fetch, locals.token)
});
