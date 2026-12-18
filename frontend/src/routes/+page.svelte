<script lang="ts">
	import { sections } from '#lib/sections.js';
</script>

<svelte:head>
	<title>EtherFlower</title>
	<meta
		name="description"
		content="EtherFlower"
	/>
</svelte:head>

<section class="py-16 sm:py-24">
	<h1 class="max-w-3xl text-5xl font-bold tracking-tight sm:text-6xl">
		Najwyższy honor: umrzeć ze starości.
	</h1>

	<p class="mt-10">
		Poznaj system:
		{#each sections as section, i}
			<a href="/{section.slug}" class="underline underline-offset-2 hover:text-neutral-600">{section.label}</a
			>{i < sections.length - 1 ? ', ' : ''}
		{/each}
	</p>
</section>
<section style="background-color: aquamarine; height: 50cm width: 100%">

</section>