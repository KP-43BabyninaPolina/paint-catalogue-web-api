import type { ApiErrorResponse } from '../types/dto';

const API_URL = (import.meta.env.VITE_API_URL as string | undefined)?.replace(/\/$/, '') ?? '';

export class ApiError extends Error {
    readonly status: number;

    constructor(status: number, message: string) {
        super(message);
        this.name = 'ApiError';
        this.status = status;
    }
}

/**
 * Extracts a human-readable error message from ASP.NET Core error responses:
 * - `{ error: "..." }` returned by controllers and CatalogueAccessMiddleware (403, 404, 409);
 * - `{ errors: { Field: ["..."] } }` returned by FluentValidation (400 Bad Request);
 * - `{ detail / title }` returned by GlobalExceptionHandler (500 Internal Server Error).
 */
function extractErrorMessage(data: ApiErrorResponse | null, status: number): string {
    if (data?.error) {
        return data.error;
    }

    if (data?.errors) {
        const validationMessages = Object.entries(data.errors)
            .flatMap(([field, messages]) => messages.map((msg) => `${field}: ${msg}`));

        if (validationMessages.length > 0) {
            return validationMessages.join(' | ');
        }
    }

    if (data?.detail) {
        return data.detail;
    }

    if (data?.title) {
        return data.title;
    }

    return `Request failed with HTTP status ${status}`;
}

export async function request<T>(endpoint: string, init?: RequestInit): Promise<T> {
    if (!API_URL) {
        throw new Error('VITE_API_URL is not configured in the client .env file.');
    }

    const headers = new Headers(init?.headers);
    if (init?.body && !headers.has('Content-Type')) {
        headers.set('Content-Type', 'application/json');
    }

    const response = await fetch(`${API_URL}${endpoint}`, {
        ...init,
        headers,
    });

    if (!response.ok) {
        const errorBody = (await response.json().catch(() => null)) as ApiErrorResponse | null;
        throw new ApiError(response.status, extractErrorMessage(errorBody, response.status));
    }

    if (response.status === 204) {
        return undefined as T;
    }

    return (await response.json()) as Promise<T>;
}