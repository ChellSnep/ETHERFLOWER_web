<script lang="ts">
	import { formatBytes, formatDate, resourceTypeLabel } from '#lib/format.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
	let resource = $derived(data.resource);
</script>

<svelte:head>
	<title>{resource.title} – EtherFlower</title>
	<meta name="description" content={resource.description} />
</svelte:head>

<nav aria-label="Ścieżka" class="mt-10 text-sm text-neutral-500">
	<a href="/biblioteka" class="hover:text-black">← Resources</a>
</nav>

<p class="mt-4 text-sm tracking-wide text-neutral-500 uppercase">{resourceTypeLabel(resource.type)}</p>
<h1 class="mt-1 text-6xl font-bold tracking-tight">{resource.title}</h1>
<p class="mt-4 max-w-xl text-xl">{resource.description}</p>
<p class="mt-3 text-sm text-neutral-500">
	Wersja {resource.version} · PDF, {formatBytes(resource.fileSizeBytes)} · opublikowano {formatDate(resource.publishedAt)}
	· pobrań: {resource.downloadCount}
</p>

{#if resource.isAvailable}
	<div class="mt-6">
		<a
			href="/biblioteka/{resource.slug}/plik?pobierz"
			data-sveltekit-reload
			class="inline-block rounded-lg bg-black px-7 py-3 text-white hover:bg-neutral-700"
		>
			Pobierz PDF
		</a>
	</div>

	<!-- Podgląd: przeglądarka wyświetla PDF z adresu serwera SvelteKit (plik/+server.ts). -->
	<iframe
		title="Podgląd: {resource.title}"
		src="/biblioteka/{resource.slug}/plik"
		class="mt-8 h-[80vh] w-full rounded-lg border border-neutral-300 bg-white"
	></iframe>
	<p class="mt-3 text-sm text-neutral-500">
		Podgląd nie wyświetla się? Użyj przycisku „Pobierz PDF” albo
		<a href="/biblioteka/{resource.slug}/plik" target="_blank" rel="noopener" class="underline">
			otwórz plik w nowej karcie</a
		>.
	</p>
{:else}
	<p class="mt-8 rounded-lg border border-neutral-300 p-6">
		Plik tego materiału jest chwilowo niedostępny. Spróbuj ponownie później.
	</p>
{/if}
