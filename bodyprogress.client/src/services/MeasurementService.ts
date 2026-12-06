import type { Measurement } from "../types/Measurement";

const API_URL = "https://localhost:7088/api";

export async function getMeasurements(): Promise<Measurement[]> {
    const response = await fetch(`${API_URL}/measurements`);

    if(!response.ok){
        throw new Error("Fehler beim Laden der Messwerte");
    }

    return response.json();
}