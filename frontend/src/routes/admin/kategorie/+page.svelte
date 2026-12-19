<script lang="ts">
	import { buttonClass, inputClass } from '#lib/ui.js';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
	const pattern = '[a-z0-9]+(-[a-z0-9]+)*';
</script>

<svelte:head><title>Kategorie – panel administracyjny</title></svelte:head>

<h1 class="mt-8 text-5xl font-bold tracking-tight">Kategorie</h1>

{#if form?.message}
	<p role="alert" class="mt-6 max-w-3xl rounded-lg border border-black p-4">{form.message}</p>
{:else if form && 'done' in form}
	<p role="status" class="mt-6 max-w-3xl rounded-lg border border-neutral-300 p-4">{form.done}</p>
{/if}

<form method="post" action="?/create" class="mt-8 flex max-w-3xl flex-wrap items-end gap-3">
	<div class="min-w-48 flex-1">
		<label for="new-name" class="mb-1 block text-sm text-neutral-600">Nowa kategoria: nazwa</label>
		<input id="new-name" name="name" required value={form?.scope === 'new' ? form.name : ''} class={inputClass} />
	</div>
	<div class="min-w-48 flex-1">
		<label for="new-slug" class="mb-1 block text-sm text-neutral-600">Adres (slug)</label>
		<input id="new-slug" name="slug" required {pattern} value={form?.scope === 'new' ? form.slug : ''} class={inputClass} />
	</div>
	<button type="submit" class={buttonClass}>Dodaj</button>
</form>

<ul class="mt-10 max-w-3xl divide-y divide-neutral-300 border-y border-neutral-300">
	{#each data.categories as category (category.id)}
		<li class="py-4">
			<form method="post" class="flex flex-wrap items-end gap-3">
				<input type="hidden" name="id" value={category.id} />
				<div class="min-w-40 flex-1">
					<label for="name-{category.id}" class="sr-only">Nazwa</label>
					<input id="name-{category.id}" name="name" required value={category.name} class={inputClass} />
				</div>
				<div class="min-w-40 flex-1">
					<label for="slug-{category.id}" class="sr-only">Adres (slug)</label>
					<input id="slug-{category.id}" name="slug" required {pattern} value={category.slug} class={inputClass} />
				</div>
				<span class="w-24 text-sm text-neutral-500">Produktów: {category.productCount}</span>
				<button type="submit" formaction="?/update" class="rounded-lg border border-black px-5 py-3 hover:bg-neutral-100">Zapisz</button>
				<button
					type="submit"
					formaction="?/delete"
					onclick={(e) => {
						if (!confirm(`Usunąć kategorię „${category.name}”?`)) e.preventDefault();
					}}
					class="rounded-lg border border-red-700 px-5 py-3 text-red-700 hover:bg-red-50"
				>
					Usuń
				</button>
			</form>
		</li>
	{/each}
</ul>
