<script lang="ts">
	import ResourceForm from '#lib/components/admin/ResourceForm.svelte';
	import { buttonClass } from '#lib/ui.js';
	import type { PageProps } from './$types';

	let { form }: PageProps = $props();
</script>

<svelte:head><title>Nowy materiał – panel administracyjny</title></svelte:head>

<h1 class="mt-8 text-5xl font-bold tracking-tight">Nowy materiał</h1>

<form method="post" enctype="multipart/form-data" class="mt-8 max-w-3xl space-y-4">
	<ResourceForm values={form?.values} />
	{#if form?.message}
		<p role="alert" class="rounded-lg border border-black p-4">{form.message}</p>
	{/if}
	<button type="submit" class={buttonClass}>Dodaj materiał</button>
</form>
