<script lang="ts">
	import { page } from '$app/state';
	import ProductForm from '#lib/components/admin/ProductForm.svelte';
	import { buttonClass, dangerButtonClass } from '#lib/ui.js';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
</script>

<svelte:head><title>{data.product.name} – panel administracyjny</title></svelte:head>

<p class="mt-8 text-sm text-neutral-500"><a href="/admin/produkty" class="hover:text-black">← Produkty</a></p>
<h1 class="mt-2 text-5xl font-bold tracking-tight">{data.product.name}</h1>

<form method="post" action="?/save" class="mt-8 max-w-3xl space-y-4">
	<ProductForm product={data.product} categories={data.categories} values={form?.values} />

	{#if form?.message && !form.deleteError}
		<p role="alert" class="rounded-lg border border-black p-4">{form.message}</p>
	{/if}
	{#if form?.saved || page.url.searchParams.has('utworzono')}
		<p role="status" class="rounded-lg border border-neutral-300 p-4">
			{form?.saved ? 'Zapisano zmiany.' : 'Produkt został utworzony.'}
		</p>
	{/if}

	<button type="submit" class={buttonClass}>Zapisz zmiany</button>
</form>

<form
	method="post"
	action="?/delete"
	class="mt-12 max-w-3xl border-t border-neutral-300 pt-6"
	onsubmit={(e) => {
		if (!confirm('Usunąć ten produkt? Tej operacji nie można cofnąć.')) e.preventDefault();
	}}
>
	{#if form?.deleteError}
		<p role="alert" class="mb-4 rounded-lg border border-black p-4">{form.message}</p>
	{/if}
	<button type="submit" class={dangerButtonClass}>Usuń produkt</button>
</form>
