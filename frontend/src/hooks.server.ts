import type { Handle } from '@sveltejs/kit/hooks';
import { TOKEN_COOKIE, clearSession, parseToken } from '#lib/server/session.js';

// Przy każdym żądaniu ustalamy, kto je wysyła, na podstawie tokenu z ciasteczka.
export const handle: Handle = async ({ event, resolve }) => {
	const token = event.cookies.get(TOKEN_COOKIE);
	const user = token ? parseToken(token) : null;

	if (token && !user) clearSession(event.cookies); // token wygasł lub jest uszkodzony

	event.locals.user = user;
	event.locals.token = user ? (token ?? null) : null;

	return resolve(event);
};
