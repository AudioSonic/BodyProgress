export interface Measurement {
    id: number;
    date: string;
    weight: number;
    bodyFat: number;
    waist: number | null;
    chest: number | null;
    biceps: number | null;
    hips: number | null;
    thigh: number | null;
    calf: number | null;
}