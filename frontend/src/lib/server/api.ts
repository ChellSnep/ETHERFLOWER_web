import { error } from '@sveltejs/kit';
import { API_URL } from '$app/env/private';

/**
 * Pobiera JSON z backendu ASP.NET Core. Wywoływane tylko na serwerze SvelteKit (w funkcjach load),
 * więc przeglądarka nie musi znać adresu API.
 */
export async function apiGet<T>(path: string, fetchFn: typeof fetch): Promise<T> {
	let res: Response;
	try {
		res = await fetchFn(`${API_URL}${path}`);
	} catch {
		error(503, 'Serwer danych jest chwilowo niedostępny. Spróbuj ponownie za chwilę.');
	}

	if (res.status === 404) error(404, 'Nie znaleziono strony.');
	if (!res.ok) error(502, 'Serwer danych zwrócił błąd.');

	return (await res.json()) as T;
}
