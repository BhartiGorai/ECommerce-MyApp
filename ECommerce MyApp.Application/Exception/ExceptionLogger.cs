using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace MyApp.Application.Exceptions
{
    public static class ExceptionLogger
    {
        public static async Task LogExceptionAsync(IConfiguration configuration, Exception ex, string controller, string action)
        {
            string connectionString = configuration.GetConnectionString("ConnStr");
            using var conn = new OracleConnection(connectionString);
            await conn.OpenAsync();

            using var cmd = new OracleCommand(@"
                    INSERT INTO Demo_EXCEPTIONS (MESSAGE, STACKTRACE, CONTROLLER_NAME, ACTION_NAME)
                    VALUES (:msg, :stack, :ctrl, :act)", conn);

            cmd.Parameters.Add(new OracleParameter(":msg", ex.Message));
            cmd.Parameters.Add(new OracleParameter(":stack", ex.StackTrace ?? string.Empty));
            cmd.Parameters.Add(new OracleParameter(":ctrl", controller));
            cmd.Parameters.Add(new OracleParameter(":act", action));

            await cmd.ExecuteNonQueryAsync();
        }
    }
}