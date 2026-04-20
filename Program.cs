using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab_2_1;

internal static class Program
{
    private const double IntegralLeft = 0;
    private const double IntegralRight = 10;
    private const double IntegralStep = 0.2;

    private const double Epsilon = 1e-7;
    private const int MaxIterations = 100;

    private const double OdeX0 = 1;
    private const double OdeY0 = 1;
    private const double OdeStep = 0.1;
    private const int OdeSteps = 10;

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        PrintHeader("ЛАБОРАТОРНА РОБОТА 2.1: ДОСЛІДЖЕННЯ МАТЕМАТИЧНИХ АЛГОРИТМІВ");
        Console.WriteLine("Варіант: 8");
        Console.WriteLine("Інтеграл: ∫(6x + 5)dx від 0 до 10, h = 0.2");
        Console.WriteLine("Рівняння: y(x) = (x - 2)^2 - x = 0");
        Console.WriteLine("ОДУ: y' = y^2 / x - y, метод Рунге-Кутта 3-го порядку\n");

        DemonstrateLevel1();
        DemonstrateLevel2();
        DemonstrateLevel3();

        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
        Console.WriteLine("К І Н Е Ц Ь");
        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
    }

    /// <summary>
    /// Демонструє завдання першого рівня.
    /// </summary>
    private static void DemonstrateLevel1()
    {
        PrintSection("ЗАВДАННЯ ПЕРШОГО РІВНЯ");
        Console.WriteLine("Дії: обчислення інтеграла методами прямокутників, трапецій та Сімпсона.\n");

        double exactValue = MathematicalModels.IntegralAntiderivative(IntegralRight)
                          - MathematicalModels.IntegralAntiderivative(IntegralLeft);

        List<(string Method, double Value)> results =
        [
            ("Прямокутників", NumericalIntegrationService.IntegrateRectangles(MathematicalModels.IntegralFunction, IntegralLeft, IntegralRight, IntegralStep)),
            ("Трапецій", NumericalIntegrationService.IntegrateTrapezoid(MathematicalModels.IntegralFunction, IntegralLeft, IntegralRight, IntegralStep)),
            ("Сімпсона", NumericalIntegrationService.IntegrateSimpson(MathematicalModels.IntegralFunction, IntegralLeft, IntegralRight, IntegralStep))
        ];

        Console.WriteLine($"Точне значення інтеграла: {exactValue:F6}\n");
        PrintIntegralTable(results, exactValue);
    }

    /// <summary>
    /// Демонструє завдання другого рівня.
    /// </summary>
    private static void DemonstrateLevel2()
    {
        PrintSection("ЗАВДАННЯ ДРУГОГО РІВНЯ");
        Console.WriteLine("Дії: пошук коренів рівняння методами половинчастого ділення, дотичних і хорд.\n");

        List<RootResult> roots = [];

        // Корінь поблизу x = 1
        roots.Add(RootFindingService.FindByBisection(MathematicalModels.EquationFunction, 0, 2, Epsilon, MaxIterations));
        roots.Add(RootFindingService.FindByNewton(MathematicalModels.EquationFunction, MathematicalModels.EquationDerivative, 0.8, Epsilon, MaxIterations));
        roots.Add(RootFindingService.FindBySecant(MathematicalModels.EquationFunction, 0, 2, Epsilon, MaxIterations));

        // Корінь поблизу x = 4
        roots.Add(RootFindingService.FindByBisection(MathematicalModels.EquationFunction, 3, 5, Epsilon, MaxIterations));
        roots.Add(RootFindingService.FindByNewton(MathematicalModels.EquationFunction, MathematicalModels.EquationDerivative, 4.4, Epsilon, MaxIterations));
        roots.Add(RootFindingService.FindBySecant(MathematicalModels.EquationFunction, 3, 5, Epsilon, MaxIterations));

        PrintRootTable(roots);
    }

    /// <summary>
    /// Демонструє завдання третього рівня.
    /// </summary>
    private static void DemonstrateLevel3()
    {
        PrintSection("ЗАВДАННЯ ТРЕТЬОГО РІВНЯ");
        Console.WriteLine("Дії: чисельний розв'язок ОДУ 1-го порядку методом Рунге-Кутта 3-го порядку.\n");
        Console.WriteLine($"Початкові умови: x0 = {OdeX0}, y0 = {OdeY0}, h = {OdeStep}, кроків = {OdeSteps}.\n");

        List<OdePoint> points = DifferentialEquationSolver.SolveRungeKutta3(
            MathematicalModels.DifferentialEquation,
            OdeX0,
            OdeY0,
            OdeStep,
            OdeSteps);

        PrintOdeTable(points);
    }

    /// <summary>
    /// Друкує таблицю результатів інтегрування.
    /// </summary>
    /// <param name="results">Результати по методах.</param>
    /// <param name="exactValue">Точне значення інтеграла.</param>
    private static void PrintIntegralTable(IReadOnlyCollection<(string Method, double Value)> results, double exactValue)
    {
        Console.WriteLine("╔════════════════════════ РЕЗУЛЬТАТИ ІНТЕГРУВАННЯ ════════════════════════╗");
        Console.WriteLine("║ №  │ Метод            │ Значення інтеграла │ Абсолютна похибка         ║");
        Console.WriteLine("╠════╪══════════════════╪════════════════════╪════════════════════════════╣");

        int index = 1;
        foreach ((string method, double value) in results)
        {
            double error = Math.Abs(value - exactValue);
            Console.WriteLine($"║ {index,2} │ {TrimOrPad(method, 16)} │ {value,18:F8} │ {error,26:E6} ║");
            index++;
        }

        Console.WriteLine("╚════╧══════════════════╧════════════════════╧════════════════════════════╝\n");
    }

    /// <summary>
    /// Друкує таблицю знайдених коренів.
    /// </summary>
    /// <param name="roots">Список результатів пошуку коренів.</param>
    private static void PrintRootTable(IReadOnlyCollection<RootResult> roots)
    {
        Console.WriteLine("╔════════════════════════ РЕЗУЛЬТАТИ ПОШУКУ КОРЕНІВ ════════════════════════╗");
        Console.WriteLine("║ №  │ Метод                │ Корінь x       │ f(x)             │ Ітерації   ║");
        Console.WriteLine("╠════╪══════════════════════╪════════════════╪══════════════════╪════════════╣");

        int index = 1;
        foreach (RootResult result in roots)
        {
            Console.WriteLine(
                $"║ {index,2} │ {TrimOrPad(result.Method, 20)} │ {result.Root,14:F9} │ {result.FunctionValue,16:E6} │ {result.Iterations,10} ║");
            index++;
        }

        Console.WriteLine("╚════╧══════════════════════╧════════════════╧══════════════════╧════════════╝\n");
    }

    /// <summary>
    /// Друкує таблицю розв'язку ОДУ.
    /// </summary>
    /// <param name="points">Точки чисельного розв'язку.</param>
    private static void PrintOdeTable(IReadOnlyCollection<OdePoint> points)
    {
        Console.WriteLine("╔════════════════════════ РОЗВ'ЯЗОК ОДУ (РК3) ════════════════════════╗");
        Console.WriteLine("║ Крок │ x          │ y(x)                                          ║");
        Console.WriteLine("╠══════╪════════════╪════════════════════════════════════════════════╣");

        foreach (OdePoint point in points)
        {
            Console.WriteLine($"║ {point.StepIndex,4} │ {point.X,10:F4} │ {point.Y,46:F10} ║");
        }

        Console.WriteLine("╚══════╧════════════╧════════════════════════════════════════════════╝\n");
    }

    /// <summary>
    /// Обрізає або доповнює рядок до заданої довжини.
    /// </summary>
    /// <param name="value">Вхідний рядок.</param>
    /// <param name="length">Цільова довжина.</param>
    /// <returns>Рядок фіксованої довжини.</returns>
    private static string TrimOrPad(string value, int length)
    {
        if (value.Length == length)
        {
            return value;
        }

        if (value.Length > length)
        {
            return value[..(length - 1)] + "…";
        }

        return value.PadRight(length);
    }

    /// <summary>
    /// Друкує головний заголовок програми.
    /// </summary>
    /// <param name="title">Текст заголовка.</param>
    private static void PrintHeader(string title)
    {
        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
        Console.WriteLine(title);
        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
    }

    /// <summary>
    /// Друкує заголовок секції.
    /// </summary>
    /// <param name="title">Назва секції.</param>
    private static void PrintSection(string title)
    {
        Console.WriteLine("\n╔══════════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine($"║ {title.PadRight(80)} ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════╝");
    }
}