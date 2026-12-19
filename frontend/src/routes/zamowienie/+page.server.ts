import { fail, redirect } from '@sveltejs/kit';
import { API_URL } from '$app/env/private';
import type { Actions } from './$types';

export const actions: Actions = {
	default: async ({ request, fetch, cookies, locals }) => {
		const form = await request.formData();
		const values = {
			customerName: String(form.get('customerName') ?? '').trim(),
			email: String(form.get('email') ?? '').trim(),
			shippingAddress: String(form.get('shippingAddress') ?? '').trim()
		};

		let items: unknown;
		try {
			items = JSON.parse(String(form.get('items') ?? '[]'));
		} catch {
			items = [];
		}
		if (!Array.isArray(items) || items.length === 0) {
			return fail(400, { message: 'Koszyk jest pusty.', values });
		}

		let res: Response;
		try {
			res = await fetch(`${API_URL}/api/orders`, {
				method: 'POST',
				headers: {
					'content-type': 'application/json',
					// Zalogowany użytkownik: API przypisze zamówienie do jego konta.
					...(locals.token ? { authorization: `Bearer ${locals.token}` } : {})
				},
				body: JSON.stringify({ ...values, shippingAddress: values.shippingAddress || null, items })
			});
		} catch {
			return fail(503, { message: 'Serwer sklepu jest chwilowo niedostępny. Spróbuj ponownie.', values });
		}

		if (!res.ok) {
			const problem = (await res.json().catch(() => null)) as { title?: string; errors?: unknown } | null;
			const message =
				res.status === 400 && problem?.errors
					? 'Sprawdź poprawność wprowadzonych danych (imię, adres e-mail, ilości).'
					: (problem?.title ?? 'Nie udało się złożyć zamówienia.');
			return fail(res.status >= 500 ? 502 : res.status, { message, values });
		}

		const order = (await res.json()) as { id: number };

		// Adres e-mail zapamiętany w ciasteczku pozwala wyświetlić potwierdzenie bez umieszczania go w adresie URL.
		cookies.set('order_email', values.email, {
			path: '/zamowienie',
			httpOnly: true,
			sameSite: 'lax',
			maxAge: 60 * 60
		});

		redirect(303, `/zamowienie/${order.id}`);
	}
};
