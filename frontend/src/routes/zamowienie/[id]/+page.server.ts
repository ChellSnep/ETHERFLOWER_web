import { error } from '@sveltejs/kit';
import { apiGet } from '#lib/server/api.js';
import type { OrderConfirmation } from '#lib/types.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ params, cookies, fetch, locals }) => {
	// Zamówienie widzi tylko jego właściciel: zalogowany użytkownik (token) albo osoba, która je złożyła
	// jako gość (adres e-mail zapisany w ciasteczku przez formularz).
	const email = cookies.get('order_email');
	if (!email && !locals.user) error(404, 'Nie znaleziono zamówienia.');

	const order = await apiGet<OrderConfirmation>(
		`/api/orders/${encodeURIComponent(params.id)}${email ? `?email=${encodeURIComponent(email)}` : ''}`,
		fetch,
		locals.token
	);
	return { order };
};
