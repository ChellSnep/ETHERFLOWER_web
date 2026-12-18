// Typy odpowiadają obiektom DTO zwracanym przez API (backend/EtherFlower.Api/Contracts/Dtos.cs).

export type LoreSection = 'World' | 'Rules' | 'Classes';
export type ResourceType = 'Starter' | 'Rules' | 'CharacterSheet' | 'Adventure';

export interface LoreArticleListItem {
	slug: string;
	title: string;
	section: LoreSection;
	summary: string;
	sortOrder: number;
}

export interface LoreArticle {
	slug: string;
	title: string;
	section: LoreSection;
	summary: string;
	contentMd: string;
	updatedAt: string;
}

export interface Resource {
	slug: string;
	title: string;
	description: string;
	type: ResourceType;
	version: string;
	fileSizeBytes: number;
	publishedAt: string;
	isAvailable: boolean;
	downloadCount: number;
}
