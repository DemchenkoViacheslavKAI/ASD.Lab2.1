using System;

namespace Lab_2_1;

/// <summary>
/// Містить математичні функції відповідно до варіанта 8.
/// </summary>
public static class MathematicalModels
{
    /// <summary>
    /// Підінтегральна функція для рівня 1: f(x) = 6x + 5.
    /// </summary>
    /// <param name="x">Аргумент.</param>
    /// <returns>Значення функції.</returns>
    public static double IntegralFunction(double x)
    {
        return 6 * x + 5;
    }

    /// <summary>
    /// Точне значення первісної F(x) для f(x) = 6x + 5.
    /// </summary>
    /// <param name="x">Аргумент.</param>
    /// <returns>Значення первісної.</returns>
    public static double IntegralAntiderivative(double x)
    {
        return 3 * x * x + 5 * x;
    }

    /// <summary>
    /// Функція рівняння для рівня 2: y(x) = (x - 2)^2 - x.
    /// </summary>
    /// <param name="x">Аргумент.</param>
    /// <returns>Значення функції.</returns>
    public static double EquationFunction(double x)
    {
        return Math.Pow(x - 2, 2) - x;
    }

    /// <summary>
    /// Похідна функції для методу дотичних.
    /// </summary>
    /// <param name="x">Аргумент.</param>
    /// <returns>Значення похідної.</returns>
    public static double EquationDerivative(double x)
    {
        return 2 * x - 5;
    }

    /// <summary>
    /// Права частина диференціального рівняння для рівня 3: y' = y^2/x - y.
    /// </summary>
    /// <param name="x">Поточне x.</param>
    /// <param name="y">Поточне y.</param>
    /// <returns>Похідна y' в точці (x, y).</returns>
    public static double DifferentialEquation(double x, double y)
    {
        if (Math.Abs(x) < 1e-12)
        {
            throw new ArgumentOutOfRangeException(nameof(x), "Для рівняння y' = y^2/x - y значення x не може дорівнювати 0.");
        }

        return y * y / x - y;
    }
}