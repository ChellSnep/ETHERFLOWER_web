<script lang="ts">
	// Formularz jest na razie tylko makietą 
	let notice = $state(false);

	function onsubmit(event: SubmitEvent) {
		event.preventDefault();
		notice = true;
	}

	const field =
		'w-full rounded-lg border border-neutral-400 bg-white px-4 py-3 placeholder:text-neutral-500';
</script>

<svelte:head>
	<title>Contact – EtherFlower</title>
</svelte:head>

<h1 class="mt-12 text-6xl font-bold tracking-tight">Contact</h1>
<p class="mt-8 max-w-2xl">Masz pytanie o grę, materiały albo zamówienie? Napisz wiadomość.</p>

<h2 class="mt-10 text-xl font-medium">Napisz do nas</h2>

<form {onsubmit} class="mt-6 max-w-2xl space-y-4">
	<div>
		<label for="name" class="sr-only">Imię</label>
		<input id="name" name="name" type="text" required autocomplete="name" placeholder="Imię" class={field} />
	</div>
	<div>
		<label for="email" class="sr-only">E-mail</label>
		<input id="email" name="email" type="email" required autocomplete="email" placeholder="E-mail" class={field} />
	</div>
	<div>
		<label for="message" class="sr-only">Wiadomość</label>
		<textarea id="message" name="message" required rows="9" placeholder="Wiadomość" class={field}></textarea>
	</div>
	<button type="submit" class="rounded-lg bg-black px-14 py-3 text-white hover:bg-neutral-700">Wyślij</button>
	{#if notice}
		<p role="status" class="text-neutral-600">Formularz narazie niedostępny.</p>
	{/if}
</form>
