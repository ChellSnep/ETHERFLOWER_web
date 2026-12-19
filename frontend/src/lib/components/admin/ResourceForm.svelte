<script lang="ts">
	import { resourceTypeLabel } from '#lib/format.js';
	import { inputClass } from '#lib/ui.js';
	import type { AdminResource, ResourceType } from '#lib/types.js';
	import type { ResourceFormValues } from '#lib/server/admin.js';

	let { resource, values }: { resource?: AdminResource; values?: ResourceFormValues } = $props();

	const types: ResourceType[] = ['Starter', 'Rules', 'CharacterSheet', 'Adventure'];

	const v = $derived<ResourceFormValues>(
		values ?? {
			slug: resource?.slug ?? '',
			title: resource?.title ?? '',
			description: resource?.description ?? '',
			type: resource?.type ?? 'Starter',
			version: resource?.version ?? '1.0',
			isPublished: resource?.isPublished ?? true
		}
	);
</script>

<div class="grid gap-4 sm:grid-cols-2">
	<div>
		<label for="title" class="mb-1 block text-sm text-neutral-600">Tytuł</label>
		<input id="title" name="title" required value={v.title} class={inputClass} />
	</div>
	<div>
		<label for="slug" class="mb-1 block text-sm text-neutral-600">Adres (slug), np. zasady-startowe</label>
		<input id="slug" name="slug" required pattern="[a-z0-9]+(-[a-z0-9]+)*" value={v.slug} class={inputClass} />
	</div>
</div>

<div>
	<label for="description" class="mb-1 block text-sm text-neutral-600">Opis</label>
	<textarea id="description" name="description" required rows="3" class={inputClass}>{v.description}</textarea>
</div>

<div class="grid gap-4 sm:grid-cols-2">
	<div>
		<label for="type" class="mb-1 block text-sm text-neutral-600">Rodzaj</label>
		<select id="type" name="type" class={inputClass}>
			{#each types as type}
				<option value={type} selected={v.type === type}>{resourceTypeLabel(type)}</option>
			{/each}
		</select>
	</div>
	<div>
		<label for="version" class="mb-1 block text-sm text-neutral-600">Wersja</label>
		<input id="version" name="version" required value={v.version} class={inputClass} />
	</div>
</div>

<div>
	<label for="file" class="mb-1 block text-sm text-neutral-600">
		{resource ? 'Nowy plik PDF (pozostaw puste, aby zachować obecny)' : 'Plik PDF (maks. 20 MB)'}
	</label>
	<input id="file" name="file" type="file" accept="application/pdf,.pdf" required={!resource} class={inputClass} />
</div>

<label class="flex items-center gap-3">
	<input type="checkbox" name="isPublished" checked={v.isPublished} class="h-5 w-5" />
	Opublikowany (widoczny w bibliotece)
</label>
