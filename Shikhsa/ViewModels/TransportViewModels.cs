using Microsoft.AspNetCore.Mvc.Rendering;
using Shikhsa.Models;
using System.ComponentModel.DataAnnotations;

namespace Shikhsa.ViewModels
{
    public class TransportFeeConfigFormVM
    {
        public int Id { get; set; }

        [Required] public int AcademicYearId { get; set; }
        [Required] public int FeeTypeId { get; set; }
        [Required] public int FeeBasisId { get; set; }
        [Required] public int CalculationRuleId { get; set; }
        [Required] public int BillingFrequencyId { get; set; }
        public int? DirectionId { get; set; }
        [Required] public int PricingModeId { get; set; }
        [Required] public DateOnly EffectiveFrom { get; set; }
        [Required] public DateOnly EffectiveTo { get; set; }
        [Range(0, 10000000)] public decimal? FixedAmount { get; set; }
        [Range(0, 10000000)] public decimal? PerKmRate { get; set; }
        [Range(0, 10000000)] public decimal? PerTripRate { get; set; }
        [Range(0, 10000000)] public decimal? MinimumFee { get; set; }
        [Range(0, 10000000)] public decimal? MaximumFee { get; set; }
        [Range(0, 100)] public decimal? TwoWayMultiplier { get; set; }
        [Range(0, 10000000)] public decimal? TwoWayAdditionalAmount { get; set; }
        public string? AcademicYearName { get; set; }
        public string? FeeTypeName { get; set; }
        public string? FeeBasisName { get; set; }
        public string? CalculationRuleName { get; set; }
        public long? FeeHeadingId { get; set; }
        public string? FeeHeadingName { get; set; }
        public List<TransportFeeSlabInputVM> Slabs { get; set; } = new();
    }

    public class TransportFeeSlabInputVM
    {
        [Range(0, 100000)] public decimal MinKm { get; set; }
        [Range(0, 100000)] public decimal MaxKm { get; set; }
        [Range(0, 10000000)] public decimal Fee { get; set; }
    }

    public class TransportFeeConfigPageVM
    {
        public TransportFeeConfigFormVM Form { get; set; } = new();
        public List<TransportFeeConfigListItemVM> Items { get; set; } = new();
        public List<SelectListItem> AcademicYears { get; set; } = new();
        public List<DataListItem> FeeTypes { get; set; } = new();
        public List<SelectListItem> FeeBases { get; set; } = new();
        public List<SelectListItem> CalculationRules { get; set; } = new();
        public List<SelectListItem> BillingFrequencies { get; set; } = new();
        public List<DataListItem> Directions { get; set; } = new();
        public List<DataListItem> PricingModes { get; set; } = new();
        public List<FeeHeading> feeHeadings { get; set; } = new();
    }

   public class TransportFeeConfigListItemVM
        {
            public int Id { get; set; }

            public int AcademicYearId { get; set; }
            public string AcademicYearName { get; set; } = string.Empty;

            public int FeeTypeId { get; set; }
            public string FeeTypeName { get; set; } = string.Empty;

            public int FeeBasisId { get; set; }
            public string FeeBasisName { get; set; } = string.Empty;

            public int CalculationRuleId { get; set; }
            public string CalculationRuleName { get; set; } = string.Empty;
            public int DirectionId { get; set; }
            public string DirectionName { get; set; } = string.Empty;
            public int PricingModeId {get; set; }
            public string PricingModeName { get; set; } = string.Empty;
            public string Frequency { get; set; } = string.Empty;
            public string FixedAmounts { get; set; } = string.Empty;
            public string PerKMRate { get; set; } = string.Empty;
            public string PerTripRate { get; set; } = string.Empty;
            public string MinimumAmount { get; set; } = string.Empty;
            public string MaximumAmount { get; set; } = string.Empty;
            public string TwoWayMultiplier { get; set; } = string.Empty;
            public string TwoWayAdditionalAmount { get; set; } = string.Empty;
        public long? FeeHeadingId { get; set; }
        public string FeeHeadingName { get; set; } = string.Empty;
        //public DateTime EffectiveFrom { get; set; }
        //public DateTime? EffectiveTo { get; set; }
        public DateOnly EffectiveFrom { get; set; }
            public DateOnly EffectiveTo { get; set; }

            public bool IsActive { get; set; }

            public DateTime AddedDate { get; set; }
        }
    //public class StudentTransportAssignmentRowViewModel
    //{
    //    public int Id { get; set; }
    //    public long StudentId { get; set; }
    //    public int AcademicYearId { get; set; }
    //    public int VehicleId { get; set; }
    //    public string VehicleNumber { get; set; } = "";
    //    public int? TransportFeeConfigId { get; set; }
    //    public DateOnly EffectiveFrom { get; set; }
    //    public DateOnly? EffectiveTo { get; set; }
    //}
    public class StudentTransportAssignmentRowViewModel
    {
        public int Id { get; set; }

        public string StudentName { get; set; } = "";

        public string ClassSection { get; set; } = "";

        public string AcademicYear { get; set; } = "";

        public string VehicleNumber { get; set; } = "";

        public string FeeNames { get; set; } = "";

        public DateOnly EffectiveFrom { get; set; }

        public DateOnly? EffectiveTo { get; set; }
    }
    //public class StudentTransportAssignmentViewModel
    //{
    //    public StudentTransportAssignment Form { get; set; } = new();

    //    public List<StudentTransportAssignmentRowViewModel> Assignments
    //    { get; set; } = new();

    //    public List<SelectListItem> Students { get; set; } = new();

    //    public List<Batches> AcademicYears { get; set; } = new();

    //    public List<SelectListItem> Vehicles { get; set; } = new();

    //    public List<SelectListItem> FeeConfigurations { get; set; } = new();
    //}
    public class TransportBulkStudentViewModel
    {
        public long StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? FatherName { get; set; }
        public string? ClassSection { get; set; }
        public string? Address { get; set; }
        public decimal? DistanceFromSchool { get; set; }
        public List<int> AssignedFeeIds { get; set; } = new();
        public List<dynamic> AssignedFees { get; set; } = new();
        public bool HasTransportAssigned => AssignedFeeIds.Any();
    }
    public class StudentTransportAssignmentViewModel
    {
        public StudentTransportAssignment Form { get; set; } = new();

        public List<SelectListItem> Students { get; set; } = new();

        public List<Batches> AcademicYears { get; set; } = new();

        public List<DataListItem> Classes { get; set; } = new();

        public List<SelectListItem> Vehicles { get; set; } = new();

        public List<SelectListItem> FeeConfigurations { get; set; } = new();

        public List<StudentTransportAssignmentRowViewModel> Assignments { get; set; } = new();

        public List<int> SelectedFeeIds { get; set; } = new();

        public int? SelectedClassId { get; set; }
    }
}
