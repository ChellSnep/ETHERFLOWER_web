<script lang="ts">
	import LoreForm from '#lib/components/admin/LoreForm.svelte';
	import { buttonClass } from '#lib/ui.js';
	import type { PageProps } from './$types';

	let { form }: PageProps = $props();
</script>

<svelte:head><title>Nowy artykuł – panel administracyjny</title></svelte:head>

<h1 class="mt-8 text-5xl font-bold tracking-tight">Nowy artykuł</h1>

<form method="post" class="mt-8 max-w-3xl space-y-4">
	<LoreForm values={form?.values} />
	{#if form?.message}
		<p role="alert" class="rounded-lg border border-black p-4">{form.message}</p>
	{/if}
	<button type="submit" class={buttonClass}>Utwórz artykuł</button>
</form>
