using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Shikhsa.Helpers;
using Shikhsa.Models;
using Shikhsa.Models.Certificate;
using Shikhsa.Models.Common;
using Shikhsa.Models.Notification;
using Shikhsa.Models.Payment;
using Shikhsa.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Emit;

namespace Shikhsa.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor httpContextAccessor)
            : base(options) { _httpContextAccessor = httpContextAccessor;
            Database.SetCommandTimeout(120);
        }

        public DbSet<Menu> Menus { get; set; }
        public DbSet<RoleMenu> RoleMenus { get; set; }
        public DbSet<Language> Languages { get; set; }

        public DbSet<Translation> Translations { get; set; }
        public DbSet<RoleMenuPermission> RoleMenuPermissions{ get; set; }
        public DbSet<DataList> DataLists { get; set; }
        public DbSet<Batches> Batches { get; set; }
        public DbSet<SchoolMaster> SchoolMasters { get; set; }
        public DbSet<DataListItem> DataListItems { get; set; }
        public DbSet<Tbl_StudentsRegistrations> Tbl_StudentsRegistrations { get; set; }
        public DbSet<Tbl_Parents> Tbl_Parents { get; set; }
        public DbSet<Tbl_StudentDocument> Tbl_StudentDocument { get; set; }
        public DbSet<Tbl_PreviousSchoolRecord> Tbl_PreviousSchoolRecord { get; set; }
        public DbSet<Tbl_Students> Tbl_Students { get; set; }
        public DbSet<EmailLog> EmailLogs { get; set; }
        public DbSet<SubjectMasters> SubjectMasters { get; set; }
        public DbSet<ClassBatchSubjectHeader> ClassBatchSubjectHeaders { get; set; }
        public DbSet<ClassBatchSubjectDetail> ClassBatchSubjectDetails { get; set; }
        public DbSet<ExamCategory> ExamCategories { get; set; }
        public DbSet<StaffMaster> StaffMasters { get; set; }

        public DbSet<StaffAcademic> StaffAcademics { get; set; }

        public DbSet<StaffExperience> StaffExperiences { get; set; }

        public DbSet<StaffDocument> StaffDocuments { get; set; }

        public DbSet<StaffEmergencyContact> StaffEmergencyContacts { get; set; }

        public DbSet<StaffLeaveSetting> StaffLeaveSettings { get; set; }
        public DbSet<ScholasticExam> scholasticExams { get; set; }
        public DbSet<ClassTeacherSubjectAssignment> ClassTeacherSubjectAssignments { get; set; }
        public DbSet<ClassTeacher> ClassTeachers { get; set; }
        public DbSet<GradingCriteria> GradingCriteria { get; set; }
        public DbSet<AttendanceType> AttendanceTypes { get; set; }

        public DbSet<StaffAttendance> StaffAttendances { get; set; }
        public DbSet<NotificationTemplate> NotificationTemplates { get; set; }

        public DbSet<NotificationCategory> NotificationCategories { get; set; }

        public DbSet<NotificationPlaceholder> NotificationPlaceholders { get; set; }

        public DbSet<NotificationLog> NotificationLogs { get; set; }
        public DbSet<NotificationTemplateCategory> NotificationTemplateCategories { get; set; }
        public DbSet<FeeHeading> FeeHeadings { get; set; }

        public DbSet<FeeFrequency> FeeFrequencies { get; set; }
        public DbSet<TuitionFeePlan> TuitionFeePlans  { get; set; }
        public DbSet<TransportFeePlan> TransportFeePlans { get; set; }
        public DbSet<HostelFeePlan> HostelFeePlans { get; set; }
        public DbSet<CoScholasticArea> CoScholasticAreas { get; set; }

        public DbSet<CoScholastic> CoScholastics { get; set; }
        public DbSet<Tbl_ExamObtainedMarks> ExamObtainedMarks { get; set; }
        public DbSet<StudentExamSummary> StudentExamSummaries { get; set; }
        public DbSet<CoScholasticGrade> CoScholasticGrades { get; set; }
        public DbSet<StudentAttendance> StudentAttendances { get; set; }
        public DbSet<ReportCardSetting> ReportCardSettings { get; set; }
        #region Fee
        public DbSet<StudentFee> StudentFees { get; set; }
        public DbSet<FeeReceipt> FeeReceipt { get; set; }
        public DbSet<FeeReceiptDetail> FeeReceiptDetail { get; set; }
        public DbSet<PaymentTransactionDetail> PaymentTransactionDetail { get; set; }
        public DbSet<PaymentTransactionFeeDetail> PaymentTransactionFeeDetail { get; set; }
        public DbSet<StudentFeeCredit> StudentFeeCredit { get; set; }
        public DbSet<StudentFeeCreditAdjustment> StudentFeeCreditAdjustment { get; set; }
        public DbSet<StudentUnpaidFeeSPResult> StudentUnpaidFeeSPResults{ get; set; }
        public DbSet<PaymentGatewaySetting> PaymentGatewaySettings { get; set; }
        public DbSet<Certificates> Certificates { get; set; }
        public DbSet<CertificateTemplate> CertificateTemplates { get; set; } = null!;
        public DbSet<CertificateTemplateCategory> CertificateTemplateCategories { get; set; } = null!;
        public DbSet<GeneratedCertificate> GeneratedCertificates { get; set; } = null!;
        public DbSet<CertificateTypeMaster> CertificateTypes { get; set; } = null!;
        public DbSet<SchoolEmailSetting> SchoolEmailSettings { get; set; } = null!;
        public DbSet<PaymentGatewaySettingValue> PaymentGatewaySettingValues { get; set; }
        public DbSet<LeaveApplication> LeaveApplications { get; set; }
        public DbSet<TransportFeeConfig> TransportFeeConfig { get; set; }
        public DbSet<TransportFeeDetail> TransportFeeConfigDetails { get; set; }
        public DbSet<TransportFeeBasis> TransportFeeBases { get; set; }
        public DbSet<TransportCalculationRule> TransportCalculationRules { get; set; }
        public DbSet<TransportVehicle> TransportVehicles { get; set; }

        public DbSet<TransportFeeConfigVehicle> TransportFeeConfigVehicles { get; set; }
        public DbSet<StudentTransportAssignment> StudentTransportAssignments{ get; set; }
        #endregion Fee
        protected override void OnModelCreating(ModelBuilder builder)
        {

            foreach (var entity in builder.Model.GetEntityTypes())
            {
                System.Diagnostics.Debug.WriteLine(entity.ClrType.FullName);
            }

            base.OnModelCreating(builder);

            // Ignore MigrationOperation entity - it shouldn't be persisted
            builder.Ignore<MigrationOperation>();

            builder.Entity<Menu>()
                .HasOne(m => m.Parent)
                .WithMany(m => m.Children)
                .HasForeignKey(m => m.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            // ... rest of your configuration
     

        

            //builder.Entity<Menu>()
            //    .HasOne(m => m.Parent)
            //    .WithMany(m => m.Children)
            //    .HasForeignKey(m => m.ParentId)
            //    .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<RoleMenu>()
                .HasOne(rm => rm.Role)
                .WithMany()
                .HasForeignKey(rm => rm.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<RoleMenu>()
                .HasOne(rm => rm.Menu)
                .WithMany(m => m.RoleMenus)
                .HasForeignKey(rm => rm.MenuId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<RoleMenu>()
                .HasIndex(rm => new { rm.RoleId, rm.MenuId })
                .IsUnique();
            builder.Entity<DataListItem>()
                .HasOne(x => x.DataList)
                .WithMany(x => x.DataListItems)
                .HasForeignKey(x => x.DataListId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<StaffMaster>()
.HasIndex(x => x.AadhaarNumber)
.IsUnique();
            builder.Entity<StaffMaster>().ToTable("StaffMaster");
            builder.Entity<StaffAcademic>().ToTable("StaffAcademic");
            builder.Entity<StaffExperience>().ToTable("StaffExperience");
            builder.Entity<StaffDocument>().ToTable("StaffDocument");
            builder.Entity<StaffEmergencyContact>().ToTable("StaffEmergencyContact");
            builder.Entity<StaffLeaveSetting>().ToTable("StaffLeaveSetting");
            builder.Entity<StaffMaster>().HasIndex(x => x.Email).IsUnique();

            builder.Entity<StaffMaster>().HasIndex(x => x.MobileNo).IsUnique();

            builder.Entity<StaffMaster>().HasIndex(x => x.StaffCode).IsUnique();

            builder.Entity<StaffMaster>().HasIndex(x => x.AadhaarNumber).IsUnique();
            builder.Entity<StaffMaster>().HasOne<StaffMaster>().WithMany().HasForeignKey(x => x.ReportingStaffId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<StaffMaster>().HasOne(s => s.User) .WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.SetNull);
            foreach (var property in builder.Model.GetEntityTypes().SelectMany(t => t.GetProperties()).Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }
            builder.Entity<GradingCriteria>().HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId);

            builder.Entity<GradingCriteria>().HasOne(x => x.Class).WithMany().HasForeignKey(x => x.ClassId);

            builder.Entity<GradingCriteria>().HasOne(x => x.Term).WithMany().HasForeignKey(x => x.TermId);
            builder.Entity<StaffAttendance>().HasOne(x => x.Staff).WithMany().HasForeignKey(x => x.StaffId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StaffAttendance>().HasOne(x => x.AttendanceType).WithMany().HasForeignKey(x => x.AttendanceTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<StaffAttendance>().HasIndex(x => new{ x.StaffId,x.AttendanceDate}).IsUnique();
            builder.Entity<ClassTeacherSubjectAssignment>().HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ClassTeacherSubjectAssignment>().HasOne(x => x.Subject).WithMany().HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ClassTeacherSubjectAssignment>().HasOne(x => x.Staff).WithMany().HasForeignKey(x => x.StaffId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<NotificationCategory>().HasIndex(x => x.CategoryCode).IsUnique();

            builder.Entity<NotificationTemplate>().HasIndex(x => x.TemplateCode).IsUnique();

            builder.Entity<NotificationPlaceholder>().HasIndex(x => x.PlaceholderCode).IsUnique();

            builder.Entity<NotificationTemplateCategory>().HasKey(x => new { x.NotificationTemplateId, x.NotificationCategoryId });
            // ApplicationNo must be unique
            builder.Entity<Tbl_StudentsRegistrations>().HasAlternateKey(x => x.ApplicationNo);

            // Tbl_Students -> Tbl_StudentsRegistrations
            builder.Entity<Tbl_Students>().HasOne(x => x.StudentRegistration).WithMany(x => x.Students).HasForeignKey(x => x.ApplicationNo).HasPrincipalKey(x => x.ApplicationNo).OnDelete(DeleteBehavior.Restrict);

            // Student Document -> Registration
           builder.Entity<Tbl_StudentDocument>().HasOne(x => x.StudentRegistration).WithMany().HasForeignKey(x => x.ApplicationNo).HasPrincipalKey(x => x.ApplicationNo).OnDelete(DeleteBehavior.Restrict);

            // Previous School Record -> Registration
            builder.Entity<Tbl_PreviousSchoolRecord>().HasOne(x => x.StudentRegistration).WithMany().HasForeignKey(x => x.ApplicationNo).HasPrincipalKey(x => x.ApplicationNo).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<NotificationPlaceholder>().HasOne(x => x.NotificationCategory).WithMany(x => x.NotificationPlaceholders).HasForeignKey(x => x.NotificationCategoryId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<NotificationTemplateCategory>().HasOne(x => x.NotificationTemplate).WithMany(x => x.NotificationTemplateCategories).HasForeignKey(x => x.NotificationTemplateId).OnDelete(DeleteBehavior.NoAction);

            builder.Entity<NotificationTemplateCategory>().HasOne(x => x.NotificationCategory).WithMany(x => x.NotificationTemplateCategories).HasForeignKey(x => x.NotificationCategoryId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<FeeFrequency>().HasData(new FeeFrequency{    FrequencyId = 1,    Value = "ONETIME",    Text = "One Time", Months=0,   DisplayOrder = 1,    IsActive = true, AddedDate = new DateTime(2025, 1, 1) }, new FeeFrequency{    FrequencyId = 2,    Value = "MONTHLY",    Text = "Monthly",  Months=1,  DisplayOrder = 2,    IsActive = true, AddedDate = new DateTime(2025, 1, 1) }, new FeeFrequency{    FrequencyId = 3,    Value = "QUARTERLY",    Text = "Quarterly", Months=3,   DisplayOrder = 3,    IsActive = true, AddedDate = new DateTime(2025, 1, 1) },new FeeFrequency{    FrequencyId = 4,    Value = "HALFYEARLY",    Text = "Half Yearly",Months=6,    DisplayOrder = 4,    IsActive = true, AddedDate = new DateTime(2025, 1, 1) },new FeeFrequency{    FrequencyId = 5,    Value = "YEARLY",    Text = "Yearly",   Months=12, DisplayOrder = 5,    IsActive = true, AddedDate = new DateTime(2025, 1, 1) } );
            builder.Entity<MenuPermissionItem>().HasOne(x => x.SubMenu).WithMany().HasForeignKey(x => x.SubMenuId).OnDelete(DeleteBehavior.Cascade);
            builder.Entity<TuitionFeePlan>().HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<TuitionFeePlan>().HasOne(x => x.FeeHeading).WithMany().HasForeignKey(x => x.FeeHeadingId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<TransportFeePlan>().HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<TransportFeePlan>().HasOne(x => x.FeeHeading).WithMany().HasForeignKey(x => x.FeeHeadingId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<HostelFeePlan>().HasOne(x => x.FeeHeading).WithMany().HasForeignKey(x => x.FeeHeadingId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<CoScholasticArea>().HasOne<CoScholastic>().WithMany().HasForeignKey(x => x.CoScholasticId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<CoScholasticArea>().HasOne<DataListItem>().WithMany().HasForeignKey(x => x.ClassId).HasPrincipalKey(x => x.DataListItemId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<ScholasticExam>() .HasOne(x => x.Class) .WithMany() .HasForeignKey(x => x.ClassId) .HasPrincipalKey(x => x.DataListItemId) .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<ScholasticExam>().HasOne(x => x.ExamTypes).WithMany().HasForeignKey(x => x.ExamType).HasPrincipalKey(x => x.DataListItemId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<ScholasticExam>().HasOne(x => x.Subject).WithMany().HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<ScholasticExam>().HasOne<Batches>().WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<ScholasticExam>().HasOne<ExamCategory>().WithMany().HasForeignKey(x => x.ExamCategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<ScholasticExam>(entity => {entity.HasKey(x => x.Id); entity.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).HasPrincipalKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.Subject).WithMany().HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.Class).WithMany().HasForeignKey(x => x.ClassId).HasPrincipalKey(x => x.DataListItemId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.ExamTypes).WithMany().HasForeignKey(x => x.ExamType).HasPrincipalKey(x => x.DataListItemId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.ExamCategory).WithMany().HasForeignKey(x => x.ExamCategoryId).OnDelete(DeleteBehavior.Restrict);
            });
           builder.Entity<StudentExamSummary>().HasIndex(x => new{x.BatchId,x.ClassId,x.SectionId,x.ExamCategoryId,x.StudentId}).IsUnique();
            builder.Entity<StudentExamSummary>(entity =>
            {
                entity.HasOne(s => s.Class).WithMany().HasForeignKey(s => s.ClassId).OnDelete(DeleteBehavior.NoAction);entity.HasOne(s => s.Section).WithMany().HasForeignKey(s => s.SectionId).OnDelete(DeleteBehavior.NoAction);entity.HasOne(s => s.Student).WithMany().HasForeignKey(s => s.StudentId).OnDelete(DeleteBehavior.NoAction);entity.HasOne(s => s.Batch).WithMany().HasForeignKey(s => s.BatchId).OnDelete(DeleteBehavior.NoAction);entity.HasOne(s => s.ExamCategory).WithMany().HasForeignKey(s => s.ExamCategoryId).OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<CoScholasticArea>().HasOne(x => x.CoScholastic).WithMany().HasForeignKey(x => x.CoScholasticId).HasPrincipalKey(x => x.CoScholasticId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<StudentAttendance>().HasOne(x => x.Section).WithMany().HasForeignKey(x => x.SectionId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<StudentAttendance>().HasOne(x => x.Class).WithMany().HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<StudentAttendance>().HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.NoAction);
            builder.Entity<StudentAttendance>().HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.NoAction);

            builder.Entity<PaymentTransactionDetail>(entity =>
            {
                entity.HasKey(x => x.PaymentTransactionId);
                entity.HasOne(x => x.Student)
                    .WithMany()
                    .HasForeignKey(x => x.StudentId)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(x => x.PaymentMode)
                    .WithMany()
                    .HasForeignKey(x => x.PaymentModeId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<PaymentTransactionFeeDetail>(entity =>
            {
                entity.HasKey(x => x.PaymentTransactionFeeDetailId);
                entity.HasOne(x => x.PaymentTransaction)
                    .WithMany(x => x.FeeDetails)
                    .HasForeignKey(x => x.PaymentTransactionId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(x => x.StudentFee)
                    .WithMany(x => x.PaymentDetails)
                    .HasForeignKey(x => x.StudentFeeId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<FeeReceipt>(entity =>
            {
                entity.HasKey(x => x.FeeReceiptId);
                entity.HasOne(x => x.Student)
                    .WithMany()
                    .HasForeignKey(x => x.StudentId)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(x => x.PaymentMode)
                    .WithMany()
                    .HasForeignKey(x => x.PaymentModeId)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(x => x.PaymentTransaction)
                    .WithMany(x => x.Receipts)
                    .HasForeignKey(x => x.PaymentTransactionId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<FeeReceiptDetail>(entity =>
            {
                entity.HasKey(x => x.FeeReceiptDetailId);

                entity.HasOne(x => x.FeeReceipt)
                    .WithMany(x => x.Details)
                    .HasForeignKey(x => x.FeeReceiptId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.StudentFee)
                    .WithMany(x => x.ReceiptDetails)         // ✅ fix: existing collection se link karo
                    .HasForeignKey(x => x.StudentFeeId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<StudentFee>(entity =>
            {
                entity.HasKey(x => x.StudentFeeId);
                entity.HasOne(x => x.Student)
                    .WithMany()
                    .HasForeignKey(x => x.StudentId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<StudentFeeCredit>(entity =>
            {
                entity.HasKey(x => x.FeeCreditId);
                entity.HasOne(x => x.Student)
                    .WithMany()
                    .HasForeignKey(x => x.StudentId)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(x => x.FeeReceipt)
                    .WithMany(x => x.Credits)
                    .HasForeignKey(x => x.FeeReceiptId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<StudentFeeCreditAdjustment>(entity =>
            {
                entity.HasKey(x => x.FeeCreditAdjustmentId);

               
                entity.HasOne(x => x.FeeCredit)
                    .WithMany()
                    .HasForeignKey(x => x.FeeCreditId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.StudentFee)
                    .WithMany(x => x.CreditAdjustments)
                    .HasForeignKey(x => x.StudentFeeId)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(x => x.FeeReceipt)
                    .WithMany()
                    .HasForeignKey(x => x.FeeReceiptId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<StudentUnpaidFeeSPResult>().HasNoKey().ToView(null);
            builder.Entity<FeeHeading>().HasData(
        new FeeHeading
        {
            FeeHeadingId = 1,
            FeeHeadingName = "January Month School Fee",
            FrequencyId = 1,
            Jan = true,
            Feb = false,
            Mar = false,
            Apr = false,
            May = false,
            Jun = false,
            Jul = false,
            Aug = false,
            Sep = false,
            Oct = false,
            Nov = false,
            Dec = false,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 2,
            FeeHeadingName = "February Month School Fee",
            FrequencyId = 1,
            Jan = false,
            Feb = true,
            Mar = false,
            Apr = false,
            May = false,
            Jun = false,
            Jul = false,
            Aug = false,
            Sep = false,
            Oct = false,
            Nov = false,
            Dec = false,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 3,
            FeeHeadingName = "March Month School Fee",
            FrequencyId = 1,
            Jan = false,
            Feb = false,
            Mar = true,
            Apr = false,
            May = false,
            Jun = false,
            Jul = false,
            Aug = false,
            Sep = false,
            Oct = false,
            Nov = false,
            Dec = false,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 4,
            FeeHeadingName = "April Month School Fee",
            FrequencyId = 1,
            Jan = false,
            Feb = false,
            Mar = false,
            Apr = true,
            May = false,
            Jun = false,
            Jul = false,
            Aug = false,
            Sep = false,
            Oct = false,
            Nov = false,
            Dec = false,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 5,
            FeeHeadingName = "May Month School Fee",
            FrequencyId = 1,
            Jan = false,
            Feb = false,
            Mar = false,
            Apr = false,
            May = true,
            Jun = false,
            Jul = false,
            Aug = false,
            Sep = false,
            Oct = false,
            Nov = false,
            Dec = false,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 6,
            FeeHeadingName = "June Month School Fee",
            FrequencyId = 1,
            Jan = false,
            Feb = false,
            Mar = false,
            Apr = false,
            May = false,
            Jun = true,
            Jul = false,
            Aug = false,
            Sep = false,
            Oct = false,
            Nov = false,
            Dec = false,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 7,
            FeeHeadingName = "July Month School Fee",
            FrequencyId = 1,
            Jul = true,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 8,
            FeeHeadingName = "August Month School Fee",
            FrequencyId = 1,
            Aug = true,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 9,
            FeeHeadingName = "September Month School Fee",
            FrequencyId = 1,
            Sep = true,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 10,
            FeeHeadingName = "October Month School Fee",
            FrequencyId = 1,
            Oct = true,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 11,
            FeeHeadingName = "November Month School Fee",
            FrequencyId = 1,
            Nov = true,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 12,
            FeeHeadingName = "December Month School Fee",
            FrequencyId = 1,
            Dec = true,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 13,
            FeeHeadingName = "Admission Fee",
            FrequencyId = 1,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        },

        new FeeHeading
        {
            FeeHeadingId = 14,
            FeeHeadingName = "Readmission Fee",
            FrequencyId = 1,
            AddedDate = new DateTime(2026, 1, 1),
            IsActive = true
        }
    );
            //builder.Entity<SchoolEmailSetting>().HasQueryFilter(e => e.IsActive);         
            builder.Entity<SchoolEmailSetting>().HasIndex(e => new { e.SchoolId, e.Priority }).IsUnique().HasFilter("[IsActive] = 1");
            //builder.Entity<PaymentGatewaySetting>().HasQueryFilter(g => !g.IsDeleted);
            builder.Entity<PaymentGatewaySetting>()
                .HasIndex(g => g.GatewayName).IsUnique().HasFilter("[IsDeleted] = 0");
            //
            builder.Entity<PaymentGatewaySettingValue>()
                .HasOne(v => v.Gateway).WithMany(g => g.Values)
                .HasForeignKey(v => v.PaymentGatewaySettingId).OnDelete(DeleteBehavior.Cascade);
            builder.Entity<PaymentGatewaySettingValue>()
                .HasIndex(v => new { v.PaymentGatewaySettingId, v.SettingKey }).IsUnique();
            //builder.Entity<TransportFeeConfig>().HasMany(x => x.Details).WithOne(x => x.Config).HasForeignKey(x => x.ConfigId).OnDelete(DeleteBehavior.Cascade);
            //builder.Entity<TransportFeeConfig>().HasIndex(x => new { x.AcademicYearId, x.VehicleId, x.FeeBasis }).IsUnique();
            builder.Entity<TransportRoute>(e => { e.ToTable("TransportRoutes"); e.HasKey(x => x.Id); e.HasIndex(x => x.RouteCode).IsUnique(); e.Property(x => x.TotalDistanceKm).HasPrecision(10, 2); e.HasMany(x => x.Stops).WithOne(x => x.Route).HasForeignKey(x => x.RouteId).OnDelete(DeleteBehavior.Cascade); });

            builder.Entity<TransportStop>(e => { e.ToTable("TransportStops"); e.HasKey(x => x.Id); e.HasIndex(x => x.StopCode).IsUnique(); e.Property(x => x.Latitude).HasPrecision(10, 7); e.Property(x => x.Longitude).HasPrecision(10, 7); });

            builder.Entity<TransportRouteStop>(e => { e.HasKey(x => x.Id); e.HasIndex(x => new { x.RouteId, x.StopId }).IsUnique(); e.ToTable("TransportRouteStops"); e.HasIndex(x => new { x.RouteId, x.SequenceNo }).IsUnique(); e.Property(x => x.DistanceFromPreviousKm).HasPrecision(10, 2); });

            builder.Entity<TransportZone>(e => { e.ToTable("TransportZones"); e.HasKey(x => x.Id); e.HasIndex(x => x.ZoneCode).IsUnique(); e.HasMany(x => x.Stops).WithOne(x => x.Zone).HasForeignKey(x => x.ZoneId).OnDelete(DeleteBehavior.Cascade); });
            builder.Entity<TransportZoneStop>(e => { e.ToTable("TransportZoneStops"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.ZoneId, x.StopId }).IsUnique(); });
            
            builder.Entity<TransportDriver>(e => { e.ToTable("TransportDrivers"); e.HasKey(x => x.Id); });
            builder.Entity<TransportVehicleAssignment>(e => { e.ToTable("TransportVehicleAssignments"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.VehicleId, x.EffectiveFrom }); });
            builder.Entity<TransportFeeConfig>(e => { e.ToTable("TransportFeeConfigs"); e.HasKey(x => x.Id); e.Property(x => x.FixedAmount).HasPrecision(18, 2); e.Property(x => x.PerKmRate).HasPrecision(18, 4); e.Property(x => x.PerTripRate).HasPrecision(18, 2); e.Property(x => x.MinimumFee).HasPrecision(18, 2); e.Property(x => x.MaximumFee).HasPrecision(18, 2); e.Property(x => x.TwoWayMultiplier).HasPrecision(10, 4); e.Property(x => x.TwoWayAdditionalAmount).HasPrecision(18, 2); e.HasMany(x => x.Slabs).WithOne(x => x.FeeConfig).HasForeignKey(x => x.FeeConfigId).OnDelete(DeleteBehavior.Cascade); e.HasIndex(x => new { x.AcademicYearId, x.FeeTypeId, x.EffectiveFrom, x.EffectiveTo }); });
            builder.Entity<TransportFeeSlab>(e => { e.ToTable("TransportFeeSlabs"); e.HasKey(x => x.Id); e.Property(x => x.MinKm).HasPrecision(10, 2); e.Property(x => x.MaxKm).HasPrecision(10, 2); e.Property(x => x.Fee).HasPrecision(18, 2); e.HasIndex(x => new { x.FeeConfigId, x.MinKm, x.MaxKm }); });
            //builder.Entity<StudentTransportAssignment>(e => { e.ToTable("StudentTransportAssignments"); e.HasKey(x => x.Id); e.Property(x => x.AgreedFee).HasPrecision(18, 2); e.HasIndex(x => new { x.StudentId, x.AcademicYearId, x.EffectiveFrom, x.EffectiveTo }); });
            builder.Entity<StudentTransportAssignmentHistory>(e =>{    e.ToTable("StudentTransportAssignmentHistory");    e.HasKey(x => x.Id);});builder.Entity<TransportBillingPeriod>(e => { e.ToTable("TransportBillingPeriods"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.AcademicYearId, x.StartDate, x.EndDate }).IsUnique(); });
            builder.Entity<TransportFeeDemand>(e => { e.ToTable("TransportFeeDemands"); e.HasKey(x => x.Id); e.Property(x => x.GrossAmount).HasPrecision(18, 2); e.Property(x => x.DiscountAmount).HasPrecision(18, 2); e.Property(x => x.AdjustmentAmount).HasPrecision(18, 2); e.Property(x => x.NetAmount).HasPrecision(18, 2); e.Property(x => x.PaidAmount).HasPrecision(18, 2); e.HasIndex(x => new { x.StudentId, x.AssignmentId, x.BillingPeriodId }).IsUnique(); });
            builder.Entity<TransportFeeAdjustment>(e => { e.ToTable("TransportFeeAdjustments"); e.HasKey(x => x.Id); e.Property(x => x.Amount).HasPrecision(18, 2); });
            builder.Entity<TransportFeeLedgerEntry>(e =>{    e.ToTable("TransportFeeLedger");    e.HasKey(x => x.Id);    e.Property(x => x.Debit).HasPrecision(18, 2);    e.Property(x => x.Credit).HasPrecision(18, 2);    e.HasIndex(x => new { x.StudentId, x.TransactionDate });});
            var transportSeedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
            builder.Entity<TransportFeeBasis>().HasData(new TransportFeeBasis { Id = 1, Code = "ROUTE", Name = "Route Based", RequiresRoute = true, SortOrder = 1,AddedDate = transportSeedDate }, new TransportFeeBasis { Id = 2, Code = "STOP", Name = "Stop Based", AddedDate = transportSeedDate, RequiresStop = true, SortOrder = 2 }, new TransportFeeBasis { Id = 3, Code = "DISTANCE", Name = "Distance Based", RequiresDistance = true, AddedDate = transportSeedDate, SortOrder = 3 }, new TransportFeeBasis { Id = 4, Code = "ZONE", Name = "Zone Based", RequiresZone = true, AddedDate = transportSeedDate, SortOrder = 4 }, new TransportFeeBasis { Id = 5, Code = "FIXED", Name = "Fixed Fee", AddedDate = transportSeedDate, SortOrder = 5 }, new TransportFeeBasis { Id = 6, Code = "TRIP", Name = "Trip Based", RequiresTrip = true, AddedDate = transportSeedDate, SortOrder = 6 });
            builder.Entity<TransportCalculationRule>().HasData(
    new TransportCalculationRule
    {
        Id = 1,
        Code = "FIXED",
        Name = "Fixed Amount",
        RequiresFixedAmount = true,
        SortOrder = 1,
        AddedDate = transportSeedDate,
        IsActive = true
    },
    new TransportCalculationRule
    {
        Id = 2,
        Code = "DISTANCE_SLAB",
        Name = "Distance Slab",
        RequiresSlabs = true,
        SortOrder = 2,
        AddedDate = transportSeedDate,
        IsActive = true
    },
    new TransportCalculationRule
    {
        Id = 3,
        Code = "PER_KM",
        Name = "Per KM",
        RequiresPerKmRate = true,
        SortOrder = 3,
        AddedDate = transportSeedDate,
        IsActive = true
    },
    new TransportCalculationRule
    {
        Id = 4,
        Code = "PER_TRIP",
        Name = "Per Trip",
        RequiresPerTripRate = true,
        SortOrder = 4,
        AddedDate = transportSeedDate,
        IsActive = true
    },
    new TransportCalculationRule
    {
        Id = 5,
        Code = "ZONE",
        Name = "Zone Based",
        SortOrder = 5,
        AddedDate = transportSeedDate,
        IsActive = true
    },
    new TransportCalculationRule
    {
        Id = 6,
        Code = "ROUTE",
        Name = "Route Based",
        SortOrder = 6,
        AddedDate = transportSeedDate,
        IsActive = true
    },
    new TransportCalculationRule
    {
        Id = 7,
        Code = "STOP",
        Name = "Stop Based",
        SortOrder = 7,
        AddedDate = transportSeedDate,
        IsActive = true
    }
);
            builder.Entity<TransportVehicle>().HasIndex(x => x.VehicleNumber).IsUnique();
            builder.Entity<TransportFeeConfigVehicle>() .HasIndex(x => new {     x.TransportFeeConfigId,     x.VehicleId }) .IsUnique();
            builder.Entity<TransportFeeConfigVehicle>().HasOne(x => x.FeeConfig).WithMany(x => x.Vehicles).HasForeignKey(x => x.TransportFeeConfigId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<TransportFeeConfigVehicle>().HasOne(x => x.Vehicle).WithMany(x => x.FeeConfigurations).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<TransportFeeConfig>().HasOne(x => x.FeeHeading).WithMany().HasForeignKey(x => x.FeeHeadingId).OnDelete(DeleteBehavior.Restrict);
            //builder.Entity<StudentTransportAssignment>().HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
            //builder.Entity<StudentTransportAssignment>().HasOne(x => x.AcademicYear).WithMany().HasForeignKey(x => x.AcademicYearId).OnDelete(DeleteBehavior.Restrict);
            //builder.Entity<StudentTransportAssignment>().HasOne(x => x.Vehicle).WithMany().HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Restrict);
            //builder.Entity<StudentTransportAssignment>().HasOne(x => x.FeeConfig).WithMany().HasForeignKey(x => x.TransportFeeConfigId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<StudentTransportAssignment>(e =>
            {
                e.ToTable("StudentTransportAssignments");

                e.HasKey(x => x.Id);

                e.HasIndex(x => new
                {
                    x.StudentId,
                    x.AcademicYearId,
                    x.EffectiveFrom,
                    x.EffectiveTo
                });

                e.HasOne<Tbl_Students>()
                    .WithMany()
                    .HasForeignKey(x => x.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<Batches>()
                    .WithMany()
                    .HasForeignKey(x => x.AcademicYearId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<TransportVehicle>()
                    .WithMany()
                    .HasForeignKey(x => x.VehicleId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<TransportFeeConfig>()
                    .WithMany()
                    .HasForeignKey(x => x.TransportFeeConfigId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
           
        }
        public override int SaveChanges()
        {
            var currentUser = _httpContextAccessor.HttpContext?.Session.GetCurrentUser();

            string userName = currentUser?.UserName
                              ?? _httpContextAccessor.HttpContext?.User?.Identity?.Name
                              ?? "";

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.AddedDate = DateTime.Now;
                    entry.Entity.AddedBy = userName;
                    entry.Entity.IsActive = true;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedDate = DateTime.Now;
                    entry.Entity.UpdatedBy = userName;

                    entry.Property(x => x.AddedDate).IsModified = false;
                    entry.Property(x => x.AddedBy).IsModified = false;
                }
            }

            return base.SaveChanges();
        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var currentUser = _httpContextAccessor.HttpContext?.Session.GetCurrentUser();

            string userName = currentUser?.UserName
                              ?? _httpContextAccessor.HttpContext?.User?.Identity?.Name
                              ?? "";

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.AddedDate = DateTime.Now;
                    entry.Entity.AddedBy = userName;
                    entry.Entity.IsActive = true;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedDate = DateTime.Now;
                    entry.Entity.UpdatedBy = userName;

                    entry.Property(x => x.AddedDate).IsModified = false;
                    entry.Property(x => x.AddedBy).IsModified = false;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}