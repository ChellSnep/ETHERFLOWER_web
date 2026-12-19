<script lang="ts">
	import { onMount } from 'svelte';
	import { enhance } from '$app/forms';
	import { cart } from '#lib/cart.svelte.js';
	import { formatPrice } from '#lib/format.js';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
	let submitting = $state(false);

	onMount(() => cart.load());

	const field = 'w-full rounded-lg border border-neutral-400 bg-white px-4 py-3 placeholder:text-neutral-500';

	let itemsJson = $derived(
		JSON.stringify(cart.items.map((item) => ({ productSlug: item.slug, quantity: item.quantity })))
	);
</script>

<svelte:head>
	<title>Zamówienie – EtherFlower</title>
</svelte:head>

<h1 class="mt-12 text-6xl font-bold tracking-tight">Zamówienie</h1>

{#if cart.ready}
	{#if cart.items.length}
		<ul class="mt-8 max-w-2xl divide-y divide-neutral-300 border-y border-neutral-300">
			{#each cart.items as item (item.slug)}
				<li class="flex justify-between gap-4 py-3">
					<span>{item.name} × {item.quantity}</span>
					<span class="font-medium">{formatPrice(item.price * item.quantity)}</span>
				</li>
			{/each}
		</ul>
		<p class="mt-4 max-w-2xl text-right text-xl font-bold">Razem: {formatPrice(cart.total)}</p>

		<form
			method="post"
			class="mt-8 max-w-2xl space-y-4"
			use:enhance={() => {
				submitting = true;
				return async ({ update }) => {
					await update();
					submitting = false;
				};
			}}
		>
			<input type="hidden" name="items" value={itemsJson} />

			<div>
				<label for="customerName" class="sr-only">Imię i nazwisko</label>
				<input
					id="customerName"
					name="customerName"
					required
					autocomplete="name"
					placeholder="Imię i nazwisko"
					value={form?.values?.customerName ?? data.user?.displayName ?? ''}
					class={field}
				/>
			</div>
			<div>
				<label for="email" class="sr-only">E-mail</label>
				<input
					id="email"
					name="email"
					type="email"
					required
					autocomplete="email"
					placeholder="E-mail"
					value={form?.values?.email ?? data.user?.email ?? ''}
					class={field}
				/>
			</div>
			<div>
				<label for="shippingAddress" class="sr-only">Adres dostawy</label>
				<textarea
					id="shippingAddress"
					name="shippingAddress"
					rows="3"
					required={cart.hasPhysical}
					autocomplete="street-address"
					placeholder={cart.hasPhysical ? 'Adres dostawy' : 'Adres dostawy (niewymagany dla produktów cyfrowych)'}
					class={field}>{form?.values?.shippingAddress ?? ''}</textarea
				>
			</div>

			{#if form?.message}
				<p role="alert" class="rounded-lg border border-black p-4">{form.message}</p>
			{/if}

			<button
				type="submit"
				disabled={submitting}
				class="rounded-lg bg-black px-10 py-3 text-white hover:bg-neutral-700 disabled:opacity-50"
			>
				{submitting ? 'Przetwarzanie…' : 'Złóż zamówienie'}
			</button>
			<p class="text-sm text-neutral-500">
				Płatność jest symulowana: zamówienie zostanie od razu oznaczone jako opłacone.
			</p>
		</form>
	{:else}
		<p class="mt-8 max-w-xl">Twój koszyk jest pusty, więc nie ma czego zamawiać.</p>
		<a href="/sklep" class="mt-6 inline-block rounded-lg bg-black px-7 py-3 text-white hover:bg-neutral-700">
			Przejdź do sklepu
		</a>
	{/if}
{/if}
