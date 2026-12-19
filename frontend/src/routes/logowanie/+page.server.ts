import { fail, redirect } from '@sveltejs/kit';
import { API_URL } from '$app/env/private';
import { problemMessage } from '#lib/server/api.js';
import { safeNext, setSession } from '#lib/server/session.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = ({ locals, url }) => {
	if (locals.user) redirect(303, safeNext(url));
};

export const actions: Actions = {
	default: async ({ request, fetch, cookies, url }) => {
		const form = await request.formData();
		const email = String(form.get('email') ?? '').trim();
		const password = String(form.get('password') ?? '');

		let res: Response;
		try {
			res = await fetch(`${API_URL}/api/auth/login`, {
				method: 'POST',
				headers: { 'content-type': 'application/json' },
				body: JSON.stringify({ email, password })
			});
		} catch {
			return fail(503, { message: 'Serwer jest chwilowo niedostępny. Spróbuj ponownie.', email });
		}

		if (!res.ok) {
			const message = await problemMessage(res, 'Nie udało się zalogować.');
			return fail(res.status >= 500 ? 502 : res.status, { message, email });
		}

		const auth = (await res.json()) as { accessToken: string; expiresAt: string };
		setSession(cookies, auth.accessToken, auth.expiresAt);
		redirect(303, safeNext(url));
	}
};
