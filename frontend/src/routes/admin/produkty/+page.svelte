<script lang="ts">
	import Pager from '#lib/components/Pager.svelte';
	import { formatPrice, productTypeLabel } from '#lib/format.js';
	import { buttonClass, inputClass } from '#lib/ui.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();

	const pageHref = (page: number) => `?${new URLSearchParams({ ...(data.q ? { q: data.q } : {}), page: String(page) })}`;
</script>

<svelte:head><title>Produkty – panel administracyjny</title></svelte:head>

<div class="mt-8 flex flex-wrap items-baseline justify-between gap-4">
	<h1 class="text-5xl font-bold tracking-tight">Produkty</h1>
	<a href="/admin/produkty/nowy" class={buttonClass}>Dodaj produkt</a>
</div>

<form method="get" class="mt-6 flex max-w-lg gap-3">
	<label for="q" class="sr-only">Szukaj</label>
	<input id="q" name="q" type="search" placeholder="Szukaj po nazwie lub adresie" value={data.q} class={inputClass} />
	<button type="submit" class="rounded-lg border border-black px-6 hover:bg-neutral-100">Szukaj</button>
</form>

<div class="mt-6 overflow-x-auto">
	<table class="w-full text-left">
		<thead class="border-b border-neutral-300 text-sm text-neutral-500">
			<tr>
				<th class="py-2 pr-4 font-normal">Nazwa</th>
				<th class="py-2 pr-4 font-normal">Kategoria</th>
				<th class="py-2 pr-4 font-normal">Typ</th>
				<th class="py-2 pr-4 text-right font-normal">Cena</th>
				<th class="py-2 pr-4 text-right font-normal">Stan</th>
				<th class="py-2 font-normal">Aktywny</th>
			</tr>
		</thead>
		<tbody class="divide-y divide-neutral-200">
			{#each data.products.items as product}
				<tr>
					<td class="py-3 pr-4"><a href="/admin/produkty/{product.id}" class="font-medium underline underline-offset-2">{product.name}</a></td>
					<td class="py-3 pr-4">{product.categoryName}</td>
					<td class="py-3 pr-4">{productTypeLabel(product.type)}</td>
					<td class="py-3 pr-4 text-right">{formatPrice(product.price)}</td>
					<td class="py-3 pr-4 text-right">{product.type === 'Physical' ? product.stock : '–'}</td>
					<td class="py-3">{product.isActive ? 'tak' : 'nie'}</td>
				</tr>
			{:else}
				<tr><td colspan="6" class="py-6 text-neutral-500">Brak produktów.</td></tr>
			{/each}
		</tbody>
	</table>
</div>

<Pager page={data.products.page} totalPages={data.products.totalPages} href={pageHref} />
