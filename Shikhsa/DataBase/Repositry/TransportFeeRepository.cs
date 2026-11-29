using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;   // NuGet: System.Data.SqlClient (ya Microsoft.Data.SqlClient)
using System.Linq;
using Dapper;
using Shikhsa.Models;
using Shikhsa.ViewModels;


namespace Shiksha.Repository
{
    public class TransportFeeRepository
    {
        private const int AcademicStartMonth = 4;   // April; apne school ke hisab se badlein
        private readonly string _cs;

        public TransportFeeRepository(string connectionString)
        {
            _cs = connectionString;
        }

        private IDbConnection Db() => new SqlConnection(_cs);
        private const CommandType SP = CommandType.StoredProcedure;

        // month ko academic-year order (1..12) me convert karta hai
        private static int MonthIdx(int month) => ((month - AcademicStartMonth + 12) % 12) + 1;

        // NULL/NULL = pura year
        //private static Tuple<int, int> MonthRange(byte? from, byte? to) =>
        //    (from.HasValue && to.HasValue)
        //        ? Tuple.Create(MonthIdx(from.Value), MonthIdx(to.Value))
        //        : Tuple.Create(1, 12);

        //// ---------- School Master ----------
        //public byte GetFeeBasis()
        //{
        //    using (var c = Db())
        //        return c.ExecuteScalar<byte>("usp_TransportFee_GetBasis", commandType: SP);
        //}

        //public void SaveFeeBasis(byte basis)
        //{
        //    using (var c = Db())
        //        c.Execute("usp_TransportFee_SaveBasis", new { Basis = basis }, commandType: SP);
        //}

        //// ---------- Vehicles ----------
        //public IEnumerable<DataListItem> GetVehicles()
        //{
        //    using (var c = Db())
        //        return c.Query<DataListItem>("usp_TransportFee_GetVehicles", commandType: SP).ToList();
        //}

        //// ---------- Read ----------
        //public IEnumerable<TransportFeeConfig> GetByYear(int academicYearId)
        //{
        //    using (var c = Db())
        //    using (var g = c.QueryMultiple("usp_TransportFee_GetByYear", new { AcademicYearId = academicYearId }, commandType: SP))
        //    {
        //        var list = g.Read<TransportFeeConfig>().ToList();
        //        var det = g.Read<TransportFeeDetail>().ToLookup(x => x.ConfigId);
        //        foreach (var f in list) f.Details = det[f.ConfigId].ToList();
        //        return list;
        //    }
        //}

        //public TransportFeeConfig GetById(int configId)
        //{
        //    using (var c = Db())
        //    using (var g = c.QueryMultiple("usp_TransportFee_GetById", new { ConfigId = configId }, commandType: SP))
        //    {
        //        var cfg = g.ReadFirstOrDefault<TransportFeeConfig>();
        //        if (cfg != null) cfg.Details = g.Read<TransportFeeDetail>().ToList();
        //        return cfg;
        //    }
        //}

        //// ---------- Validation ----------
        //public List<string> Validate(TransportFeeConfig cfg)
        //{
        //    var err = new List<string>();
        //    if (cfg.Details == null) cfg.Details = new List<TransportFeeDetail>();

        //    if (cfg.FeeBasis != GetFeeBasis())
        //        err.Add("Fee basis School Master ke basis se match nahi karta.");

        //    if (cfg.FromMonth.HasValue != cfg.ToMonth.HasValue)
        //        err.Add("From Month aur To Month dono select karein, ya dono khali chhodein (pura year).");

        //    if (cfg.MaxFee.HasValue && cfg.MaxFee < 0) err.Add("Max Fee negative nahi ho sakti.");

        //    if (cfg.Details.Count == 0 && !(cfg.PerKmRate > 0))
        //        err.Add("Kam se kam ek slab/trip fee ya Per-KM rate dein.");

        //    // slab checks (trip-wise group karke)
        //    foreach (var grp in cfg.Details.GroupBy(d => d.TripNo))
        //    {
        //        if (cfg.FeeBasis == 2 && grp.Key == 0) err.Add("Trip basis me Trip No zaroori hai.");

        //        var ranged = grp.Where(d => d.MinKm.HasValue || d.MaxKm.HasValue).OrderBy(d => d.MinKm).ToList();
        //        foreach (var d in ranged)
        //            if (!d.MinKm.HasValue || !d.MaxKm.HasValue || d.MinKm > d.MaxKm)
        //                err.Add($"Trip {grp.Key}: slab {d.MinKm}-{d.MaxKm} galat hai.");

        //        for (int i = 1; i < ranged.Count; i++)
        //            if (ranged[i].MinKm <= ranged[i - 1].MaxKm)
        //                err.Add($"Trip {grp.Key}: slabs overlap ho rahe hain ({ranged[i - 1].MinKm}-{ranged[i - 1].MaxKm} / {ranged[i].MinKm}-{ranged[i].MaxKm}).");

