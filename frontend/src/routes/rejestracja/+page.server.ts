import { fail, redirect } from '@sveltejs/kit';
import { API_URL } from '$app/env/private';
import { problemMessage } from '#lib/server/api.js';
import { setSession } from '#lib/server/session.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = ({ locals }) => {
	if (locals.user) redirect(303, '/konto');
};

export const actions: Actions = {
	default: async ({ request, fetch, cookies }) => {
		const form = await request.formData();
		const values = {
			displayName: String(form.get('displayName') ?? '').trim(),
			email: String(form.get('email') ?? '').trim()
		};
		const password = String(form.get('password') ?? '');

		let res: Response;
		try {
			res = await fetch(`${API_URL}/api/auth/register`, {
				method: 'POST',
				headers: { 'content-type': 'application/json' },
				body: JSON.stringify({ ...values, password })
			});
		} catch {
			return fail(503, { message: 'Serwer jest chwilowo niedostępny. Spróbuj ponownie.', values });
		}

		if (!res.ok) {
			const message = await problemMessage(res, 'Nie udało się założyć konta.');
			return fail(res.status >= 500 ? 502 : res.status, { message, values });
		}

		// Po rejestracji użytkownik jest od razu zalogowany.
		const auth = (await res.json()) as { accessToken: string; expiresAt: string };
		setSession(cookies, auth.accessToken, auth.expiresAt);
		redirect(303, '/konto');
	}
};
