<script lang="ts">
	import type { PageProps } from './$types';

	let { form }: PageProps = $props();

	const field = 'w-full rounded-lg border border-neutral-400 bg-white px-4 py-3 placeholder:text-neutral-500';
</script>

<svelte:head>
	<title>Logowanie – EtherFlower</title>
</svelte:head>

<h1 class="mt-12 text-6xl font-bold tracking-tight">Logowanie</h1>

<form method="post" class="mt-8 max-w-md space-y-4">
	<div>
		<label for="email" class="sr-only">E-mail</label>
		<input
			id="email"
			name="email"
			type="email"
			required
			autocomplete="email"
			placeholder="E-mail"
			value={form?.email ?? ''}
			class={field}
		/>
	</div>
	<div>
		<label for="password" class="sr-only">Hasło</label>
		<input
			id="password"
			name="password"
			type="password"
			required
			autocomplete="current-password"
			placeholder="Hasło"
			class={field}
		/>
	</div>

	{#if form?.message}
		<p role="alert" class="rounded-lg border border-black p-4">{form.message}</p>
	{/if}

	<button type="submit" class="rounded-lg bg-black px-10 py-3 text-white hover:bg-neutral-700">Zaloguj</button>
</form>

<p class="mt-6">
	Nie masz konta? <a href="/rejestracja" class="underline underline-offset-2">Załóż konto</a>
</p>
