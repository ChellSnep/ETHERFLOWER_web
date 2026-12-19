import { apiGet } from '#lib/server/api.js';
import type { AdminResource } from '#lib/types.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ fetch, locals }) => ({
	resources: await apiGet<AdminResource[]>('/api/admin/resources', fetch, locals.token)
});
