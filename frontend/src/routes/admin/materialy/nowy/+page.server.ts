import { fail, redirect } from '@sveltejs/kit';
import { adminRequest, failStatus, parseResourceForm } from '#lib/server/admin.js';
import type { Actions } from './$types';

export const actions: Actions = {
	default: async (event) => {
		const { values, body, hasFile } = parseResourceForm(await event.request.formData());
		if (!hasFile) return fail(400, { message: 'Dołącz plik PDF.', values });

		const result = await adminRequest<{ id: number }>(event, 'POST', '/api/admin/resources', body);
		if (!result.ok) return fail(failStatus(result.status), { message: result.message, values });

		redirect(303, `/admin/materialy/${result.data.id}?utworzono`);
	}
};
