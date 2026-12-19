<script lang="ts">
	import { formatBytes, resourceTypeLabel } from '#lib/format.js';
	import { buttonClass } from '#lib/ui.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head><title>Materiały – panel administracyjny</title></svelte:head>

<div class="mt-8 flex flex-wrap items-baseline justify-between gap-4">
	<h1 class="text-5xl font-bold tracking-tight">Materiały</h1>
	<a href="/admin/materialy/nowy" class={buttonClass}>Dodaj materiał</a>
</div>

<div class="mt-6 overflow-x-auto">
	<table class="w-full text-left">
		<thead class="border-b border-neutral-300 text-sm text-neutral-500">
			<tr>
				<th class="py-2 pr-4 font-normal">Tytuł</th>
				<th class="py-2 pr-4 font-normal">Rodzaj</th>
				<th class="py-2 pr-4 font-normal">Wersja</th>
				<th class="py-2 pr-4 text-right font-normal">Plik</th>
				<th class="py-2 pr-4 text-right font-normal">Pobrań</th>
				<th class="py-2 font-normal">Status</th>
			</tr>
		</thead>
		<tbody class="divide-y divide-neutral-200">
			{#each data.resources as resource}
				<tr>
					<td class="py-3 pr-4"><a href="/admin/materialy/{resource.id}" class="font-medium underline underline-offset-2">{resource.title}</a></td>
					<td class="py-3 pr-4">{resourceTypeLabel(resource.type)}</td>
					<td class="py-3 pr-4">{resource.version}</td>
					<td class="py-3 pr-4 text-right">{resource.fileAvailable ? formatBytes(resource.fileSizeBytes) : 'brak pliku'}</td>
					<td class="py-3 pr-4 text-right">{resource.downloadCount}</td>
					<td class="py-3">{resource.isPublished ? 'opublikowany' : 'ukryty'}</td>
				</tr>
			{:else}
				<tr><td colspan="6" class="py-6 text-neutral-500">Brak materiałów.</td></tr>
			{/each}
		</tbody>
	</table>
</div>
