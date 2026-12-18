import type { LoreSection } from './types.js';

export interface SectionInfo {
	/** Fragment adresu URL, np. /swiat */
	slug: string;
	/** Wartość enuma LoreSection w API */
	api: LoreSection;
	label: string;
	blurb: string;
}

export const sections: SectionInfo[] = [
	{ slug: 'swiat', api: 'World', label: 'Świat', blurb: 'Krainy, historia i tajemnice świata EtherFlower.' },
	{ slug: 'zasady', api: 'Rules', label: 'Zasady', blurb: 'Mechanika gry: testy, cechy i magia eteru.' },
	{ slug: 'klasy', api: 'Classes', label: 'Klasy', blurb: 'Klasy postaci i ich możliwości.' }
];

export const sectionBySlug = (slug: string) => sections.find((s) => s.slug === slug);

export const sectionByApi = (api: LoreSection) => sections.find((s) => s.api === api);
