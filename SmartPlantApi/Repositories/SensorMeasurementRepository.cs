using MySqlConnector;
using SmartPlantApi.Models;

namespace SmartPlantApi.Repositories;

/// <summary>Gemmer og henter sensormålinger i MySQL.</summary>
public class SensorMeasurementRepository : ISensorMeasurementRepository
{
    private readonly string _connectionString;

    public SensorMeasurementRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("SmartPlantDatabase")
            ?? throw new InvalidOperationException(
                "Connection string 'SmartPlantDatabase' mangler i konfigurationen.");
    }

    public async Task SaveMeasurementsAsync(
        IReadOnlyCollection<SensorMeasurement> measurements)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            const string sql = @"
                INSERT INTO SensorMeasurements (SensorType, Value, RecordedAt)
                VALUES (@SensorType, @Value, @RecordedAt);";

            foreach (var measurement in measurements)
            {
                await using var command = new MySqlCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("@SensorType", measurement.SensorType);
                command.Parameters.AddWithValue("@Value", measurement.Value);
                command.Parameters.AddWithValue("@RecordedAt", measurement.RecordedAt);
                await command.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<SensorMeasurement>> GetAllMeasurementsAsync()
    {
        var measurements = new List<SensorMeasurement>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = @"
            SELECT Id, SensorType, Value, RecordedAt
            FROM SensorMeasurements
            ORDER BY RecordedAt DESC, Id DESC;";

        await using var command = new MySqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            measurements.Add(new SensorMeasurement
            {
                Id = reader.GetInt32("Id"),
                SensorType = reader.GetString("SensorType"),
                Value = reader.GetDouble("Value"),
                RecordedAt = reader.GetDateTime("RecordedAt")
            });
        }

        return measurements;
    }
}
