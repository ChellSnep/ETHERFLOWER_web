<script lang="ts">
	import { onMount } from 'svelte';
	import { cart } from '#lib/cart.svelte.js';

	onMount(() => cart.load());
</script>

<a href="/koszyk" class="underline underline-offset-2 hover:text-neutral-600">
	Koszyk{cart.ready ? ` (${cart.count})` : ''}
</a>
