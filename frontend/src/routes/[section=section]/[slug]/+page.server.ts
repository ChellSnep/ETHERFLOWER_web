import { error } from '@sveltejs/kit';
import { apiGet } from '#lib/server/api.js';
import { renderMarkdown } from '#lib/server/markdown.js';
import { sectionBySlug } from '#lib/sections.js';
import type { LoreArticle } from '#lib/types.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ params, fetch }) => {
	const section = sectionBySlug(params.section)!;
	const article = await apiGet<LoreArticle>(`/api/lore/${encodeURIComponent(params.slug)}`, fetch);

	// Artykuł z innej sekcji nie powinien być dostępny pod adresem tej sekcji.
	if (article.section !== section.api) error(404, 'Nie znaleziono strony.');

	return { section, article, html: renderMarkdown(article.contentMd) };
};
