import { fail, redirect } from '@sveltejs/kit';
import { adminRequest, failStatus, parseLoreForm } from '#lib/server/admin.js';
import type { Actions } from './$types';

export const actions: Actions = {
	default: async (event) => {
		const { values, body, error } = parseLoreForm(await event.request.formData());
		if (error) return fail(400, { message: error, values });

		const result = await adminRequest<{ id: number }>(event, 'POST', '/api/admin/lore', body);
		if (!result.ok) return fail(failStatus(result.status), { message: result.message, values });

		redirect(303, `/admin/artykuly/${result.data.id}?utworzono`);
	}
};
