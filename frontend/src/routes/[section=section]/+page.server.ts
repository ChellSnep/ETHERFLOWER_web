import { apiGet } from '#lib/server/api.js';
import { sectionBySlug } from '#lib/sections.js';
import type { LoreArticleListItem } from '#lib/types.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ params, fetch }) => {
	// Dopasowanie [section=section] w src/params.ts gwarantuje, że sekcja istnieje.
	const section = sectionBySlug(params.section)!;
	const articles = await apiGet<LoreArticleListItem[]>(`/api/lore?section=${section.api}`, fetch);
	return { section, articles };
};
