import type { Recipes } from "../types/Recipes";

const API_URL = "https://localhost:7088/api";

export async function getRecipes(): Promise<Recipes[]>{
    const response = await fetch(`${API_URL}/recipes`);

    if(!response.ok){
        throw new Error("Fehler beim Laden der Rezepte");
    }

    return response.json();
}