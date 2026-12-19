<script lang="ts">
	import { page } from '$app/state';
	import ResourceForm from '#lib/components/admin/ResourceForm.svelte';
	import { formatBytes } from '#lib/format.js';
	import { buttonClass, dangerButtonClass } from '#lib/ui.js';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
</script>

<svelte:head><title>{data.resource.title} – panel administracyjny</title></svelte:head>

<p class="mt-8 text-sm text-neutral-500"><a href="/admin/materialy" class="hover:text-black">← Materiały</a></p>
<h1 class="mt-2 text-5xl font-bold tracking-tight">{data.resource.title}</h1>
<p class="mt-2 text-sm text-neutral-500">
	Plik: {data.resource.fileName}
	({data.resource.fileAvailable ? formatBytes(data.resource.fileSizeBytes) : 'brak pliku na serwerze'}) · pobrań: {data.resource.downloadCount}
</p>

<form method="post" action="?/save" enctype="multipart/form-data" class="mt-8 max-w-3xl space-y-4">
	<ResourceForm resource={data.resource} values={form?.values} />

	{#if form?.message && !form.deleteError}
		<p role="alert" class="rounded-lg border border-black p-4">{form.message}</p>
	{/if}
	{#if form?.saved || page.url.searchParams.has('utworzono')}
		<p role="status" class="rounded-lg border border-neutral-300 p-4">
			{form?.saved ? 'Zapisano zmiany.' : 'Materiał został dodany.'}
		</p>
	{/if}

	<button type="submit" class={buttonClass}>Zapisz zmiany</button>
</form>

<form
	method="post"
	action="?/delete"
	class="mt-12 max-w-3xl border-t border-neutral-300 pt-6"
	onsubmit={(e) => {
		if (!confirm('Usunąć ten materiał razem z plikiem PDF? Tej operacji nie można cofnąć.')) e.preventDefault();
	}}
>
	{#if form?.deleteError}
		<p role="alert" class="mb-4 rounded-lg border border-black p-4">{form.message}</p>
	{/if}
	<button type="submit" class={dangerButtonClass}>Usuń materiał</button>
</form>
