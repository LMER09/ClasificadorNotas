using System;

class ClasificadorNotas
{
    static void Main()
    {
        Console.Write("Ingresa tu nota (0-100): ");
        double nota = double.Parse(Console.ReadLine());

        // ── 1. if SIMPLE: solo actúa si hay algo que reportar ──
        if (nota < 0 || nota > 100)
        {
            Console.WriteLine("Nota fuera de rango.");
            return;
        }

        // ── 2. if-else if-else: clasificación completa ──
        string calificacion;

        if (nota >= 90) calificacion = "A — Excelente";
        else if (nota >= 80) calificacion = "B — Muy Bueno";
        else if (nota >= 70) calificacion = "C — Bueno";
        else if (nota >= 60) calificacion = "D — Suficiente";
        else calificacion = "F — Reprobado";

        Console.WriteLine($"Calificación: {calificacion}");

        // ── 3. Operador ternario: versión compacta para una decisión ──
        string estado = nota >= 70
            ? "APROBADO"
            : "REPROBADO";

        Console.WriteLine($"Estado    : {estado}");

        // ── 4. Condición compuesta: beca ──
        if (nota >= 90 && nota <= 100)
            Console.WriteLine("¡Candidato a beca de excelencia!");
    }
}