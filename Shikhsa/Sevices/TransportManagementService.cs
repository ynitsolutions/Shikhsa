using Microsoft.EntityFrameworkCore;
using Shikhsa.Data;
using Shikhsa.Models;
using System.Text.Json;

namespace Shikhsa.Sevices
{
    public class TransportManagementService
    {
        private readonly ApplicationDbContext _db;

        public TransportManagementService(ApplicationDbContext db) => _db = db;

        public async Task<int> SaveRouteAsync(TransportRoute route, string? userId, CancellationToken ct = default)
        {
            ValidateRoute(route);
            route.RouteCode = route.RouteCode.Trim().ToUpperInvariant();
            route.RouteName = route.RouteName.Trim();

            if (route.Id == 0)
            {
                route.AddedBy = userId;
                route.AddedDate = DateTime.UtcNow;
                _db.Set<TransportRoute>().Add(route);
            }
            else
            {
                var entity = await _db.Set<TransportRoute>().Include(x => x.Stops)
                    .FirstOrDefaultAsync(x => x.Id == route.Id, ct)
                    ?? throw new InvalidOperationException("Route not found.");

                entity.RouteCode = route.RouteCode;
                entity.RouteName = route.RouteName;
                entity.StartingPoint = route.StartingPoint;
                entity.EndingPoint = route.EndingPoint;
                entity.TotalDistanceKm = route.TotalDistanceKm;
                entity.EstimatedMinutes = route.EstimatedMinutes;
                entity.IsActive = route.IsActive;
                entity.UpdatedDate = DateTime.UtcNow;
                entity.UpdatedBy = userId;
            }

            await _db.SaveChangesAsync(ct);
            return route.Id;
        }

        public async Task AssignStopsAsync(int routeId, IReadOnlyCollection<TransportRouteStop> stops, string? userId, CancellationToken ct = default)
        {
            var route = await _db.Set<TransportRoute>().Include(x => x.Stops)
                .FirstOrDefaultAsync(x => x.Id == routeId && x.IsActive, ct)
                ?? throw new InvalidOperationException("Active route not found.");

            if (stops.Select(x => x.StopId).Distinct().Count() != stops.Count)
                throw new InvalidOperationException("Same stop cannot be added twice to a route.");

            var stopIds = stops.Select(x => x.StopId).Distinct().ToList();
            var activeStopIds = await _db.Set<TransportStop>()
                .Where(x => stopIds.Contains(x.Id) && x.IsActive)
                .Select(x => x.Id).ToListAsync(ct);

            if (activeStopIds.Count != stopIds.Count)
                throw new InvalidOperationException("One or more stops are invalid or inactive.");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.Set<TransportRouteStop>().RemoveRange(route.Stops);
            var sequence = 1;
            foreach (var item in stops.OrderBy(x => x.SequenceNo))
            {
                item.Id = 0;
                item.RouteId = routeId;
                item.SequenceNo = sequence++;
                _db.Set<TransportRouteStop>().Add(item);
            }
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }

        //public async Task<int> SaveStudentAssignmentAsync(StudentTransportAssignment assignment, string? userId, CancellationToken ct = default)
        //{
        //    if (assignment.EffectiveTo.HasValue && assignment.EffectiveTo < assignment.EffectiveFrom)
        //        throw new InvalidOperationException("Effective To cannot be earlier than Effective From.");

        //    var overlap = await _db.Set<StudentTransportAssignment>().AnyAsync(x =>
        //        x.StudentId == assignment.StudentId &&
        //        x.AcademicYearId == assignment.AcademicYearId &&
        //        x.IsActive &&
        //        x.Id != assignment.Id &&
        //        x.EffectiveFrom <= (assignment.EffectiveTo ?? DateOnly.MaxValue) &&
        //        (x.EffectiveTo ?? DateOnly.MaxValue) >= assignment.EffectiveFrom, ct);

        //    if (overlap)
        //        throw new InvalidOperationException("Student already has an overlapping active transport assignment.");

        //    await using var tx = await _db.Database.BeginTransactionAsync(ct);

        //    if (assignment.Id == 0)
        //    {
        //        assignment.AddedBy = userId;
        //        assignment.AddedDate = DateTime.UtcNow;
        //        _db.Set<StudentTransportAssignment>().Add(assignment);
        //        await _db.SaveChangesAsync(ct);
        //        _db.Set<StudentTransportAssignmentHistory>().Add(new()
        //        {
        //            AssignmentId = assignment.Id,
        //            StudentId = assignment.StudentId,
        //            Action = "Created",
        //            NewValuesJson = JsonSerializer.Serialize(assignment),
        //            ChangedBy = userId
        //        });
        //    }
        //    else
        //    {
        //        var old = await _db.Set<StudentTransportAssignment>().AsNoTracking()
        //            .FirstOrDefaultAsync(x => x.Id == assignment.Id, ct)
        //            ?? throw new InvalidOperationException("Assignment not found.");

