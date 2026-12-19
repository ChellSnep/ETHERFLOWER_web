<script lang="ts">
	import { onMount } from 'svelte';
	import { cart, MAX_QUANTITY } from '#lib/cart.svelte.js';
	import { formatPrice } from '#lib/format.js';

	onMount(() => cart.load());
</script>

<svelte:head>
	<title>Koszyk – EtherFlower</title>
</svelte:head>

<h1 class="mt-12 text-6xl font-bold tracking-tight">Koszyk</h1>

{#if cart.ready}
	{#if cart.items.length}
		<ul class="mt-10 divide-y divide-neutral-300 border-y border-neutral-300">
			{#each cart.items as item (item.slug)}
				<li class="flex flex-wrap items-center justify-between gap-4 py-5">
					<div class="min-w-48 flex-1">
						<a href="/sklep/{item.slug}" class="text-xl font-bold tracking-tight hover:underline">{item.name}</a>
						<p class="text-sm text-neutral-500">{formatPrice(item.price)} / szt.</p>
					</div>
					<div class="flex items-center gap-4">
						<label class="sr-only" for="qty-{item.slug}">Ilość: {item.name}</label>
						<input
							id="qty-{item.slug}"
							type="number"
							min="1"
							max={MAX_QUANTITY}
							value={item.quantity}
							onchange={(e) => cart.setQuantity(item.slug, e.currentTarget.valueAsNumber)}
							class="w-20 rounded-lg border border-neutral-400 px-3 py-2"
						/>
						<p class="w-28 text-right font-medium">{formatPrice(item.price * item.quantity)}</p>
						<button
							type="button"
							onclick={() => cart.remove(item.slug)}
							class="text-sm text-neutral-500 underline underline-offset-2 hover:text-black"
						>
							Usuń
						</button>
					</div>
				</li>
			{/each}
		</ul>

		<p class="mt-6 text-right text-2xl font-bold tracking-tight">Razem: {formatPrice(cart.total)}</p>
		<p class="mt-1 text-right text-sm text-neutral-500">Ostateczne ceny potwierdza sklep przy składaniu zamówienia.</p>

		<div class="mt-8 flex flex-wrap justify-end gap-4">
			<a href="/sklep" class="rounded-lg border border-black px-7 py-3 hover:bg-neutral-100">Kontynuuj zakupy</a>
			<a href="/zamowienie" class="rounded-lg bg-black px-7 py-3 text-white hover:bg-neutral-700">
				Przejdź do zamówienia
			</a>
		</div>
		<p class="mt-6 text-right">
			<button
				type="button"
				onclick={() => cart.clear()}
				class="text-sm text-neutral-500 underline underline-offset-2 hover:text-black"
			>
				Wyczyść koszyk
			</button>
		</p>
	{:else}
		<p class="mt-8 max-w-xl">Twój koszyk jest pusty.</p>
		<a href="/sklep" class="mt-6 inline-block rounded-lg bg-black px-7 py-3 text-white hover:bg-neutral-700">
			Przejdź do sklepu
		</a>
	{/if}
{/if}
