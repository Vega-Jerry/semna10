using System;
using System.Collections.Generic;
using System.Linq;

namespace VacunacionCOVID19
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CAMPAÑA NACIONAL DE VACUNACIÓN COVID-19 ===\n");

            // 1️⃣ Conjunto universal (500 ciudadanos)
            HashSet<string> todos = GenerarCiudadanos(500);

            // 2️⃣ Conjunto Pfizer (75 ciudadanos tomados del conjunto universal)
            HashSet<string> pfizer = SeleccionarVacunados(todos, 75);

            // 3️⃣ Conjunto AstraZeneca (75 ciudadanos tomados del conjunto universal)
            HashSet<string> astraZeneca = SeleccionarVacunados(todos, 75);

            // =============================
            // OPERACIONES DE TEORÍA DE CONJUNTOS
            // =============================

            // A ∪ B (Unión)
            HashSet<string> unionVacunados = new HashSet<string>(pfizer);
            unionVacunados.UnionWith(astraZeneca);

            // A ∩ B (Intersección)
            HashSet<string> ambasDosis = new HashSet<string>(pfizer);
            ambasDosis.IntersectWith(astraZeneca);

            // Solo Pfizer (A - B)
            HashSet<string> soloPfizer = new HashSet<string>(pfizer);
            soloPfizer.ExceptWith(astraZeneca);

            // Solo AstraZeneca (B - A)
            HashSet<string> soloAstra = new HashSet<string>(astraZeneca);
            soloAstra.ExceptWith(pfizer);

            // No vacunados (Universal - Unión)
            HashSet<string> noVacunados = new HashSet<string>(todos);
            noVacunados.ExceptWith(unionVacunados);

            // =============================
            // RESULTADOS
            // =============================

            Console.WriteLine($"Total ciudadanos: {todos.Count}");
            Console.WriteLine($"Vacunados Pfizer: {pfizer.Count}");
            Console.WriteLine($"Vacunados AstraZeneca: {astraZeneca.Count}\n");

            Console.WriteLine("=== RESULTADOS ===\n");

            Console.WriteLine($"1️⃣ No vacunados: {noVacunados.Count}");
            Console.WriteLine($"2️⃣ Ambas dosis: {ambasDosis.Count}");
            Console.WriteLine($"3️⃣ Solo Pfizer: {soloPfizer.Count}");
            Console.WriteLine($"4️⃣ Solo AstraZeneca: {soloAstra.Count}");

            // Verificación matemática
            Console.WriteLine("\n=== VERIFICACIÓN MATEMÁTICA ===");
            Console.WriteLine($"|A ∪ B| = {unionVacunados.Count}");
            Console.WriteLine($"No vacunados + Vacunados = {noVacunados.Count + unionVacunados.Count}");
        }

        // Generar ciudadanos ficticios
        static HashSet<string> GenerarCiudadanos(int cantidad)
        {
            HashSet<string> ciudadanos = new HashSet<string>();

            for (int i = 1; i <= cantidad; i++)
            {
                ciudadanos.Add($"Ciudadano {i}");
            }

            return ciudadanos;
        }

        // Seleccionar ciudadanos aleatorios del conjunto universal
        static HashSet<string> SeleccionarVacunados(HashSet<string> universo, int cantidad)
        {
            Random random = new Random();

            return universo
                .OrderBy(x => random.Next())
                .Take(cantidad)
                .ToHashSet();
        }
    }
}
