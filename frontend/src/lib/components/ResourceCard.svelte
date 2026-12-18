<script lang="ts">
	import type { Resource } from '#lib/types.js';
	import { formatBytes, resourceTypeLabel } from '#lib/format.js';

	let { resource }: { resource: Resource } = $props();
</script>

<article class="flex flex-col rounded-lg border border-neutral-300 p-6">
	<p class="text-sm tracking-wide text-neutral-500 uppercase">{resourceTypeLabel(resource.type)}</p>
	<h3 class="mt-1 text-2xl font-bold tracking-tight">
		<a href="/biblioteka/{resource.slug}" class="hover:underline">{resource.title}</a>
	</h3>
	<p class="mt-3 flex-1">{resource.description}</p>
	<p class="mt-4 text-sm text-neutral-500">
		Wersja {resource.version} · PDF, {formatBytes(resource.fileSizeBytes)} · pobrań: {resource.downloadCount}
	</p>
	<div class="mt-4 flex flex-wrap gap-3">
		<a
			href="/biblioteka/{resource.slug}"
			class="rounded-lg bg-black px-5 py-2 text-white hover:bg-neutral-700"
		>
			Podgląd
		</a>
		{#if resource.isAvailable}
			<a
				href="/biblioteka/{resource.slug}/plik?pobierz"
				data-sveltekit-reload
				class="rounded-lg border border-black px-5 py-2 hover:bg-neutral-100"
			>
				Pobierz
			</a>
		{/if}
	</div>
</article>
