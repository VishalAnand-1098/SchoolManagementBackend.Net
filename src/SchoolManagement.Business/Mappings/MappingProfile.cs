using SchoolManagement.Business.DTOs.Auth;
using SchoolManagement.Business.DTOs.Cms;
using SchoolManagement.Business.DTOs.SchoolAdmin;
using SchoolManagement.Domain.Entities;

namespace SchoolManagement.Business.Mappings;

public class MappingProfile : AutoMapper.Profile
{
    public MappingProfile()
    {
        CreateMap<ApplicationUser, UserDto>()
            .ForMember(dest => dest.Roles, opt => opt.MapFrom(src =>
                src.UserRoles.Select(ur => ur.Role.Name)));

        CreateMap<CmsPage, CmsPageDto>();
        CreateMap<CreateUpdateCmsPageDto, CmsPage>();
        CreateMap<CmsSlider, CmsSliderDto>();
        CreateMap<CreateUpdateCmsSliderDto, CmsSlider>();
        CreateMap<CmsNews, CmsNewsDto>();
        CreateMap<CreateUpdateCmsNewsDto, CmsNews>();
        CreateMap<CmsNotice, CmsNoticeDto>();
        CreateMap<CreateUpdateCmsNoticeDto, CmsNotice>();
        CreateMap<CmsDownload, CmsDownloadDto>();
        CreateMap<CreateUpdateCmsDownloadDto, CmsDownload>();
        CreateMap<ContactMessage, ContactMessageDto>();
        CreateMap<SubmitContactDto, ContactMessage>();

        CreateMap<School, SchoolDto>()
            .ForMember(dest => dest.HasDirectorPhoto, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.DirectorPhotoUrl)));
        CreateMap<CreateUpdateSchoolDto, School>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Code, opt => opt.Ignore())
            .ForMember(dest => dest.Students, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());
        CreateMap<Student, StudentDto>()
            .ForMember(dest => dest.SchoolName, opt => opt.Ignore())
            .ForMember(dest => dest.SchoolCode, opt => opt.Ignore())
            .ForMember(dest => dest.ClassName, opt => opt.Ignore())
            .ForMember(dest => dest.SessionName, opt => opt.Ignore())
            .ForMember(dest => dest.SubjectIds, opt => opt.Ignore())
            .ForMember(dest => dest.Subjects, opt => opt.Ignore())
            .ForMember(dest => dest.RollNo, opt => opt.Ignore())
            .ForMember(dest => dest.ResultStatus, opt => opt.Ignore())
            .ForMember(dest => dest.HasAdmitCard, opt => opt.Ignore())
            .ForMember(dest => dest.AdmitCardPublished, opt => opt.Ignore())
            .ForMember(dest => dest.HasResult, opt => opt.Ignore())
            .ForMember(dest => dest.ResultPublished, opt => opt.Ignore())
            .ForMember(dest => dest.HasPhoto, opt => opt.Ignore());
        CreateMap<CreateUpdateStudentDto, Student>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.AcknowledgementNo, opt => opt.Ignore())
            .ForMember(dest => dest.EnrollmentNo, opt => opt.Ignore())
            .ForMember(dest => dest.School, opt => opt.Ignore())
            .ForMember(dest => dest.Class, opt => opt.Ignore())
            .ForMember(dest => dest.Session, opt => opt.Ignore())
            .ForMember(dest => dest.AdmitCard, opt => opt.Ignore())
            .ForMember(dest => dest.ExamResult, opt => opt.Ignore())
            .ForMember(dest => dest.StudentSubjects, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());
        CreateMap<AcademicSession, AcademicSessionDto>();
        CreateMap<AcademicClass, AcademicClassDto>();
        CreateMap<Subject, SubjectDto>();
        // PhotoUrl on DTO is applied to Student in the service, not AdmitCard
        CreateMap<CreateUpdateAdmitCardDto, AdmitCard>();
        CreateMap<CreateUpdateCourseOfferingDto, CourseOffering>();
    }
}
