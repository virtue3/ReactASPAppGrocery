/**
 * Grocery Store Color Palette
 * These constants match the CSS custom properties defined in colors.css
 */
// ideally I would use SCSS or some other post css utility (tailwind?) to sync this with the css files


export const COLORS = {
  // Primary Colors
  PRIMARY: '#8C5A58',
  SECONDARY: '#CFA69A',
  
  // Background Colors
  BACKGROUND: '#91815B',
  SURFACE: '#B78A7B',
  
  // Text Colors
  TEXT_PRIMARY: '#3D2B2B',
  TEXT_LIGHT: '#B49A7F',
  
  // Accent Colors
  ACCENT: '#A46C64',
  BORDER: '#70534F',
} as const;

/**
 * Bootstrap theme color mappings
 */
export const BOOTSTRAP_COLORS = {
  PRIMARY: COLORS.PRIMARY,
  SECONDARY: COLORS.SECONDARY,
  SUCCESS: '#6C8C5A',
  INFO: '#5A8C8C',
  WARNING: '#8C7C5A',
  DANGER: '#8C5A5A',
  LIGHT: COLORS.TEXT_LIGHT,
  DARK: COLORS.TEXT_PRIMARY,
} as const;

/**
 * Color variants with opacity
 */
export const COLOR_VARIANTS = {
  PRIMARY_LIGHT: `${COLORS.PRIMARY}20`, // 20% opacity
  PRIMARY_MEDIUM: `${COLORS.PRIMARY}50`, // 50% opacity
  PRIMARY_DARK: `${COLORS.PRIMARY}80`, // 80% opacity
  
  SECONDARY_LIGHT: `${COLORS.SECONDARY}20`,
  SECONDARY_MEDIUM: `${COLORS.SECONDARY}50`,
  SECONDARY_DARK: `${COLORS.SECONDARY}80`,
  
  ACCENT_LIGHT: `${COLORS.ACCENT}20`,
  ACCENT_MEDIUM: `${COLORS.ACCENT}50`,
  ACCENT_DARK: `${COLORS.ACCENT}80`,
} as const;

/**
 * CSS custom property names for dynamic styling
 */
export const CSS_VARIABLES = {
  PRIMARY: '--color-primary',
  SECONDARY: '--color-secondary',
  BACKGROUND: '--color-background',
  SURFACE: '--color-surface',
  TEXT_PRIMARY: '--color-text-primary',
  TEXT_LIGHT: '--color-text-light',
  ACCENT: '--color-accent',
  BORDER: '--color-border',
} as const;

/**
 * Utility function to get CSS variable value
 */
export const getCSSVariable = (variableName: string): string => {
  return `var(${variableName})`;
};

/**
 * Utility function to create rgba color with opacity
 */
export const withOpacity = (color: string, opacity: number): string => {
  // Remove # if present
  const hex = color.replace('#', '');
  
  // Parse hex to RGB
  const r = parseInt(hex.substr(0, 2), 16);
  const g = parseInt(hex.substr(2, 2), 16);
  const b = parseInt(hex.substr(4, 2), 16);
  
  return `rgba(${r}, ${g}, ${b}, ${opacity})`;
};

export type ColorKey = keyof typeof COLORS;
export type BootstrapColorKey = keyof typeof BOOTSTRAP_COLORS;
export type ColorVariantKey = keyof typeof COLOR_VARIANTS;
