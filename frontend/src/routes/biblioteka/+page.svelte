<script lang="ts">
	import ResourceCard from '#lib/components/ResourceCard.svelte';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>Resources – EtherFlower</title>
	<meta name="description" content="Darmowe PDF-y do systemu EtherFlower: zasady startowe, karty postaci i przygody." />
</svelte:head>

<h1 class="mt-12 text-6xl font-bold tracking-tight">Resources</h1>
<p class="mt-6 max-w-xl">Zasady startowe, karty postaci i przygody do przeglądania online oraz pobrania.</p>

{#if data.resources.length}
	<div class="mt-10 grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
		{#each data.resources as resource}
			<ResourceCard {resource} />
		{/each}
	</div>
{:else}
	<p class="mt-10 text-neutral-500">Biblioteka jest na razie pusta.</p>
{/if}
