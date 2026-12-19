<script lang="ts">
	import { formatDate, formatPrice, orderStatusLabel } from '#lib/format.js';
	import { nextStatuses } from '#lib/orders.js';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
	let order = $derived(data.order);
	let next = $derived(nextStatuses(order.status));
</script>

<svelte:head><title>Zamówienie nr {order.id} – panel administracyjny</title></svelte:head>

<p class="mt-8 text-sm text-neutral-500"><a href="/admin/zamowienia" class="hover:text-black">← Zamówienia</a></p>
<h1 class="mt-2 text-5xl font-bold tracking-tight">Zamówienie nr {order.id}</h1>
<p class="mt-3 text-xl">Status: <strong>{orderStatusLabel(order.status)}</strong></p>

<ul class="mt-8 max-w-2xl divide-y divide-neutral-300 border-y border-neutral-300">
	{#each order.items as line}
		<li class="flex justify-between gap-4 py-3">
			<span>{line.productName} × {line.quantity}</span>
			<span class="font-medium">{formatPrice(line.lineTotal)}</span>
		</li>
	{/each}
</ul>
<p class="mt-4 max-w-2xl text-right text-xl font-bold">Razem: {formatPrice(order.total)}</p>

<dl class="mt-8 max-w-2xl space-y-1 text-neutral-600">
	<div><dt class="inline font-medium text-black">Klient:</dt> <dd class="inline">{order.customerName}</dd></div>
	<div><dt class="inline font-medium text-black">E-mail:</dt> <dd class="inline">{order.email}</dd></div>
	{#if order.shippingAddress}
		<div><dt class="inline font-medium text-black">Adres dostawy:</dt> <dd class="inline">{order.shippingAddress}</dd></div>
	{/if}
	<div><dt class="inline font-medium text-black">Złożono:</dt> <dd class="inline">{formatDate(order.createdAt)}</dd></div>
</dl>

<section class="mt-10 max-w-2xl border-t border-neutral-300 pt-6">
	<h2 class="text-2xl font-bold tracking-tight">Zmiana statusu</h2>

	{#if form?.message}
		<p role="alert" class="mt-4 rounded-lg border border-black p-4">{form.message}</p>
	{:else if form && 'done' in form}
		<p role="status" class="mt-4 rounded-lg border border-neutral-300 p-4">{form.done}</p>
	{/if}

	{#if next.length}
		<form method="post" action="?/status" class="mt-4 flex flex-wrap gap-3">
			{#each next as status}
				<button
					type="submit"
					name="status"
					value={status}
					onclick={(e) => {
						if (status === 'Cancelled' && !confirm('Anulować zamówienie? Produkty fizyczne wrócą do magazynu.')) e.preventDefault();
					}}
					class={status === 'Cancelled'
						? 'rounded-lg border border-red-700 px-6 py-3 text-red-700 hover:bg-red-50'
						: 'rounded-lg bg-black px-6 py-3 text-white hover:bg-neutral-700'}
				>
					{status === 'Cancelled' ? 'Anuluj zamówienie' : `Oznacz jako: ${orderStatusLabel(status)}`}
				</button>
			{/each}
		</form>
	{:else}
		<p class="mt-4 text-neutral-500">To zamówienie jest zamknięte, więc jego statusu nie można już zmienić.</p>
	{/if}
</section>
