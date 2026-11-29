using Shikhsa.Models.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shikhsa.Models
{

    public abstract class TransportAuditableEntity:BaseEntity
    {
        public int Id { get; set; }
        //public bool IsActive { get; set; } = true;
        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        //[MaxLength(450)] public string? CreatedBy { get; set; }
        //public DateTime? ModifiedAt { get; set; }
        //[MaxLength(450)] public string? ModifiedBy { get; set; }
    }

    public class TransportMaster : TransportAuditableEntity
    {
        [Required, MaxLength(50)] public string MasterType { get; set; } = "";
        [Required, MaxLength(50)] public string Code { get; set; } = "";
        [Required, MaxLength(150)] public string Name { get; set; } = "";
        [MaxLength(500)] public string? Description { get; set; }
        public int SortOrder { get; set; }
    }

    public class TransportRoute : TransportAuditableEntity
    {
        [Required, MaxLength(30)] public string RouteCode { get; set; } = "";
        [Required, MaxLength(150)] public string RouteName { get; set; } = "";
        [MaxLength(250)] public string? StartingPoint { get; set; }
        [MaxLength(250)] public string? EndingPoint { get; set; }
        public decimal? TotalDistanceKm { get; set; }
        public int? EstimatedMinutes { get; set; }
        public ICollection<TransportRouteStop> Stops { get; set; } = new List<TransportRouteStop>();
    }

    public class TransportStop : TransportAuditableEntity
    {
        [Required, MaxLength(30)] public string StopCode { get; set; } = "";
        [Required, MaxLength(150)] public string StopName { get; set; } = "";
        [MaxLength(500)] public string? Address { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }

    public class TransportRouteStop
    {
        public int Id { get; set; }
        public int RouteId { get; set; }
        public TransportRoute? Route { get; set; }
        public int StopId { get; set; }
        public TransportStop? Stop { get; set; }
        public int SequenceNo { get; set; }
        public decimal? DistanceFromPreviousKm { get; set; }
        public TimeOnly? PickupTime { get; set; }
        public TimeOnly? DropTime { get; set; }
        public bool IsPickupAllowed { get; set; } = true;
        public bool IsDropAllowed { get; set; } = true;
    }

    public class TransportZone : TransportAuditableEntity
    {
        [Required, MaxLength(30)] public string ZoneCode { get; set; } = "";
        [Required, MaxLength(150)] public string ZoneName { get; set; } = "";
        public ICollection<TransportZoneStop> Stops { get; set; } = new List<TransportZoneStop>();
    }

    public class TransportZoneStop
    {
        public int Id { get; set; }
        public int ZoneId { get; set; }
        public TransportZone? Zone { get; set; }
        public int StopId { get; set; }
        public TransportStop? Stop { get; set; }
    }

   

    public class TransportDriver : TransportAuditableEntity
    {
        [Required, MaxLength(150)] public string DriverName { get; set; } = "";
        [MaxLength(20)] public string? MobileNumber { get; set; }
        [MaxLength(30)] public string? LicenceNumber { get; set; }
        public DateOnly? LicenceExpiryDate { get; set; }
        [MaxLength(500)] public string? Address { get; set; }
    }

    public class TransportVehicleAssignment : TransportAuditableEntity
    {
        public int VehicleId { get; set; }
        public int? DriverId { get; set; }
        public int? RouteId { get; set; }
        public DateOnly EffectiveFrom { get; set; }
        public DateOnly? EffectiveTo { get; set; }
        [MaxLength(100)] public string? ShiftName { get; set; }
    }

    public class TransportFeeConfig : TransportAuditableEntity
    {
        public int AcademicYearId { get; set; } // Map to existing Shikhsa academic year.
        public int FeeTypeId { get; set; }      // Map to existing fee type if applicable.
        public int FeeBasisId { get; set; }
        public int CalculationRuleId { get; set; }
        public int BillingFrequencyId { get; set; }
        public int? DirectionId { get; set; }
        public int PricingModeId { get; set; }
        public DateOnly EffectiveFrom { get; set; }
        public DateOnly EffectiveTo { get; set; }
        public decimal? FixedAmount { get; set; }
        public decimal? PerKmRate { get; set; }
        public decimal? PerTripRate { get; set; }
        public decimal? MinimumFee { get; set; }
        public decimal? MaximumFee { get; set; }
        public decimal? TwoWayMultiplier { get; set; }
        public decimal? TwoWayAdditionalAmount { get; set; }
        public long? FeeHeadingId { get; set; }

        [ForeignKey(nameof(FeeHeadingId))]
        public virtual FeeHeading? FeeHeading { get; set; }

        public virtual ICollection<TransportFeeConfigVehicle> Vehicles
        { get; set; } = new List<TransportFeeConfigVehicle>();
        public ICollection<TransportFeeSlab> Slabs { get; set; } = new List<TransportFeeSlab>();
    }

    public class TransportFeeSlab
    {
        public int Id { get; set; }
        public int FeeConfigId { get; set; }
        public TransportFeeConfig? FeeConfig { get; set; }
        public decimal MinKm { get; set; }
        public decimal MaxKm { get; set; }
        public decimal Fee { get; set; }
        public int SortOrder { get; set; }
    }

    //public class StudentTransportAssignment : TransportAuditableEntity
    //{
    //    public long StudentId { get; set; } // Scalar reference to existing student PK.
    //    public int AcademicYearId { get; set; }
    //    public int AssignmentModeId { get; set; }
    //    public int? RouteId { get; set; }
    //    public int? PickupStopId { get; set; }
    //    public int? DropStopId { get; set; }
    //    public int? ZoneId { get; set; }
    //    public int? VehicleId { get; set; }
    //    public int DirectionId { get; set; }
    //    public DateOnly EffectiveFrom { get; set; }
    //    public DateOnly? EffectiveTo { get; set; }
    //    public int? FeeConfigId { get; set; }
    //    public decimal? AgreedFee { get; set; }
    //    [MaxLength(500)] public string? Remarks { get; set; }
    //}

    public class StudentTransportAssignmentHistory
    {
        public long Id { get; set; }
        public int AssignmentId { get; set; }
        public long StudentId { get; set; }
        [Required, MaxLength(40)] public string Action { get; set; } = "";
        public string? OldValuesJson { get; set; }
        public string? NewValuesJson { get; set; }
        [MaxLength(450)] public string? ChangedBy { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }

    public class TransportBillingPeriod : TransportAuditableEntity
    {
        public int AcademicYearId { get; set; }
        public int BillingFrequencyId { get; set; }
        [Required, MaxLength(80)] public string PeriodName { get; set; } = "";
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public DateOnly DueDate { get; set; }
        public bool IsLocked { get; set; }
    }

    public class TransportFeeDemand : TransportAuditableEntity
    {
        public long StudentId { get; set; }
        public int AcademicYearId { get; set; }
        public int AssignmentId { get; set; }
        public int BillingPeriodId { get; set; }
        public int FeeConfigId { get; set; }
        public decimal GrossAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal AdjustmentAmount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public DateOnly DueDate { get; set; }
        [MaxLength(30)] public string Status { get; set; } = "Pending";
        [MaxLength(100)] public string? CalculationReference { get; set; }
    }

    public class TransportFeeAdjustment : TransportAuditableEntity
    {
        public int DemandId { get; set; }
        public int AdjustmentTypeId { get; set; }
        public decimal Amount { get; set; }
        [Required, MaxLength(500)] public string Reason { get; set; } = "";
        public bool IsApproved { get; set; }
        [MaxLength(450)] public string? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }

    public class TransportFeeLedgerEntry
    {
        public long Id { get; set; }
        public long StudentId { get; set; }
        public int? DemandId { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
        [Required, MaxLength(30)] public string TransactionType { get; set; } = "";
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        [MaxLength(250)] public string? Reference { get; set; }
        [MaxLength(450)] public string? CreatedBy { get; set; }
    }
    public class TransportFeeCalculationRequest
    {
        public int FeeConfigId { get; set; }

        public decimal DistanceKm { get; set; }

        public int? DirectionId { get; set; }

        public byte TripNo { get; set; }

        public int BillingDays { get; set; }

        public int TotalPeriodDays { get; set; }
    }

    public class TransportFeeCalculationResult
    {
        public int FeeConfigId { get; set; }

        public decimal DistanceKm { get; set; }

        public decimal BaseFee { get; set; }

        public decimal DirectionFee { get; set; }

        public decimal ProratedFee { get; set; }

        public decimal FinalFee { get; set; }

        public int BillingDays { get; set; }

        public int TotalPeriodDays { get; set; }
    }
   

    public class TransportFeeBasis : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        public bool RequiresRoute { get; set; }
        public bool RequiresStop { get; set; }
        public bool RequiresDistance { get; set; }
        public bool RequiresZone { get; set; }
        public bool RequiresTrip { get; set; }

        public int SortOrder { get; set; }
       
    }

    public class TransportCalculationRule : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        public bool RequiresSlabs { get; set; }
        public bool RequiresPerKmRate { get; set; }
        public bool RequiresPerTripRate { get; set; }
        public bool RequiresFixedAmount { get; set; }

        public int SortOrder { get; set; }
        
    }
    public class TransportVehicle : BaseEntity
    {
        [Key]
        public int VehicleId { get; set; }

        [Required]
        [StringLength(30)]
        public string VehicleNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string VehicleName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? VehicleType { get; set; }

        [StringLength(100)]
        public string? Make { get; set; }

        [StringLength(100)]
        public string? Model { get; set; }

        [StringLength(50)]
        public string? RegistrationNumber { get; set; }

        public int? SeatingCapacity { get; set; }

        public int? ManufacturingYear { get; set; }

        [StringLength(100)]
        public string? InsuranceNumber { get; set; }

        public DateTime? InsuranceExpiryDate { get; set; }

        public DateTime? FitnessExpiryDate { get; set; }

        public DateTime? PermitExpiryDate { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        public virtual ICollection<TransportFeeConfigVehicle> FeeConfigurations
        { get; set; } = new List<TransportFeeConfigVehicle>();
    }

    public class TransportFeeConfigVehicle : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TransportFeeConfigId { get; set; }

        [ForeignKey(nameof(TransportFeeConfigId))]
        public virtual TransportFeeConfig? FeeConfig { get; set; }

        [Required]
        public int VehicleId { get; set; }

        [ForeignKey(nameof(VehicleId))]
        public virtual TransportVehicle? Vehicle { get; set; }
    }
    //public class StudentTransportAssignment : BaseEntity
    //{
    //    [Key]
    //    public int Id { get; set; }

    //    [Required]
    //    public long StudentId { get; set; }

    //    [ForeignKey(nameof(StudentId))]
    //    public virtual Tbl_Students? Student { get; set; }

    //    [Required]
    //    public int AcademicYearId { get; set; }

    //    [ForeignKey(nameof(AcademicYearId))]
    //    public virtual Batches? AcademicYear { get; set; }

    //    [Required]
    //    public int VehicleId { get; set; }

    //    [ForeignKey(nameof(VehicleId))]
    //    public virtual TransportVehicle? Vehicle { get; set; }

    //    public int? TransportFeeConfigId { get; set; }

    //    [ForeignKey(nameof(TransportFeeConfigId))]
    //    public virtual TransportFeeConfig? FeeConfig { get; set; }

    //    [Required]
    //    public DateOnly EffectiveFrom { get; set; }

    //    public DateOnly? EffectiveTo { get; set; }
    //}

    public class StudentTransportAssignment : BaseEntity
    {
        [Key]
        public int Id { get; set; }  // int hi rakhein

        public long StudentId { get; set; }

        public int AcademicYearId { get; set; }

        public int VehicleId { get; set; }

        public int? TransportFeeConfigId { get; set; }

        public DateOnly EffectiveFrom { get; set; }

        public DateOnly? EffectiveTo { get; set; }
    }
    public class StudentTransportAssignmentFee:BaseEntity
    {
        public int Id { get; set; }

        public int AssignmentId { get; set; }

        public int TransportFeeConfigId { get; set; }

        public StudentTransportAssignment? Assignment { get; set; }

        public TransportFeeConfig? TransportFeeConfig { get; set; }
    }
}