        //        if (ranged.Count > 0 && grp.Count() > ranged.Count)
        //            err.Add($"Trip {grp.Key}: flat fee aur slab ek saath nahi ho sakte.");
        //    }

        //    // same vehicle + year + option + fee type me month period overlap
        //    using (var c = Db())
        //    {
        //        var others = c.Query<TransportFeeConfig>("usp_TransportFee_GetPeriods", new
        //        {
        //            cfg.AcademicYearId,
        //            cfg.VehicleId,
        //            cfg.OptionId,
        //            cfg.FeeTypeId,
        //            cfg.ConfigId
        //        }, commandType: SP);

        //        var mine = MonthRange(cfg.FromMonth, cfg.ToMonth);
        //        foreach (var o in others)
        //        {
        //            var theirs = MonthRange(o.FromMonth, o.ToMonth);
        //            if (mine.Item1 <= theirs.Item2 && theirs.Item1 <= mine.Item2)
        //            {
        //                err.Add("Is vehicle ki is Academic Year me in months ke liye fee pehle se configured hai.");
        //                break;
        //            }
        //        }
        //    }
        //    return err;
        //}

        //// ---------- Save ----------
        //public int Save(TransportFeeConfig cfg, int userId)
        //{
        //    var dt = new DataTable();
        //    dt.Columns.Add("TripNo", typeof(byte));
        //    dt.Columns.Add("MinKm", typeof(decimal));
        //    dt.Columns.Add("MaxKm", typeof(decimal));
        //    dt.Columns.Add("Fee", typeof(decimal));
        //    foreach (var d in cfg.Details)
        //        dt.Rows.Add(d.TripNo, (object)d.MinKm ?? DBNull.Value, (object)d.MaxKm ?? DBNull.Value, d.Fee);

        //    var p = new DynamicParameters();
        //    p.Add("ConfigId", cfg.ConfigId);
        //    p.Add("AcademicYearId", cfg.AcademicYearId);
        //    p.Add("VehicleId", cfg.VehicleId);
        //    p.Add("FeeTypeId", cfg.FeeTypeId);
        //    p.Add("OptionId", cfg.OptionId);
        //    p.Add("FeeBasis", cfg.FeeBasis);
        //    p.Add("PerKmRate", cfg.PerKmRate);
        //    p.Add("MaxFee", cfg.MaxFee);
        //    p.Add("FromMonth", cfg.FromMonth);
        //    p.Add("ToMonth", cfg.ToMonth);
        //    p.Add("UserId", userId);
        //    p.Add("Details", dt.AsTableValuedParameter("dbo.TransportFeeDetailType"));

        //    using (var c = Db())
        //    {
        //        cfg.ConfigId = c.ExecuteScalar<int>("usp_TransportFee_Save", p, commandType: SP);
        //        return cfg.ConfigId;
        //    }
        //}

        //public void Delete(int configId)
        //{
        //    using (var c = Db())
        //        c.Execute("usp_TransportFee_Delete", new { ConfigId = configId }, commandType: SP);
        //}

        //// ---------- Fee calculation ----------
        //public decimal? CalculateFee(int academicYearId, int vehicleId, int optionId, byte tripNo, decimal km, int month)
        //{
        //    var cfg = GetByYear(academicYearId)
        //        .Where(x => x.VehicleId == vehicleId && x.OptionId == optionId)
        //        .FirstOrDefault(x =>
        //        {
        //            var r = MonthRange(x.FromMonth, x.ToMonth);
        //            var m = MonthIdx(month);
        //            return m >= r.Item1 && m <= r.Item2;
        //        });
        //    if (cfg == null) return null;

        //    decimal? fee = null;
        //    var rows = cfg.Details.Where(d => cfg.FeeBasis == 2 ? d.TripNo == tripNo : d.TripNo == 0).ToList();

        //    var slab = rows.FirstOrDefault(d => d.MinKm.HasValue && km >= d.MinKm && km <= d.MaxKm);
        //    if (slab != null) fee = slab.Fee;
        //    else
        //    {
        //        var flat = rows.FirstOrDefault(d => !d.MinKm.HasValue && !d.MaxKm.HasValue);
        //        if (flat != null) fee = flat.Fee;
        //        else if (cfg.PerKmRate.HasValue) fee = cfg.PerKmRate.Value * km;
        //    }
        //    if (fee == null) return null;
        //    if (cfg.MaxFee.HasValue && fee > cfg.MaxFee) fee = cfg.MaxFee;   // vehicle cap
        //    return Math.Round(fee.Value, 2);
        //}
        
    }
}