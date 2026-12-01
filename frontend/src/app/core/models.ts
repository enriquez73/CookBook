export type CookerFunction =
  | 'WhiteRice' | 'BrownRice' | 'Porridge' | 'Soup' | 'Steam' | 'Cake' | 'KeepWarm' | 'Other';

/** Attrezzatura di cottura gestita dal backend; le ricette la referenziano tramite `slug`. */
export interface CookingAppliance {
  slug: string;
  name: string;
  /** Se true le ricette che la usano devono indicare anche la funzione del cuociriso. */
  requiresCookerFunction: boolean;
}

export interface CookingApplianceRequest {
  name: string;
  slug?: string | null;
  requiresCookerFunction?: boolean;
}

export const COOKER_FUNCTIONS: { value: CookerFunction; label: string }[] = [
  { value: 'WhiteRice', label: 'Riso bianco' },
  { value: 'BrownRice', label: 'Riso integrale' },
  { value: 'Porridge', label: 'Porridge / Congee' },
  { value: 'Soup', label: 'Zuppa' },
  { value: 'Steam', label: 'Vapore (cestello)' },
  { value: 'Cake', label: 'Dolce' },
  { value: 'KeepWarm', label: 'Mantenimento caldo' },
  { value: 'Other', label: 'Altro' },
];

export const functionLabel = (v: CookerFunction | null): string | null =>
  v ? COOKER_FUNCTIONS.find((f) => f.value === v)?.label ?? v : null;

export interface Ingredient { name: string; quantity: string | null; group?: string | null; }

/** Valori nutrizionali per porzione; ogni campo è facoltativo. */
export interface Nutrition {
  caloriesKcal: number | null;
  proteinG: number | null;
  carbohydratesG: number | null;
  sugarsG: number | null;
  fatG: number | null;
  saturatedFatG: number | null;
  fiberG: number | null;
  sodiumMg: number | null;
}

export type NutritionKey = keyof Nutrition;

export const NUTRITION_FIELDS: { key: NutritionKey; label: string; unit: string; sub?: boolean }[] = [
  { key: 'caloriesKcal', label: 'Calorie', unit: 'kcal' },
  { key: 'fatG', label: 'Grassi', unit: 'g' },
  { key: 'saturatedFatG', label: 'di cui saturi', unit: 'g', sub: true },
  { key: 'carbohydratesG', label: 'Carboidrati', unit: 'g' },
  { key: 'sugarsG', label: 'di cui zuccheri', unit: 'g', sub: true },
  { key: 'fiberG', label: 'Fibre', unit: 'g' },
  { key: 'proteinG', label: 'Proteine', unit: 'g' },
  { key: 'sodiumMg', label: 'Sodio', unit: 'mg' },
];

export const emptyNutrition = (): Nutrition => ({
  caloriesKcal: null, proteinG: null, carbohydratesG: null, sugarsG: null,
  fatG: null, saturatedFatG: null, fiberG: null, sodiumMg: null,
});

export interface Media {
  id: string;
  kind: 'Photo' | 'VideoFile' | 'VideoUrl';
  url: string;
  caption: string | null;
}

export interface RecipeStep {
  id: string;
  text: string;
  imageUrl: string | null;
}

export interface RecipeSummary {
  id: string;
  title: string;
  description: string | null;
  servings: number;
  cookingTimeMinutes: number;
  cookerFunction: CookerFunction | null;
  /** Slug delle attrezzature usate. */
  cookingAppliances: string[];
  usesSteamer: boolean;
  tags: string[];
  coverUrl: string | null;
  hasVideo: boolean;
}

export interface RecipeDetail {
  id: string;
  title: string;
  description: string | null;
  servings: number;
  riceCups: number;
  cookingTimeMinutes: number;
  cookerFunction: CookerFunction | null;
  /** Slug delle attrezzature usate. */
  cookingAppliances: string[];
  usesSteamer: boolean;
  ingredients: Ingredient[];
  steps: string[];
  stepDetails: RecipeStep[];
  tags: string[];
  media: Media[];
  createdAt: string;
  updatedAt: string;
  nutrition: Nutrition | null;
}

export interface RecipeRequest {
  title: string;
  description: string | null;
  servings: number;
  riceCups: number;
  cookingTimeMinutes: number;
  cookerFunction: CookerFunction | null;
  cookingAppliances: string[];
  usesSteamer: boolean;
  ingredients: Ingredient[];
  steps: string[];
  stepIds: (string | null)[];
  tags: string[];
  nutrition: Nutrition | null;
}

export interface RecipeFilter {
  search?: string;
  /** Slug dell'attrezzatura. */
  cookingAppliance?: string;
  cookerFunction?: string;
  tag?: string;
  maxMinutes?: number | null;
  servings?: number | null;
}
