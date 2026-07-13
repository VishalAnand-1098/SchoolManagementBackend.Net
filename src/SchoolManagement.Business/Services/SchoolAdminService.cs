using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Business.DTOs.Common;
using SchoolManagement.Business.DTOs.SchoolAdmin;
using SchoolManagement.Business.Interfaces;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Exceptions;
using SchoolManagement.Domain.Interfaces;

namespace SchoolManagement.Business.Services;

public class SchoolAdminService(IUnitOfWork unitOfWork, IMapper mapper) : ISchoolAdminService
{
    public async Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken cancellationToken = default)
    {
        return new DashboardStatsDto
        {
            TotalSchools = await unitOfWork.Repository<School>().Query().CountAsync(cancellationToken),
            TotalStudents = await unitOfWork.Repository<Student>().Query().CountAsync(cancellationToken),
            TotalClasses = await unitOfWork.Repository<AcademicClass>().Query().CountAsync(cancellationToken),
            TotalSubjects = await unitOfWork.Repository<Subject>().Query().CountAsync(cancellationToken),
            TotalSessions = await unitOfWork.Repository<AcademicSession>().Query().CountAsync(cancellationToken),
            PublishedResults = await unitOfWork.Repository<ExamResult>().Query().CountAsync(r => r.IsPublished, cancellationToken),
            PublishedAdmitCards = await unitOfWork.Repository<AdmitCard>().Query().CountAsync(a => a.IsPublished, cancellationToken)
        };
    }

    public async Task<IReadOnlyList<SchoolDto>> GetSchoolsAsync(CancellationToken cancellationToken = default)
    {
        // Do not select LogoUrl here — base64 logos are large and slowed every admin page.
        return await unitOfWork.Repository<School>().Query()
            .OrderBy(s => s.Name)
            .Select(s => new SchoolDto
            {
                Id = s.Id,
                Name = s.Name,
                Code = s.Code,
                Address = s.Address,
                District = s.District,
                State = s.State,
                ContactPhone = s.ContactPhone,
                ContactEmail = s.ContactEmail,
                LogoUrl = null,
                HasLogo = s.LogoUrl != null && s.LogoUrl != "",
                Status = s.Status
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<SchoolDto> GetSchoolByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<School>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("School not found.");
        var dto = mapper.Map<SchoolDto>(entity);
        dto.HasLogo = !string.IsNullOrEmpty(entity.LogoUrl);
        return dto;
    }

    public async Task<SchoolDto> CreateSchoolAsync(CreateUpdateSchoolDto dto, CancellationToken cancellationToken = default)
    {
        var entity = mapper.Map<School>(dto);
        await unitOfWork.Repository<School>().AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<SchoolDto>(entity);
    }

    public async Task<SchoolDto> UpdateSchoolAsync(Guid id, CreateUpdateSchoolDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<School>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("School not found.");
        mapper.Map(dto, entity);
        unitOfWork.Repository<School>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<SchoolDto>(entity);
    }

    public async Task DeleteSchoolAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<School>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("School not found.");
        entity.IsDeleted = true;
        unitOfWork.Repository<School>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AcademicSessionDto>> GetSessionsAsync(CancellationToken cancellationToken = default)
    {
        var items = await unitOfWork.Repository<AcademicSession>().Query()
            .OrderByDescending(s => s.Year)
            .ToListAsync(cancellationToken);
        return mapper.Map<List<AcademicSessionDto>>(items);
    }

    public async Task<AcademicSessionDto> CreateSessionAsync(CreateUpdateSessionDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.IsCurrent)
            await ClearCurrentSessionAsync(cancellationToken);

        var entity = mapper.Map<AcademicSession>(dto);
        await unitOfWork.Repository<AcademicSession>().AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<AcademicSessionDto>(entity);
    }

    public async Task<AcademicSessionDto> UpdateSessionAsync(Guid id, CreateUpdateSessionDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<AcademicSession>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Session not found.");

        if (dto.IsCurrent && !entity.IsCurrent)
            await ClearCurrentSessionAsync(cancellationToken);

        mapper.Map(dto, entity);
        unitOfWork.Repository<AcademicSession>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<AcademicSessionDto>(entity);
    }

    public async Task SetCurrentSessionAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<AcademicSession>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Session not found.");
        await ClearCurrentSessionAsync(cancellationToken);
        entity.IsCurrent = true;
        unitOfWork.Repository<AcademicSession>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteSessionAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<AcademicSession>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Session not found.");
        entity.IsDeleted = true;
        unitOfWork.Repository<AcademicSession>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AcademicClassDto>> GetClassesAsync(CancellationToken cancellationToken = default)
    {
        var items = await unitOfWork.Repository<AcademicClass>().Query()
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync(cancellationToken);
        return mapper.Map<List<AcademicClassDto>>(items);
    }

    public async Task<AcademicClassDto> CreateClassAsync(CreateUpdateClassDto dto, CancellationToken cancellationToken = default)
    {
        var entity = mapper.Map<AcademicClass>(dto);
        await unitOfWork.Repository<AcademicClass>().AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<AcademicClassDto>(entity);
    }

    public async Task<AcademicClassDto> UpdateClassAsync(Guid id, CreateUpdateClassDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<AcademicClass>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Class not found.");
        mapper.Map(dto, entity);
        unitOfWork.Repository<AcademicClass>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<AcademicClassDto>(entity);
    }

    public async Task DeleteClassAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<AcademicClass>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Class not found.");
        entity.IsDeleted = true;
        unitOfWork.Repository<AcademicClass>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SubjectDto>> GetSubjectsAsync(Guid? classId, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<Subject>().Query().Include(s => s.Class).AsQueryable();
        if (classId.HasValue)
            query = query.Where(s => s.ClassId == classId.Value);

        var items = await query.OrderBy(s => s.Name).ToListAsync(cancellationToken);
        return items.Select(s => new SubjectDto
        {
            Id = s.Id,
            ClassId = s.ClassId,
            ClassName = s.Class.Name,
            Name = s.Name,
            Code = s.Code,
            MaxMarks = s.MaxMarks,
            Status = s.Status
        }).ToList();
    }

    public async Task<SubjectDto> CreateSubjectAsync(CreateUpdateSubjectDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureClassExistsAsync(dto.ClassId, cancellationToken);
        var entity = mapper.Map<Subject>(dto);
        await unitOfWork.Repository<Subject>().AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return (await GetSubjectsAsync(dto.ClassId, cancellationToken)).First(s => s.Id == entity.Id);
    }

    public async Task<SubjectDto> UpdateSubjectAsync(Guid id, CreateUpdateSubjectDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<Subject>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Subject not found.");
        await EnsureClassExistsAsync(dto.ClassId, cancellationToken);
        mapper.Map(dto, entity);
        unitOfWork.Repository<Subject>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return (await GetSubjectsAsync(dto.ClassId, cancellationToken)).First(s => s.Id == id);
    }

    public async Task DeleteSubjectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<Subject>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Subject not found.");
        entity.IsDeleted = true;
        unitOfWork.Repository<Subject>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<StudentDto>> GetStudentsAsync(
        PaginationParams pagination, StudentFilterParams filter, CancellationToken cancellationToken = default)
    {
        var query = ApplyStudentFilters(unitOfWork.Repository<Student>().Query(), filter);
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(s => s.FullName)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(s => new StudentDto
            {
                Id = s.Id,
                EnrollmentNo = s.EnrollmentNo,
                FullName = s.FullName,
                FatherName = s.FatherName,
                MotherName = s.MotherName,
                DateOfBirth = s.DateOfBirth,
                Gender = s.Gender,
                Nationality = s.Nationality,
                PhotoUrl = null,
                HasPhoto = s.PhotoUrl != null && s.PhotoUrl != "",
                SchoolId = s.SchoolId,
                SchoolName = s.School.Name,
                ClassId = s.ClassId,
                ClassName = s.Class.Name,
                SessionId = s.SessionId,
                SessionName = s.Session.Name,
                Status = s.Status,
                HasAdmitCard = s.AdmitCard != null,
                AdmitCardPublished = s.AdmitCard != null && s.AdmitCard.IsPublished,
                HasResult = s.ExamResult != null,
                ResultPublished = s.ExamResult != null && s.ExamResult.IsPublished
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<StudentDto>
        {
            Items = items,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalCount = total
        };
    }

    public async Task<StudentDto> GetStudentByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var student = await BuildStudentQuery(new StudentFilterParams())
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new NotFoundException("Student not found.");
        var dto = MapStudent(student);
        dto.PhotoUrl = student.PhotoUrl;
        return dto;
    }

    public async Task<StudentDto> CreateStudentAsync(CreateUpdateStudentDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateStudentRefsAsync(dto, cancellationToken);
        await EnsureEnrollmentUniqueAsync(dto.EnrollmentNo, dto.SessionId, null, cancellationToken);

        var entity = mapper.Map<Student>(dto);
        await unitOfWork.Repository<Student>().AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetStudentByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<StudentDto> UpdateStudentAsync(Guid id, CreateUpdateStudentDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<Student>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Student not found.");
        await ValidateStudentRefsAsync(dto, cancellationToken);
        await EnsureEnrollmentUniqueAsync(dto.EnrollmentNo, dto.SessionId, id, cancellationToken);

        mapper.Map(dto, entity);
        unitOfWork.Repository<Student>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetStudentByIdAsync(id, cancellationToken);
    }

    public async Task DeleteStudentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<Student>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Student not found.");
        entity.IsDeleted = true;
        unitOfWork.Repository<Student>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AdmitCardDto>> GetAdmitCardsAsync(
        StudentFilterParams filter, CancellationToken cancellationToken = default)
    {
        var query = ApplyStudentFilters(unitOfWork.Repository<Student>().Query(), filter);

        var rows = await query
            .OrderBy(s => s.FullName)
            .Select(s => new
            {
                s.ClassId,
                Card = new AdmitCardDto
                {
                    Id = s.AdmitCard != null ? s.AdmitCard.Id : Guid.Empty,
                    StudentId = s.Id,
                    SchoolId = s.SchoolId,
                    EnrollmentNo = s.EnrollmentNo,
                    StudentName = s.FullName,
                    FatherName = s.FatherName,
                    MotherName = s.MotherName,
                    DateOfBirth = s.DateOfBirth,
                    Gender = s.Gender,
                    PhotoUrl = null,
                    SchoolName = s.School.Name,
                    SchoolCode = s.School.Code,
                    SchoolLogoUrl = null,
                    ClassName = s.Class.Name,
                    SessionName = s.Session.Name,
                    HallTicketNo = s.AdmitCard != null ? s.AdmitCard.HallTicketNo : null,
                    ExamCenter = s.AdmitCard != null ? s.AdmitCard.ExamCenter : null,
                    ExamCenterCode = s.AdmitCard != null ? s.AdmitCard.ExamCenterCode : null,
                    ExamCenterAddress = s.AdmitCard != null ? s.AdmitCard.ExamCenterAddress : null,
                    ExamDate = s.AdmitCard != null ? s.AdmitCard.ExamDate : null,
                    Instructions = s.AdmitCard != null ? s.AdmitCard.Instructions : null,
                    IsPublished = s.AdmitCard != null && s.AdmitCard.IsPublished,
                    PublishedDate = s.AdmitCard != null ? s.AdmitCard.PublishedDate : null
                }
            })
            .ToListAsync(cancellationToken);

        var subjectsByClass = await LoadSubjectsByClassAsync(
            rows.Select(r => r.ClassId).Distinct().ToList(), cancellationToken);

        foreach (var row in rows)
        {
            row.Card.Subjects = subjectsByClass.TryGetValue(row.ClassId, out var subjects) ? subjects : [];
        }

        return rows.Select(r => r.Card).ToList();
    }

    public async Task<AdmitCardDto> UpsertAdmitCardAsync(CreateUpdateAdmitCardDto dto, CancellationToken cancellationToken = default)
    {
        var student = await BuildStudentQuery(new StudentFilterParams())
            .FirstOrDefaultAsync(s => s.Id == dto.StudentId, cancellationToken)
            ?? throw new NotFoundException("Student not found.");

        if (!string.IsNullOrWhiteSpace(dto.PhotoUrl))
        {
            student.PhotoUrl = dto.PhotoUrl;
            unitOfWork.Repository<Student>().Update(student);
        }

        var existing = await unitOfWork.Repository<AdmitCard>().Query()
            .FirstOrDefaultAsync(a => a.StudentId == dto.StudentId, cancellationToken);

        if (existing is null)
        {
            existing = mapper.Map<AdmitCard>(dto);
            existing.StudentId = dto.StudentId;
            existing.SessionId = student.SessionId;
            await unitOfWork.Repository<AdmitCard>().AddAsync(existing, cancellationToken);
        }
        else
        {
            mapper.Map(dto, existing);
            existing.StudentId = dto.StudentId;
            unitOfWork.Repository<AdmitCard>().Update(existing);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        student.AdmitCard = existing;

        var subjectsByClass = await LoadSubjectsByClassAsync([student.ClassId], cancellationToken);
        return MapAdmitCard(student, subjectsByClass);
    }

    public async Task PublishAdmitCardAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        var card = await unitOfWork.Repository<AdmitCard>().Query()
            .FirstOrDefaultAsync(a => a.StudentId == studentId, cancellationToken)
            ?? throw new NotFoundException("Admit card not found. Save details first.");
        card.IsPublished = true;
        card.PublishedDate = DateTime.UtcNow;
        unitOfWork.Repository<AdmitCard>().Update(card);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task UnpublishAdmitCardAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        var card = await unitOfWork.Repository<AdmitCard>().Query()
            .FirstOrDefaultAsync(a => a.StudentId == studentId, cancellationToken)
            ?? throw new NotFoundException("Admit card not found.");
        card.IsPublished = false;
        card.PublishedDate = null;
        unitOfWork.Repository<AdmitCard>().Update(card);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ExamResultDto>> GetExamResultsAsync(
        StudentFilterParams filter, CancellationToken cancellationToken = default)
    {
        var query = ApplyStudentFilters(unitOfWork.Repository<Student>().Query(), filter);

        var rows = await query
            .OrderBy(s => s.FullName)
            .Select(s => new
            {
                ResultId = s.ExamResult != null ? s.ExamResult.Id : (Guid?)null,
                Dto = new ExamResultDto
                {
                    Id = s.ExamResult != null ? s.ExamResult.Id : Guid.Empty,
                    StudentId = s.Id,
                    SchoolId = s.SchoolId,
                    EnrollmentNo = s.EnrollmentNo,
                    StudentName = s.FullName,
                    FatherName = s.FatherName,
                    MotherName = s.MotherName,
                    DateOfBirth = s.DateOfBirth,
                    Gender = s.Gender,
                    Nationality = s.Nationality ?? "INDIAN",
                    PhotoUrl = null,
                    SchoolName = s.School.Name,
                    SchoolCode = s.School.Code,
                    SchoolLogoUrl = null,
                    ClassName = s.Class.Name,
                    SessionName = s.Session.Name,
                    HallTicketNo = s.AdmitCard != null ? s.AdmitCard.HallTicketNo : null,
                    ExamCenterCode = s.AdmitCard != null ? s.AdmitCard.ExamCenterCode : s.School.Code,
                    ExamDate = s.AdmitCard != null ? s.AdmitCard.ExamDate : null,
                    TotalMarks = s.ExamResult != null ? s.ExamResult.TotalMarks : 0,
                    ObtainedMarks = s.ExamResult != null ? s.ExamResult.ObtainedMarks : 0,
                    Percentage = s.ExamResult != null ? s.ExamResult.Percentage : 0,
                    Division = s.ExamResult != null ? s.ExamResult.Division : null,
                    ResultStatus = s.ExamResult != null ? s.ExamResult.ResultStatus : "",
                    IsPublished = s.ExamResult != null && s.ExamResult.IsPublished,
                    PublishedDate = s.ExamResult != null ? s.ExamResult.PublishedDate : null
                }
            })
            .ToListAsync(cancellationToken);

        var resultIds = rows.Where(r => r.ResultId.HasValue).Select(r => r.ResultId!.Value).ToList();
        var linesByResult = new Dictionary<Guid, List<ResultSubjectDto>>();
        if (resultIds.Count > 0)
        {
            var lines = await unitOfWork.Repository<ResultSubject>().Query()
                .Where(rs => resultIds.Contains(rs.ExamResultId))
                .Select(rs => new
                {
                    rs.ExamResultId,
                    Line = new ResultSubjectDto
                    {
                        SubjectId = rs.SubjectId,
                        SubjectName = rs.Subject.Name,
                        SubjectCode = rs.Subject.Code,
                        MaxMarks = rs.MaxMarks,
                        TheoryMarks = rs.TheoryMarks,
                        PracticalMarks = rs.PracticalMarks,
                        ObtainedMarks = rs.ObtainedMarks,
                        Grade = rs.Grade
                    }
                })
                .ToListAsync(cancellationToken);

            linesByResult = lines
                .GroupBy(x => x.ExamResultId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.Line).ToList());
        }

        foreach (var row in rows)
        {
            if (row.ResultId.HasValue && linesByResult.TryGetValue(row.ResultId.Value, out var subjects))
                row.Dto.Subjects = subjects;
        }

        return rows.Select(r => r.Dto).ToList();
    }

    public async Task<ExamResultDto> UpsertExamResultAsync(CreateUpdateExamResultDto dto, CancellationToken cancellationToken = default)
    {
        var student = await BuildStudentQuery(new StudentFilterParams())
            .FirstOrDefaultAsync(s => s.Id == dto.StudentId, cancellationToken)
            ?? throw new NotFoundException("Student not found.");

        var classSubjects = await unitOfWork.Repository<Subject>().Query()
            .Where(s => s.ClassId == student.ClassId)
            .ToListAsync(cancellationToken);

        var existing = await unitOfWork.Repository<ExamResult>().Query()
            .Include(r => r.Subjects)
            .FirstOrDefaultAsync(r => r.StudentId == dto.StudentId, cancellationToken);

        if (existing is null)
        {
            existing = new ExamResult
            {
                StudentId = dto.StudentId,
                SessionId = student.SessionId,
                ResultStatus = dto.ResultStatus
            };
            await unitOfWork.Repository<ExamResult>().AddAsync(existing, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        else
        {
            existing.ResultStatus = dto.ResultStatus;
            foreach (var line in existing.Subjects.ToList())
            {
                line.IsDeleted = true;
                unitOfWork.Repository<ResultSubject>().Update(line);
            }
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        decimal total = 0, obtained = 0;
        foreach (var input in dto.Subjects)
        {
            var subject = classSubjects.FirstOrDefault(s => s.Id == input.SubjectId)
                ?? throw new NotFoundException($"Subject {input.SubjectId} not found for this class.");

            var theory = input.TheoryMarks;
            var practical = input.PracticalMarks;
            var lineTotal = (theory ?? 0) + (practical ?? 0);
            if (lineTotal <= 0 && input.ObtainedMarks > 0)
            {
                theory = input.ObtainedMarks;
                lineTotal = input.ObtainedMarks;
            }

            total += subject.MaxMarks;
            obtained += lineTotal;
            var line = new ResultSubject
            {
                ExamResultId = existing.Id,
                SubjectId = subject.Id,
                MaxMarks = subject.MaxMarks,
                TheoryMarks = theory,
                PracticalMarks = practical,
                ObtainedMarks = lineTotal,
                Grade = input.Grade
            };
            await unitOfWork.Repository<ResultSubject>().AddAsync(line, cancellationToken);
        }

        existing.TotalMarks = total;
        existing.ObtainedMarks = obtained;
        existing.Percentage = total > 0 ? Math.Round(obtained / total * 100, 2) : 0;
        existing.Division = CalculateDivision(existing.Percentage);
        unitOfWork.Repository<ExamResult>().Update(existing);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await MapExamResultAsync(existing, cancellationToken);
    }

    public async Task PublishExamResultAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        var result = await unitOfWork.Repository<ExamResult>().Query()
            .FirstOrDefaultAsync(r => r.StudentId == studentId, cancellationToken)
            ?? throw new NotFoundException("Result not found. Enter marks first.");
        result.IsPublished = true;
        result.PublishedDate = DateTime.UtcNow;
        unitOfWork.Repository<ExamResult>().Update(result);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task UnpublishExamResultAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        var result = await unitOfWork.Repository<ExamResult>().Query()
            .FirstOrDefaultAsync(r => r.StudentId == studentId, cancellationToken)
            ?? throw new NotFoundException("Result not found.");
        result.IsPublished = false;
        result.PublishedDate = null;
        unitOfWork.Repository<ExamResult>().Update(result);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CourseOfferingDto>> GetCourseOfferingsAsync(
        Guid? schoolId, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<CourseOffering>().Query()
            .Include(c => c.School)
            .AsQueryable();

        if (schoolId.HasValue)
            query = query.Where(c => c.SchoolId == schoolId.Value);

        var items = await query
            .OrderBy(c => c.School.Name)
            .ThenBy(c => c.DisplayOrder)
            .ToListAsync(cancellationToken);

        return items.Select(MapCourseOffering).ToList();
    }

    public async Task<CourseOfferingDto> CreateCourseOfferingAsync(
        CreateUpdateCourseOfferingDto dto, CancellationToken cancellationToken = default)
    {
        _ = await unitOfWork.Repository<School>().GetByIdAsync(dto.SchoolId, cancellationToken)
            ?? throw new NotFoundException("School not found.");

        var entity = mapper.Map<CourseOffering>(dto);
        await unitOfWork.Repository<CourseOffering>().AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        entity.School = await unitOfWork.Repository<School>().GetByIdAsync(dto.SchoolId, cancellationToken)!;
        return MapCourseOffering(entity);
    }

    public async Task<CourseOfferingDto> UpdateCourseOfferingAsync(
        Guid id, CreateUpdateCourseOfferingDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<CourseOffering>().Query()
            .Include(c => c.School)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new NotFoundException("Course not found.");

        _ = await unitOfWork.Repository<School>().GetByIdAsync(dto.SchoolId, cancellationToken)
            ?? throw new NotFoundException("School not found.");

        mapper.Map(dto, entity);
        unitOfWork.Repository<CourseOffering>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return MapCourseOffering(entity);
    }

    public async Task DeleteCourseOfferingAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<CourseOffering>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Course not found.");
        entity.IsDeleted = true;
        unitOfWork.Repository<CourseOffering>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PublicSessionDto>> GetPublicSessionsAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.Repository<AcademicSession>().Query()
            .Where(s => s.Status == EntityStatus.Active)
            .OrderByDescending(s => s.Year)
            .Select(s => new PublicSessionDto { Id = s.Id, Name = s.Name, IsCurrent = s.IsCurrent })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PublicSchoolDto>> GetPublicSchoolsAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.Repository<School>().Query()
            .Where(s => s.Status == EntityStatus.Active)
            .OrderBy(s => s.Name)
            .Select(s => new PublicSchoolDto
            {
                Id = s.Id,
                Name = s.Name,
                Code = s.Code,
                District = s.District,
                State = s.State
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<PublicAdmitCardDto?> LookupAdmitCardAsync(
        string enrollmentNo, Guid sessionId, Guid? schoolId = null, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<Student>().Query()
            .Include(s => s.School)
            .Include(s => s.Class)
            .Include(s => s.Session)
            .Include(s => s.AdmitCard)
            .Where(s =>
                s.EnrollmentNo == enrollmentNo &&
                s.SessionId == sessionId &&
                s.AdmitCard != null &&
                s.AdmitCard.IsPublished);

        if (schoolId.HasValue)
            query = query.Where(s => s.SchoolId == schoolId.Value);

        var student = await query.FirstOrDefaultAsync(cancellationToken);

        if (student?.AdmitCard is null) return null;

        var subjectsByClass = await LoadSubjectsByClassAsync([student.ClassId], cancellationToken);
        return MapPublicAdmitCard(student, subjectsByClass);
    }

    public async Task<PublicExamResultDto?> LookupExamResultAsync(
        string enrollmentNo, Guid sessionId, Guid? schoolId = null, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<Student>().Query()
            .Include(s => s.School)
            .Include(s => s.Class)
            .Include(s => s.Session)
            .Include(s => s.AdmitCard)
            .Include(s => s.ExamResult)!.ThenInclude(r => r!.Subjects).ThenInclude(rs => rs.Subject)
            .Where(s =>
                s.EnrollmentNo == enrollmentNo &&
                s.SessionId == sessionId &&
                s.ExamResult != null &&
                s.ExamResult.IsPublished);

        if (schoolId.HasValue)
            query = query.Where(s => s.SchoolId == schoolId.Value);

        var student = await query.FirstOrDefaultAsync(cancellationToken);

        if (student?.ExamResult is null) return null;

        var result = student.ExamResult;
        return new PublicExamResultDto
        {
            EnrollmentNo = student.EnrollmentNo,
            StudentName = student.FullName,
            FatherName = student.FatherName,
            MotherName = student.MotherName,
            DateOfBirth = student.DateOfBirth,
            Gender = student.Gender,
            Nationality = string.IsNullOrWhiteSpace(student.Nationality) ? "INDIAN" : student.Nationality,
            PhotoUrl = student.PhotoUrl,
            SchoolName = student.School.Name,
            SchoolCode = student.School.Code,
            SchoolLogoUrl = student.School.LogoUrl,
            ClassName = student.Class.Name,
            SessionName = student.Session.Name,
            HallTicketNo = student.AdmitCard?.HallTicketNo,
            ExamCenterCode = student.AdmitCard?.ExamCenterCode ?? student.School.Code,
            ExamDate = student.AdmitCard?.ExamDate,
            TotalMarks = result.TotalMarks,
            ObtainedMarks = result.ObtainedMarks,
            Percentage = result.Percentage,
            Division = result.Division,
            ResultStatus = result.ResultStatus,
            Subjects = result.Subjects.Where(rs => !rs.IsDeleted).Select(rs => new ResultSubjectDto
            {
                SubjectId = rs.SubjectId,
                SubjectName = rs.Subject.Name,
                SubjectCode = rs.Subject.Code,
                MaxMarks = rs.MaxMarks,
                TheoryMarks = rs.TheoryMarks,
                PracticalMarks = rs.PracticalMarks,
                ObtainedMarks = rs.ObtainedMarks,
                Grade = rs.Grade
            }).ToList()
        };
    }

    public async Task<IReadOnlyList<PublicCourseOfferingDto>> GetPublicCourseOfferingsAsync(
        Guid? schoolId, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<CourseOffering>().Query()
            .Include(c => c.School)
            .Where(c => c.IsPublished && c.Status == EntityStatus.Active);

        if (schoolId.HasValue)
            query = query.Where(c => c.SchoolId == schoolId.Value);

        return await query
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new PublicCourseOfferingDto
            {
                Id = c.Id,
                SchoolName = c.School.Name,
                Title = c.Title,
                Summary = c.Summary,
                ClassLevel = c.ClassLevel,
                Duration = c.Duration,
                DisplayOrder = c.DisplayOrder
            })
            .ToListAsync(cancellationToken);
    }

    private IQueryable<Student> ApplyStudentFilters(IQueryable<Student> query, StudentFilterParams filter)
    {
        if (filter.SchoolId.HasValue)
            query = query.Where(s => s.SchoolId == filter.SchoolId.Value);
        if (filter.ClassId.HasValue)
            query = query.Where(s => s.ClassId == filter.ClassId.Value);
        if (filter.SessionId.HasValue)
            query = query.Where(s => s.SessionId == filter.SessionId.Value);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLower();
            query = query.Where(s =>
                s.FullName.ToLower().Contains(term) ||
                s.EnrollmentNo.ToLower().Contains(term));
        }
        return query;
    }

    private IQueryable<Student> BuildStudentQuery(StudentFilterParams filter)
    {
        var query = unitOfWork.Repository<Student>().Query()
            .Include(s => s.School)
            .Include(s => s.Class)
            .Include(s => s.Session)
            .Include(s => s.AdmitCard)
            .Include(s => s.ExamResult)
            .AsQueryable();

        return ApplyStudentFilters(query, filter);
    }

    private static StudentDto MapStudent(Student s) => new()
    {
        Id = s.Id,
        EnrollmentNo = s.EnrollmentNo,
        FullName = s.FullName,
        FatherName = s.FatherName,
        MotherName = s.MotherName,
        DateOfBirth = s.DateOfBirth,
        Gender = s.Gender,
        Nationality = s.Nationality,
        PhotoUrl = null,
        HasPhoto = !string.IsNullOrWhiteSpace(s.PhotoUrl),
        SchoolId = s.SchoolId,
        SchoolName = s.School.Name,
        ClassId = s.ClassId,
        ClassName = s.Class.Name,
        SessionId = s.SessionId,
        SessionName = s.Session.Name,
        Status = s.Status,
        HasAdmitCard = s.AdmitCard is not null,
        AdmitCardPublished = s.AdmitCard?.IsPublished ?? false,
        HasResult = s.ExamResult is not null,
        ResultPublished = s.ExamResult?.IsPublished ?? false
    };

    private async Task<Dictionary<Guid, List<AdmitCardSubjectDto>>> LoadSubjectsByClassAsync(
        IReadOnlyList<Guid> classIds, CancellationToken cancellationToken)
    {
        if (classIds.Count == 0)
            return new Dictionary<Guid, List<AdmitCardSubjectDto>>();

        var subjects = await unitOfWork.Repository<Subject>().Query()
            .Where(s => classIds.Contains(s.ClassId) && s.Status == EntityStatus.Active)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);

        return subjects
            .GroupBy(s => s.ClassId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(s => new AdmitCardSubjectDto { Name = s.Name, Code = s.Code }).ToList());
    }

    private static AdmitCardDto MapAdmitCard(
        Student s, IReadOnlyDictionary<Guid, List<AdmitCardSubjectDto>> subjectsByClass) => new()
    {
        Id = s.AdmitCard?.Id ?? Guid.Empty,
        StudentId = s.Id,
        SchoolId = s.SchoolId,
        EnrollmentNo = s.EnrollmentNo,
        StudentName = s.FullName,
        FatherName = s.FatherName,
        MotherName = s.MotherName,
        DateOfBirth = s.DateOfBirth,
        Gender = s.Gender,
        PhotoUrl = null,
        SchoolName = s.School.Name,
        SchoolCode = s.School.Code,
        SchoolLogoUrl = null,
        ClassName = s.Class.Name,
        SessionName = s.Session.Name,
        HallTicketNo = s.AdmitCard?.HallTicketNo,
        ExamCenter = s.AdmitCard?.ExamCenter,
        ExamCenterCode = s.AdmitCard?.ExamCenterCode,
        ExamCenterAddress = s.AdmitCard?.ExamCenterAddress,
        ExamDate = s.AdmitCard?.ExamDate,
        Instructions = s.AdmitCard?.Instructions,
        IsPublished = s.AdmitCard?.IsPublished ?? false,
        PublishedDate = s.AdmitCard?.PublishedDate,
        Subjects = subjectsByClass.TryGetValue(s.ClassId, out var subjects) ? subjects : []
    };

    private static ExamResultDto MapExamResultListItem(
        Student student,
        IReadOnlyDictionary<Guid, List<ResultSubject>> linesByResult)
    {
        var result = student.ExamResult;
        if (result is null)
        {
            return new ExamResultDto
            {
                StudentId = student.Id,
                SchoolId = student.SchoolId,
                EnrollmentNo = student.EnrollmentNo,
                StudentName = student.FullName,
                SchoolName = student.School.Name,
                SchoolCode = student.School.Code,
                ClassName = student.Class.Name,
                SessionName = student.Session.Name
            };
        }

        linesByResult.TryGetValue(result.Id, out var lines);
        lines ??= [];

        return new ExamResultDto
        {
            Id = result.Id,
            StudentId = result.StudentId,
            SchoolId = student.SchoolId,
            EnrollmentNo = student.EnrollmentNo,
            StudentName = student.FullName,
            FatherName = student.FatherName,
            MotherName = student.MotherName,
            DateOfBirth = student.DateOfBirth,
            Gender = student.Gender,
            Nationality = string.IsNullOrWhiteSpace(student.Nationality) ? "INDIAN" : student.Nationality,
            PhotoUrl = null,
            SchoolName = student.School.Name,
            SchoolCode = student.School.Code,
            SchoolLogoUrl = null,
            ClassName = student.Class.Name,
            SessionName = student.Session.Name,
            HallTicketNo = student.AdmitCard?.HallTicketNo,
            ExamCenterCode = student.AdmitCard?.ExamCenterCode ?? student.School.Code,
            ExamDate = student.AdmitCard?.ExamDate,
            TotalMarks = result.TotalMarks,
            ObtainedMarks = result.ObtainedMarks,
            Percentage = result.Percentage,
            Division = result.Division,
            ResultStatus = result.ResultStatus,
            IsPublished = result.IsPublished,
            PublishedDate = result.PublishedDate,
            Subjects = lines.Select(rs => new ResultSubjectDto
            {
                SubjectId = rs.SubjectId,
                SubjectName = rs.Subject.Name,
                SubjectCode = rs.Subject.Code,
                MaxMarks = rs.MaxMarks,
                TheoryMarks = rs.TheoryMarks,
                PracticalMarks = rs.PracticalMarks,
                ObtainedMarks = rs.ObtainedMarks,
                Grade = rs.Grade
            }).ToList()
        };
    }

    private async Task<ExamResultDto> MapExamResultAsync(ExamResult result, CancellationToken cancellationToken)
    {
        var student = await BuildStudentQuery(new StudentFilterParams())
            .FirstAsync(s => s.Id == result.StudentId, cancellationToken);

        var lines = await unitOfWork.Repository<ResultSubject>().Query()
            .Include(rs => rs.Subject)
            .Where(rs => rs.ExamResultId == result.Id)
            .ToListAsync(cancellationToken);

        return new ExamResultDto
        {
            Id = result.Id,
            StudentId = result.StudentId,
            SchoolId = student.SchoolId,
            EnrollmentNo = student.EnrollmentNo,
            StudentName = student.FullName,
            FatherName = student.FatherName,
            MotherName = student.MotherName,
            DateOfBirth = student.DateOfBirth,
            Gender = student.Gender,
            Nationality = string.IsNullOrWhiteSpace(student.Nationality) ? "INDIAN" : student.Nationality,
            PhotoUrl = student.PhotoUrl,
            SchoolName = student.School.Name,
            SchoolCode = student.School.Code,
            SchoolLogoUrl = student.School.LogoUrl,
            ClassName = student.Class.Name,
            SessionName = student.Session.Name,
            HallTicketNo = student.AdmitCard?.HallTicketNo,
            ExamCenterCode = student.AdmitCard?.ExamCenterCode ?? student.School.Code,
            ExamDate = student.AdmitCard?.ExamDate,
            TotalMarks = result.TotalMarks,
            ObtainedMarks = result.ObtainedMarks,
            Percentage = result.Percentage,
            Division = result.Division,
            ResultStatus = result.ResultStatus,
            IsPublished = result.IsPublished,
            PublishedDate = result.PublishedDate,
            Subjects = lines.Select(rs => new ResultSubjectDto
            {
                SubjectId = rs.SubjectId,
                SubjectName = rs.Subject.Name,
                SubjectCode = rs.Subject.Code,
                MaxMarks = rs.MaxMarks,
                TheoryMarks = rs.TheoryMarks,
                PracticalMarks = rs.PracticalMarks,
                ObtainedMarks = rs.ObtainedMarks,
                Grade = rs.Grade
            }).ToList()
        };
    }

    private async Task ClearCurrentSessionAsync(CancellationToken cancellationToken)
    {
        var current = await unitOfWork.Repository<AcademicSession>().Query()
            .Where(s => s.IsCurrent)
            .ToListAsync(cancellationToken);
        foreach (var session in current)
        {
            session.IsCurrent = false;
            unitOfWork.Repository<AcademicSession>().Update(session);
        }
    }

    private async Task EnsureClassExistsAsync(Guid classId, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.Repository<AcademicClass>().GetByIdAsync(classId, cancellationToken)
            ?? throw new NotFoundException("Class not found.");
    }

    private async Task ValidateStudentRefsAsync(CreateUpdateStudentDto dto, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.Repository<School>().GetByIdAsync(dto.SchoolId, cancellationToken)
            ?? throw new NotFoundException("School not found.");
        _ = await unitOfWork.Repository<AcademicClass>().GetByIdAsync(dto.ClassId, cancellationToken)
            ?? throw new NotFoundException("Class not found.");
        _ = await unitOfWork.Repository<AcademicSession>().GetByIdAsync(dto.SessionId, cancellationToken)
            ?? throw new NotFoundException("Session not found.");
    }

    private async Task EnsureEnrollmentUniqueAsync(
        string enrollmentNo, Guid sessionId, Guid? excludeId, CancellationToken cancellationToken)
    {
        var exists = await unitOfWork.Repository<Student>().Query()
            .AnyAsync(s =>
                s.EnrollmentNo == enrollmentNo &&
                s.SessionId == sessionId &&
                (!excludeId.HasValue || s.Id != excludeId.Value), cancellationToken);
        if (exists)
            throw new AppException("Enrollment number already exists for this session.", 400);
    }

    private static PublicAdmitCardDto MapPublicAdmitCard(
        Student student, IReadOnlyDictionary<Guid, List<AdmitCardSubjectDto>> subjectsByClass) => new()
    {
        EnrollmentNo = student.EnrollmentNo,
        StudentName = student.FullName,
        FatherName = student.FatherName,
        MotherName = student.MotherName,
        Gender = student.Gender,
        SchoolName = student.School.Name,
        SchoolCode = student.School.Code,
        SchoolLogoUrl = student.School.LogoUrl,
        SchoolAddress = student.School.Address,
        SchoolDistrict = student.School.District,
        SchoolState = student.School.State,
        ClassName = student.Class.Name,
        SessionName = student.Session.Name,
        HallTicketNo = student.AdmitCard!.HallTicketNo,
        ExamCenter = student.AdmitCard.ExamCenter,
        ExamCenterCode = student.AdmitCard.ExamCenterCode,
        ExamCenterAddress = student.AdmitCard.ExamCenterAddress,
        ExamDate = student.AdmitCard.ExamDate,
        Instructions = student.AdmitCard.Instructions,
        DateOfBirth = student.DateOfBirth,
        PhotoUrl = student.PhotoUrl,
        Subjects = subjectsByClass.TryGetValue(student.ClassId, out var subjects) ? subjects : []
    };

    private static string CalculateDivision(decimal percentage) => percentage switch
    {
        >= 60 => "FIRST DIVISION",
        >= 45 => "SECOND DIVISION",
        >= 33 => "THIRD DIVISION",
        _ => "FAIL"
    };

    private static CourseOfferingDto MapCourseOffering(CourseOffering c) => new()
    {
        Id = c.Id,
        SchoolId = c.SchoolId,
        SchoolName = c.School.Name,
        Title = c.Title,
        Summary = c.Summary,
        ClassLevel = c.ClassLevel,
        Duration = c.Duration,
        DisplayOrder = c.DisplayOrder,
        IsPublished = c.IsPublished,
        Status = c.Status
    };
}
