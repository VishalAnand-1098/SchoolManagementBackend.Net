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
    public async Task<DashboardStatsDto> GetDashboardStatsAsync(Guid? schoolId = null, CancellationToken cancellationToken = default)
    {
        var studentQuery = unitOfWork.Repository<Student>().Query();
        var admitQuery = unitOfWork.Repository<AdmitCard>().Query();
        var resultQuery = unitOfWork.Repository<ExamResult>().Query();

        if (schoolId.HasValue)
        {
            studentQuery = studentQuery.Where(s => s.SchoolId == schoolId.Value);
            admitQuery = admitQuery.Where(a => a.Student.SchoolId == schoolId.Value);
            resultQuery = resultQuery.Where(r => r.Student.SchoolId == schoolId.Value);
        }

        return new DashboardStatsDto
        {
            TotalSchools = schoolId.HasValue
                ? 1
                : await unitOfWork.Repository<School>().Query().CountAsync(cancellationToken),
            TotalStudents = await studentQuery.CountAsync(cancellationToken),
            TotalClasses = await unitOfWork.Repository<AcademicClass>().Query().CountAsync(cancellationToken),
            TotalSubjects = await unitOfWork.Repository<Subject>().Query().CountAsync(cancellationToken),
            TotalSessions = await unitOfWork.Repository<AcademicSession>().Query().CountAsync(cancellationToken),
            PublishedResults = await resultQuery.CountAsync(r => r.IsPublished, cancellationToken),
            PublishedAdmitCards = await admitQuery.CountAsync(a => a.IsPublished, cancellationToken)
        };
    }

    public async Task<IReadOnlyList<SchoolDto>> GetSchoolsAsync(CancellationToken cancellationToken = default)
    {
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
                ContactEmail = s.ContactEmail,
                DirectorName = s.DirectorName,
                DirectorPhotoUrl = null,
                DirectorPan = s.DirectorPan,
                HasDirectorPhoto = s.DirectorPhotoUrl != null && s.DirectorPhotoUrl != "",
                Status = s.Status
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<SchoolDto> GetSchoolByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<School>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("School not found.");
        return MapSchool(entity);
    }

    public async Task<SchoolDto> CreateSchoolAsync(CreateUpdateSchoolDto dto, CancellationToken cancellationToken = default)
    {
        ValidateSchoolPassword(dto.Password, required: true);

        var code = string.IsNullOrWhiteSpace(dto.Code)
            ? await GenerateSchoolCodeAsync(cancellationToken)
            : dto.Code.Trim();
        ValidateSchoolCode(code);

        if (await unitOfWork.Repository<School>().Query().AnyAsync(s => s.Code == code, cancellationToken))
            throw new AppException("School code already exists.");

        var loginEmail = ResolveLoginEmail(dto);
        if (await unitOfWork.Users.Query().AnyAsync(u => u.Email.ToLower() == loginEmail, cancellationToken))
            throw new AppException("Login email is already registered.");

        var role = await unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == AppRoles.SchoolAdmin, cancellationToken)
            ?? throw new BadRequestException("SchoolAdmin role is not configured.");

        var entity = new School
        {
            Name = dto.Name.Trim(),
            Code = code,
            Address = dto.Address.Trim(),
            District = dto.District.Trim(),
            State = dto.State.Trim(),
            DirectorName = dto.DirectorName?.Trim(),
            DirectorPhotoUrl = dto.DirectorPhotoUrl,
            DirectorPan = dto.DirectorPan?.Trim().ToUpperInvariant(),
            LogoUrl = dto.DirectorPhotoUrl,
            ContactEmail = loginEmail,
            Status = EntityStatus.Active
        };
        await unitOfWork.Repository<School>().AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var adminUser = new ApplicationUser
        {
            FullName = string.IsNullOrWhiteSpace(entity.DirectorName) ? $"{entity.Name} Admin" : entity.DirectorName,
            Email = loginEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password!),
            SchoolId = entity.Id,
            Status = EntityStatus.Active
        };
        await unitOfWork.Users.AddAsync(adminUser, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await unitOfWork.AddUserRoleAsync(new ApplicationUserRole
        {
            UserId = adminUser.Id,
            RoleId = role.Id
        }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MapSchool(entity);
    }

    public async Task<SchoolDto> UpdateSchoolAsync(Guid id, CreateUpdateSchoolDto dto, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(dto.Password))
            ValidateSchoolPassword(dto.Password, required: false);

        var entity = await unitOfWork.Repository<School>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("School not found.");

        // School code is not editable after creation.
        entity.Name = dto.Name.Trim();
        entity.Address = dto.Address.Trim();
        entity.District = dto.District.Trim();
        entity.State = dto.State.Trim();
        entity.DirectorName = dto.DirectorName?.Trim();
        entity.DirectorPan = dto.DirectorPan?.Trim().ToUpperInvariant();
        if (dto.DirectorPhotoUrl is not null)
        {
            entity.DirectorPhotoUrl = string.IsNullOrWhiteSpace(dto.DirectorPhotoUrl) ? null : dto.DirectorPhotoUrl;
            entity.LogoUrl = entity.DirectorPhotoUrl;
        }

        string? loginEmail = null;
        if (!string.IsNullOrWhiteSpace(dto.LoginEmail) || !string.IsNullOrWhiteSpace(dto.ContactEmail))
        {
            loginEmail = ResolveLoginEmail(dto);
            entity.ContactEmail = loginEmail;
        }
        else
        {
            loginEmail = entity.ContactEmail;
        }

        unitOfWork.Repository<School>().Update(entity);

        var adminUser = await unitOfWork.Users.Query()
            .FirstOrDefaultAsync(u => u.SchoolId == id, cancellationToken);

        if (adminUser is not null)
        {
            if (!string.IsNullOrWhiteSpace(loginEmail)
                && !string.Equals(adminUser.Email, loginEmail, StringComparison.OrdinalIgnoreCase))
            {
                if (await unitOfWork.Users.Query().AnyAsync(u => u.Email.ToLower() == loginEmail && u.Id != adminUser.Id, cancellationToken))
                    throw new AppException("Login email is already registered.");
                adminUser.Email = loginEmail;
            }

            adminUser.FullName = string.IsNullOrWhiteSpace(entity.DirectorName) ? $"{entity.Name} Admin" : entity.DirectorName!;
            if (!string.IsNullOrWhiteSpace(dto.Password))
                adminUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            unitOfWork.Users.Update(adminUser);
        }
        else if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            if (string.IsNullOrWhiteSpace(loginEmail))
                throw new BadRequestException("A valid login email is required for school admin access.");

            if (await unitOfWork.Users.Query().AnyAsync(u => u.Email.ToLower() == loginEmail, cancellationToken))
                throw new AppException("Login email is already registered.");

            var role = await unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == AppRoles.SchoolAdmin, cancellationToken)
                ?? throw new BadRequestException("SchoolAdmin role is not configured.");

            var newAdmin = new ApplicationUser
            {
                FullName = string.IsNullOrWhiteSpace(entity.DirectorName) ? $"{entity.Name} Admin" : entity.DirectorName!,
                Email = loginEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                SchoolId = entity.Id,
                Status = EntityStatus.Active
            };
            await unitOfWork.Users.AddAsync(newAdmin, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.AddUserRoleAsync(new ApplicationUserRole
            {
                UserId = newAdmin.Id,
                RoleId = role.Id
            }, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return MapSchool(entity);
    }

    public async Task DeleteSchoolAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<School>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("School not found.");
        entity.IsDeleted = true;
        unitOfWork.Repository<School>().Update(entity);

        var adminUsers = await unitOfWork.Users.Query()
            .Where(u => u.SchoolId == id)
            .ToListAsync(cancellationToken);
        foreach (var user in adminUsers)
        {
            user.Status = EntityStatus.Inactive;
            user.IsDeleted = true;
            unitOfWork.Users.Update(user);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static SchoolDto MapSchool(School entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Code = entity.Code,
        Address = entity.Address,
        District = entity.District,
        State = entity.State,
        ContactEmail = entity.ContactEmail,
        DirectorName = entity.DirectorName,
        DirectorPhotoUrl = entity.DirectorPhotoUrl,
        DirectorPan = entity.DirectorPan,
        HasDirectorPhoto = !string.IsNullOrWhiteSpace(entity.DirectorPhotoUrl),
        LogoUrl = entity.LogoUrl ?? entity.DirectorPhotoUrl,
        Status = entity.Status
    };

    private static void ValidateSchoolCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code) || !System.Text.RegularExpressions.Regex.IsMatch(code.Trim(), @"^\d+$"))
            throw new BadRequestException("School code must be numeric.");
    }

    private static void ValidateSchoolPassword(string? password, bool required)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            if (required)
                throw new BadRequestException("Password is required for school login.");
            return;
        }

        if (password.Length < 6)
            throw new BadRequestException("Password must be at least 6 characters.");
    }

    private static string ResolveLoginEmail(CreateUpdateSchoolDto dto)
    {
        var email = !string.IsNullOrWhiteSpace(dto.LoginEmail)
            ? dto.LoginEmail.Trim()
            : dto.ContactEmail?.Trim();

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new BadRequestException("A valid login email is required for school admin access.");

        return email.ToLowerInvariant();
    }

    private async Task<string> GenerateSchoolCodeAsync(CancellationToken cancellationToken)
    {
        var codes = await unitOfWork.Repository<School>().Query()
            .Select(s => s.Code)
            .ToListAsync(cancellationToken);

        var max = 1010000;
        foreach (var code in codes)
        {
            if (int.TryParse(code, out var n) && n > max)
                max = n;
        }

        return (max + 1).ToString();
    }

    public async Task<IReadOnlyList<AcademicSessionDto>> GetSessionsAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.Repository<AcademicSession>().Query()
            .OrderByDescending(s => s.Year)
            .ThenBy(s => s.Name)
            .Select(s => new AcademicSessionDto { Id = s.Id, Name = s.Name })
            .ToListAsync(cancellationToken);
    }

    public async Task<AcademicSessionDto> CreateSessionAsync(CreateUpdateSessionDto dto, CancellationToken cancellationToken = default)
    {
        var name = NormalizeSessionName(dto.Name);
        if (await unitOfWork.Repository<AcademicSession>().Query().AnyAsync(s => s.Name == name, cancellationToken))
            throw new AppException("Session already exists.");

        var entity = BuildSessionEntity(name);
        await unitOfWork.Repository<AcademicSession>().AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new AcademicSessionDto { Id = entity.Id, Name = entity.Name };
    }

    public async Task<AcademicSessionDto> UpdateSessionAsync(Guid id, CreateUpdateSessionDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<AcademicSession>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Session not found.");

        var name = NormalizeSessionName(dto.Name);
        if (await unitOfWork.Repository<AcademicSession>().Query().AnyAsync(s => s.Name == name && s.Id != id, cancellationToken))
            throw new AppException("Session already exists.");

        ApplySessionName(entity, name);
        unitOfWork.Repository<AcademicSession>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new AcademicSessionDto { Id = entity.Id, Name = entity.Name };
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
        return await unitOfWork.Repository<AcademicClass>().Query()
            .OrderBy(c => c.Name)
            .Select(c => new AcademicClassDto { Id = c.Id, Name = c.Name })
            .ToListAsync(cancellationToken);
    }

    public async Task<AcademicClassDto> CreateClassAsync(CreateUpdateClassDto dto, CancellationToken cancellationToken = default)
    {
        var name = dto.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("Class name is required.");
        if (await unitOfWork.Repository<AcademicClass>().Query().AnyAsync(c => c.Name == name, cancellationToken))
            throw new AppException("Class already exists.");

        var entity = new AcademicClass { Name = name, Status = EntityStatus.Active };
        await unitOfWork.Repository<AcademicClass>().AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new AcademicClassDto { Id = entity.Id, Name = entity.Name };
    }

    public async Task<AcademicClassDto> UpdateClassAsync(Guid id, CreateUpdateClassDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<AcademicClass>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Class not found.");

        var name = dto.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("Class name is required.");
        if (await unitOfWork.Repository<AcademicClass>().Query().AnyAsync(c => c.Name == name && c.Id != id, cancellationToken))
            throw new AppException("Class already exists.");

        entity.Name = name;
        unitOfWork.Repository<AcademicClass>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new AcademicClassDto { Id = entity.Id, Name = entity.Name };
    }

    public async Task DeleteClassAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<AcademicClass>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Class not found.");
        entity.IsDeleted = true;
        unitOfWork.Repository<AcademicClass>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SubjectDto>> GetSubjectsAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.Repository<Subject>().Query()
            .OrderBy(s => s.Code)
            .ThenBy(s => s.Name)
            .Select(s => new SubjectDto { Id = s.Id, Name = s.Name, Code = s.Code })
            .ToListAsync(cancellationToken);
    }

    public async Task<SubjectDto> CreateSubjectAsync(CreateUpdateSubjectDto dto, CancellationToken cancellationToken = default)
    {
        var name = dto.Name.Trim().ToUpperInvariant();
        var code = dto.Code.Trim();
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(code))
            throw new BadRequestException("Subject name and code are required.");

        // The unique index on Code is not filtered by IsDeleted, so we must also
        // consider soft-deleted subjects to avoid a database-level unique violation.
        var existing = await unitOfWork.Repository<Subject>().Query()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.Code == code, cancellationToken);

        if (existing is not null && !existing.IsDeleted)
            throw new AppException($"A subject with code '{code}' already exists.");

        if (existing is not null)
        {
            // Re-activate a previously deleted subject that reused this code.
            existing.IsDeleted = false;
            existing.Name = name;
            existing.MaxMarks = existing.MaxMarks <= 0 ? 100 : existing.MaxMarks;
            existing.Status = EntityStatus.Active;
            unitOfWork.Repository<Subject>().Update(existing);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return new SubjectDto { Id = existing.Id, Name = existing.Name, Code = existing.Code };
        }

        var entity = new Subject
        {
            Name = name,
            Code = code,
            MaxMarks = 100,
            Status = EntityStatus.Active
        };
        await unitOfWork.Repository<Subject>().AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new SubjectDto { Id = entity.Id, Name = entity.Name, Code = entity.Code };
    }

    public async Task<SubjectDto> UpdateSubjectAsync(Guid id, CreateUpdateSubjectDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<Subject>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Subject not found.");

        var name = dto.Name.Trim().ToUpperInvariant();
        var code = dto.Code.Trim();
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(code))
            throw new BadRequestException("Subject name and code are required.");
        // Include soft-deleted rows since the unique index on Code covers them too.
        if (await unitOfWork.Repository<Subject>().Query()
                .IgnoreQueryFilters()
                .AnyAsync(s => s.Code == code && s.Id != id, cancellationToken))
            throw new AppException($"A subject with code '{code}' already exists.");

        entity.Name = name;
        entity.Code = code;
        unitOfWork.Repository<Subject>().Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new SubjectDto { Id = entity.Id, Name = entity.Name, Code = entity.Code };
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
            .OrderByDescending(s => s.CreatedDate)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(s => new StudentDto
            {
                Id = s.Id,
                AcknowledgementNo = s.AcknowledgementNo,
                EnrollmentNo = s.EnrollmentNo,
                FullName = s.FullName,
                FatherName = s.FatherName,
                MotherName = s.MotherName,
                DateOfBirth = s.DateOfBirth,
                Gender = s.Gender,
                Nationality = s.Nationality,
                Address = s.Address,
                PhotoUrl = null,
                HasPhoto = s.PhotoUrl != null && s.PhotoUrl != "",
                SchoolId = s.SchoolId,
                SchoolName = s.School.Name,
                SchoolCode = s.School.Code,
                ClassId = s.ClassId,
                ClassName = s.Class.Name,
                SessionId = s.SessionId,
                SessionName = s.Session.Name,
                Status = s.Status,
                HasAdmitCard = s.AdmitCard != null,
                AdmitCardPublished = s.AdmitCard != null && s.AdmitCard.IsPublished,
                RollNo = s.AdmitCard != null ? s.AdmitCard.HallTicketNo : null,
                HasResult = s.ExamResult != null,
                ResultPublished = s.ExamResult != null && s.ExamResult.IsPublished,
                ResultStatus = s.ExamResult != null ? s.ExamResult.ResultStatus : null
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
            .Include(s => s.StudentSubjects)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new NotFoundException("Student not found.");
        var dto = MapStudent(student);
        dto.PhotoUrl = student.PhotoUrl;
        dto.SubjectIds = student.StudentSubjects.Select(ss => ss.SubjectId).ToList();
        dto.Subjects = await LoadStudentSubjectsAsync(student.Id, cancellationToken);
        return dto;
    }

    public async Task<StudentDto> CreateStudentAsync(CreateUpdateStudentDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateStudentRefsAsync(dto, cancellationToken);
        if (dto.SubjectIds is null || dto.SubjectIds.Count == 0)
            throw new BadRequestException("Select at least one subject.");

        var entity = mapper.Map<Student>(dto);
        entity.AcknowledgementNo = await GenerateAcknowledgementNoAsync(cancellationToken);
        entity.EnrollmentNo = string.Empty;
        entity.Address = dto.Address?.Trim();
        await unitOfWork.Repository<Student>().AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await ReplaceStudentSubjectsAsync(entity.Id, dto.SubjectIds, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetStudentByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<StudentDto> UpdateStudentAsync(Guid id, CreateUpdateStudentDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<Student>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Student not found.");
        await ValidateStudentRefsAsync(dto, cancellationToken);
        if (dto.SubjectIds is null || dto.SubjectIds.Count == 0)
            throw new BadRequestException("Select at least one subject.");

        // Keep acknowledgement + enrollment; school can change only if not locked by policy — allow class/session updates.
        entity.FullName = dto.FullName.Trim();
        entity.FatherName = dto.FatherName?.Trim();
        entity.MotherName = dto.MotherName?.Trim();
        entity.DateOfBirth = dto.DateOfBirth;
        entity.Gender = dto.Gender;
        entity.Nationality = dto.Nationality;
        entity.Address = dto.Address?.Trim();
        entity.ClassId = dto.ClassId;
        entity.SessionId = dto.SessionId;
        entity.SchoolId = dto.SchoolId;
        entity.Status = dto.Status;
        if (dto.PhotoUrl is not null)
            entity.PhotoUrl = string.IsNullOrWhiteSpace(dto.PhotoUrl) ? null : dto.PhotoUrl;

        unitOfWork.Repository<Student>().Update(entity);
        await ReplaceStudentSubjectsAsync(id, dto.SubjectIds, cancellationToken);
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

    public async Task<StudentDto> EnrollStudentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var student = await BuildStudentQuery(new StudentFilterParams())
            .Include(s => s.AdmitCard)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new NotFoundException("Student not found.");

        if (!string.IsNullOrWhiteSpace(student.EnrollmentNo))
            throw new AppException("Student is already enrolled.");

        var enrollmentNo = await GenerateEnrollmentNoAsync(cancellationToken);
        var rollNo = await GenerateRollNoAsync(cancellationToken);

        student.EnrollmentNo = enrollmentNo;
        unitOfWork.Repository<Student>().Update(student);

        var card = student.AdmitCard;
        if (card is null)
        {
            card = new AdmitCard
            {
                StudentId = student.Id,
                SessionId = student.SessionId,
                HallTicketNo = rollNo,
                ExamCenterCode = student.School.Code,
                ExamCenter = student.School.Name,
                IsPublished = true,
                PublishedDate = DateTime.UtcNow
            };
            await unitOfWork.Repository<AdmitCard>().AddAsync(card, cancellationToken);
        }
        else
        {
            card.HallTicketNo = string.IsNullOrWhiteSpace(card.HallTicketNo) ? rollNo : card.HallTicketNo;
            card.ExamCenterCode ??= student.School.Code;
            card.IsPublished = true;
            card.PublishedDate = DateTime.UtcNow;
            unitOfWork.Repository<AdmitCard>().Update(card);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetStudentByIdAsync(id, cancellationToken);
    }

    public async Task<AdmitCardDto> GetStudentAdmitCardAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        var student = await BuildStudentQuery(new StudentFilterParams())
            .Include(s => s.AdmitCard)
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken)
            ?? throw new NotFoundException("Student not found.");

        if (string.IsNullOrWhiteSpace(student.EnrollmentNo))
            throw new BadRequestException("Student is not enrolled yet.");

        var subjects = await LoadStudentSubjectsAsync(studentId, cancellationToken);
        if (subjects.Count == 0)
            subjects = await LoadActiveSubjectsAsync(cancellationToken);

        var dto = MapAdmitCard(student, subjects);
        dto.PhotoUrl = student.PhotoUrl;
        dto.SchoolLogoUrl = student.School.LogoUrl ?? student.School.DirectorPhotoUrl;
        return dto;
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

        var subjects = await LoadActiveSubjectsAsync(cancellationToken);
        foreach (var row in rows)
            row.Card.Subjects = subjects;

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

        var subjects = await LoadStudentSubjectsAsync(dto.StudentId, cancellationToken);
        if (subjects.Count == 0)
            subjects = await LoadActiveSubjectsAsync(cancellationToken);
        return MapAdmitCard(student, subjects);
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
                    PhotoUrl = s.PhotoUrl,
                    SchoolName = s.School.Name,
                    SchoolCode = s.School.Code,
                    SchoolLogoUrl = s.School.LogoUrl ?? s.School.DirectorPhotoUrl,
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

    public async Task<ExamResultDto> GetExamResultByStudentIdAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        var result = await unitOfWork.Repository<ExamResult>().Query()
            .FirstOrDefaultAsync(r => r.StudentId == studentId, cancellationToken)
            ?? throw new NotFoundException("Result not found for this student.");
        return await MapExamResultAsync(result, cancellationToken);
    }

    public async Task<ExamResultDto> UpsertExamResultAsync(CreateUpdateExamResultDto dto, CancellationToken cancellationToken = default)
    {
        var student = await BuildStudentQuery(new StudentFilterParams())
            .FirstOrDefaultAsync(s => s.Id == dto.StudentId, cancellationToken)
            ?? throw new NotFoundException("Student not found.");

        var classSubjects = await unitOfWork.Repository<Subject>().Query()
            .Where(s => s.Status == EntityStatus.Active)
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
                ?? throw new NotFoundException($"Subject {input.SubjectId} not found.");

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
        existing.Division = string.IsNullOrWhiteSpace(dto.Division)
            ? CalculateDivision(existing.Percentage)
            : dto.Division.Trim();
        if (dto.DispatchDate.HasValue)
        {
            existing.PublishedDate = dto.DispatchDate.Value.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(dto.DispatchDate.Value, DateTimeKind.Utc)
                : dto.DispatchDate.Value.ToUniversalTime();
        }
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
        result.PublishedDate ??= DateTime.UtcNow;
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
            .ThenBy(c => c.Title)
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
        var sessions = await unitOfWork.Repository<AcademicSession>().Query()
            .Where(s => s.Status == EntityStatus.Active)
            .OrderByDescending(s => s.Year)
            .ThenBy(s => s.Name)
            .Select(s => new PublicSessionDto { Id = s.Id, Name = s.Name })
            .ToListAsync(cancellationToken);

        if (sessions.Count > 0)
            sessions[0].IsCurrent = true;

        return sessions;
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
        string enrollmentNo, Guid? sessionId = null, Guid? schoolId = null, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<Student>().Query()
            .Include(s => s.School)
            .Include(s => s.Class)
            .Include(s => s.Session)
            .Include(s => s.AdmitCard)
            .Where(s =>
                s.EnrollmentNo == enrollmentNo &&
                s.AdmitCard != null &&
                s.AdmitCard.IsPublished);

        if (sessionId.HasValue)
            query = query.Where(s => s.SessionId == sessionId.Value);

        if (schoolId.HasValue)
            query = query.Where(s => s.SchoolId == schoolId.Value);

        query = query.OrderByDescending(s => s.Session.StartDate);

        var student = await query.FirstOrDefaultAsync(cancellationToken);

        if (student?.AdmitCard is null) return null;

        var subjects = await LoadStudentSubjectsAsync(student.Id, cancellationToken);
        if (subjects.Count == 0)
            subjects = await LoadActiveSubjectsAsync(cancellationToken);
        return MapPublicAdmitCard(student, subjects);
    }

    public async Task<PublicExamResultDto?> LookupExamResultAsync(
        string enrollmentNo, Guid? sessionId = null, Guid? schoolId = null, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<Student>().Query()
            .Include(s => s.School)
            .Include(s => s.Class)
            .Include(s => s.Session)
            .Include(s => s.AdmitCard)
            .Include(s => s.ExamResult)!.ThenInclude(r => r!.Subjects).ThenInclude(rs => rs.Subject)
            .Where(s =>
                s.EnrollmentNo == enrollmentNo &&
                s.ExamResult != null &&
                s.ExamResult.IsPublished);

        if (sessionId.HasValue)
            query = query.Where(s => s.SessionId == sessionId.Value);

        if (schoolId.HasValue)
            query = query.Where(s => s.SchoolId == schoolId.Value);

        query = query.OrderByDescending(s => s.Session.StartDate);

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
            .ThenBy(c => c.Title)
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
                s.EnrollmentNo.ToLower().Contains(term) ||
                s.AcknowledgementNo.ToLower().Contains(term));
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
        AcknowledgementNo = s.AcknowledgementNo,
        EnrollmentNo = s.EnrollmentNo,
        FullName = s.FullName,
        FatherName = s.FatherName,
        MotherName = s.MotherName,
        DateOfBirth = s.DateOfBirth,
        Gender = s.Gender,
        Nationality = s.Nationality,
        Address = s.Address,
        PhotoUrl = null,
        HasPhoto = !string.IsNullOrWhiteSpace(s.PhotoUrl),
        SchoolId = s.SchoolId,
        SchoolName = s.School.Name,
        SchoolCode = s.School.Code,
        ClassId = s.ClassId,
        ClassName = s.Class.Name,
        SessionId = s.SessionId,
        SessionName = s.Session.Name,
        Status = s.Status,
        HasAdmitCard = s.AdmitCard is not null,
        AdmitCardPublished = s.AdmitCard?.IsPublished ?? false,
        RollNo = s.AdmitCard?.HallTicketNo,
        HasResult = s.ExamResult is not null,
        ResultPublished = s.ExamResult?.IsPublished ?? false,
        ResultStatus = s.ExamResult?.ResultStatus
    };

    private async Task ReplaceStudentSubjectsAsync(Guid studentId, List<Guid> subjectIds, CancellationToken cancellationToken)
    {
        var distinctIds = subjectIds.Distinct().ToList();
        var validCount = await unitOfWork.Repository<Subject>().Query()
            .CountAsync(s => distinctIds.Contains(s.Id), cancellationToken);
        if (validCount != distinctIds.Count)
            throw new BadRequestException("One or more selected subjects are invalid.");

        await unitOfWork.Repository<StudentSubject>().Query()
            .IgnoreQueryFilters()
            .Where(ss => ss.StudentId == studentId)
            .ExecuteDeleteAsync(cancellationToken);

        foreach (var subjectId in distinctIds)
        {
            await unitOfWork.Repository<StudentSubject>().AddAsync(new StudentSubject
            {
                StudentId = studentId,
                SubjectId = subjectId
            }, cancellationToken);
        }
    }

    private async Task<List<AdmitCardSubjectDto>> LoadStudentSubjectsAsync(Guid studentId, CancellationToken cancellationToken)
    {
        return await unitOfWork.Repository<StudentSubject>().Query()
            .Where(ss => ss.StudentId == studentId)
            .OrderBy(ss => ss.Subject.Code)
            .ThenBy(ss => ss.Subject.Name)
            .Select(ss => new AdmitCardSubjectDto { Name = ss.Subject.Name, Code = ss.Subject.Code })
            .ToListAsync(cancellationToken);
    }

    private async Task<string> GenerateAcknowledgementNoAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 20; attempt++)
        {
            var ack = $"ACK{Random.Shared.Next(10_000_000, 99_999_999)}";
            var exists = await unitOfWork.Repository<Student>().Query()
                .AnyAsync(s => s.AcknowledgementNo == ack, cancellationToken);
            if (!exists) return ack;
        }
        throw new AppException("Unable to generate acknowledgement number. Please try again.");
    }

    private async Task<string> GenerateEnrollmentNoAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 20; attempt++)
        {
            // 15-digit enrollment like sample PDF (100114780689450)
            var enrollment = $"1001{Random.Shared.NextInt64(10_000_000_000L, 99_999_999_999L)}";
            var exists = await unitOfWork.Repository<Student>().Query()
                .AnyAsync(s => s.EnrollmentNo == enrollment, cancellationToken);
            if (!exists) return enrollment;
        }
        throw new AppException("Unable to generate enrollment number. Please try again.");
    }

    private async Task<string> GenerateRollNoAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 20; attempt++)
        {
            var roll = Random.Shared.Next(11_000_000, 19_999_999).ToString();
            var exists = await unitOfWork.Repository<AdmitCard>().Query()
                .AnyAsync(a => a.HallTicketNo == roll, cancellationToken);
            if (!exists) return roll;
        }
        throw new AppException("Unable to generate roll number. Please try again.");
    }

    private async Task<List<AdmitCardSubjectDto>> LoadActiveSubjectsAsync(CancellationToken cancellationToken)
    {
        return await unitOfWork.Repository<Subject>().Query()
            .Where(s => s.Status == EntityStatus.Active)
            .OrderBy(s => s.Code)
            .ThenBy(s => s.Name)
            .Select(s => new AdmitCardSubjectDto { Name = s.Name, Code = s.Code })
            .ToListAsync(cancellationToken);
    }

    private static AdmitCardDto MapAdmitCard(Student s, IReadOnlyList<AdmitCardSubjectDto> subjects) => new()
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
        Subjects = subjects.ToList()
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

    private static string NormalizeSessionName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("Session name is required.");
        return name.Trim().ToUpperInvariant();
    }

    private static AcademicSession BuildSessionEntity(string name)
    {
        var entity = new AcademicSession { Name = name, Status = EntityStatus.Active };
        ApplySessionName(entity, name);
        return entity;
    }

    private static void ApplySessionName(AcademicSession entity, string name)
    {
        entity.Name = name;
        var yearMatch = System.Text.RegularExpressions.Regex.Match(name, @"(19|20)\d{2}");
        var year = yearMatch.Success ? int.Parse(yearMatch.Value) : DateTime.UtcNow.Year;
        entity.Year = year;
        entity.StartDate = new DateOnly(year, 1, 1);
        entity.EndDate = new DateOnly(year, 12, 31);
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
        Student student, IReadOnlyList<AdmitCardSubjectDto> subjects) => new()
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
        Subjects = subjects.ToList()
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
