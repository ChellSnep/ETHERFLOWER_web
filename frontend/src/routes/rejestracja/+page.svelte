<script lang="ts">
	import type { PageProps } from './$types';

	let { form }: PageProps = $props();

	const field = 'w-full rounded-lg border border-neutral-400 bg-white px-4 py-3 placeholder:text-neutral-500';
</script>

<svelte:head>
	<title>Załóż konto – EtherFlower</title>
</svelte:head>

<h1 class="mt-12 text-6xl font-bold tracking-tight">Załóż konto</h1>
<p class="mt-6 max-w-xl">Konto pozwala zobaczyć historię zamówień. Zakupy możesz robić także bez konta.</p>

<form method="post" class="mt-8 max-w-md space-y-4">
	<div>
		<label for="displayName" class="sr-only">Imię lub pseudonim</label>
		<input
			id="displayName"
			name="displayName"
			required
			autocomplete="nickname"
			placeholder="Imię lub pseudonim"
			value={form?.values?.displayName ?? ''}
			class={field}
		/>
	</div>
	<div>
		<label for="email" class="sr-only">E-mail</label>
		<input
			id="email"
			name="email"
			type="email"
			required
			autocomplete="email"
			placeholder="E-mail"
			value={form?.values?.email ?? ''}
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
			minlength="8"
			autocomplete="new-password"
			placeholder="Hasło"
			class={field}
		/>
		<p class="mt-2 text-sm text-neutral-500">Minimum 8 znaków, wielka i mała litera oraz cyfra.</p>
	</div>

	{#if form?.message}
		<p role="alert" class="rounded-lg border border-black p-4">{form.message}</p>
	{/if}

	<button type="submit" class="rounded-lg bg-black px-10 py-3 text-white hover:bg-neutral-700">
		Załóż konto
	</button>
</form>

<p class="mt-6">
	Masz już konto? <a href="/logowanie" class="underline underline-offset-2">Zaloguj się</a>
</p>
