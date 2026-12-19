<script lang="ts">
	import CartLink from '#lib/components/CartLink.svelte';
	import { cart, MAX_QUANTITY } from '#lib/cart.svelte.js';
	import { formatPrice, productTypeLabel } from '#lib/format.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
	let product = $derived(data.product);

	let quantity = $state(1);
	let added = $state(false);

	// Dla produktów fizycznych ilość nie może przekroczyć stanu magazynowego.
	let maxQuantity = $derived(product.type === 'Physical' ? Math.min(product.stock, MAX_QUANTITY) : MAX_QUANTITY);

	function addToCart() {
		cart.load();
		cart.add(
			{ slug: product.slug, name: product.name, price: product.price, type: product.type },
			Math.min(Math.max(1, quantity), maxQuantity)
		);
		added = true;
	}
</script>

<svelte:head>
	<title>{product.name} – EtherFlower</title>
	<meta name="description" content={product.shortDescription} />
</svelte:head>

<div class="mt-10 flex flex-wrap items-baseline justify-between gap-4 text-sm">
	<a href="/sklep" class="text-neutral-500 hover:text-black">← Buy Now</a>
	<CartLink />
</div>

<p class="mt-6 text-sm tracking-wide text-neutral-500 uppercase">
	{product.categoryName} · {productTypeLabel(product.type)}
</p>
<h1 class="mt-1 text-6xl font-bold tracking-tight">{product.name}</h1>
<p class="mt-4 text-3xl font-medium">{formatPrice(product.price)}</p>
<p class="mt-6 max-w-2xl">{product.description}</p>

<div class="mt-8">
	{#if product.inStock}
		{#if product.type === 'Physical'}
			<p class="text-sm text-neutral-500">Dostępne: {product.stock} szt.</p>
		{/if}
		<div class="mt-3 flex flex-wrap items-center gap-3">
			<label for="quantity" class="sr-only">Ilość</label>
			<input
				id="quantity"
				type="number"
				min="1"
				max={maxQuantity}
				bind:value={quantity}
				class="w-24 rounded-lg border border-neutral-400 px-4 py-3"
			/>
			<button
				type="button"
				onclick={addToCart}
				class="rounded-lg bg-black px-8 py-3 text-white hover:bg-neutral-700"
			>
				Dodaj do koszyka
			</button>
		</div>
		{#if added}
			<p role="status" class="mt-4">
				Dodano do koszyka. <a href="/koszyk" class="underline underline-offset-2">Przejdź do koszyka</a>
			</p>
		{/if}
	{:else}
		<p class="rounded-lg border border-neutral-300 p-4">Ten produkt jest chwilowo niedostępny.</p>
	{/if}
</div>
