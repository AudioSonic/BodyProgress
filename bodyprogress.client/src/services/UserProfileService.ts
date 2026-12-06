import type { UserProfile } from "../types/UserProfile";

const API_URL = "https://localhost:7088/api";

export async function getUserProfiles(): Promise<UserProfile[]> {
    const response = await fetch(`${API_URL}/UserProfiles`);

    if(!response.ok){
        throw new Error("Fehler beim Laden der Benutzerprofile");
    }

    return response.json();
}