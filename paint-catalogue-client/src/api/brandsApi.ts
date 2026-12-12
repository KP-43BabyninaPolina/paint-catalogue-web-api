import type { BrandCreateDto, BrandOutputDto, PaintOutputDto } from '../types/dto';
import { request } from './httpClient';

const BRANDS_ENDPOINT = '/api/brands';

export const brandsApi = {
    /** GET /api/brands — Retrieves all brands. */
    getAll: (): Promise<BrandOutputDto[]> =>
        request<BrandOutputDto[]>(BRANDS_ENDPOINT),

    /** GET /api/brands/{id} — Retrieves a specific brand by ID. */
    getById: (id: number): Promise<BrandOutputDto> =>
        request<BrandOutputDto>(`${BRANDS_ENDPOINT}/${id}`),

    /** GET /api/brands/{id}/paints — Retrieves all paints associated with a specific brand. */
    getPaintsByBrandId: (brandId: number): Promise<PaintOutputDto[]> =>
        request<PaintOutputDto[]>(`${BRANDS_ENDPOINT}/${brandId}/paints`),

    /** POST /api/brands — Creates a new brand. */
    create: (dto: BrandCreateDto): Promise<BrandOutputDto> =>
        request<BrandOutputDto>(BRANDS_ENDPOINT, {
            method: 'POST',
            body: JSON.stringify(dto),
        }),

    /** PUT /api/brands/{id} — Updates an existing brand. */
    update: (id: number, dto: BrandCreateDto): Promise<BrandOutputDto> =>
        request<BrandOutputDto>(`${BRANDS_ENDPOINT}/${id}`, {
            method: 'PUT',
            body: JSON.stringify(dto),
        }),

    /** DELETE /api/brands/{id} — Deletes a brand by ID (returns 409 Conflict if linked paints exist). */
    deleteById: (id: number): Promise<void> =>
        request<void>(`${BRANDS_ENDPOINT}/${id}`, {
            method: 'DELETE',
        }),

    /** DELETE /api/brands — Deletes all brands (returns 409 Conflict if the paint catalogue is not empty). */
    deleteAll: (): Promise<void> =>
        request<void>(BRANDS_ENDPOINT, {
            method: 'DELETE',
        }),
};