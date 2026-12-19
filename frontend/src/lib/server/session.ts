import type { Cookies } from '@sveltejs/kit';
import type { SessionUser } from '#lib/types.js';

export const TOKEN_COOKIE = 'etherflower_token';

/**
 * Odczytuje dane użytkownika z tokenu JWT. Podpisu NIE sprawdzamy – klucz zna tylko API – więc te dane służą
 * wyłącznie do wyświetlania i nawigacji. Prawdziwą kontrolę dostępu zawsze wykonuje API.
 */
export function parseToken(token: string): SessionUser | null {
	try {
		const base64 = (token.split('.')[1] ?? '').replace(/-/g, '+').replace(/_/g, '/');
		const bytes = Uint8Array.from(atob(base64), (c) => c.charCodeAt(0));
		const payload = JSON.parse(new TextDecoder().decode(bytes));

		if (typeof payload.exp !== 'number' || payload.exp * 1000 < Date.now()) return null;
		if (typeof payload.sub !== 'string') return null;

		return {
			id: payload.sub,
			email: String(payload.email ?? ''),
			displayName: String(payload.name ?? payload.email ?? ''),
			roles: ([] as string[]).concat(payload.role ?? [])
		};
	} catch {
		return null;
	}
}

export function setSession(cookies: Cookies, token: string, expiresAt: string) {
	cookies.set(TOKEN_COOKIE, token, {
		path: '/',
		httpOnly: true, // niedostępne dla JavaScriptu w przeglądarce
		sameSite: 'lax',
		expires: new Date(expiresAt)
	});
}

export function clearSession(cookies: Cookies) {
	cookies.delete(TOKEN_COOKIE, { path: '/' });
}

/** Adres, na który wracamy po zalogowaniu (?next=...). Tylko ścieżki wewnątrz serwisu. */
export function safeNext(url: URL, fallback = '/konto'): string {
	const next = url.searchParams.get('next');
	return next && next.startsWith('/') && !next.startsWith('//') ? next : fallback;
}
