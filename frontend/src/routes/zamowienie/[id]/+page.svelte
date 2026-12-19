<script lang="ts">
	import { onMount } from 'svelte';
	import { cart } from '#lib/cart.svelte.js';
	import { formatDate, formatPrice, orderStatusLabel } from '#lib/format.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
	let order = $derived(data.order);

	onMount(() => {
		// Koszyk czyścimy tylko tuż po złożeniu zamówienia, a nie przy ponownym otwarciu starego potwierdzenia.
		const ageMs = Date.now() - new Date(data.order.createdAt).getTime();
		if (ageMs < 2 * 60 * 1000) {
			cart.load();
			cart.clear();
		}
	});
</script>

<svelte:head>
	<title>Zamówienie nr {order.id} – EtherFlower</title>
</svelte:head>

<h1 class="mt-12 text-6xl font-bold tracking-tight">Dziękujemy!</h1>
<p class="mt-6 max-w-xl text-xl">
	Zamówienie nr {order.id} zostało przyjęte. Status: {orderStatusLabel(order.status)}.
</p>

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
	<div><dt class="inline font-medium text-black">Imię i nazwisko:</dt> <dd class="inline">{order.customerName}</dd></div>
	<div><dt class="inline font-medium text-black">E-mail:</dt> <dd class="inline">{order.email}</dd></div>
	{#if order.shippingAddress}
		<div><dt class="inline font-medium text-black">Adres dostawy:</dt> <dd class="inline">{order.shippingAddress}</dd></div>
	{/if}
	<div><dt class="inline font-medium text-black">Złożono:</dt> <dd class="inline">{formatDate(order.createdAt)}</dd></div>
</dl>

<a href="/sklep" class="mt-10 inline-block rounded-lg border border-black px-7 py-3 hover:bg-neutral-100">
	Wróć do sklepu
</a>
