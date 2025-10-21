using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.SqlClient;

namespace ProductClassifier
{
    class Program
    {
        // CONFIGURACIÓN
        static string connectionString = "Server=DESKTOP-7AO57SE\\SQLEXPRESS;Database=PortafolioDB;Integrated Security=true;TrustServerCertificate=true;";
        static string logFilePath = @"C:\proyectos\clasificacion_log.txt";

        // Contadores
        static int productosClasificados = 0;
        static int productosYaClasificados = 0;
        static int productosConError = 0;

        static void Main(string[] args)
        {
            IniciarLog();

            Console.WriteLine("╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║  CLASIFICADOR AUTOMÁTICO DE PRODUCTOS v1.0       ║");
            Console.WriteLine("║  Genera identificadores únicos por categoría     ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝\n");

            EscribirLog("=== INICIO DE CLASIFICACIÓN ===");
            EscribirLog($"Fecha y hora: {DateTime.Now}");

            bool continuar = true;

            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        PrevisualizarClasificacion();
                        break;
                    case "2":
                        AplicarClasificacion();
                        break;
                    case "3":
                        RevertirClasificacion();
                        break;
                    case "4":
                        MostrarEstadisticas();
                        break;
                    case "5":
                        continuar = false;
                        Console.WriteLine("\n👋 ¡Hasta pronto!");
                        EscribirLog("=== FIN DE CLASIFICACIÓN ===\n");
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n❌ Opción no válida. Intenta de nuevo.\n");
                        Console.ResetColor();
                        break;
                }

                if (continuar && opcion != "5")
                {
                    Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void MostrarMenu()
        {
            Console.WriteLine("\n┌─────────────────────────────────────────────┐");
            Console.WriteLine("│              MENÚ PRINCIPAL                 │");
            Console.WriteLine("├─────────────────────────────────────────────┤");
            Console.WriteLine("│  1. 👁  Previsualizar clasificación         │");
            Console.WriteLine("│  2. ✓  Aplicar clasificación                │");
            Console.WriteLine("│  3. ↺  Revertir clasificación               │");
            Console.WriteLine("│  4. 📊 Ver estadísticas                     │");
            Console.WriteLine("│  5. 🚪 Salir                                │");
            Console.WriteLine("└─────────────────────────────────────────────┘");
            Console.Write("\nSelecciona una opción: ");
        }

        static void PrevisualizarClasificacion()
        {
            Console.WriteLine("\n╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║           PREVISUALIZACIÓN DE CAMBIOS            ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝\n");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Obtener productos sin clasificar
                    string query = @"SELECT Id, Codigo, Nombre, Categoria, Identificador 
                                   FROM Productos 
                                   WHERE Identificador IS NULL OR Identificador = ''
                                   ORDER BY Categoria, Codigo";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            var productosPorCategoria = new Dictionary<string, List<Producto>>();

                            while (reader.Read())
                            {
                                var producto = new Producto
                                {
                                    Id = reader.GetInt32(0),
                                    Codigo = reader.GetString(1),
                                    Nombre = reader.GetString(2),
                                    Categoria = reader.IsDBNull(3) ? "Sin Categoría" : reader.GetString(3)
                                };

                                if (!productosPorCategoria.ContainsKey(producto.Categoria))
                                {
                                    productosPorCategoria[producto.Categoria] = new List<Producto>();
                                }

                                productosPorCategoria[producto.Categoria].Add(producto);
                            }

                            if (productosPorCategoria.Count == 0)
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("⚠ No hay productos sin clasificar.");
                                Console.ResetColor();
                                return;
                            }

                            Console.WriteLine($"📦 Total de productos a clasificar: {ContarProductos(productosPorCategoria)}\n");

                            foreach (var categoria in productosPorCategoria)
                            {
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.WriteLine($"\n═══ {categoria.Key} ═══");
                                Console.ResetColor();

                                int contador = 1;
                                foreach (var producto in categoria.Value)
                                {
                                    string prefijo = GenerarPrefijo(producto.Categoria);
                                    string identificador = $"{prefijo}-{contador:D3}";

                                    Console.ForegroundColor = ConsoleColor.White;
                                    Console.Write($"  {producto.Codigo} - {producto.Nombre}");
                                    Console.ForegroundColor = ConsoleColor.Green;
                                    Console.WriteLine($" → [{identificador}]");
                                    Console.ResetColor();

                                    contador++;
                                }
                            }

                            Console.WriteLine("\n" + new string('─', 50));
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("ℹ Esta es solo una vista previa. No se han realizado cambios.");
                            Console.ResetColor();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n❌ ERROR: {ex.Message}");
                Console.ResetColor();
                EscribirLog($"ERROR en previsualización: {ex.Message}");
            }
        }

