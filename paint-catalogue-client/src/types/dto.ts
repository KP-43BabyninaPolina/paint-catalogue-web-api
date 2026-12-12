import type { PaintType, Transparency } from './enums';

// ---------- errors ----------

/**
 * Response format for errors from ASP.NET Core API:
 * - `{ error }` returned from controllers/middleware due to 403, 404, 409;
 * - `{ title, status, errors }` returned automatically due to 400 (FluentValidation) and 500 (ProblemDetails).
 */
export interface ApiErrorResponse {
    error?: string;
    title?: string;
    detail?: string;
    status?: number;
    errors?: Record<string, string[]>;
}

// ---------- brands ----------

/** Model for creating (POST /api/brands) and updating (PUT /api/brands/{id}) Brand. */
export interface BrandCreateDto {
    name: string;
    country: string;
    description?: string | null;
}

/** Full output model of Brand (GET /api/brands, GET /api/brands/{id}). */
export interface BrandOutputDto {
    id: number;
    name: string;
    country: string;
    description: string | null;
}

/** Shortened Brand model for nesting in PaintOutputDto. */
export interface BrandShortOutputDto {
    id: number;
    name: string;
}

// ---------- paints ----------

/** Model for creating (POST /api/paints) and updating (PUT /api/paints/{id}) paints. */
export interface PaintCreateDto {
    /** Exactly 3 digits (e.g. "715"), unique per brand. */
    colorCode: string;
    colorName: string;
    type: PaintType;
    /** Price in UAH (> 0). */
    price: number;
    /** Volume in ml (> 0). */
    volume: number;
    /** Lightfastness level from 1 to 5. */
    lightfastness: number;
    transparency: Transparency;
    brandId: number;
}

/** Full output model for Paint with composed full title and shortened Brand. */
export interface PaintOutputDto {
    id: number;
    brand: BrandShortOutputDto;
    colorCode: string;
    colorName: string;
    type: PaintType;
    price: number;
    volume: number;
    lightfastness: number;
    transparency: Transparency;
    /** Auto generated on server (e.g. "Rosa Watercolor, Ultramarine, 10ml tube"). */
    fullTitle: string;
}