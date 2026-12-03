import { describe, it, expect } from 'vitest';
import { calculateBMI } from './calculations';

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