        static void AplicarClasificacion()
        {
            Console.WriteLine("\n╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║          APLICAR CLASIFICACIÓN                    ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝\n");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("⚠ ¿Estás seguro de aplicar la clasificación? (S/N): ");
            Console.ResetColor();
            string confirmacion = Console.ReadLine()?.ToUpper();

            if (confirmacion != "S")
            {
                Console.WriteLine("\n❌ Operación cancelada.");
                return;
            }

            productosClasificados = 0;
            productosYaClasificados = 0;
            productosConError = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Obtener productos sin clasificar agrupados por categoría
                    string queryProductos = @"SELECT Id, Codigo, Nombre, Categoria 
                                            FROM Productos 
                                            WHERE Identificador IS NULL OR Identificador = ''
                                            ORDER BY Categoria, Codigo";

                    var productosPorCategoria = new Dictionary<string, List<Producto>>();

                    using (SqlCommand command = new SqlCommand(queryProductos, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var producto = new Producto
                                {
                                    Id = reader.GetInt32(0),
                                    Codigo = reader.GetString(1),
                                    Nombre = reader.GetString(2),
                                    Categoria = reader.IsDBNull(3) ? "Sin Categoría" : reader.GetString(3)
                                };

                                if (!productosPorCategoria.ContainsKey(producto.Categoria))
                                {
                                    productosPorCategoria[producto.Categoria] = new List<Producto>();
                                }

                                productosPorCategoria[producto.Categoria].Add(producto);
                            }
                        }
                    }

                    if (productosPorCategoria.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n⚠ No hay productos sin clasificar.");
                        Console.ResetColor();
                        return;
                    }

                    Console.WriteLine($"\n📦 Clasificando {ContarProductos(productosPorCategoria)} productos...\n");

