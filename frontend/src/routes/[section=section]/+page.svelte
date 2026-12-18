<script lang="ts">
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>{data.section.label} – EtherFlower</title>
	<meta name="description" content={data.section.blurb} />
</svelte:head>

<h1 class="mt-12 text-6xl font-bold tracking-tight">{data.section.label}</h1>
<p class="mt-6 max-w-xl">{data.section.blurb}</p>

{#if data.articles.length}
	<ul class="mt-10 grid gap-6 sm:grid-cols-2">
		{#each data.articles as article}
			<li>
				<a
					href="/{data.section.slug}/{article.slug}"
					class="block h-full rounded-lg border border-neutral-300 p-6 hover:border-black"
				>
					<span class="text-2xl font-bold tracking-tight">{article.title}</span>
					<span class="mt-2 block text-neutral-600">{article.summary}</span>
				</a>
			</li>
		{/each}
	</ul>
{:else}
	<p class="mt-10 text-neutral-500">Ta sekcja nie ma jeszcze artykułów.</p>
{/if}
