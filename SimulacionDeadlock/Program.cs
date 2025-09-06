using System;
using System.Threading;

class Program
{
  

    static object RecursoA = new object();   // Recurso compartido A
    static object RecursoB = new object();   // Recurso compartido B
    static bool salir = false;               // Controla si el usuario quiere salir

    static void Proceso1()
    {
        // Bloquea primero Recurso A
        lock (RecursoA)
        {
            Console.WriteLine("{0}", "Proceso 1: Bloqueó Recurso A".PadLeft((Console.WindowWidth + "Proceso 1: Bloqueó Recurso A".Length) / 2));
            Thread.Sleep(100); // Simula trabajo mientras mantiene bloqueado A

            // Luego intenta bloquear Recurso B
            // ⚠ Aquí ocurre el deadlock si Proceso2 ya lo tiene bloqueado
            lock (RecursoB)
            {
                Console.WriteLine("{0}", "Proceso 1: Bloqueó Recurso B".PadLeft((Console.WindowWidth + "Proceso 1: Bloqueó Recurso B".Length) / 2));
            }
        }
    }

    static void Proceso2()
    {
        // Bloquea primero Recurso B
        lock (RecursoB)
        {
            Console.WriteLine("{0}", "Proceso 2: Bloqueó Recurso B".PadLeft((Console.WindowWidth + "Proceso 2: Bloqueó Recurso B".Length) / 2));

            // Luego intenta bloquear Recurso A
            // ⚠ Deadlock si Proceso1 ya lo tiene bloqueado
            lock (RecursoA)
            {
                Console.WriteLine("{0}", "Proceso 2: Bloqueó Recurso A".PadLeft((Console.WindowWidth + "Proceso 2: Bloqueó Recurso A".Length) / 2));
            }
        }
    }

    static void Main()
    {
        // Mensaje inicial centrado
        Console.WriteLine("{0}", "Simulación de deadlock iniciada.".PadLeft((Console.WindowWidth + "Simulación de deadlock iniciada.".Length) / 2));
        Console.WriteLine();
        Console.WriteLine("{0}", "Presiona 'S' para salir.".PadLeft((Console.WindowWidth + "Presiona 'S' para salir.".Length) / 2));

        Thread t1 = new Thread(Proceso1);
        Thread t2 = new Thread(Proceso2);

        t1.Start(); // Inicia hilo Proceso1
        t2.Start(); // Inicia hilo Proceso2

        // Hilo que permite salir del programa presionando 'S'
        Thread hiloSalida = new Thread(() =>
        {
            while (!salir)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.S)
                    {
                        salir = true;
                        Console.WriteLine();
                        Console.WriteLine("{0}", "Usuario solicitó salir.".PadLeft((Console.WindowWidth + "Usuario solicitó salir.".Length) / 2));
                    }
                }
                Thread.Sleep(100);
            }
        });
        hiloSalida.Start();

        // Mantiene el programa "colgado" hasta que el usuario salga
        while (!salir)
        {
            Thread.Sleep(200);
        }

        // Mensaje final centrado
        Console.WriteLine();
        Console.WriteLine("{0}", "Programa finalizado por el usuario.".PadLeft((Console.WindowWidth + "Programa finalizado por el usuario.".Length) / 2));

        Environment.Exit(0); // Fuerza salida
    }
}
