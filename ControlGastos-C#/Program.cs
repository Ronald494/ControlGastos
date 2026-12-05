using Microsoft.Data.SqlClient;
using System.Data;

namespace ControlGastos
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string connectionString = @"Server=.\SQLExpress;Database=ControlGastosDB;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                conexion.Open();
                int opcion = 0;
                do
                {

                    Console.Clear();

                    Console.WriteLine("===CONTROL DE GASTOS===");

                    Console.WriteLine("1. Registrar gasto");
                    Console.WriteLine("2. Listar gastos");
                    Console.WriteLine("3. Buscar gasto");
                    Console.WriteLine("4. Actualizar gasto");
                    Console.WriteLine("5. Eliminar gasto");
                    Console.WriteLine("6. Salir\n");

                    Console.Write("Seleccione una opción: ");
                    while (! int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 6)
                    {
                        Console.WriteLine("Opción inválida. Por favor, ingrese un número válido.");
                    }

                    switch (opcion)
                    {
                        case 1:
                            using (SqlCommand sp_AgregarGasto = new SqlCommand("sp_AgregarGasto", conexion))
                            {



                                sp_AgregarGasto.CommandType = CommandType.StoredProcedure;


                                string descripcion;

                                Console.Write("Ingresa la descripción: ");
                                descripcion = Console.ReadLine();

                                while (string.IsNullOrWhiteSpace(descripcion))
                                {
                                    Console.WriteLine("La descripción no puede estar vacía.");
                                    Console.Write("Ingresa la descripción: ");
                                    descripcion = Console.ReadLine();
                                }
                                string categoria;
                                Console.Write("Ingresa la categoria: ");
                                categoria = Console.ReadLine();
                                while (string.IsNullOrWhiteSpace(categoria))
                                {
                                    Console.WriteLine("La categoría no puede estar vacía. Por favor, ingrese una categoría válida.");
                                    Console.Write("Ingresa la categoria: ");
                                    categoria = Console.ReadLine();
                                }

                                decimal monto;

                                Console.Write("Ingresa el monto: ");

                                while (!decimal.TryParse(Console.ReadLine(), out monto) || monto <= 0)
                                {
                                    Console.WriteLine("Monto inválido. Ingrese un número mayor que cero.");
                                    Console.Write("Ingresa el monto: ");
                                }

                                DateTime fecha;

                                Console.Write("Ingresa la fecha (AAAA-MM-DD): ");

                                while (!DateTime.TryParse(Console.ReadLine(), out fecha))
                                {
                                    Console.WriteLine("Fecha inválida. Ingrese una fecha válida.");
                                    Console.Write("Ingresa la fecha (AAAA-MM-DD): ");
                                }


                                string metodoPago;
                                Console.Write("Ingresa Metodo de pago: ");
                                metodoPago = Console.ReadLine();
                                while (string.IsNullOrWhiteSpace(metodoPago))
                                {
                                    Console.WriteLine("El método de pago no puede estar vacío. Por favor, ingrese un método de pago válido.");
                                    Console.Write("Ingresa Metodo de pago: ");
                                    metodoPago = Console.ReadLine();
                                }
                                

                                sp_AgregarGasto.Parameters.Add("@Descripcion", SqlDbType.VarChar, 100).Value = descripcion;
                                sp_AgregarGasto.Parameters.Add("@Categoria", SqlDbType.VarChar, 50).Value = categoria;

                                var parametroMonto = sp_AgregarGasto.Parameters.Add("@Monto", SqlDbType.Decimal);
                                parametroMonto.Precision = 10;
                                parametroMonto.Scale = 2;
                                parametroMonto.Value = monto;



                                sp_AgregarGasto.Parameters.Add("@Fecha", SqlDbType.Date).Value = fecha;
                                sp_AgregarGasto.Parameters.Add("@MetodoPago", SqlDbType.VarChar, 30).Value = metodoPago;

                                int filasAfectadas = sp_AgregarGasto.ExecuteNonQuery();
                                Console.WriteLine($"Registros afectados: {filasAfectadas}");

                            }


                            break;
                        case 2:
                            using (SqlCommand sp_ListarGastos = new SqlCommand("sp_ListarGastos", conexion))
                            {
                                sp_ListarGastos.CommandType = System.Data.CommandType.StoredProcedure;

                                using (SqlDataReader reader = sp_ListarGastos.ExecuteReader())
                                {
                                    try
                                    {


                                        while (reader.Read())
                                        {
                                            Console.WriteLine($"Id: {reader["ID_Gasto"]}, Descripcion: {reader["Descripcion"]}, Monto: {reader["Monto"]}, Fecha: {reader["Fecha"]}");
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Error al ejecutar el procedimiento almacenado: {ex.Message}");

                                    }
                                }


                            }
                            break;
                        case 3:

                            using (SqlCommand sp_BuscarGasto = new SqlCommand("sp_BuscarGasto", conexion))
                            {

                                Console.Write("Ingrese el ID del gasto a buscar: ");
                                int idGastoBuscar = Convert.ToInt32(Console.ReadLine());

                                sp_BuscarGasto.CommandType = CommandType.StoredProcedure;

                                sp_BuscarGasto.Parameters.Add("@ID_Gasto", SqlDbType.Int).Value = idGastoBuscar;


                                using (SqlDataReader reader = sp_BuscarGasto.ExecuteReader())
                                {


                                    if (reader.Read())
                                    {




                                        Console.WriteLine($"Id: {reader["ID_Gasto"]}, Descripcion: {reader["Descripcion"]}, Monto: {reader["Monto"]}, Fecha: {reader["Fecha"]}");


                                    }
                                    else
                                    {
                                        Console.WriteLine("No se encontró el gasto con el ID proporcionado.");
                                    }

                                }
                            }

                            break;
                        case 4:
                            using (SqlCommand sp_ActualizarGasto = new SqlCommand("sp_ActualizarGasto", conexion))
                            {
                                Console.Write("Ingrese el ID del gasto a actualizar: ");
                                int idGastoActualizar = Convert.ToInt32(Console.ReadLine());

                                Console.Write("Ingrese la descripción a actualizar: ");
                                string descripcion = Console.ReadLine();

                                Console.Write("Ingrese la categoria a actualizar: ");
                                string categoria = (Console.ReadLine());

                                Console.Write("Ingrese el monto a actualizar: ");
                                decimal monto = Convert.ToDecimal(Console.ReadLine());

                                Console.Write("Ingrese la fecha a actualizar: ");
                                DateTime fecha = Convert.ToDateTime(Console.ReadLine());

                                Console.Write("Ingrese el metodo de pago a actualizar: ");
                                string metodoPago = Console.ReadLine();


                                sp_ActualizarGasto.CommandType = CommandType.StoredProcedure;

                                sp_ActualizarGasto.Parameters.Add("@ID_Gasto", SqlDbType.Int).Value = idGastoActualizar;
                                sp_ActualizarGasto.Parameters.Add("@Descripcion", SqlDbType.VarChar, 100).Value = descripcion;
                                sp_ActualizarGasto.Parameters.Add("@Categoria", SqlDbType.VarChar, 50).Value = categoria;

                                var parametroMontoActualizar = sp_ActualizarGasto.Parameters.Add("@Monto", SqlDbType.Decimal);
                                parametroMontoActualizar.Precision = 10;
                                parametroMontoActualizar.Scale = 2;
                                parametroMontoActualizar.Value = monto;


                                sp_ActualizarGasto.Parameters.Add("@Fecha", SqlDbType.Date).Value = fecha;
                                sp_ActualizarGasto.Parameters.Add("@MetodoPago", SqlDbType.VarChar, 30).Value = metodoPago;

                                int filasAfectadas = sp_ActualizarGasto.ExecuteNonQuery();

                                if (filasAfectadas > 0)
                                {
                                    Console.WriteLine("Gasto actualizado correctamente");
                                }
                                else if (filasAfectadas <= 0)
                                {
                                    Console.WriteLine("No se encontró un gasto con el ID especificado.");
                                }
                                else
                                {
                                    Console.WriteLine("No se encontró un gasto con el ID especificado.");
                                }



                                Console.WriteLine($"Registros afectados: {filasAfectadas}");




                            }
                            break;
                        case 5:
                            using (SqlCommand sp_EliminarGasto = new SqlCommand("sp_EliminarGasto", conexion))
                            {
                                Console.Write("Ingrese el ID del gasto a eliminar: ");
                                int ID_Gasto = Convert.ToInt32(Console.ReadLine());


                                sp_EliminarGasto.CommandType = CommandType.StoredProcedure;
                                sp_EliminarGasto.Parameters.Add("@ID_Gasto", SqlDbType.Int).Value = ID_Gasto;

                                int filasAfectadas = sp_EliminarGasto.ExecuteNonQuery();

                                if (filasAfectadas > 0)
                                {
                                    Console.WriteLine("Gasto eliminado correctamente.");
                                }
                                else if (filasAfectadas <= 0)
                                {
                                    Console.WriteLine("No se encontró un gasto con el ID especificado.");
                                }
                                else
                                {
                                    Console.WriteLine("No se encontró un gasto con el ID especificado.");
                                }

                                Console.WriteLine($"Registros afectados: {filasAfectadas}");

                            }
                            break;
                        case 6:
                            Console.WriteLine("Saliste del menu...");
                            break;

                        default:
                            Console.WriteLine("Opcion no valida");
                            break;
                    }
                    Console.WriteLine("\nPresiona ENTER para continuar...");
                    Console.ReadLine();
                } while (opcion != 6);


            }
            Console.ReadKey();
        }
    }
}
