import { isHttpError, redirect } from '@sveltejs/kit';
import { apiGet } from '#lib/server/api.js';
import { clearSession } from '#lib/server/session.js';
import type { OrderSummary } from '#lib/types.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ locals, fetch, cookies }) => {
	if (!locals.user) redirect(303, '/logowanie?next=/konto');

	try {
		const orders = await apiGet<OrderSummary[]>('/api/orders/mine', fetch, locals.token);
		return { orders };
	} catch (e) {
		// Token odrzucony przez API (np. zmieniony klucz) – kasujemy go i prosimy o ponowne logowanie.
		if (isHttpError(e) && e.status === 401) {
			clearSession(cookies);
			redirect(303, '/logowanie?next=/konto');
		}
		throw e;
	}
};
