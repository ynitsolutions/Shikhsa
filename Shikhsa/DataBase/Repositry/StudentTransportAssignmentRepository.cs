using Microsoft.AspNetCore.Mvc.Rendering;
using Shikhsa.Data;
using Shikhsa.Models;
using Shikhsa.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Shikhsa.DataBase.Repositry
{
    public class StudentTransportAssignmentRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly int _admittedId;

        public StudentTransportAssignmentRepository(ApplicationDbContext context)
        {
            _context = context;
            _admittedId = _context.DataListItems.Where(x => x.DataListItemValue == "Admitted" && x.IsActive).Select(x => x.DataListItemId).FirstOrDefault();
        }
       
        //public async Task<List<SelectListItem>> GetStudentsAsync()
        //{
        //    var Addmitted=_context.DataListItems.Where(x=>x.DataListItemValue=="Admitted" &&x.IsActive==true).Select(x => x.DataListItemId).FirstOrDefault();
        //    return await _context.Tbl_Students.Where(x=>x.IsActive==true && x.Status==Addmitted) 
        //        .AsNoTracking()
        //        .OrderBy(x => x.StudentId)
        //        .Select(x => new SelectListItem
        //        {
        //            Value = x.StudentId.ToString(),
        //            Text = x.ApplicationNo + " - " + x.FirstName+" "+x.MiddleName+" "+x.LastName
        //        }) .ToListAsync();
        //}
        public async Task<List<SelectListItem>> GetStudentsAsync(int batchId,int classId)
        {
            //var admitted = await _context.DataListItems.Where(x => x.DataListItemValue == "Admitted" && x.IsActive).Select(x => x.DataListItemId).FirstOrDefaultAsync();

            var students = await _context.Tbl_Students
                .AsNoTracking()
                .Where(x =>
                    x.IsActive &&
                    x.Status == _admittedId &&
                    x.AdmitBatchId == batchId &&
                    x.AdmitClassId == classId)
                .OrderBy(x => x.FirstName)
                .Select(x => new
                {
                    x.StudentId,
                    x.ApplicationNo,
                    x.FirstName,
                    x.MiddleName,
                    x.LastName,
                    x.ClassName,
                    x.SectionName
                })
                .ToListAsync();

            return students.Select(x => new SelectListItem
            {
                Value = x.StudentId.ToString(),
                Text = $"{x.ApplicationNo} - {x.FirstName} " +
                       $"{x.MiddleName} {x.LastName} - " +
                       $"{x.ClassName} - {x.SectionName}"
            }).ToList();
        }

        public async Task<List<SelectListItem>> GetVehiclesAsync()
        {
            return await _context.TransportVehicles
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.VehicleNumber)
                .Select(x => new SelectListItem
                {
                    Value = x.VehicleId.ToString(),
                    Text = x.VehicleNumber + " - " + x.VehicleName
                })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetFeeConfigurationsAsync()
        {
            return await _context.TransportFeeConfig
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.Id)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.FeeHeading.FeeHeadingName + "-" + x.Id
                })
                .ToListAsync();
        }


        //public async Task<List<StudentTransportAssignmentRowViewModel>>GetAssignmentsAsync()
        //{
        //    var assignments = await _context.StudentTransportAssignments
        //        .AsNoTracking()
        //        .Where(x => x.IsActive)
        //        .OrderByDescending(x => x.EffectiveFrom)
        //        .Select(x => new
        //        {
        //            Assignment = x,
        //            Student = _context.Tbl_Students
        //                .Where(s => s.StudentId == x.StudentId)
        //                .Select(s => new
        //                {
        //                    s.FirstName,
        //                    s.MiddleName,
        //                    s.LastName,
        //                    s.ClassName,
        //                    s.SectionName
        //                }).FirstOrDefault(),

        //            Batch = _context.Batches
        //                .Where(b => b.BatchId == x.AcademicYearId)
        //                .Select(b => b.AcademicYear)
        //                .FirstOrDefault(),

        //            Vehicle = _context.TransportVehicles
        //                .Where(v => v.VehicleId == x.VehicleId)
        //                .Select(v => v.VehicleNumber)
        //                .FirstOrDefault()
        //        })
        //        .ToListAsync();

        //    var result = new List<StudentTransportAssignmentRowViewModel>();

        //    foreach (var item in assignments)
        //    {
        //        var feeNames = await _context.StudentTransportAssignmentFees
        //            .AsNoTracking()
        //            .Where(f => f.AssignmentId == item.Assignment.Id)
        //            .Select(f => f.TransportFeeConfig!.FeeHeading.FeeHeadingName)
        //            .ToListAsync();

        //        result.Add(new StudentTransportAssignmentRowViewModel
        //        {
        //            Id = item.Assignment.Id,

        //            StudentName = item.Student == null ? "-" :
        //                $"{item.Student.FirstName} {item.Student.MiddleName} {item.Student.LastName}",

        //            ClassSection = item.Student == null ? "-" :
        //                $"{item.Student.ClassName} - {item.Student.SectionName}",

        //            AcademicYear = item.Batch ?? "-",

        //            VehicleNumber = item.Vehicle ?? "-",

        //            FeeNames = feeNames.Any()
        //                ? string.Join(", ", feeNames)
        //                : "-",

        //            EffectiveFrom = item.Assignment.EffectiveFrom,
        //            EffectiveTo = item.Assignment.EffectiveTo
        //        });
        //    }

        //    return result;
        //}
        public async Task<List<StudentTransportAssignmentRowViewModel>> GetAssignmentsAsync()
        {
           
            var assignments = await _context.StudentTransportAssignments
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.EffectiveFrom)
                .Select(x => new
                {
                    Assignment = x,

                    Student = _context.Tbl_Students
                        .Where(s => s.StudentId == x.StudentId&& s.Status==_admittedId)
                        .Select(s => new
                        {
                            s.FirstName,
                            s.MiddleName,
                            s.LastName,
                            s.AdmitClassId,
                            s.AdmitSectionId
                        })
                        .FirstOrDefault(),

                    Batch = _context.Batches
                        .Where(b => b.BatchId == x.AcademicYearId)
                        .Select(b => b.AcademicYear)
                        .FirstOrDefault(),

                    Vehicle = _context.TransportVehicles
                        .Where(v => v.VehicleId == x.VehicleId)
                        .Select(v => v.VehicleName)
                        .FirstOrDefault()
                })
                .ToListAsync();

            var result = new List<StudentTransportAssignmentRowViewModel>();

            foreach (var item in assignments)
            {
                var className = item.Student == null ? null :
                    await _context.DataListItems
                        .Where(d => d.DataListItemId == item.Student.AdmitClassId)
                        .Select(d => d.DataListItemText)
                        .FirstOrDefaultAsync();

                var sectionName = item.Student == null ? null :
                    await _context.DataListItems
                        .Where(d => d.DataListItemId == item.Student.AdmitSectionId)
                        .Select(d => d.DataListItemText)
                        .FirstOrDefaultAsync();

                var feeNames = await _context.StudentTransportAssignmentFees
                    .AsNoTracking()
                    .Where(f => f.AssignmentId == item.Assignment.Id)
                    .Select(f => f.TransportFeeConfig!.FeeHeading.FeeHeadingName)
                    .ToListAsync();

                result.Add(new StudentTransportAssignmentRowViewModel
                {
                    Id = item.Assignment.Id,

                    StudentName = item.Student == null ? "-" :
                        $"{item.Student.FirstName} {item.Student.MiddleName} {item.Student.LastName}".Trim(),

                    ClassSection = $"{className ?? "-"} - {sectionName ?? "-"}",

                    AcademicYear = item.Batch ?? "-",

                    VehicleNumber = item.Vehicle ?? "-",

                    FeeNames = feeNames.Any()
                        ? string.Join(", ", feeNames)
                        : "-",

                    EffectiveFrom = item.Assignment.EffectiveFrom,
                    EffectiveTo = item.Assignment.EffectiveTo
                });
            }

            return result;
        }
        //public async Task<List<TransportBulkStudentViewModel>> GetTransportStudentsBulkAsync(int batchId, List<int> classIds)
        //{
        //    if (batchId <= 0 || classIds == null || !classIds.Any())
        //        return new List<TransportBulkStudentViewModel>();

        //    var students = await _context.Tbl_Students
        //        .AsNoTracking()
        //        .Where(s =>
        //            s.AdmitBatchId == batchId &&
        //            classIds.Contains(s.AdmitClassId ?? 0)
        //            && s.Status==_admittedId)
        //        .Select(s => new
        //        {
        //            s.StudentId,
        //            s.FirstName,
        //            s.MiddleName,
        //            s.LastName,

        //            FatherName =
        //                (s.Parent.FatherFirstName ?? "") + " " +
        //                (s.Parent.FatherMiddleName ?? "") + " " +
        //                (s.Parent.FatherLastName ?? ""),

        //            s.AdmitClassId,
        //            s.AdmitSectionId,

        //            Address = s.LocalAddress,
        //            s.DistanceFromSchool
        //        })
        //        .ToListAsync();

        //    var result = students.Select(s => new TransportBulkStudentViewModel
        //    {
        //        StudentId = s.StudentId,

        //        FullName = string.Join(" ", new[]
        //        {
        //    s.FirstName,
        //    s.MiddleName,
        //    s.LastName
        //}.Where(x => !string.IsNullOrWhiteSpace(x))),

        //        FatherName = s.FatherName.Trim(),

        //        ClassSection =
        //            _context.DataListItems
        //                .Where(d => d.DataListItemId == s.AdmitClassId)
        //                .Select(d => d.DataListItemText)
        //                .FirstOrDefault() ?? "-"
        //            + " - " +
        //            (_context.DataListItems
        //                .Where(d => d.DataListItemId == s.AdmitSectionId)
        //                .Select(d => d.DataListItemText)
        //                .FirstOrDefault() ?? "-"),

        //        Address = s.Address,

        //        DistanceFromSchool = s.DistanceFromSchool

        //    }).ToList();

        //    return result;
        //}

        public async Task<List<TransportBulkStudentViewModel>> GetTransportStudentsBulkAsync(int batchId,List<int> classIds)
        {
            if (batchId <= 0 || classIds == null || !classIds.Any())
                return new List<TransportBulkStudentViewModel>();

            // 1. Get students
            var students = await _context.Tbl_Students
                .AsNoTracking()
                .Where(s =>
                    s.AdmitBatchId == batchId &&
                    classIds.Contains(s.AdmitClassId ?? 0) &&
                    s.Status == _admittedId)
                .Select(s => new
                {
                    s.StudentId,
                    s.FirstName,
                    s.MiddleName,
                    s.LastName,

                    FatherName =
                        (s.Parent.FatherFirstName ?? "") + " " +
                        (s.Parent.FatherMiddleName ?? "") + " " +
                        (s.Parent.FatherLastName ?? ""),

                    s.AdmitClassId,
                    s.AdmitSectionId,
                    Address = s.LocalAddress,
                    s.DistanceFromSchool
                })
                .ToListAsync();

            if (!students.Any())
                return new List<TransportBulkStudentViewModel>();

            var studentIds = students.Select(x => x.StudentId).ToList();

            // 2. Get already assigned fees for this academic year
            var assignedFees = await (
                    from assignment in _context.StudentTransportAssignments
                    join fee in _context.StudentTransportAssignmentFees
                        on assignment.Id equals fee.AssignmentId
                    join config in _context.TransportFeeConfig
                        on fee.TransportFeeConfigId equals config.Id
                    join heading in _context.FeeHeadings
                        on config.FeeHeadingId equals heading.FeeHeadingId
                    where studentIds.Contains(assignment.StudentId)
                          && assignment.AcademicYearId == batchId
                          && assignment.IsActive
                          && fee.IsActive
                          && config.IsActive
                    select new
                    {
                        assignment.StudentId,
                        FeeId = config.Id,
                        FeeName = heading.FeeHeadingName
                    }
                )
                .Distinct()
                .ToListAsync();
          

            // 3. Make lookup: StudentId -> Assigned Fee IDs
            var assignedFeeLookup = assignedFees
                .GroupBy(x => x.StudentId)
                .ToDictionary(
                    x => x.Key,
                    x => x.GroupBy(y => y.FeeId)
              .Select(g => new
              {
                  FeeId = g.Key,
                  FeeName = g.First().FeeName
              }).ToList()
                );

            // 4. Get class and section names
            var dataListIds = students
                .SelectMany(x => new[] { x.AdmitClassId ?? 0, x.AdmitSectionId ?? 0 })
                .Where(x => x > 0)
                .Distinct()
                .ToList();

            var dataList = await _context.DataListItems
                .AsNoTracking()
                .Where(x => dataListIds.Contains(x.DataListItemId))
                .ToDictionaryAsync(x => x.DataListItemId, x => x.DataListItemText);

            // 5. Prepare final result
            var result = students.Select(s =>
            {
                assignedFeeLookup.TryGetValue(s.StudentId, out var feeList);

                string className = dataList.TryGetValue(
                    s.AdmitClassId ?? 0, out var classText)
                    ? classText : "-";

                string sectionName = dataList.TryGetValue(
                    s.AdmitSectionId ?? 0, out var sectionText)
                    ? sectionText : "-";

                return new TransportBulkStudentViewModel
                {
                    StudentId = s.StudentId,

                    FullName = string.Join(" ", new[]
                    {
            s.FirstName,
            s.MiddleName,
            s.LastName
        }.Where(x => !string.IsNullOrWhiteSpace(x))),

                    FatherName = s.FatherName.Trim(),
                    ClassSection = className + " - " + sectionName,
                    Address = s.Address,
                    DistanceFromSchool = s.DistanceFromSchool,

                    AssignedFeeIds = feeList?.Select(x => x.FeeId).ToList()
                                     ?? new List<int>(),

                    AssignedFees = feeList?.Cast<dynamic>().ToList()
                                   ?? new List<dynamic>()
                };
            }).ToList();

            return result;
        }
        public async Task<StudentTransportAssignment?> GetByIdAsync(int id)
        {
            return await _context.StudentTransportAssignments
                .FirstOrDefaultAsync(x => x.Id == id);
        }



        public async Task SaveAsync(StudentTransportAssignment model,List<int> feeIds,bool removeTransport = false)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Validate student and load registration
                var student = await _context.Tbl_Students
                    .Include(x => x.StudentRegistration)
                    .FirstOrDefaultAsync(x => x.StudentId == model.StudentId);

                if (student == null)
                    throw new Exception("Selected student does not exist.");

                var registration = student.StudentRegistration;

                if (registration == null)
                    throw new Exception("Student registration record not found.");

                // 2. Validate academic year
                bool academicYearExists = await _context.Batches
                    .AnyAsync(x => x.BatchId == model.AcademicYearId);

                if (!academicYearExists)
                    throw new Exception("Selected academic year does not exist.");

                // =====================================================
                // 3. REMOVE TRANSPORT
                // =====================================================
                if (removeTransport)
                {
                    var assignments = await _context.StudentTransportAssignments
                        .Where(x =>
                            x.StudentId == model.StudentId &&
                            x.AcademicYearId == model.AcademicYearId &&
                            x.IsActive)
                        .ToListAsync();

                    var assignmentIds = assignments
                        .Select(x => x.Id)
                        .ToList();

                    // Deactivate assignments
                    foreach (var assignment in assignments)
                    {
                        assignment.IsActive = false;
                        assignment.UpdatedDate = DateTime.Now;
                    }

                    // Deactivate associated fee mappings
                    if (assignmentIds.Any())
                    {
                        var assignmentFees = await _context.StudentTransportAssignmentFees
                            .Where(x =>
                                assignmentIds.Contains(x.AssignmentId) &&
                                x.IsActive)
                            .ToListAsync();

                        foreach (var fee in assignmentFees)
                        {
                            fee.IsActive = false;
                            fee.UpdatedDate = DateTime.Now;
                        }
                    }

                    // Check whether student has an active assignment
                    // in another academic year
                    var otherAssignment = await _context.StudentTransportAssignments
                        .Where(x =>
                            x.StudentId == model.StudentId &&
                            x.AcademicYearId != model.AcademicYearId &&
                            x.IsActive)
                        .OrderByDescending(x => x.EffectiveFrom)
                        .FirstOrDefaultAsync();

                    student.IsTranspot = otherAssignment != null;
                    student.TranspotId = otherAssignment?.VehicleId;

                    registration.IsTranspot = otherAssignment != null;
                    registration.TranspotId = otherAssignment?.VehicleId;

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return;
                }

                // =====================================================
                // 4. NORMAL SAVE / UPDATE
                // =====================================================

                bool isTransportSelected = model.Id == 0 || model.IsActive;

                // Validate vehicle only when transport is selected
                if (isTransportSelected)
                {
                    bool vehicleExists = await _context.TransportVehicles
                        .AnyAsync(x =>
                            x.VehicleId == model.VehicleId &&
                            x.IsActive);

                    if (!vehicleExists)
                        throw new Exception(
                            "Selected vehicle is not active or does not exist.");
                }

                // Validate effective dates
                if (model.EffectiveTo.HasValue &&
                    model.EffectiveTo.Value < model.EffectiveFrom)
                {
                    throw new Exception(
                        "Effective To date cannot be earlier than Effective From date.");
                }

                // Clean fee IDs
                feeIds = (feeIds ?? new List<int>())
                    .Where(x => x > 0)
                    .Distinct()
                    .ToList();

                if (!isTransportSelected)
                    feeIds.Clear();

                // Validate selected fee configurations
                if (feeIds.Any())
                {
                    var validFeeIds = await _context.TransportFeeConfig
                        .Where(x =>
                            feeIds.Contains(x.Id) &&
                            x.IsActive)
                        .Select(x => x.Id)
                        .ToListAsync();

                    if (validFeeIds.Count != feeIds.Count)
                        throw new Exception(
                            "One or more fee configurations are invalid.");
                }

                // =====================================================
                // 5. SKIP FEES ALREADY ASSIGNED TO OTHER ACTIVE
                //    ASSIGNMENTS OF SAME STUDENT AND ACADEMIC YEAR
                // =====================================================

                if (isTransportSelected && feeIds.Any())
                {
                    var alreadyAssignedFeeIds = await (
                        from assignment in _context.StudentTransportAssignments
                        join fee in _context.StudentTransportAssignmentFees
                            on assignment.Id equals fee.AssignmentId
                        where assignment.StudentId == model.StudentId
                              && assignment.AcademicYearId == model.AcademicYearId
                              && assignment.IsActive
                              && assignment.Id != model.Id
                              && fee.IsActive
                              && feeIds.Contains(fee.TransportFeeConfigId)
                        select fee.TransportFeeConfigId
                    )
                    .Distinct()
                    .ToListAsync();

                    // Silently skip already assigned fees
                    feeIds = feeIds
                        .Except(alreadyAssignedFeeIds)
                        .ToList();
                }

                // =====================================================
                // 6. GET OR CREATE ASSIGNMENT
                // =====================================================

                StudentTransportAssignment entity;

                if (model.Id > 0)
                {
                    entity = await _context.StudentTransportAssignments
                        .FirstOrDefaultAsync(x => x.Id == model.Id)
                        ?? throw new Exception("Assignment not found.");

                    // Ensure assignment belongs to selected student/year
                    if (entity.StudentId != model.StudentId ||
                        entity.AcademicYearId != model.AcademicYearId)
                    {
                        throw new Exception(
                            "Invalid student transport assignment.");
                    }
                }
                else
                {
                    // Do not create an empty assignment
                    // when all selected fees are already assigned
                    if (isTransportSelected && !feeIds.Any())
                    {
                        await transaction.CommitAsync();
                        return;
                    }

                    entity = new StudentTransportAssignment
                    {
                        StudentId = model.StudentId,
                        AcademicYearId = model.AcademicYearId,
                        VehicleId = model.VehicleId,
                        EffectiveFrom = model.EffectiveFrom,
                        EffectiveTo = model.EffectiveTo,
                        AddedDate = DateTime.Now,
                        IsActive = true
                    };

                    _context.StudentTransportAssignments.Add(entity);

                    await _context.SaveChangesAsync();
                }

                // =====================================================
                // 7. UPDATE ASSIGNMENT
                // =====================================================

                if (model.Id > 0)
                {
                    entity.StudentId = model.StudentId;
                    entity.AcademicYearId = model.AcademicYearId;
                    entity.EffectiveFrom = model.EffectiveFrom;
                    entity.EffectiveTo = model.EffectiveTo;

                    if (isTransportSelected)
                        entity.VehicleId = model.VehicleId;

                    entity.IsActive = isTransportSelected;
                    entity.UpdatedDate = DateTime.Now;
                }

                // Legacy single config reference
                entity.TransportFeeConfigId =
                    feeIds.FirstOrDefault() > 0
                        ? feeIds.First()
                        : null;

                // =====================================================
                // 8. LOAD EXISTING FEE MAPPINGS
                // =====================================================

                var existingFees = await _context.StudentTransportAssignmentFees
                    .Where(x => x.AssignmentId == entity.Id)
                    .ToListAsync();

                // Deactivate mappings which are no longer selected
                foreach (var existingFee in existingFees)
                {
                    bool shouldRemainActive =
                        isTransportSelected &&
                        feeIds.Contains(existingFee.TransportFeeConfigId);

                    if (!shouldRemainActive && existingFee.IsActive)
                    {
                        existingFee.IsActive = false;
                        existingFee.UpdatedDate = DateTime.Now;
                    }
                }

                // =====================================================
                // 9. INSERT OR REACTIVATE SELECTED FEE MAPPINGS
                // =====================================================

                foreach (var feeId in feeIds)
                {
                    var existingFee = existingFees
                        .FirstOrDefault(x =>
                            x.TransportFeeConfigId == feeId);

                    if (existingFee != null)
                    {
                        // Reactivate previously inactive mapping
                        if (!existingFee.IsActive)
                        {
                            existingFee.IsActive = true;
                            existingFee.UpdatedDate = DateTime.Now;
                        }
                    }
                    else
                    {
                        // Create new mapping
                        _context.StudentTransportAssignmentFees.Add(
                            new StudentTransportAssignmentFee
                            {
                                AssignmentId = entity.Id,
                                TransportFeeConfigId = feeId,
                                AddedDate = DateTime.Now,
                                IsActive = true
                            });
                    }
                }

                // =====================================================
                // 10. UPDATE STUDENT TRANSPORT STATUS
                // =====================================================

                if (isTransportSelected)
                {
                    student.IsTranspot = true;
                    student.TranspotId = entity.VehicleId;

                    registration.IsTranspot = true;
                    registration.TranspotId = entity.VehicleId;
                }
                else
                {
                    // Check if another active assignment exists
                    var otherAssignment = await _context.StudentTransportAssignments
                        .Where(x =>
                            x.StudentId == model.StudentId &&
                            x.AcademicYearId != model.AcademicYearId &&
                            x.IsActive)
                        .OrderByDescending(x => x.EffectiveFrom)
                        .FirstOrDefaultAsync();

                    student.IsTranspot = otherAssignment != null;
                    student.TranspotId = otherAssignment?.VehicleId;

                    registration.IsTranspot = otherAssignment != null;
                    registration.TranspotId = otherAssignment?.VehicleId;
                }

                // =====================================================
                // 11. SAVE
                // =====================================================

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }



        public async Task DeactivateAsync(int id)
        {
            var entity = await GetByIdAsync(id);

            if (entity == null)
                throw new Exception("Assignment not found.");

            entity.IsActive = false;
            entity.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
        }
        public async Task<List<int>> GetSelectedFeeIdsAsync(int assignmentId)
        {
            return await _context.StudentTransportAssignmentFees
                .AsNoTracking()
                .Where(x => x.AssignmentId == assignmentId)
                .Select(x => x.TransportFeeConfigId)
                .ToListAsync();
        }
    }
}
