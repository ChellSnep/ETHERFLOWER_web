<script lang="ts">
	import { formatPrice, orderStatusLabel } from '#lib/format.js';
	import { orderStatuses } from '#lib/orders.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
	let d = $derived(data.dashboard);

	const stats = $derived([
		{ label: 'Zamówienia', value: String(d.ordersTotal) },
		{ label: 'Przychód (bez anulowanych)', value: formatPrice(d.revenue) },
		{ label: 'Aktywne produkty', value: String(d.activeProducts) },
		{ label: 'Użytkownicy', value: String(d.users) },
		{ label: 'Pobrania PDF', value: String(d.downloads) }
	]);
</script>

<svelte:head>
	<title>Pulpit – panel administracyjny</title>
</svelte:head>

<h1 class="mt-8 text-5xl font-bold tracking-tight">Pulpit</h1>

<dl class="mt-8 grid gap-4 sm:grid-cols-2 lg:grid-cols-5">
	{#each stats as stat}
		<div class="rounded-lg border border-neutral-300 p-5">
			<dt class="text-sm text-neutral-500">{stat.label}</dt>
			<dd class="mt-1 text-2xl font-bold tracking-tight">{stat.value}</dd>
		</div>
	{/each}
</dl>

<div class="mt-10 grid gap-10 md:grid-cols-2">
	<section>
		<h2 class="text-2xl font-bold tracking-tight">Zamówienia według statusu</h2>
		<ul class="mt-4 divide-y divide-neutral-300 border-y border-neutral-300">
			{#each orderStatuses as status}
				<li class="flex justify-between py-3">
					<a href="/admin/zamowienia?status={status}" class="hover:underline">{orderStatusLabel(status)}</a>
					<span class="font-medium">{d.ordersByStatus[status] ?? 0}</span>
				</li>
			{/each}
		</ul>
	</section>

	<section>
		<h2 class="text-2xl font-bold tracking-tight">Kończący się towar</h2>
		{#if d.lowStock.length}
			<ul class="mt-4 divide-y divide-neutral-300 border-y border-neutral-300">
				{#each d.lowStock as product}
					<li class="flex justify-between py-3">
						<a href="/admin/produkty/{product.id}" class="hover:underline">{product.name}</a>
						<span class="font-medium">{product.stock} szt.</span>
					</li>
				{/each}
			</ul>
		{:else}
			<p class="mt-4 text-neutral-500">Wszystkie produkty mają wystarczający zapas.</p>
		{/if}
	</section>
</div>
