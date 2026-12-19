import { error, redirect } from '@sveltejs/kit';
import type { LayoutServerLoad } from './$types';

// Dostęp do panelu: tylko rola Admin. To zabezpieczenie widoku; każde wywołanie API i tak sprawdza rolę w tokenie.
export const load: LayoutServerLoad = ({ locals, url }) => {
	if (!locals.user) redirect(303, `/logowanie?next=${encodeURIComponent(url.pathname)}`);
	if (!locals.user.roles.includes('Admin')) error(403, 'Brak uprawnień do panelu administracyjnego.');
};