        //        var entity = await _db.Set<StudentTransportAssignment>().FirstAsync(x => x.Id == assignment.Id, ct);
        //        entity.RouteId = assignment.RouteId;
        //        entity.PickupStopId = assignment.PickupStopId;
        //        entity.DropStopId = assignment.DropStopId;
        //        entity.ZoneId = assignment.ZoneId;
        //        entity.VehicleId = assignment.VehicleId;
        //        entity.DirectionId = assignment.DirectionId;
        //        entity.EffectiveFrom = assignment.EffectiveFrom;
        //        entity.EffectiveTo = assignment.EffectiveTo;
        //        entity.FeeConfigId = assignment.FeeConfigId;
        //        entity.AgreedFee = assignment.AgreedFee;
        //        entity.UpdatedDate = DateTime.UtcNow;
        //        entity.UpdatedBy = userId;

        //        _db.Set<StudentTransportAssignmentHistory>().Add(new()
        //        {
        //            AssignmentId = entity.Id,
        //            StudentId = entity.StudentId,
        //            Action = "Updated",
        //            OldValuesJson = JsonSerializer.Serialize(old),
        //            NewValuesJson = JsonSerializer.Serialize(entity),
        //            ChangedBy = userId
        //        });
        //    }

        //    await _db.SaveChangesAsync(ct);
        //    await tx.CommitAsync(ct);
        //    return assignment.Id;
        //}

        public async Task<long> SaveStudentAssignmentAsync(
            StudentTransportAssignment assignment,
            string? userId,
            CancellationToken ct = default)
        {
            if (assignment.StudentId <= 0)
                throw new InvalidOperationException("Please select a student.");

            if (assignment.AcademicYearId <= 0)
                throw new InvalidOperationException("Please select an academic year.");

            if (assignment.VehicleId <= 0)
                throw new InvalidOperationException("Please select a vehicle.");

            if (assignment.EffectiveTo.HasValue &&
                assignment.EffectiveTo.Value < assignment.EffectiveFrom)
            {
                throw new InvalidOperationException(
                    "Effective To cannot be earlier than Effective From.");
            }

            var overlap = await _db.Set<StudentTransportAssignment>()
                .AnyAsync(x =>
                    x.StudentId == assignment.StudentId &&
                    x.AcademicYearId == assignment.AcademicYearId &&
                    x.IsActive &&
                    x.Id != assignment.Id &&
                    x.EffectiveFrom <= (assignment.EffectiveTo ?? DateOnly.MaxValue) &&
                    (x.EffectiveTo ?? DateOnly.MaxValue) >= assignment.EffectiveFrom,
                    ct);

            if (overlap)
            {
                throw new InvalidOperationException(
                    "Student already has an overlapping active transport assignment.");
            }

            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            if (assignment.Id == 0)
            {
                assignment.AddedBy = userId;
                assignment.AddedDate = DateTime.UtcNow;
                assignment.IsActive = true;

                _db.Set<StudentTransportAssignment>().Add(assignment);

                await _db.SaveChangesAsync(ct);

                _db.Set<StudentTransportAssignmentHistory>().Add(new()
                {
                    AssignmentId = assignment.Id,
                    StudentId = assignment.StudentId,
                    Action = "Created",
                    NewValuesJson = JsonSerializer.Serialize(assignment),
                    ChangedBy = userId
                });
            }
            else
            {
                var old = await _db.Set<StudentTransportAssignment>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == assignment.Id, ct)
                    ?? throw new InvalidOperationException("Assignment not found.");

                var entity = await _db.Set<StudentTransportAssignment>()
                    .FirstAsync(x => x.Id == assignment.Id, ct);

                entity.StudentId = assignment.StudentId;
                entity.AcademicYearId = assignment.AcademicYearId;
                entity.VehicleId = assignment.VehicleId;
                entity.TransportFeeConfigId = assignment.TransportFeeConfigId;
                entity.EffectiveFrom = assignment.EffectiveFrom;
                entity.EffectiveTo = assignment.EffectiveTo;

                entity.UpdatedDate = DateTime.UtcNow;
                entity.UpdatedBy = userId;

                _db.Set<StudentTransportAssignmentHistory>().Add(new()
                {
                    AssignmentId = entity.Id,
                    StudentId = entity.StudentId,
                    Action = "Updated",
                    OldValuesJson = JsonSerializer.Serialize(old),
                    NewValuesJson = JsonSerializer.Serialize(entity),
                    ChangedBy = userId
                });
            }

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            return assignment.Id;
        }

        public async Task<int> CreateBillingPeriodAsync(TransportBillingPeriod period, string? userId, CancellationToken ct = default)
        {
            if (period.EndDate < period.StartDate)
                throw new InvalidOperationException("Period end date cannot be earlier than start date.");

            var duplicate = await _db.Set<TransportBillingPeriod>().AnyAsync(x =>
                x.AcademicYearId == period.AcademicYearId &&
                x.StartDate <= period.EndDate && x.EndDate >= period.StartDate, ct);

            if (duplicate)
                throw new InvalidOperationException("Billing period overlaps an existing period.");

            period.AddedBy = userId;
            period.AddedDate = DateTime.UtcNow;
            _db.Set<TransportBillingPeriod>().Add(period);
            await _db.SaveChangesAsync(ct);
            return period.Id;
        }

