<script lang="ts">
	import { formatDate, formatPrice, orderStatusLabel } from '#lib/format.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>Konto – EtherFlower</title>
</svelte:head>

<h1 class="mt-12 text-6xl font-bold tracking-tight">Konto</h1>
<p class="mt-6 text-xl">{data.user?.displayName}</p>
<p class="text-neutral-500">{data.user?.email}</p>
{#if data.user?.roles.includes('Admin')}
	<p class="mt-4">
		<a href="/admin" class="underline underline-offset-2">Panel administracyjny →</a>
	</p>
{/if}

<h2 class="mt-12 text-2xl font-bold tracking-tight">Twoje zamówienia</h2>

{#if data.orders.length}
	<ul class="mt-4 divide-y divide-neutral-300 border-y border-neutral-300">
		{#each data.orders as order}
			<li>
				<a href="/zamowienie/{order.id}" class="flex flex-wrap items-baseline justify-between gap-4 py-4 hover:bg-neutral-50">
					<span>
						<span class="font-medium">Zamówienie nr {order.id}</span>
						<span class="ml-3 text-sm text-neutral-500">{formatDate(order.createdAt)}</span>
					</span>
					<span class="flex gap-6">
						<span class="text-neutral-500">{orderStatusLabel(order.status)}</span>
						<span class="font-medium">{formatPrice(order.total)}</span>
					</span>
				</a>
			</li>
		{/each}
	</ul>
{:else}
	<p class="mt-4 text-neutral-500">Nie złożyłeś jeszcze żadnego zamówienia.</p>
	<a href="/sklep" class="mt-6 inline-block rounded-lg bg-black px-7 py-3 text-white hover:bg-neutral-700">
		Przejdź do sklepu
	</a>
{/if}
