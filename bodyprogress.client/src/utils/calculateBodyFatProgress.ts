export function calculateProgress(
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