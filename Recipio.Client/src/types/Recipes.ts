export interface Recipes {
    id: number,
    title: string,
    imageUrl: string | null,
    category: number,
    sourceUrl: string  | null,
    instructions: string
}