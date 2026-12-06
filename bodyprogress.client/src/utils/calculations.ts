export function calculateBMI(weight: number, height: number): number {
    
    if (!Number.isFinite(weight) || weight <= 0){
        throw new Error("Das Gewicht muss in einem positiven Bereich liegen und endlich sein.");
    }

    if (!Number.isFinite(height) || height <= 0){
        throw new Error("Die Größe muss in einem positiven Bereich liegen und endlich sein.");
    }

    return weight / (height * height);
}

export function calculateBodyFatProgress(
    start: number,
    current: number,
    target: number
): number {
    if (start <= target) {
        throw new Error("Startwert muss größer als Zielwert sein.");
    }

    const progress = ((start - current) / (start - target)) * 100;

    return Math.min(100, Math.max(0, progress));
}