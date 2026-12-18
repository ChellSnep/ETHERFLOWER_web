import { apiGet } from '#lib/server/api.js';
import type { Resource } from '#lib/types.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ fetch }) => ({
	resources: await apiGet<Resource[]>('/api/resources', fetch)
});
