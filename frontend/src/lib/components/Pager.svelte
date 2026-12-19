<script lang="ts">
	let { page, totalPages, href }: { page: number; totalPages: number; href: (page: number) => string } = $props();
</script>

{#if totalPages > 1}
	<nav aria-label="Strony wyników" class="mt-8 flex items-center justify-center gap-6">
		{#if page > 1}
			<a href={href(page - 1)} class="underline underline-offset-2">← Poprzednia</a>
		{/if}
		<span class="text-sm text-neutral-500">Strona {page} z {totalPages}</span>
		{#if page < totalPages}
			<a href={href(page + 1)} class="underline underline-offset-2">Następna →</a>
		{/if}
	</nav>
{/if}
