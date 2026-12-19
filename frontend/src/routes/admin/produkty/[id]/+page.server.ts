import { fail, redirect } from '@sveltejs/kit';
import { apiGet } from '#lib/server/api.js';
import { adminRequest, failStatus, parseProductForm } from '#lib/server/admin.js';
import type { AdminCategory, AdminProduct } from '#lib/types.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ params, fetch, locals }) => {
	const [product, categories] = await Promise.all([
		apiGet<AdminProduct>(`/api/admin/products/${encodeURIComponent(params.id)}`, fetch, locals.token),
		apiGet<AdminCategory[]>('/api/admin/categories', fetch, locals.token)
	]);
	return { product, categories };
};

export const actions: Actions = {
	save: async (event) => {
		const { values, body, error } = parseProductForm(await event.request.formData());
		if (error) return fail(400, { message: error, values });

		const result = await adminRequest(event, 'PUT', `/api/admin/products/${encodeURIComponent(event.params.id)}`, body);
		if (!result.ok) return fail(failStatus(result.status), { message: result.message, values });

		return { saved: true };
	},

	delete: async (event) => {
		const result = await adminRequest(event, 'DELETE', `/api/admin/products/${encodeURIComponent(event.params.id)}`);
		if (!result.ok) return fail(failStatus(result.status), { message: result.message, deleteError: true });

		redirect(303, '/admin/produkty');
	}
};
