import type { ResourceType } from './types.js';

export function formatBytes(bytes: number): string {
	if (bytes < 1024) return `${bytes} B`;
	if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(0)} KB`;
	return `${(bytes / (1024 * 1024)).toFixed(1).replace('.', ',')} MB`;
}

export function formatDate(iso: string): string {
	return new Date(iso).toLocaleDateString('pl-PL', { year: 'numeric', month: 'long', day: 'numeric' });
}

const resourceTypeLabels: Record<ResourceType, string> = {
	Starter: 'Zestaw startowy',
	Rules: 'Zasady',
	CharacterSheet: 'Karta postaci',
	Adventure: 'Przygoda'
};

export const resourceTypeLabel = (type: ResourceType) => resourceTypeLabels[type];
