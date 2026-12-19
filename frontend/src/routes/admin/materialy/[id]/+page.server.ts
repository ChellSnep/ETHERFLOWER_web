import { fail, redirect } from '@sveltejs/kit';
import { apiGet } from '#lib/server/api.js';
import { adminRequest, failStatus, parseResourceForm } from '#lib/server/admin.js';
import type { AdminResource } from '#lib/types.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ params, fetch, locals }) => ({
	resource: await apiGet<AdminResource>(`/api/admin/resources/${encodeURIComponent(params.id)}`, fetch, locals.token)
});

export const actions: Actions = {
	save: async (event) => {
		const { values, body } = parseResourceForm(await event.request.formData());

		const result = await adminRequest(event, 'PUT', `/api/admin/resources/${encodeURIComponent(event.params.id)}`, body);
		if (!result.ok) return fail(failStatus(result.status), { message: result.message, values });

		return { saved: true };
	},

	delete: async (event) => {
		const result = await adminRequest(event, 'DELETE', `/api/admin/resources/${encodeURIComponent(event.params.id)}`);
		if (!result.ok) return fail(failStatus(result.status), { message: result.message, deleteError: true });

		redirect(303, '/admin/materialy');
	}
};
