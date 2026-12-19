import { error } from '@sveltejs/kit';
import { API_URL } from '$app/env/private';

/**
 * Pobiera JSON z backendu ASP.NET Core. Wywoływane tylko na serwerze SvelteKit (w funkcjach load),
 * więc przeglądarka nie musi znać adresu API. Z tokenem wysyła nagłówek Authorization.
 */
export async function apiGet<T>(path: string, fetchFn: typeof fetch, token?: string | null): Promise<T> {
	let res: Response;
	try {
		res = await fetchFn(`${API_URL}${path}`, token ? { headers: { authorization: `Bearer ${token}` } } : undefined);
	} catch {
		error(503, 'Serwer danych jest chwilowo niedostępny. Spróbuj ponownie za chwilę.');
	}

	if (res.status === 401) error(401, 'Sesja wygasła. Zaloguj się ponownie.');
	if (res.status === 404) error(404, 'Nie znaleziono strony.');
	if (!res.ok) error(502, 'Serwer danych zwrócił błąd.');

	return (await res.json()) as T;
}

/** Wyciąga czytelny komunikat z odpowiedzi błędu API (ProblemDetails lub błędy walidacji). */
export async function problemMessage(res: Response, fallback: string): Promise<string> {
	const problem = (await res.json().catch(() => null)) as {
		title?: string;
		errors?: Record<string, string[]>;
	} | null;

	if (problem?.errors) {
		const messages = Object.values(problem.errors).flat();
		if (messages.length) return messages.join(' ');
	}
	return problem?.title ?? fallback;
}
