using System;
using System.Collections.Generic;

namespace Lab_2_1;

/// <summary>
/// Містить методи чисельного інтегрування.
/// </summary>
public static class NumericalIntegrationService
{
    /// <summary>
    /// Обчислює інтеграл методом середніх прямокутників.
    /// </summary>
    /// <param name="function">Підінтегральна функція.</param>
    /// <param name="left">Ліва межа інтегрування.</param>
    /// <param name="right">Права межа інтегрування.</param>
    /// <param name="step">Крок інтегрування.</param>
    /// <returns>Наближене значення інтеграла.</returns>
    public static double IntegrateRectangles(Func<double, double> function, double left, double right, double step)
    {
        ArgumentNullException.ThrowIfNull(function);

        int intervals = GetIntervalCount(left, right, step);
        double result = 0;

        for (int index = 0; index < intervals; index++)
        {
            double xLeft = left + index * step;
            double midpoint = xLeft + step / 2;
            result += function(midpoint) * step;
        }

        return result;
    }

    /// <summary>
    /// Обчислює інтеграл методом трапецій.
    /// </summary>
    /// <param name="function">Підінтегральна функція.</param>
    /// <param name="left">Ліва межа інтегрування.</param>
    /// <param name="right">Права межа інтегрування.</param>
    /// <param name="step">Крок інтегрування.</param>
    /// <returns>Наближене значення інтеграла.</returns>
    public static double IntegrateTrapezoid(Func<double, double> function, double left, double right, double step)
    {
        ArgumentNullException.ThrowIfNull(function);

        int intervals = GetIntervalCount(left, right, step);
        double sum = (function(left) + function(right)) / 2;

        for (int index = 1; index < intervals; index++)
        {
            double x = left + index * step;
            sum += function(x);
        }

        return sum * step;
    }

    /// <summary>
    /// Обчислює інтеграл методом Сімпсона.
    /// </summary>
    /// <param name="function">Підінтегральна функція.</param>
    /// <param name="left">Ліва межа інтегрування.</param>
    /// <param name="right">Права межа інтегрування.</param>
    /// <param name="step">Крок інтегрування.</param>
    /// <returns>Наближене значення інтеграла.</returns>
    public static double IntegrateSimpson(Func<double, double> function, double left, double right, double step)
    {
        ArgumentNullException.ThrowIfNull(function);

        int intervals = GetIntervalCount(left, right, step);
        if (intervals % 2 != 0)
        {
            throw new ArgumentException("Для методу Сімпсона кількість інтервалів має бути парною.", nameof(step));
        }

        double sum = function(left) + function(right);

        for (int index = 1; index < intervals; index++)
        {
            double x = left + index * step;
            sum += index % 2 == 0
                ? 2 * function(x)
                : 4 * function(x);
        }

        return sum * step / 3;
    }

    private static int GetIntervalCount(double left, double right, double step)
    {
        if (step <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(step), "Крок має бути додатним.");
        }

        if (right <= left)
        {
            throw new ArgumentOutOfRangeException(nameof(right), "Права межа має бути більшою за ліву.");
        }

        double countDouble = (right - left) / step;
        int intervals = (int)Math.Round(countDouble, MidpointRounding.AwayFromZero);

        if (Math.Abs(intervals * step - (right - left)) > 1e-9)
        {
            throw new ArgumentException("Крок інтегрування повинен ділити інтервал без залишку.", nameof(step));
        }

        return intervals;
    }
}

/// <summary>
/// Результат пошуку кореня алгебричного рівняння.
/// </summary>
/// <param name="Method">Назва методу.</param>
/// <param name="Root">Наближене значення кореня.</param>
/// <param name="FunctionValue">Значення f(root).</param>
/// <param name="Iterations">Кількість ітерацій.</param>
public sealed record RootResult(string Method, double Root, double FunctionValue, int Iterations);

/// <summary>
/// Містить методи чисельного знаходження коренів рівняння.
/// </summary>
public static class RootFindingService
{
    /// <summary>
    /// Знаходить корінь методом половинчастого ділення.
    /// </summary>
    /// <param name="function">Функція f(x).</param>
    /// <param name="left">Ліва межа інтервалу.</param>
    /// <param name="right">Права межа інтервалу.</param>
    /// <param name="epsilon">Допустима похибка.</param>
    /// <param name="maxIterations">Максимальна кількість ітерацій.</param>
    /// <returns>Результат пошуку кореня.</returns>
    public static RootResult FindByBisection(
        Func<double, double> function,
        double left,
        double right,
        double epsilon,
        int maxIterations)
    {
        ArgumentNullException.ThrowIfNull(function);
        ValidateCommonParameters(epsilon, maxIterations);

        double fLeft = function(left);
        double fRight = function(right);

        if (fLeft * fRight > 0)
        {
            throw new ArgumentException("На кінцях інтервалу функція має різні знаки.");
        }

        for (int iteration = 1; iteration <= maxIterations; iteration++)
        {
            double midpoint = (left + right) / 2;
            double fMid = function(midpoint);

            if (Math.Abs(fMid) < epsilon || (right - left) / 2 < epsilon)
            {
                return new RootResult("Половинчастого ділення", midpoint, fMid, iteration);
            }

            if (fLeft * fMid <= 0)
            {
                right = midpoint;
                fRight = fMid;
            }
            else
            {
                left = midpoint;
                fLeft = fMid;
            }
        }

        throw new InvalidOperationException("Метод половинчастого ділення не збігся за задану кількість ітерацій.");
    }

