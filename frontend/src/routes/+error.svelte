<script lang="ts">
	import { page } from '$app/state';
</script>

<svelte:head><title>Błąd {page.status} – EtherFlower</title></svelte:head>

<section class="py-20">
	<p class="text-7xl font-bold tracking-tight">{page.status}</p>
	<p class="mt-4 max-w-xl text-xl">{page.error?.message}</p>
	<a href="/" class="mt-8 inline-block rounded-lg bg-black px-7 py-3 text-white hover:bg-neutral-700">
		Wróć na stronę główną
	</a>
</section>