                    // Aplicar clasificación
                    foreach (var categoria in productosPorCategoria)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"\n► Procesando categoría: {categoria.Key}");
                        Console.ResetColor();

                        int contador = 1;
                        foreach (var producto in categoria.Value)
                        {
                            try
                            {
                                string prefijo = GenerarPrefijo(producto.Categoria);
                                string identificador = $"{prefijo}-{contador:D3}";

                                // Actualizar en la base de datos
                                string queryUpdate = @"UPDATE Productos 
                                                     SET Identificador = @Identificador 
                                                     WHERE Id = @Id";

                                using (SqlCommand cmdUpdate = new SqlCommand(queryUpdate, connection))
                                {
                                    cmdUpdate.Parameters.AddWithValue("@Identificador", identificador);
                                    cmdUpdate.Parameters.AddWithValue("@Id", producto.Id);
                                    cmdUpdate.ExecuteNonQuery();
                                }

                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"  ✓ {producto.Codigo} - {producto.Nombre} → [{identificador}]");
                                Console.ResetColor();

                                EscribirLog($"CLASIFICADO: {producto.Codigo} → {identificador}");
                                productosClasificados++;
                                contador++;
                            }
                            catch (Exception ex)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine($"  ✗ Error en {producto.Codigo}: {ex.Message}");
                                Console.ResetColor();
                                EscribirLog($"ERROR: {producto.Codigo} - {ex.Message}");
                                productosConError++;
                            }
                        }
                    }

                    // Resumen
                    Console.WriteLine("\n" + new string('═', 50));
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✓ Clasificación completada: {productosClasificados} productos");
                    Console.ResetColor();

                    if (productosConError > 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"✗ Productos con error: {productosConError}");
                        Console.ResetColor();
                    }

                    EscribirLog($"RESUMEN: {productosClasificados} clasificados, {productosConError} errores");
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n❌ ERROR CRÍTICO: {ex.Message}");
                Console.ResetColor();
                EscribirLog($"ERROR CRÍTICO: {ex.Message}");
            }
        }

        static void RevertirClasificacion()
        {
            Console.WriteLine("\n╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║         REVERTIR CLASIFICACIÓN                    ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝\n");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("⚠ ¿Estás seguro de eliminar TODOS los identificadores? (S/N): ");
            Console.ResetColor();
            string confirmacion = Console.ReadLine()?.ToUpper();

            if (confirmacion != "S")
            {
                Console.WriteLine("\n❌ Operación cancelada.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "UPDATE Productos SET Identificador = NULL";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        int filas = command.ExecuteNonQuery();

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\n✓ Clasificación revertida. {filas} productos actualizados.");
                        Console.ResetColor();

                        EscribirLog($"REVERTIDO: {filas} productos sin identificador");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n❌ ERROR: {ex.Message}");
                Console.ResetColor();
                EscribirLog($"ERROR en reversión: {ex.Message}");
            }
        }

        static void MostrarEstadisticas()
        {
            Console.WriteLine("\n╔═══════════════════════════════════════════════════╗");
            Console.WriteLine("║              ESTADÍSTICAS                         ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════╝\n");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Total de productos
                    string queryTotal = "SELECT COUNT(*) FROM Productos";
                    int total = 0;

                    using (SqlCommand cmd = new SqlCommand(queryTotal, connection))
                    {
                        total = (int)cmd.ExecuteScalar();
                    }

                    // Productos clasificados
                    string queryClasificados = "SELECT COUNT(*) FROM Productos WHERE Identificador IS NOT NULL AND Identificador != ''";
                    int clasificados = 0;

                    using (SqlCommand cmd = new SqlCommand(queryClasificados, connection))
                    {
                        clasificados = (int)cmd.ExecuteScalar();
                    }

                    // Productos sin clasificar
                    int sinClasificar = total - clasificados;

                    // Por categoría
                    string queryCategorias = @"SELECT Categoria, COUNT(*) as Total,
                                              SUM(CASE WHEN Identificador IS NOT NULL AND Identificador != '' THEN 1 ELSE 0 END) as Clasificados
                                              FROM Productos
                                              GROUP BY Categoria
                                              ORDER BY Categoria";

                    Console.WriteLine($"📊 Total de productos: {total}");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✓ Productos clasificados: {clasificados}");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"⊘ Productos sin clasificar: {sinClasificar}");
                    Console.ResetColor();

                    Console.WriteLine("\n" + new string('─', 50));
                    Console.WriteLine("\nDesglose por categoría:\n");

                    using (SqlCommand cmd = new SqlCommand(queryCategorias, connection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string categoria = reader.IsDBNull(0) ? "Sin Categoría" : reader.GetString(0);
                                int totalCat = reader.GetInt32(1);
                                int clasificadosCat = reader.GetInt32(2);

                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.Write($"  {categoria}: ");
                                Console.ResetColor();
                                Console.WriteLine($"{clasificadosCat}/{totalCat} clasificados");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n❌ ERROR: {ex.Message}");
                Console.ResetColor();
            }
        }

        static string GenerarPrefijo(string categoria)
        {
            if (string.IsNullOrEmpty(categoria))
                return "PROD";

            // Generar prefijo de 4 letras basado en la categoría
            string limpio = categoria.ToUpper().Replace(" ", "");

            if (limpio.Length >= 4)
                return limpio.Substring(0, 4);

            return limpio.PadRight(4, 'X');
        }

        static int ContarProductos(Dictionary<string, List<Producto>> diccionario)
        {
            int total = 0;
            foreach (var lista in diccionario.Values)
            {
                total += lista.Count;
            }
            return total;
        }

        static void IniciarLog()
        {
            try
            {
                File.WriteAllText(logFilePath, "");
            }
            catch { }
        }

        static void EscribirLog(string mensaje)
        {
            try
            {
                string lineaLog = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {mensaje}";
                File.AppendAllText(logFilePath, lineaLog + Environment.NewLine);
            }
            catch { }
        }
    }

    // Clase auxiliar para representar un producto
    class Producto
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
    }
}