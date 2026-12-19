import { error } from '@sveltejs/kit';
import { API_URL } from '$app/env/private';
import type { RequestHandler } from './$types';

/**
 * Przekazuje plik PDF z API do przeglądarki. Dzięki temu przeglądarka rozmawia tylko z serwerem
 * SvelteKit (bez CORS i bez znajomości adresu API).
 *  - /biblioteka/{slug}/plik           → podgląd (API: inline=true, nie liczy się jako pobranie)
 *  - /biblioteka/{slug}/plik?pobierz   → pobranie (API zapisuje je w tabeli resource_downloads)
 */
export const GET: RequestHandler = async ({ params, url, fetch, locals }) => {
	const download = url.searchParams.has('pobierz');

	let res: Response;
	try {
		res = await fetch(`${API_URL}/api/resources/${encodeURIComponent(params.slug)}/file?inline=${!download}`, {
			headers: locals.token ? { authorization: `Bearer ${locals.token}` } : undefined
		});
	} catch {
		error(503, 'Serwer danych jest chwilowo niedostępny.');
	}

	if (res.status === 404) error(404, 'Plik nie istnieje.');
	if (!res.ok || !res.body) error(502, 'Nie udało się pobrać pliku.');

	const headers = new Headers({ 'content-type': 'application/pdf' });
	const disposition = res.headers.get('content-disposition');
	if (disposition) headers.set('content-disposition', disposition);

	return new Response(res.body, { headers });
};
