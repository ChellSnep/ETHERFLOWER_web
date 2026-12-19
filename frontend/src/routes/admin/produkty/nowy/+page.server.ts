import { fail, redirect } from '@sveltejs/kit';
import { apiGet } from '#lib/server/api.js';
import { adminRequest, failStatus, parseProductForm } from '#lib/server/admin.js';
import type { AdminCategory } from '#lib/types.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ fetch, locals }) => ({
	categories: await apiGet<AdminCategory[]>('/api/admin/categories', fetch, locals.token)
});

export const actions: Actions = {
	default: async (event) => {
		const { values, body, error } = parseProductForm(await event.request.formData());
		if (error) return fail(400, { message: error, values });

		const result = await adminRequest<{ id: number }>(event, 'POST', '/api/admin/products', body);
		if (!result.ok) return fail(failStatus(result.status), { message: result.message, values });

		redirect(303, `/admin/produkty/${result.data.id}?utworzono`);
	}
};
