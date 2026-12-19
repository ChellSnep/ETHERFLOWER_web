// See https://svelte.dev/docs/kit/types#app.d.ts
// for information about these interfaces
declare global {
	namespace App {
		interface Locals {
			/** Zalogowany użytkownik odczytany z tokenu w ciasteczku (null dla gości). */
			user: import('#lib/types.js').SessionUser | null;
			/** Token JWT do przekazywania w nagłówku Authorization przy wywołaniach API. */
			token: string | null;
		}
	}
}

export {};
