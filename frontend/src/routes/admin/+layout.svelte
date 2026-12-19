<script lang="ts">
	import { page } from '$app/state';
	import type { LayoutProps } from './$types';

	let { children }: LayoutProps = $props();

	const links = [
		{ href: '/admin', label: 'Pulpit' },
		{ href: '/admin/produkty', label: 'Produkty' },
		{ href: '/admin/kategorie', label: 'Kategorie' },
		{ href: '/admin/artykuly', label: 'Artykuły' },
		{ href: '/admin/materialy', label: 'Materiały' },
		{ href: '/admin/zamowienia', label: 'Zamówienia' }
	];

	const isActive = (href: string) =>
		href === '/admin' ? page.url.pathname === href : page.url.pathname.startsWith(href);
</script>

<svelte:head>
	<meta name="robots" content="noindex" />
</svelte:head>

<p class="mt-8 text-sm tracking-wide text-neutral-500 uppercase">Panel administracyjny</p>
<nav aria-label="Panel administracyjny" class="mt-2 flex flex-wrap gap-x-6 gap-y-1 border-b border-neutral-300 pb-3">
	{#each links as link}
		<a
			href={link.href}
			aria-current={isActive(link.href) ? 'page' : undefined}
			class="border-b-2 border-transparent hover:border-neutral-400 aria-[current=page]:border-black"
		>
			{link.label}
		</a>
	{/each}
</nav>

{@render children()}