        //public async Task<int> GenerateDemandsAsync(int billingPeriodId, string? userId, CancellationToken ct = default)
        //{
        //    var period = await _db.Set<TransportBillingPeriod>()
        //        .FirstOrDefaultAsync(x => x.Id == billingPeriodId && x.IsActive, ct)
        //        ?? throw new InvalidOperationException("Billing period not found.");

        //    if (period.IsLocked) throw new InvalidOperationException("Billing period is locked.");

        //    var assignments = await _db.Set<StudentTransportAssignment>()
        //        .Where(x => x.IsActive && x.AcademicYearId == period.AcademicYearId &&
        //                    x.EffectiveFrom <= period.EndDate &&
        //                    (!x.EffectiveTo.HasValue || x.EffectiveTo.Value >= period.StartDate) &&
        //                    x.FeeConfigId.HasValue)
        //        .ToListAsync(ct);

        //    var existingAssignmentIds = await _db.Set<TransportFeeDemand>()
        //        .Where(x => x.BillingPeriodId == billingPeriodId)
        //        .Select(x => x.AssignmentId).ToListAsync(ct);
        //    var existing = existingAssignmentIds.ToHashSet();

        //    var rows = assignments.Where(x => !existing.Contains(x.Id)).Select(x =>
        //    {
        //        // Fee amount must be calculated by the calculation service before production demand generation.
        //        // This safe scaffold uses agreed fee only; replace with calculator call in the orchestration layer.
        //        var amount = x.AgreedFee ?? 0m;
        //        return new TransportFeeDemand
        //        {
        //            StudentId = x.StudentId,
        //            AcademicYearId = x.AcademicYearId,
        //            AssignmentId = x.Id,
        //            BillingPeriodId = period.Id,
        //            FeeConfigId = x.FeeConfigId!.Value,
        //            GrossAmount = amount,
        //            NetAmount = amount,
        //            DueDate = period.DueDate,
        //            Status = "Pending",
        //            AddedBy = userId
        //        };
        //    }).ToList();

        //    if (rows.Count == 0) return 0;

        //    await using var tx = await _db.Database.BeginTransactionAsync(ct);
        //    _db.Set<TransportFeeDemand>().AddRange(rows);
        //    await _db.SaveChangesAsync(ct);

        //    _db.Set<TransportFeeLedgerEntry>().AddRange(rows.Select(x => new TransportFeeLedgerEntry
        //    {
        //        StudentId = x.StudentId,
        //        DemandId = x.Id,
        //        TransactionType = "Demand",
        //        Debit = x.NetAmount,
        //        Credit = 0,
        //        Reference = $"Transport demand #{x.Id}",
        //        CreatedBy = userId
        //    }));
        //    await _db.SaveChangesAsync(ct);
        //    await tx.CommitAsync(ct);
        //    return rows.Count;
        //}

        public async Task<int> GenerateDemandsAsync(
            int billingPeriodId,
            string? userId,
            CancellationToken ct = default)
        {
            var period = await _db.Set<TransportBillingPeriod>()
                .FirstOrDefaultAsync(
                    x => x.Id == billingPeriodId && x.IsActive, ct)
                ?? throw new InvalidOperationException("Billing period not found.");

            if (period.IsLocked)
                throw new InvalidOperationException("Billing period is locked.");

            var assignments = await _db.Set<StudentTransportAssignment>()
                .Where(x =>
                    x.IsActive &&
                    x.AcademicYearId == period.AcademicYearId &&
                    x.EffectiveFrom <= period.EndDate &&
                    (!x.EffectiveTo.HasValue ||
                     x.EffectiveTo.Value >= period.StartDate) &&
                    x.TransportFeeConfigId.HasValue)
                .ToListAsync(ct);

            var existingAssignmentIds = await _db.Set<TransportFeeDemand>()
                .Where(x => x.BillingPeriodId == billingPeriodId)
                .Select(x => x.AssignmentId)
                .ToListAsync(ct);

            var existing = existingAssignmentIds.ToHashSet();

            var newAssignments = assignments
                .Where(x => !existing.Contains(x.Id))
                .ToList();

            // Fee calculation must be completed before generating actual demands.
            // Do not generate zero-value demands.
            if (newAssignments.Any())
            {
                throw new InvalidOperationException(
                    "Transport fee calculation is not yet connected. " +
                    "Connect TransportFeeCalculator before generating demands.");
            }

            return 0;
        }

        private static void ValidateRoute(TransportRoute route)
        {
            if (string.IsNullOrWhiteSpace(route.RouteCode) || string.IsNullOrWhiteSpace(route.RouteName))
                throw new InvalidOperationException("Route code and route name are required.");
            if (route.TotalDistanceKm < 0) throw new InvalidOperationException("Distance cannot be negative.");
        }
    }
}
