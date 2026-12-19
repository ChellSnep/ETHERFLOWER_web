import { redirect } from '@sveltejs/kit';
import { clearSession } from '#lib/server/session.js';
import type { RequestHandler } from './$types';

// Wylogowanie = usunięcie ciasteczka z tokenem (serwer API nie trzyma sesji).
export const POST: RequestHandler = ({ cookies }) => {
	clearSession(cookies);
	redirect(303, '/');
};
