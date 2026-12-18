<script lang="ts">
	import { formatDate } from '#lib/format.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>{data.article.title} – EtherFlower</title>
	<meta name="description" content={data.article.summary} />
</svelte:head>

<nav aria-label="Ścieżka" class="mt-10 text-sm text-neutral-500">
	<a href="/{data.section.slug}" class="hover:text-black">← {data.section.label}</a>
</nav>

<article>
	<h1 class="mt-4 text-6xl font-bold tracking-tight">{data.article.title}</h1>
	<p class="mt-4 max-w-xl text-xl text-neutral-600">{data.article.summary}</p>

	<!-- Treść pochodzi z markdown-it z wyłączonym surowym HTML (patrz lib/server/markdown.ts). -->
	<div class="markdown mt-8">{@html data.html}</div>

	<p class="mt-12 text-sm text-neutral-500">Zaktualizowano {formatDate(data.article.updatedAt)}</p>
</article>
