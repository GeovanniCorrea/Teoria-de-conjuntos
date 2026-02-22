using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // ===============================
        // UNIVERSO: 500 ciudadanos
        // ===============================
        HashSet<string> ciudadanos = new HashSet<string>();

        for (int i = 1; i <= 500; i++)
        {
            ciudadanos.Add("Ciudadano " + i);
        }

        // ===============================
        // Conjunto Pfizer (75 ciudadanos)
        // ===============================
        HashSet<string> pfizer = new HashSet<string>();

        for (int i = 1; i <= 75; i++)
        {
            pfizer.Add("Ciudadano " + i);
        }

        // ===============================
        // Conjunto AstraZeneca (75 ciudadanos)
        // 23 coinciden con Pfizer
        // ===============================
        HashSet<string> astraZeneca = new HashSet<string>();

        // 23 ciudadanos con ambas dosis (del 53 al 75)
        for (int i = 53; i <= 75; i++)
        {
            astraZeneca.Add("Ciudadano " + i);
        }

        // Completamos hasta tener 75 en total
        for (int i = 76; i <= 127; i++)
        {
            astraZeneca.Add("Ciudadano " + i);
        }

        // ===============================
        // OPERACIONES DE TEORÍA DE CONJUNTOS
        // ===============================

        // Unión: P ∪ A
        HashSet<string> vacunados = new HashSet<string>(pfizer);
        vacunados.UnionWith(astraZeneca);

        // No vacunados: U - (P ∪ A)
        HashSet<string> noVacunados = new HashSet<string>(ciudadanos);
        noVacunados.ExceptWith(vacunados);

        // Ambas dosis: P ∩ A
        HashSet<string> ambasDosis = new HashSet<string>(pfizer);
        ambasDosis.IntersectWith(astraZeneca);

        // Solo Pfizer: P - A
        HashSet<string> soloPfizer = new HashSet<string>(pfizer);
        soloPfizer.ExceptWith(astraZeneca);

        // Solo AstraZeneca: A - P
        HashSet<string> soloAstraZeneca = new HashSet<string>(astraZeneca);
        soloAstraZeneca.ExceptWith(pfizer);

        // ===============================
        // RESULTADOS
        // ===============================

        Console.WriteLine("=========================================");
        Console.WriteLine("REPORTE DE CAMPAÑA DE VACUNACIÓN COVID-19");
        Console.WriteLine("=========================================\n");

        Console.WriteLine("Total ciudadanos: " + ciudadanos.Count);
        Console.WriteLine("Vacunados con Pfizer: " + pfizer.Count);
        Console.WriteLine("Vacunados con AstraZeneca: " + astraZeneca.Count);
        Console.WriteLine("Con ambas dosis: " + ambasDosis.Count);
        Console.WriteLine("Solo Pfizer: " + soloPfizer.Count);
        Console.WriteLine("Solo AstraZeneca: " + soloAstraZeneca.Count);
        Console.WriteLine("No vacunados: " + noVacunados.Count);
    }
}

