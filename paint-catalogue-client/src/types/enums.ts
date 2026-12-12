/** Paint type (corresponds to C# enum PaintType). */
export const PaintType = {
    Watercolor: 'Watercolor',
    Gouache: 'Gouache',
    Acrylic: 'Acrylic',
    Oil: 'Oil',
} as const;

export type PaintType = (typeof PaintType)[keyof typeof PaintType];

/** Paint transparency level (corresponds to C# enum Transparency). */
export const Transparency = {
    Opaque: 'Opaque',
    SemiTransparent: 'SemiTransparent',
    Transparent: 'Transparent',
} as const;

export type Transparency = (typeof Transparency)[keyof typeof Transparency];

export const PAINT_TYPES: readonly PaintType[] = [
    PaintType.Watercolor,
    PaintType.Gouache,
    PaintType.Acrylic,
    PaintType.Oil,
];

export const TRANSPARENCIES: readonly Transparency[] = [
    Transparency.Opaque,
    Transparency.SemiTransparent,
    Transparency.Transparent,
];