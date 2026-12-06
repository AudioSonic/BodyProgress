import { describe, it, expect } from 'vitest';
import { calculateBMI, calculateBodyFatProgress } from './calculations';

describe('calculateBMI', () => {

    it('sollte den korrekten BMI berechnen', () => {

        // Arrange
        const weight = 80;
        const height = 1.80;

        // Act
        const result = calculateBMI(weight, height);

        // Assert
        expect(result).toBeCloseTo(24.69, 2);
    });

    it.each([
        [-80, 1.80],
        [0, 1.80],
        [80, 0],
        [80, -1.80],
        [NaN, 1.80],
        [Infinity, 1.80],
    ])('sollte bei ungültigen Eingaben einen Fehler werfen', (weight, height) => {

        // Arrange
        // weight und height werden durch it.each bereitgestellt.

        // Act & Assert
        expect(() => calculateBMI(weight, height)).toThrow();
    });
});

describe('calculateBodyFat', () => {
    it('sollte den korrekten KFA berechnen', () => {
        // Arrange
        const startKFA = 36;
        const currentKFA = 28;
        const targetKFA = 20;

        // Act
        const result = calculateBodyFatProgress(startKFA, currentKFA, targetKFA);

        // Assert
        expect(result).toBeCloseTo(50);
    })
})