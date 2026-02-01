using System;
using System.Collections.Generic;

namespace PracticaEstructuraDatos
{
    // Clase que representa a una persona en la fila
    public class Visitante
    {
        public string Nombre { get; set; }
        public int Ticket { get; set; }

        public Visitante(string nombre, int ticket)
        {
            Nombre = nombre;
            Ticket = ticket;
        }
    }

    class Programa
    {
        static void Main(string[] args)
        {
            // Uso de la estructura de datos Queue (Cola) - FIFO
            Queue<Visitante> filaAtraccion = new Queue<Visitante>();
            int capacidadMaxima = 30; // Según requerimiento de la guía 

            Console.WriteLine("--- Registro de Visitantes: Atracción Parque ---");

            // Simulación de ingreso (Encolar)
            for (int i = 1; i <= capacidadMaxima; i++)
            {
                filaAtraccion.Enqueue(new Visitante($"Visitante {i}", i));
            }

            [cite_start]// Reportería: Visualizar elementos 
            Console.WriteLine($"\nTotal de personas en cola: {filaAtraccion.Count}");
            
            Console.WriteLine("\n--- Orden de ingreso a la atracción ---");
            // Simulación de salida (Desencolar en orden FIFO)
            while (filaAtraccion.Count > 0)
            {
                Visitante proximo = filaAtraccion.Dequeue();
                Console.WriteLine($"Ingresando: {proximo.Nombre} | Ticket: {proximo.Ticket}");
            }

            Console.WriteLine("\nTodos los asientos han sido ocupados.");
            Console.ReadKey();
        }
    }
}