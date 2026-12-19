<script lang="ts">
	import { formatDate } from '#lib/format.js';
	import { sectionByApi } from '#lib/sections.js';
	import { buttonClass } from '#lib/ui.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head><title>Artykuły – panel administracyjny</title></svelte:head>

<div class="mt-8 flex flex-wrap items-baseline justify-between gap-4">
	<h1 class="text-5xl font-bold tracking-tight">Artykuły</h1>
	<a href="/admin/artykuly/nowy" class={buttonClass}>Dodaj artykuł</a>
</div>

<div class="mt-6 overflow-x-auto">
	<table class="w-full text-left">
		<thead class="border-b border-neutral-300 text-sm text-neutral-500">
			<tr>
				<th class="py-2 pr-4 font-normal">Tytuł</th>
				<th class="py-2 pr-4 font-normal">Sekcja</th>
				<th class="py-2 pr-4 text-right font-normal">Kolejność</th>
				<th class="py-2 font-normal">Zmieniono</th>
			</tr>
		</thead>
		<tbody class="divide-y divide-neutral-200">
			{#each data.articles as article}
				<tr>
					<td class="py-3 pr-4"><a href="/admin/artykuly/{article.id}" class="font-medium underline underline-offset-2">{article.title}</a></td>
					<td class="py-3 pr-4">{sectionByApi(article.section)?.label ?? article.section}</td>
					<td class="py-3 pr-4 text-right">{article.sortOrder}</td>
					<td class="py-3">{formatDate(article.updatedAt)}</td>
				</tr>
			{:else}
				<tr><td colspan="4" class="py-6 text-neutral-500">Brak artykułów.</td></tr>
			{/each}
		</tbody>
	</table>
</div>
