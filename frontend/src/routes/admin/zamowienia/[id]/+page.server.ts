import { fail } from '@sveltejs/kit';
import { apiGet } from '#lib/server/api.js';
import { adminRequest, failStatus } from '#lib/server/admin.js';
import type { OrderConfirmation } from '#lib/types.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ params, fetch, locals }) => ({
	order: await apiGet<OrderConfirmation>(`/api/admin/orders/${encodeURIComponent(params.id)}`, fetch, locals.token)
});

export const actions: Actions = {
	status: async (event) => {
		const form = await event.request.formData();
		const status = String(form.get('status') ?? '');

		const result = await adminRequest(event, 'PUT', `/api/admin/orders/${encodeURIComponent(event.params.id)}/status`, { status });
		if (!result.ok) return fail(failStatus(result.status), { message: result.message });

		return { done: 'Status zamówienia został zmieniony.' };
	}
};
