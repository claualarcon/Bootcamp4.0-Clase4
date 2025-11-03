/*
    * Bootcamp 4.0 Resolucion Guia de ejercicios Clase 4
    * Colecciones: Listas, Arreglos, Diccionarios, Pilas y Colas
    * Desarrollado por Claudia Alarcon
    * Fecha: Noviembre 2025 
*/

using System;
using System.Collections.Generic;
using System.Linq;

namespace Clase4_Alarcon
    {
    class Program
    {
        static void Main()
        {
            bool salir =false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("======================================");
                Console.WriteLine("     Guia de Ejercicios - Clase 4     ");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Promedio de 10 examenes");
                Console.WriteLine("2. Mayores y menores de edad");
                Console.WriteLine("3. Nombre con mas y menos letras");
                Console.WriteLine("4. Lista de supermercado");
                Console.WriteLine("5. Matriz 5x5 (I/P)");
                Console.WriteLine("6. Temperaturas mensuales");
                Console.WriteLine("7. Tabla de multiplicar (1 al 9)");
                Console.WriteLine("8. Juego de la X escondidas");
                Console.WriteLine("9. Diccionario de calificaciones");
                Console.WriteLine("10. Simulador de atencion en ventanilla");
                Console.WriteLine("11. Inventario con multiples colecciones");
                Console.WriteLine("0. Salir");
                Console.WriteLine("======================================");
                Console.WriteLine("Selecione una opcion (0-11): ");

                string? opcion = Console.ReadLine();

                Console.Clear();

                switch (opcion)
                {
                    case "1":
                        Ejercicio1();
                        break;
                    case "2":
                        Ejercicio2();
                        break;
                    case "3":
                        Ejercicio3();
                        break;
                    case "4":
                        Ejercicio4();
                        break;
                    case "5":
                        Ejercicio5();
                        break;
                    case "6":
                        Ejercicio6();
                        break;
                    case "7":
                        Ejercicio7();
                        break;
                    case "8":
                        Ejercicio8();
                        break;
                    case "9":
                        Ejercicio9();
                        break;
                    case "10":
                        Ejercicio10();
                        break;
                    case "11":
                        Ejercicio11();
                        break;
                    case "0":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        break;
                }
            }
            Console.WriteLine("\nFin del programa. Presione una tecla para Salir...");
            Console.ReadKey();
        }

        //====================================//
        //    Resolucion de los ejercicios    //
        //====================================//

        static void Ejercicio1()
        {
            Console.WriteLine("Ejercicio 1 - Promedio de exámenes");

            List<double> notas = new List<double>(); //Variable para almacenar las notas

            //Cargamos las notas 
            for (int i = 0; i <= 10; i++)
            {
                Console.Write($"Ingrese la nota del examen {i+1}: ");
                double nota;
                while (!double.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 100)
                {
                    Console.Write("Ingrese una nota válida (0-10): ");
                }
                notas.Add(nota);
            }

            //Mostramos todas las notas
            Console.WriteLine("\nNotas ingresadas:");
            for (int i = 0; i < notas.Count; i++)
            {
                Console.WriteLine($"Examen {i+1}: {notas[i]}");
            }

            //Calculamos el promedio
            double promedio = notas.Average();

            //Mostramos el promedio
            Console.WriteLine($"\nPromedio General: {promedio:F2}");


            Console.ReadKey();
        }

        static void Ejercicio2()
        {
            Console.WriteLine("Ejercicio 2 - Mayores y menores de edad");

            List<int> edades = new List<int>();

            // Cargar las 20 edades se considera hasta 120 como edad valida.
            for (int i = 0; i < 20; i++)
            {
                int edad;
                Console.Write($"Ingrese la edad de la persona {i + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out edad) || edad < 0 || edad > 120)
                {
                    Console.Write("Ingrese una edad válida (0 a 120): ");
                }
                edades.Add(edad);
            }

            // Contar mayores y menores
            int mayores = edades.Count(e => e >= 18);
            int menores = edades.Count(e => e < 18);

            // Mostrar resultados
            Console.WriteLine("\nResultados:");
            Console.WriteLine($"Total de personas: {edades.Count}");
            Console.WriteLine($"Mayores de edad: {mayores}");
            Console.WriteLine($"Menores de edad: {menores}");



            Console.ReadKey();
        }

        static void Ejercicio3()
        {
            Console.WriteLine("Ejercicio 3 - Nombres más largos y más cortos");

            List<string> estudiantes = new List<string>();

            Console.WriteLine("Ingrese los nombres de los estudiantes (mínimo 1, máximo 20).");
            for (int i = 0; i < 20; i++)
            {
                Console.Write($"Nombre del estudiante {i + 1} (o 'fin' para terminar): ");
                string nombre = Console.ReadLine() ?? "";
                if (nombre.ToLower() == "fin") break;
                if (!string.IsNullOrWhiteSpace(nombre))
                    estudiantes.Add(nombre.Trim());
            }

            if (estudiantes.Count == 0)
            {
                Console.WriteLine("No se ingresaron nombres.");
                return;
            }

            // Buscar el nombre con más letras
            string nombreMasLargo = estudiantes.OrderByDescending(n => n.Length).First();
            // Buscar el nombre con menos letras
            string nombreMasCorto = estudiantes.OrderBy(n => n.Length).First();

            Console.WriteLine($"\nNombre con más letras: {nombreMasLargo} ({nombreMasLargo.Length} letras)");
            Console.WriteLine($"Nombre con menos letras: {nombreMasCorto} ({nombreMasCorto.Length} letras)");
            Console.ReadKey();
        }

        static void Ejercicio4()
        {
            Console.WriteLine("Ejercicio 4 - Lista de supermercado");

            // Lista original de supermercado
            List<string> listaSuper = new List<string> { "leche", "pan", "huevos", "queso", "arroz", "fideos" };

            // Lista de elementos que compró pero no estaban
            List<string> compradosExtra = new List<string>();

            Console.WriteLine("Elementos de la lista: " + string.Join(", ", listaSuper));
            Console.WriteLine("Ingrese los productos que va a comprar. Escriba 'fin' para terminar.\n");

            while (true)
            {
                Console.Write("Producto: ");
                string input = (Console.ReadLine() ?? "").Trim().ToLower();

                if (input == "fin") break;
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ingrese un producto válido.");
                    continue;
                }

                if (listaSuper.Contains(input))
                {
                    listaSuper.Remove(input);
                    Console.WriteLine($"'{input}' estaba en la lista y fue comprado.");
                }
                else
                {
                    compradosExtra.Add(input);
                    Console.WriteLine($"'{input}' no estaba en la lista. Se agrega a compras extra.");
                }
            }

            // Mostrar resultados finales
            Console.WriteLine("\n=== Resumen de compras ===");
            Console.WriteLine("Productos que no se compraron de la lista original: " +
                              (listaSuper.Count > 0 ? string.Join(", ", listaSuper) : "Todos comprados"));
            Console.WriteLine("Productos comprados que no estaban en la lista: " +
                              (compradosExtra.Count > 0 ? string.Join(", ", compradosExtra) : "Ninguno"));

            Console.ReadKey();
        }

        static void Ejercicio5()
        {
            Console.WriteLine("Ejercicio 5 - Matriz 5x5 I/P");
            int filas = 5;
            int columnas = 5;

            char[,] matriz = new char[filas, columnas];

            // Llenar la matriz
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    // Suma de índices para determinar par o impar
                    if ((i + j) % 2 == 0)
                        matriz[i, j] = 'P';
                    else
                        matriz[i, j] = 'I';
                }
            }

            // Imprimir la matriz
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write(matriz[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }

        static void Ejercicio6()
        {
            Console.WriteLine("Ejercicio 6 - Temperaturas del mes");
            int filas = 5;  // semanas
            int columnas = 7; // días de la semana
            int[,] temperaturas = new int[filas, columnas];
            Random rnd = new Random();
            string[] diasSemana = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };

            // Llenar matriz con temperaturas aleatorias entre 7 y 38
            int diaMes = 1;
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (diaMes <= 31)
                    {
                        temperaturas[i, j] = rnd.Next(7, 39); // 7 a 38 inclusive
                        diaMes++;
                    }
                    else
                    {
                        temperaturas[i, j] = 0; // días vacíos (mes termina antes del fin de la matriz)
                    }
                }
            }

            // Mostrar la matriz
            Console.WriteLine("Temperaturas (°C) por semana y día:");
            for (int i = 0; i < filas; i++)
            {
                Console.Write($"Semana {i + 1}: ");
                for (int j = 0; j < columnas; j++)
                {
                    if (temperaturas[i, j] != 0)
                        Console.Write($"{temperaturas[i, j],2} ");
                    else
                        Console.Write("   "); // espacio para días fuera del mes
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n=== Análisis semanal ===");

            // Variables para temperatura máxima del mes
            int tempMaxMes = int.MinValue;
            int diaMaxMes = 0;
            int semanaMaxMes = 0;

            diaMes = 1;

            for (int i = 0; i < filas; i++)
            {
                int tempMaxSemana = int.MinValue;
                int tempMinSemana = int.MaxValue;
                int diaMaxSemana = -1;
                int diaMinSemana = -1;
                int sumaSemana = 0;
                int diasCuenta = 0;

                for (int j = 0; j < columnas; j++)
                {
                    int temp = temperaturas[i, j];
                    if (temp == 0) continue; // saltar días fuera del mes

                    sumaSemana += temp;
                    diasCuenta++;

                    if (temp > tempMaxSemana)
                    {
                        tempMaxSemana = temp;
                        diaMaxSemana = j;
                    }

                    if (temp < tempMinSemana)
                    {
                        tempMinSemana = temp;
                        diaMinSemana = j;
                    }

                    // Comparar para máxima del mes
                    if (temp > tempMaxMes)
                    {
                        tempMaxMes = temp;
                        diaMaxMes = j;
                        semanaMaxMes = i;
                    }

                    diaMes++;
                }

                double promedioSemana = diasCuenta > 0 ? (double)sumaSemana / diasCuenta : 0;

                Console.WriteLine($"Semana {i + 1}: Máx={tempMaxSemana}°C ({diasSemana[diaMaxSemana]}), " +
                                  $"Mín={tempMinSemana}°C ({diasSemana[diaMinSemana]}), Promedio={promedioSemana:F2}°C");
            }

            Console.WriteLine($"\nMáxima del mes: {tempMaxMes}°C el {diasSemana[diaMaxMes]}, Semana {semanaMaxMes + 1}");
        
        Console.ReadKey();

        }

        static void Ejercicio7()
        {
            Console.WriteLine("Ejercicio 7 - Tablas del 1 al 9");
            int[,] tabla = new int[10, 10]; // matriz 10x10 (0 al 9)

            // Llenar la primera fila y columna con los números del 0 al 9
            for (int i = 0; i < 10; i++)
            {
                tabla[0, i] = i; // primera fila
                tabla[i, 0] = i; // primera columna
            }

            // Calcular los productos (i * j)
            for (int i = 1; i < 10; i++)
            {
                for (int j = 1; j < 10; j++)
                {
                    tabla[i, j] = i * j;
                }
            }

            // Mostrar la matriz por pantalla
            Console.WriteLine("Matriz de multiplicación del 1 al 9:\n");

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    Console.Write($"{tabla[i, j],4}"); // alineado a 4 espacios
                }
                Console.WriteLine();
            }

            Console.ReadKey();

        }



        static void Ejercicio8()
        {
            Console.WriteLine("Ejercicio 8 - Juego de las X escondidas");
            const int filas = 10;
            const int columnas = 10;
            char[,] matriz = new char[filas, columnas];
            Random random = new Random();

            // Cantidad de X a ocultar (por ejemplo, 10)
            int cantidadX = 10;

            // Inicializar matriz con '*'
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    matriz[i, j] = '*';
                }
            }

            // Esconder las X en lugares aleatorios
            int colocadas = 0;
            while (colocadas < cantidadX)
            {
                int f = random.Next(filas);
                int c = random.Next(columnas);

                if (matriz[f, c] == '*') // evita repetir posiciones
                {
                    matriz[f, c] = 'X';
                    colocadas++;
                }
            }

            // Crear matriz visible (oculta las X al jugador)
            char[,] visible = new char[filas, columnas];
            for (int i = 0; i < filas; i++)
                for (int j = 0; j < columnas; j++)
                    visible[i, j] = '*';

            int aciertos = 0;
            int errores = 0;
            const int maxErrores = 3;

            // Ciclo principal del juego
            while (errores < maxErrores && aciertos < cantidadX)
            {
                Console.WriteLine($"\nIntentos fallidos: {errores}/{maxErrores}");
                Console.WriteLine($"Aciertos: {aciertos}/{cantidadX}");
                MostrarMatriz(visible);

                Console.Write("\nIngrese la fila (0-9): ");
                if (!int.TryParse(Console.ReadLine(), out int fila))
                {
                    Console.WriteLine("Error. Debe ingresar un número.");
                    continue;
                }
                Console.Write("Ingrese la columna (0-9): ");
                if (!int.TryParse(Console.ReadLine(), out int columna))
                {
                    Console.WriteLine("Error. Debe ingresar un número.");
                    continue;
                }

                if (fila < 0 || fila >= filas || columna < 0 || columna >= columnas)
                {
                    Console.WriteLine("Posición fuera de rango. Intente de nuevo.");
                    continue;
                }

                if (matriz[fila, columna] == 'X')
                {
                    Console.WriteLine("¡Acertaste una X!");
                    visible[fila, columna] = 'X';
                    matriz[fila, columna] = '-'; // marcar como encontrada
                    aciertos++;
                }
                else
                {
                    Console.WriteLine("No hay una X en esa posición.");
                    visible[fila, columna] = 'O';
                    errores++;
                }
            }

            // Resultado final
            Console.WriteLine("\n=== Fin del juego ===");
            if (aciertos == cantidadX)
                Console.WriteLine("¡Ganaste! Encontraste todas las X.");
            else
                Console.WriteLine("Perdiste, alcanzaste el máximo de errores.");

            Console.WriteLine("\nMatriz final (mostrando las X reales):");

            MostrarMatrizConX(matriz, visible);
            Console.ReadKey();
        }
        //-------------Metodos Auxiliares del ejercicio 8----------------//
        static void MostrarMatriz(char[,] m)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    Console.Write($"{m[i, j]} ");
                }
                Console.WriteLine();
            }
        }

        static void MostrarMatrizConX(char[,] real, char[,] visible)
        {
            for (int i = 0; i < real.GetLength(0); i++)
            {
                for (int j = 0; j < real.GetLength(1); j++)
                {
                    if (real[i, j] == 'X') Console.Write("X ");
                    else Console.Write($"{visible[i, j]} ");
                }
                Console.WriteLine();
            }
        }

        //-----------------------------------------------------------------//
        static void Ejercicio9()
        {
            Console.WriteLine("Ejercicio 9 - Diccionario de calificaciones");
            Dictionary<string, double> calificaciones = new Dictionary<string, double>();
            string nombre;
            double nota;

            // --- a. Agregar alumnos y sus notas ---
            while (true)
            {
                Console.Write("Ingrese el nombre del alumno (o 'fin' para terminar): ");
                nombre = Console.ReadLine() ?? "";

                if (nombre.ToLower() == "fin")
                    break;

                Console.Write($"Ingrese la nota de {nombre}: ");
                if (!double.TryParse(Console.ReadLine(), out nota))
                {
                    Console.WriteLine("Nota no válida. Intente nuevamente.\n");
                    continue;
                }

                calificaciones[nombre] = nota;
            }

            // Verificar que haya alumnos cargados
            if (calificaciones.Count == 0)
            {
                Console.WriteLine("No se ingresaron calificaciones.");
                return;
            }

            // --- b. Mostrar el promedio general del curso ---
            double promedio = calificaciones.Values.Average();

            // --- c. Indicar el alumno con mejor y peor nota ---
            var mejor = calificaciones.Aggregate((x, y) => x.Value > y.Value ? x : y);
            var peor = calificaciones.Aggregate((x, y) => x.Value < y.Value ? x : y);

            Console.WriteLine("\n=== Resultados ===");
            Console.WriteLine($"Promedio general del curso: {promedio:F2}");
            Console.WriteLine($"Mejor nota: {mejor.Key} con {mejor.Value}");
            Console.WriteLine($"Peor nota: {peor.Key} con {peor.Value}");

            Console.WriteLine("\nListado completo:");
            foreach (var kvp in calificaciones)
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            }
            Console.ReadKey();
        }

        static void Ejercicio10()
        {
            Console.WriteLine("Ejercicio 10 - Simulador de atención en ventanilla");

            Queue<string> clientes = new Queue<string>();
            string nombre;

            // --- a. Encolar nombres de clientes ---
            while (true)
            {
                Console.Write("Ingrese el nombre del cliente (o 'fin' para comenzar la atención): ");
                nombre = Console.ReadLine() ?? "";

                if (nombre.ToLower() == "fin")
                    break;

                clientes.Enqueue(nombre);
                Console.WriteLine($"Cliente '{nombre}' agregado a la fila. Total en cola: {clientes.Count}\n");
            }

            if (clientes.Count == 0)
            {
                Console.WriteLine("No hay clientes en la fila.");
                return;
            }

            // --- b. Atender (desencolar) uno por uno ---
            Console.WriteLine("\n=== Comienza la atención ===\n");

            while (clientes.Count > 0)
            {
                string atendiendo = clientes.Dequeue(); // elimina y devuelve el primero en la cola
                Console.WriteLine($"Atendiendo a: {atendiendo}");
                Console.WriteLine($"Quedan {clientes.Count} cliente(s) en la fila.\n");

                Console.WriteLine("Presione ENTER para atender al siguiente...");
                Console.ReadLine();
            }

            Console.WriteLine("Todos los clientes han sido atendidos.");

            Console.ReadKey();
        }

        static void Ejercicio11()
        {
            Console.WriteLine("Ejercicio 11 - Inventario con múltiples colecciones");

            List<string> productos = new List<string>();
            Dictionary<string, int> stock = new Dictionary<string, int>();
            Stack<string> historial = new Stack<string>();

            int opcion;
            do
            {
                Console.WriteLine("\n--- SISTEMA DE INVENTARIO ---");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Vender producto");
                Console.WriteLine("3. Mostrar inventario");
                Console.WriteLine("4. Mostrar últimas 3 acciones");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción inválida.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        AgregarProducto(productos, stock, historial);
                        break;
                    case 2:
                        VenderProducto(stock, historial);
                        break;
                    case 3:
                        MostrarInventario(stock);
                        break;
                    case 4:
                        MostrarUltimasAcciones(historial);
                        break;
                    case 0:
                        Console.WriteLine("Volviendo al menú principal...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (opcion != 0);
        

         }

        //---------Metodos Auxiliares del ejercicio 11---------//

        // a. Agregar un producto y su cantidad
        static void AgregarProducto(List<string> productos, Dictionary<string, int> stock, Stack<string> historial)
        {
            Console.Write("Ingrese el nombre del producto: ");
            string nombre = Console.ReadLine() ?? "";

            Console.Write("Ingrese la cantidad inicial: ");
            if (int.TryParse(Console.ReadLine(), out int cantidad))
            {
                if (!stock.ContainsKey(nombre))
                {
                    productos.Add(nombre);
                    stock[nombre] = cantidad;
                    historial.Push($"Agregado {cantidad} unidades de {nombre}");
                    Console.WriteLine($"Producto '{nombre}' agregado con {cantidad} unidades.");
                }
                else
                {
                    stock[nombre] += cantidad;
                    historial.Push($"Aumentado stock de {nombre} en {cantidad}");
                    Console.WriteLine($" Stock de '{nombre}' actualizado. Nuevo total: {stock[nombre]}.");
                }
            }
            else
            {
                Console.WriteLine("Cantidad inválida.");
            }
        }

        // b. Vender un producto (restar stock)
        static void VenderProducto(Dictionary<string, int> stock, Stack<string> historial)
        {
            Console.Write("Ingrese el nombre del producto a vender: ");
            string nombre = Console.ReadLine() ?? "";

            if (stock.ContainsKey(nombre))
            {
                Console.Write("Ingrese la cantidad vendida: ");
                if (int.TryParse(Console.ReadLine(), out int cantidad))
                {
                    if (stock[nombre] >= cantidad)
                    {
                        stock[nombre] -= cantidad;
                        historial.Push($"Vendidas {cantidad} unidades de {nombre}");
                        Console.WriteLine($"Venta registrada. Quedan {stock[nombre]} unidades de {nombre}.");
                    }
                    else
                    {
                        Console.WriteLine(" No hay suficiente stock para completar la venta.");
                    }
                }
                else
                {
                    Console.WriteLine("Cantidad inválida.");
                }
            }
            else
            {
                Console.WriteLine(" El producto no existe en el inventario.");
            }
        }

        //c. Mostrar el inventario actual
        static void MostrarInventario(Dictionary<string, int> stock)
        {
            Console.WriteLine("\n--- INVENTARIO ACTUAL ---");
            if (stock.Count == 0)
            {
                Console.WriteLine("No hay productos registrados.");
            }
            else
            {
                foreach (var item in stock)
                {
                    Console.WriteLine($"Producto: {item.Key} | Stock: {item.Value}");
                }
            }
        }

        //d. Mostrar las últimas 3 acciones
        static void MostrarUltimasAcciones(Stack<string> historial)
        {
            Console.WriteLine("\n--- ÚLTIMAS ACCIONES ---");
            if (historial.Count == 0)
            {
                Console.WriteLine("No se han realizado acciones.");
            }
            else
            {
                int i = 0;
                foreach (var accion in historial)
                {
                    Console.WriteLine(accion);
                    i++;
                    if (i == 3) break; // solo las 3 más recientes
                }
            }
        }

    }
}
