<script lang="ts">
	import CartLink from '#lib/components/CartLink.svelte';
	import ProductCard from '#lib/components/ProductCard.svelte';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();

	const sortLabels = [
		['Newest', 'Najnowsze'],
		['PriceAsc', 'Cena rosnąco'],
		['PriceDesc', 'Cena malejąco'],
		['Name', 'Nazwa A–Z']
	] as const;

	const pageHref = (page: number) => {
		const params = new URLSearchParams();
		const { q, category, sort } = data.filters;
		if (q) params.set('q', q);
		if (category) params.set('category', category);
		if (sort !== 'Newest') params.set('sort', sort);
		params.set('page', String(page));
		return `?${params}`;
	};

	const field = 'rounded-lg border border-neutral-400 bg-white px-4 py-2';
</script>

<svelte:head>
	<title>Buy Now – EtherFlower</title>
	<meta name="description" content="Sklep EtherFlower: podręczniki i produkty dodatkowe." />
</svelte:head>

<div class="mt-12 flex flex-wrap items-baseline justify-between gap-4">
	<h1 class="text-6xl font-bold tracking-tight">Buy Now</h1>
	<CartLink />
</div>

<form method="get" class="mt-8 flex flex-wrap items-end gap-3">
	<div>
		<label for="q" class="sr-only">Szukaj</label>
		<input id="q" name="q" type="search" placeholder="Szukaj produktu" value={data.filters.q} class={field} />
	</div>
	<div>
		<label for="category" class="sr-only">Kategoria</label>
		<select id="category" name="category" class={field}>
			<option value="">Wszystkie kategorie</option>
			{#each data.categories as category}
				<option value={category.slug} selected={category.slug === data.filters.category}>
					{category.name} ({category.productCount})
				</option>
			{/each}
		</select>
	</div>
	<div>
		<label for="sort" class="sr-only">Sortowanie</label>
		<select id="sort" name="sort" class={field}>
			{#each sortLabels as [value, label]}
				<option {value} selected={value === data.filters.sort}>{label}</option>
			{/each}
		</select>
	</div>
	<button type="submit" class="rounded-lg bg-black px-6 py-2 text-white hover:bg-neutral-700">Filtruj</button>
</form>

{#if data.products.items.length}
	<p class="mt-6 text-sm text-neutral-500">Znaleziono: {data.products.totalCount}</p>
	<ul class="mt-4 grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
		{#each data.products.items as product}
			<li><ProductCard {product} /></li>
		{/each}
	</ul>

	{#if data.products.totalPages > 1}
		<nav aria-label="Strony wyników" class="mt-10 flex items-center justify-center gap-6">
			{#if data.products.page > 1}
				<a href={pageHref(data.products.page - 1)} class="underline underline-offset-2">← Poprzednia</a>
			{/if}
			<span class="text-sm text-neutral-500">Strona {data.products.page} z {data.products.totalPages}</span>
			{#if data.products.page < data.products.totalPages}
				<a href={pageHref(data.products.page + 1)} class="underline underline-offset-2">Następna →</a>
			{/if}
		</nav>
	{/if}
{:else}
	<p class="mt-10 text-neutral-500">Nie znaleziono produktów spełniających kryteria.</p>
{/if}
