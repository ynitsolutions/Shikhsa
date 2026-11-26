using Shikhsa.Models.Common;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Shikhsa.Models
{
   

    public class TransportFeeDetail
    {
        [Key]
        public int DetailId { get; set; }
        public int ConfigId { get; set; }
        public byte TripNo { get; set; }          // 0 = Distance basis
        public decimal? MinKm { get; set; }
        public decimal? MaxKm { get; set; }
        [Range(0, 1000000)]
        public decimal Fee { get; set; }
    }

    //public class TransportFeeConfig:BaseEntity
    //{
    //    [Key]
    //    public int ConfigId { get; set; }
    //    [Required] public int AcademicYearId { get; set; }
    //    [Required] public int VehicleId { get; set; }
    //    public string VehicleName { get; set; }       // list ke liye (join se)
    //    public int? FeeTypeId { get; set; }           // existing "Fee Type" dropdown
    //    public int OptionId { get; set; }             // existing "Transport Option" (One Way / Two Way...)
    //    public byte FeeBasis { get; set; }
    //    public decimal? PerKmRate { get; set; }
    //    public decimal? MaxFee { get; set; }
    //    public byte? FromMonth { get; set; }
    //    public byte? ToMonth { get; set; }
    //    public List<TransportFeeDetail> Details { get; set; } = new List<TransportFeeDetail>();
    //}

    //public class VehicleItem
    //{
    //    public int VehicleId { get; set; }
    //    public string VehicleName { get; set; }       // e.g. "UP78 AB 1234"
    //}
}