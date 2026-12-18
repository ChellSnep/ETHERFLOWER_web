import { defineEnvVars } from '@sveltejs/kit/env';

export const variables = defineEnvVars({
	API_URL: {
		description: 'Adres backendu ASP.NET Core widoczny z serwera SvelteKit (w Dockerze: http://api:8080)',
		schema: (value) => value || 'http://localhost:5080'
	}
});
