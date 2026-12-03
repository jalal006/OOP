using System.Data;
using MaintenanceLog.Contracts;
using Microsoft.Data.SqlClient;

namespace MaintenanceLog.Api;

public class SqlMaintenanceRepository : IMaintenanceRepository
{
    private readonly string connectionString;

    public SqlMaintenanceRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public async Task<IReadOnlyList<MaintenanceRecord>> ListAsync(string? search, bool includeDeleted, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT Id, EquipmentName, IssueDescription, ReportedDate, Status, IsDeleted
            FROM dbo.MaintenanceRecords
            WHERE (IsDeleted = 0 AND (@search IS NULL OR CHARINDEX(@search, EquipmentName COLLATE Latin1_General_100_CI_AS_SC) > 0))
               OR (IsDeleted = 1 AND @includeDeleted = 1 AND @search IS NULL)
            ORDER BY ReportedDate DESC, Id DESC;
            """;

        await using var connection = new SqlConnection(connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@includeDeleted", SqlDbType.Bit).Value = includeDeleted;
        SqlParameter searchParameter = command.Parameters.Add("@search", SqlDbType.NVarChar, MaintenanceInput.EquipmentNameLimit);
        searchParameter.Value = DBNull.Value;
        if (!string.IsNullOrWhiteSpace(search))
        {
            searchParameter.Value = search.Trim();
        }
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var records = new List<MaintenanceRecord>();
        while (await reader.ReadAsync(cancellationToken))
        {
            if (reader.GetBoolean(5))
            {
                records.Add(new MaintenanceRecord { Id = reader.GetInt32(0), IsDeleted = true });
            }
            else
            {
                records.Add(ReadRecord(reader));
            }
        }
        return records;
    }

    public async Task<MaintenanceRecord?> FindAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT Id, EquipmentName, IssueDescription, ReportedDate, Status
            FROM dbo.MaintenanceRecords
            WHERE Id = @id AND IsDeleted = 0;
            """;

        await using var connection = new SqlConnection(connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return ReadRecord(reader);
        }
        return null;
    }

    public async Task<MaintenanceRecord> CreateAsync(MaintenanceRecord record, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT dbo.MaintenanceRecords (EquipmentName, IssueDescription, ReportedDate, Status)
            OUTPUT INSERTED.Id
            VALUES (@equipmentName, @issueDescription, @reportedDate, @status);
            """;

        await using var connection = new SqlConnection(connectionString);
        await using var command = new SqlCommand(sql, connection);
        AddRecordParameters(command, record);
        await connection.OpenAsync(cancellationToken);
        object? result = await command.ExecuteScalarAsync(cancellationToken);
        if (result == null)
        {
            throw new InvalidOperationException("SQL Server did not return the new record ID.");
        }
        record.Id = (int)result;
        return record;
    }

    public async Task<bool> UpdateAsync(MaintenanceRecord record, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE dbo.MaintenanceRecords
            SET EquipmentName = @equipmentName,
                IssueDescription = @issueDescription,
                ReportedDate = @reportedDate,
                Status = @status
            WHERE Id = @id AND IsDeleted = 0;
            """;

        await using var connection = new SqlConnection(connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = record.Id;
        AddRecordParameters(command, record);
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE dbo.MaintenanceRecords
            SET IsDeleted = 1
            WHERE Id = @id AND IsDeleted = 0;
            """;

        await using var connection = new SqlConnection(connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    private static void AddRecordParameters(SqlCommand command, MaintenanceRecord record)
    {
        command.Parameters.Add("@equipmentName", SqlDbType.NVarChar, MaintenanceInput.EquipmentNameLimit).Value =
            record.EquipmentName;
        command.Parameters.Add("@issueDescription", SqlDbType.NVarChar, MaintenanceInput.IssueDescriptionLimit).Value =
            record.IssueDescription;
        command.Parameters.Add("@reportedDate", SqlDbType.Date).Value = record.ReportedDate;
        command.Parameters.Add("@status", SqlDbType.TinyInt).Value = (byte)record.Status;
    }

    private static MaintenanceRecord ReadRecord(SqlDataReader reader)
    {
        return new MaintenanceRecord
        {
            Id = reader.GetInt32(0),
            EquipmentName = reader.GetString(1),
            IssueDescription = reader.GetString(2),
            ReportedDate = reader.GetFieldValue<DateOnly>(3),
            Status = (MaintenanceStatus)reader.GetByte(4)
        };
    }
}
