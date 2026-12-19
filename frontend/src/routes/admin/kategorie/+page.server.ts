import { fail } from '@sveltejs/kit';
import { apiGet } from '#lib/server/api.js';
import { adminRequest, failStatus } from '#lib/server/admin.js';
import type { AdminCategory } from '#lib/types.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ fetch, locals }) => ({
	categories: await apiGet<AdminCategory[]>('/api/admin/categories', fetch, locals.token)
});

const read = async (request: Request) => {
	const form = await request.formData();
	return {
		id: String(form.get('id') ?? ''),
		name: String(form.get('name') ?? '').trim(),
		slug: String(form.get('slug') ?? '').trim()
	};
};

export const actions: Actions = {
	create: async (event) => {
		const { name, slug } = await read(event.request);
		const result = await adminRequest(event, 'POST', '/api/admin/categories', { name, slug });
		if (!result.ok) return fail(failStatus(result.status), { message: result.message, scope: 'new', name, slug });
		return { done: 'Kategoria została dodana.' };
	},

	update: async (event) => {
		const { id, name, slug } = await read(event.request);
		const result = await adminRequest(event, 'PUT', `/api/admin/categories/${encodeURIComponent(id)}`, { name, slug });
		if (!result.ok) return fail(failStatus(result.status), { message: result.message, scope: id });
		return { done: 'Zapisano zmiany.' };
	},

	delete: async (event) => {
		const { id } = await read(event.request);
		const result = await adminRequest(event, 'DELETE', `/api/admin/categories/${encodeURIComponent(id)}`);
		if (!result.ok) return fail(failStatus(result.status), { message: result.message, scope: id });
		return { done: 'Kategoria została usunięta.' };
	}
};
