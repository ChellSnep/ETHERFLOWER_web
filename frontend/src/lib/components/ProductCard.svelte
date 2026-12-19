<script lang="ts">
	import type { ProductListItem } from '#lib/types.js';
	import { formatPrice, productTypeLabel } from '#lib/format.js';

	let { product }: { product: ProductListItem } = $props();
</script>

<a
	href="/sklep/{product.slug}"
	class="flex h-full flex-col rounded-lg border border-neutral-300 p-6 hover:border-black"
>
	<span class="text-sm tracking-wide text-neutral-500 uppercase">
		{product.categoryName} · {productTypeLabel(product.type)}
	</span>
	<span class="mt-1 text-2xl font-bold tracking-tight">{product.name}</span>
	<span class="mt-3 flex-1 text-neutral-600">{product.shortDescription}</span>
	<span class="mt-4 flex items-baseline justify-between">
		<span class="text-xl font-medium">{formatPrice(product.price)}</span>
		{#if !product.inStock}
			<span class="text-sm text-neutral-500">Brak w magazynie</span>
		{/if}
	</span>
</a>
