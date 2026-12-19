<script lang="ts">
	import Pager from '#lib/components/Pager.svelte';
	import { formatDate, formatPrice, orderStatusLabel } from '#lib/format.js';
	import { orderStatuses } from '#lib/orders.js';
	import { inputClass } from '#lib/ui.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();

	const pageHref = (page: number) => {
		const params = new URLSearchParams();
		if (data.filters.q) params.set('q', data.filters.q);
		if (data.filters.status) params.set('status', data.filters.status);
		params.set('page', String(page));
		return `?${params}`;
	};
</script>

<svelte:head><title>Zamówienia – panel administracyjny</title></svelte:head>

<h1 class="mt-8 text-5xl font-bold tracking-tight">Zamówienia</h1>

<form method="get" class="mt-6 flex flex-wrap gap-3">
	<div>
		<label for="q" class="sr-only">Szukaj</label>
		<input id="q" name="q" type="search" placeholder="Imię lub e-mail" value={data.filters.q} class={inputClass} />
	</div>
	<div>
		<label for="status" class="sr-only">Status</label>
		<select id="status" name="status" class={inputClass}>
			<option value="">Wszystkie statusy</option>
			{#each orderStatuses as status}
				<option value={status} selected={status === data.filters.status}>{orderStatusLabel(status)}</option>
			{/each}
		</select>
	</div>
	<button type="submit" class="rounded-lg border border-black px-6 hover:bg-neutral-100">Filtruj</button>
</form>

<div class="mt-6 overflow-x-auto">
	<table class="w-full text-left">
		<thead class="border-b border-neutral-300 text-sm text-neutral-500">
			<tr>
				<th class="py-2 pr-4 font-normal">Nr</th>
				<th class="py-2 pr-4 font-normal">Data</th>
				<th class="py-2 pr-4 font-normal">Klient</th>
				<th class="py-2 pr-4 font-normal">Status</th>
				<th class="py-2 pr-4 text-right font-normal">Szt.</th>
				<th class="py-2 text-right font-normal">Suma</th>
			</tr>
		</thead>
		<tbody class="divide-y divide-neutral-200">
			{#each data.orders.items as order}
				<tr>
					<td class="py-3 pr-4"><a href="/admin/zamowienia/{order.id}" class="font-medium underline underline-offset-2">{order.id}</a></td>
					<td class="py-3 pr-4">{formatDate(order.createdAt)}</td>
					<td class="py-3 pr-4">
						{order.customerName}
						<span class="block text-sm text-neutral-500">{order.email}{order.hasAccount ? ' · konto' : ' · gość'}</span>
					</td>
					<td class="py-3 pr-4">{orderStatusLabel(order.status)}</td>
					<td class="py-3 pr-4 text-right">{order.itemCount}</td>
					<td class="py-3 text-right font-medium">{formatPrice(order.total)}</td>
				</tr>
			{:else}
				<tr><td colspan="6" class="py-6 text-neutral-500">Brak zamówień.</td></tr>
			{/each}
		</tbody>
	</table>
</div>

<Pager page={data.orders.page} totalPages={data.orders.totalPages} href={pageHref} />
