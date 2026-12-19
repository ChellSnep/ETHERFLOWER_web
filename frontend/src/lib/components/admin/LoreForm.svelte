<script lang="ts">
	import { sections } from '#lib/sections.js';
	import { inputClass } from '#lib/ui.js';
	import type { AdminLore } from '#lib/types.js';
	import type { LoreFormValues } from '#lib/server/admin.js';

	let { article, values }: { article?: AdminLore; values?: LoreFormValues } = $props();

	const v = $derived<LoreFormValues>(
		values ?? {
			slug: article?.slug ?? '',
			title: article?.title ?? '',
			section: article?.section ?? 'World',
			summary: article?.summary ?? '',
			contentMd: article?.contentMd ?? '',
			sortOrder: String(article?.sortOrder ?? 1)
		}
	);
</script>

<div class="grid gap-4 sm:grid-cols-2">
	<div>
		<label for="title" class="mb-1 block text-sm text-neutral-600">Tytuł</label>
		<input id="title" name="title" required value={v.title} class={inputClass} />
	</div>
	<div>
		<label for="slug" class="mb-1 block text-sm text-neutral-600">Adres (slug), np. sady-i-krainy</label>
		<input id="slug" name="slug" required pattern="[a-z0-9]+(-[a-z0-9]+)*" value={v.slug} class={inputClass} />
	</div>
</div>

<div class="grid gap-4 sm:grid-cols-2">
	<div>
		<label for="section" class="mb-1 block text-sm text-neutral-600">Sekcja</label>
		<select id="section" name="section" class={inputClass}>
			{#each sections as s}
				<option value={s.api} selected={v.section === s.api}>{s.label}</option>
			{/each}
		</select>
	</div>
	<div>
		<label for="sortOrder" class="mb-1 block text-sm text-neutral-600">Kolejność w sekcji</label>
		<input id="sortOrder" name="sortOrder" type="number" value={v.sortOrder} class={inputClass} />
	</div>
</div>

<div>
	<label for="summary" class="mb-1 block text-sm text-neutral-600">Krótkie streszczenie (lista artykułów)</label>
	<input id="summary" name="summary" required value={v.summary} class={inputClass} />
</div>

<div>
	<label for="contentMd" class="mb-1 block text-sm text-neutral-600">Treść (Markdown, np. ## Nagłówek)</label>
	<textarea id="contentMd" name="contentMd" required rows="16" class="{inputClass} font-mono text-base">{v.contentMd}</textarea>
</div>