    /// <summary>
    /// Знаходить корінь методом дотичних (Ньютона).
    /// </summary>
    /// <param name="function">Функція f(x).</param>
    /// <param name="derivative">Похідна f'(x).</param>
    /// <param name="initialGuess">Початкове наближення.</param>
    /// <param name="epsilon">Допустима похибка.</param>
    /// <param name="maxIterations">Максимальна кількість ітерацій.</param>
    /// <returns>Результат пошуку кореня.</returns>
    public static RootResult FindByNewton(
        Func<double, double> function,
        Func<double, double> derivative,
        double initialGuess,
        double epsilon,
        int maxIterations)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentNullException.ThrowIfNull(derivative);
        ValidateCommonParameters(epsilon, maxIterations);

        double current = initialGuess;

        for (int iteration = 1; iteration <= maxIterations; iteration++)
        {
            double fCurrent = function(current);
            if (Math.Abs(fCurrent) < epsilon)
            {
                return new RootResult("Дотичних (Ньютона)", current, fCurrent, iteration);
            }

            double dCurrent = derivative(current);
            if (Math.Abs(dCurrent) < 1e-12)
            {
                throw new InvalidOperationException("Похідна надто близька до нуля в методі Ньютона.");
            }

            double next = current - fCurrent / dCurrent;
            if (Math.Abs(next - current) < epsilon)
            {
                double fNext = function(next);
                return new RootResult("Дотичних (Ньютона)", next, fNext, iteration);
            }

            current = next;
        }

        throw new InvalidOperationException("Метод Ньютона не збігся за задану кількість ітерацій.");
    }

    /// <summary>
    /// Знаходить корінь методом хорд.
    /// </summary>
    /// <param name="function">Функція f(x).</param>
    /// <param name="x0">Перше початкове наближення.</param>
    /// <param name="x1">Друге початкове наближення.</param>
    /// <param name="epsilon">Допустима похибка.</param>
    /// <param name="maxIterations">Максимальна кількість ітерацій.</param>
    /// <returns>Результат пошуку кореня.</returns>
    public static RootResult FindBySecant(
        Func<double, double> function,
        double x0,
        double x1,
        double epsilon,
        int maxIterations)
    {
        ArgumentNullException.ThrowIfNull(function);
        ValidateCommonParameters(epsilon, maxIterations);

        double previous = x0;
        double current = x1;

        for (int iteration = 1; iteration <= maxIterations; iteration++)
        {
            double fPrevious = function(previous);
            double fCurrent = function(current);

            if (Math.Abs(fCurrent) < epsilon)
            {
                return new RootResult("Хорд", current, fCurrent, iteration);
            }

            double denominator = fCurrent - fPrevious;
            if (Math.Abs(denominator) < 1e-12)
            {
                throw new InvalidOperationException("Нульовий знаменник у методі хорд.");
            }

            double next = current - fCurrent * (current - previous) / denominator;
            if (Math.Abs(next - current) < epsilon)
            {
                double fNext = function(next);
                return new RootResult("Хорд", next, fNext, iteration);
            }

            previous = current;
            current = next;
        }

        throw new InvalidOperationException("Метод хорд не збігся за задану кількість ітерацій.");
    }

    private static void ValidateCommonParameters(double epsilon, int maxIterations)
    {
        if (epsilon <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(epsilon), "Похибка має бути додатною.");
        }

        if (maxIterations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxIterations), "Кількість ітерацій має бути додатною.");
        }
    }
}

/// <summary>
/// Точка чисельного розв'язку диференціального рівняння.
/// </summary>
/// <param name="StepIndex">Номер кроку.</param>
/// <param name="X">Значення аргументу x.</param>
/// <param name="Y">Наближене значення y(x).</param>
public sealed record OdePoint(int StepIndex, double X, double Y);

/// <summary>
/// Містить метод чисельного розв'язання ОДУ першого порядку.
/// </summary>
public static class DifferentialEquationSolver
{
    /// <summary>
    /// Розв'язує ОДУ методом Рунге-Кутта третього порядку.
    /// </summary>
    /// <param name="derivative">Права частина рівняння y' = f(x, y).</param>
    /// <param name="x0">Початкове значення x.</param>
    /// <param name="y0">Початкове значення y.</param>
    /// <param name="step">Крок інтегрування.</param>
    /// <param name="steps">Кількість кроків.</param>
    /// <returns>Послідовність точок наближеного розв'язку.</returns>
    public static List<OdePoint> SolveRungeKutta3(
        Func<double, double, double> derivative,
        double x0,
        double y0,
        double step,
        int steps)
    {
        ArgumentNullException.ThrowIfNull(derivative);

        if (step <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(step), "Крок має бути додатним.");
        }

        if (steps <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(steps), "Кількість кроків має бути додатною.");
        }

        List<OdePoint> points = [new OdePoint(0, x0, y0)];

        double x = x0;
        double y = y0;

        for (int index = 1; index <= steps; index++)
        {
            double k1 = derivative(x, y);
            double k2 = derivative(x + step / 2, y + step * k1 / 2);
            double k3 = derivative(x + step, y - step * k1 + 2 * step * k2);

            y += step * (k1 + 4 * k2 + k3) / 6;
            x += step;

            points.Add(new OdePoint(index, x, y));
        }

        return points;
    }
}