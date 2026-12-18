import { defineParams } from '@sveltejs/kit/params';
import { sections } from '#lib/sections.ts';

// Dopasowanie [section=section]: tylko /swiat, /zasady i /klasy trafiają do stron z artykułami.
export const params = defineParams({
	section: (param) => (sections.some((s) => s.slug === param) ? param : undefined)
});
