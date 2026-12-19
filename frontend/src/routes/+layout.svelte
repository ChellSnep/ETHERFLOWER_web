<script lang="ts">
	import '../app.css';
	import favicon from '#lib/assets/favicon.svg';
	import { page } from '$app/state';
	import type { LayoutProps } from './$types';

	let { children, data }: LayoutProps = $props();

	const links = [
		{ href: '/', label: 'Home' },
		{ href: '/sklep', label: 'Buy Now' },
		{ href: '/biblioteka', label: 'Resources' },
		{ href: '/kontakt', label: 'Contact' }
	];

	const isActive = (href: string) =>
		page.url.pathname === href || page.url.pathname.startsWith(`${href}/`);
</script>

<svelte:head>
	<link rel="icon" href={favicon} />
	<meta name="theme-color" content="#ffffff" />
</svelte:head>

<header class="mx-auto max-w-5xl px-6 pt-8">
	<div class="flex justify-end gap-5 text-sm">
		{#if data.user}
			<a href="/konto" class="hover:underline">{data.user.displayName}</a>
			<form method="post" action="/wyloguj">
				<button type="submit" class="hover:underline">Wyloguj</button>
			</form>
		{:else}
			<a href="/logowanie" class="hover:underline">Zaloguj</a>
			<a href="/rejestracja" class="hover:underline">Załóż konto</a>
		{/if}
	</div>
	<a href="/" class="mt-4 block text-center text-4xl font-bold tracking-tight sm:text-5xl">EtherFlower</a>
	<nav
		aria-label="Główna nawigacja"
		class="mt-6 flex flex-wrap justify-center gap-x-8 gap-y-2 border-b border-neutral-300 pb-5"
	>
		{#each links as link}
			<a
				href={link.href}
				aria-current={isActive(link.href) ? 'page' : undefined}
				class="border-b-2 border-transparent tracking-wide hover:border-neutral-400 aria-[current=page]:border-black"
			>
				{link.label}
			</a>
		{/each}
	</nav>
</header>

<main class="mx-auto max-w-5xl px-6 pb-24">
	{@render children()}
</main>

<footer class="mx-auto max-w-5xl px-6">
	<p class="border-t border-neutral-300 py-8 text-sm text-neutral-500">EtherFlower</p>
</footer>
