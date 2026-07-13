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

        CreateMap<School, SchoolDto>();
        CreateMap<CreateUpdateSchoolDto, School>();
        CreateMap<AcademicSession, AcademicSessionDto>();
        CreateMap<CreateUpdateSessionDto, AcademicSession>();
        CreateMap<AcademicClass, AcademicClassDto>();
        CreateMap<CreateUpdateClassDto, AcademicClass>();
        CreateMap<Subject, SubjectDto>();
        CreateMap<CreateUpdateSubjectDto, Subject>();
        CreateMap<Student, StudentDto>();
        CreateMap<CreateUpdateStudentDto, Student>();
        // PhotoUrl on DTO is applied to Student in the service, not AdmitCard
        CreateMap<CreateUpdateAdmitCardDto, AdmitCard>();
        CreateMap<CreateUpdateCourseOfferingDto, CourseOffering>();
    }
}
