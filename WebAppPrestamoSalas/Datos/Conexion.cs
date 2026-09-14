using System.Data.SqlClient;

namespace WebAppPrestamoSalas.Datos
{
    public class Conexion
    {
        private readonly string connectionString = string.Empty;
        public Conexion()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            #pragma warning disable CS8601 // Posible asignación de referencia nula
            connectionString = builder.GetSection("ConnectionStrings:CadenaSQL").Value;
            #pragma warning restore CS8601 // Posible asignación de referencia nula
        }

        public string getCadenaSQL()
        {
            return connectionString;

        }
    }
}
