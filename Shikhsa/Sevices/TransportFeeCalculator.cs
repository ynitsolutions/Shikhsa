using Dapper;
using Shikhsa.Models;
using System.Data;
using System.Data.SqlClient;

namespace Shikhsa.Sevices
{
    public class TransportFeeCalculator
    {
        private readonly string _connectionString;

        public TransportFeeCalculator(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("DefaultConnection is missing.");
        }

        public async Task<TransportFeeCalculationResult> CalculateAsync(TransportFeeCalculationRequest request, CancellationToken ct = default)
        {
            if (request.FeeConfigId <= 0) throw new ArgumentOutOfRangeException(nameof(request.FeeConfigId));
            if (request.DistanceKm < 0) throw new ArgumentOutOfRangeException(nameof(request.DistanceKm));
            if (request.BillingDays < 0 || request.TotalPeriodDays <= 0 || request.BillingDays > request.TotalPeriodDays)
                throw new ArgumentException("Invalid billing day values.");

            await using var connection = new SqlConnection(_connectionString);
            var command = new CommandDefinition(
                "dbo.usp_Transport_CalculateFee",
                new
                {
                    request.FeeConfigId,
                    request.DistanceKm,
                    request.DirectionId,
                    request.TripNo,
                    request.BillingDays,
                    request.TotalPeriodDays
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct);

            return await connection.QuerySingleAsync<TransportFeeCalculationResult>(command);
        }
    }
}
