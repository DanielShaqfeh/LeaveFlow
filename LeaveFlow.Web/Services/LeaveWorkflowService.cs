using System.Data;
using Microsoft.Data.SqlClient;

namespace LeaveFlow.Web.Services;

// Uses plain ADO.NET to call stored procedures.
public class LeaveWorkflowService
{
    private readonly string _connectionString;

    public LeaveWorkflowService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
    }

    public async Task<(bool Success, string Message)> ApproveAsync(int requestId)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("usp_ApproveLeaveRequest", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Parameterized: the value is never glued into the SQL text
            command.Parameters.Add("@RequestId", SqlDbType.Int).Value = requestId;

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            return (true, "Leave request approved.");
        }
        catch (SqlException ex) when (ex.Number is 50001 or 50002 or 50003)
        {
            // These are the errors our stored procedure THROWs on purpose
            return (false, ex.Message);
        }
    }
}
