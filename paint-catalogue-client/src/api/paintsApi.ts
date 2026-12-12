import type { PaintCreateDto, PaintOutputDto } from '../types/dto';
import { request } from './httpClient';

const PAINTS_ENDPOINT = '/api/paints';

export const paintsApi = {
    /** GET /api/paints — Retrieves all paints. */
    getAll: (): Promise<PaintOutputDto[]> =>
        request<PaintOutputDto[]>(PAINTS_ENDPOINT),

    /** GET /api/paints/{id} — Retrieves a specific paint by ID. */
    getById: (id: number): Promise<PaintOutputDto> =>
        request<PaintOutputDto>(`${PAINTS_ENDPOINT}/${id}`),

    /** POST /api/paints — Creates a new paint. */
    create: (dto: PaintCreateDto): Promise<PaintOutputDto> =>
        request<PaintOutputDto>(PAINTS_ENDPOINT, {
            method: 'POST',
            body: JSON.stringify(dto),
        }),

    /** PUT /api/paints/{id} — Updates an existing paint. */
    update: (id: number, dto: PaintCreateDto): Promise<PaintOutputDto> =>
        request<PaintOutputDto>(`${PAINTS_ENDPOINT}/${id}`, {
            method: 'PUT',
            body: JSON.stringify(dto),
        }),

    /** DELETE /api/paints/{id} — Deletes a paint by ID. */
    deleteById: (id: number): Promise<void> =>
        request<void>(`${PAINTS_ENDPOINT}/${id}`, {
            method: 'DELETE',
        }),

    /** DELETE /api/paints — Deletes all paints. */
    deleteAll: (): Promise<void> =>
        request<void>(PAINTS_ENDPOINT, {
            method: 'DELETE',
        }),
};