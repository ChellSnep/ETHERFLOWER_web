import { API_URL } from '$app/env/private';
import { problemMessage } from '#lib/server/api.js';

type Result<T> = { ok: true; data: T } | { ok: false; status: number; message: string };

interface ApiEvent {
	fetch: typeof fetch;
	locals: App.Locals;
}

/**
 * Wywołanie zapisującego endpointu API z tokenem administratora.
 * Obiekt body jest wysyłany jako JSON, a FormData jako multipart (przesyłanie plików).
 */
export async function adminRequest<T = unknown>(
	event: ApiEvent,
	method: 'POST' | 'PUT' | 'DELETE',
	path: string,
	body?: unknown
): Promise<Result<T>> {
	const headers: Record<string, string> = {};
	if (event.locals.token) headers.authorization = `Bearer ${event.locals.token}`;

	let payload: BodyInit | undefined;
	if (body instanceof FormData) {
		payload = body;
	} else if (body !== undefined) {
		headers['content-type'] = 'application/json';
		payload = JSON.stringify(body);
	}

	let res: Response;
	try {
		res = await event.fetch(`${API_URL}${path}`, { method, headers, body: payload });
	} catch {
		return { ok: false, status: 503, message: 'Serwer jest chwilowo niedostępny. Spróbuj ponownie.' };
	}

	if (!res.ok) {
		return { ok: false, status: res.status, message: await problemMessage(res, 'Operacja nie powiodła się.') };
	}
	if (res.status === 204) return { ok: true, data: undefined as T };
	return { ok: true, data: (await res.json()) as T };
}

/** Status odpowiedzi akcji formularza dla błędu z API (błędy 5xx pokazujemy jako 502). */
export const failStatus = (status: number) => (status >= 500 ? 502 : status);

const text = (form: FormData, key: string) => String(form.get(key) ?? '').trim();

// ---------- Produkty ----------

export interface ProductFormValues {
	slug: string;
	name: string;
	shortDescription: string;
	description: string;
	price: string;
	stock: string;
	type: string;
	categoryId: string;
	isActive: boolean;
	imageUrls: string;
	version: string;
}

export function parseProductForm(form: FormData) {
	const values: ProductFormValues = {
		slug: text(form, 'slug'),
		name: text(form, 'name'),
		shortDescription: text(form, 'shortDescription'),
		description: text(form, 'description'),
		price: text(form, 'price'),
		stock: text(form, 'stock'),
		type: text(form, 'type'),
		categoryId: text(form, 'categoryId'),
		isActive: form.has('isActive'),
		imageUrls: String(form.get('imageUrls') ?? ''),
		version: text(form, 'version')
	};

	const price = Number(values.price.replace(',', '.'));
	const stock = Number.parseInt(values.stock, 10);
	const categoryId = Number.parseInt(values.categoryId, 10);
	const urls = values.imageUrls.split('\n').map((line) => line.trim()).filter(Boolean);

	let error: string | null = null;
	if (!values.price || !Number.isFinite(price)) error = 'Podaj poprawną cenę, np. 49,90.';
	else if (!Number.isInteger(stock)) error = 'Podaj stan magazynowy jako liczbę całkowitą.';
	else if (!Number.isInteger(categoryId)) error = 'Wybierz kategorię.';

	const body = {
		slug: values.slug,
		name: values.name,
		shortDescription: values.shortDescription,
		description: values.description,
		price,
		stock,
		type: values.type,
		isActive: values.isActive,
		categoryId,
		images: urls.map((url) => ({ url, altText: values.name })),
		version: values.version ? Number(values.version) : null
	};

	return { values, body, error };
}

// ---------- Artykuły ----------

export interface LoreFormValues {
	slug: string;
	title: string;
	section: string;
	summary: string;
	contentMd: string;
	sortOrder: string;
}

export function parseLoreForm(form: FormData) {
	const values: LoreFormValues = {
		slug: text(form, 'slug'),
		title: text(form, 'title'),
		section: text(form, 'section'),
		summary: text(form, 'summary'),
		contentMd: String(form.get('contentMd') ?? ''),
		sortOrder: text(form, 'sortOrder')
	};
	const sortOrder = values.sortOrder ? Number.parseInt(values.sortOrder, 10) : 0;
	const error = Number.isInteger(sortOrder) ? null : 'Kolejność musi być liczbą całkowitą.';

	return { values, body: { ...values, sortOrder }, error };
}

// ---------- Materiały PDF ----------

export interface ResourceFormValues {
	slug: string;
	title: string;
	description: string;
	type: string;
	version: string;
	isPublished: boolean;
}

export function parseResourceForm(form: FormData) {
	const values: ResourceFormValues = {
		slug: text(form, 'slug'),
		title: text(form, 'title'),
		description: text(form, 'description'),
		type: text(form, 'type'),
		version: text(form, 'version') || '1.0',
		isPublished: form.has('isPublished')
	};

	// Do API wysyłamy multipart: pola tekstowe + (opcjonalnie) plik PDF.
	const body = new FormData();
	body.set('slug', values.slug);
	body.set('title', values.title);
	body.set('description', values.description);
	body.set('type', values.type);
	body.set('version', values.version);
	body.set('isPublished', String(values.isPublished));

	const file = form.get('file');
	const hasFile = file instanceof File && file.size > 0;
	if (hasFile) body.set('file', file, file.name);

	return { values, body, hasFile };
}
