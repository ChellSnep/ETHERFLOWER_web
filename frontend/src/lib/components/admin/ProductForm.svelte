<script lang="ts">
	import { inputClass } from '#lib/ui.js';
	import type { AdminCategory, AdminProduct } from '#lib/types.js';
	import type { ProductFormValues } from '#lib/server/admin.js';

	let {
		product,
		categories,
		values
	}: { product?: AdminProduct; categories: AdminCategory[]; values?: ProductFormValues } = $props();

	// Po błędzie walidacji pokazujemy to, co użytkownik wpisał; w przeciwnym razie dane z bazy.
	const v = $derived<ProductFormValues>(
		values ?? {
			slug: product?.slug ?? '',
			name: product?.name ?? '',
			shortDescription: product?.shortDescription ?? '',
			description: product?.description ?? '',
			price: product ? product.price.toFixed(2).replace('.', ',') : '',
			stock: product ? String(product.stock) : '0',
			type: product?.type ?? 'Physical',
			categoryId: product ? String(product.categoryId) : (categories[0] ? String(categories[0].id) : ''),
			isActive: product?.isActive ?? true,
			imageUrls: product?.images.map((i) => i.url).join('\n') ?? '',
			version: product ? String(product.version) : ''
		}
	);
</script>

<input type="hidden" name="version" value={product ? String(product.version) : v.version} />

<div class="grid gap-4 sm:grid-cols-2">
	<div>
		<label for="name" class="mb-1 block text-sm text-neutral-600">Nazwa</label>
		<input id="name" name="name" required value={v.name} class={inputClass} />
	</div>
	<div>
		<label for="slug" class="mb-1 block text-sm text-neutral-600">Adres (slug), np. moj-produkt</label>
		<input id="slug" name="slug" required pattern="[a-z0-9]+(-[a-z0-9]+)*" value={v.slug} class={inputClass} />
	</div>
</div>

<div>
	<label for="shortDescription" class="mb-1 block text-sm text-neutral-600">Krótki opis (lista produktów)</label>
	<input id="shortDescription" name="shortDescription" required value={v.shortDescription} class={inputClass} />
</div>

<div>
	<label for="description" class="mb-1 block text-sm text-neutral-600">Opis</label>
	<textarea id="description" name="description" required rows="6" class={inputClass}>{v.description}</textarea>
</div>

<div class="grid gap-4 sm:grid-cols-4">
	<div>
		<label for="price" class="mb-1 block text-sm text-neutral-600">Cena (zł)</label>
		<input id="price" name="price" required inputmode="decimal" value={v.price} class={inputClass} />
	</div>
	<div>
		<label for="stock" class="mb-1 block text-sm text-neutral-600">Stan magazynowy</label>
		<input id="stock" name="stock" type="number" min="0" required value={v.stock} class={inputClass} />
	</div>
	<div>
		<label for="type" class="mb-1 block text-sm text-neutral-600">Typ</label>
		<select id="type" name="type" class={inputClass}>
			<option value="Physical" selected={v.type === 'Physical'}>Fizyczny</option>
			<option value="Digital" selected={v.type === 'Digital'}>Cyfrowy</option>
		</select>
	</div>
	<div>
		<label for="categoryId" class="mb-1 block text-sm text-neutral-600">Kategoria</label>
		<select id="categoryId" name="categoryId" required class={inputClass}>
			{#each categories as category}
				<option value={category.id} selected={String(category.id) === v.categoryId}>{category.name}</option>
			{/each}
		</select>
	</div>
</div>

<div>
	<label for="imageUrls" class="mb-1 block text-sm text-neutral-600">Adresy zdjęć (po jednym w wierszu)</label>
	<textarea id="imageUrls" name="imageUrls" rows="3" class={inputClass}>{v.imageUrls}</textarea>
</div>

<label class="flex items-center gap-3">
	<input type="checkbox" name="isActive" checked={v.isActive} class="h-5 w-5" />
	Produkt aktywny (widoczny w sklepie)
</label>
