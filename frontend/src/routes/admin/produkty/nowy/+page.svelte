<script lang="ts">
	import ProductForm from '#lib/components/admin/ProductForm.svelte';
	import { buttonClass } from '#lib/ui.js';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
</script>

<svelte:head><title>Nowy produkt – panel administracyjny</title></svelte:head>

<h1 class="mt-8 text-5xl font-bold tracking-tight">Nowy produkt</h1>

{#if data.categories.length === 0}
	<p class="mt-6">Najpierw dodaj <a href="/admin/kategorie" class="underline underline-offset-2">kategorię</a>.</p>
{:else}
	<form method="post" class="mt-8 max-w-3xl space-y-4">
		<ProductForm categories={data.categories} values={form?.values} />
		{#if form?.message}
			<p role="alert" class="rounded-lg border border-black p-4">{form.message}</p>
		{/if}
		<button type="submit" class={buttonClass}>Utwórz produkt</button>
	</form>
{/if}
