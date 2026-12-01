using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Business.DTOs.Common;
using SchoolManagement.Business.DTOs.Pragyan;
using SchoolManagement.Business.Interfaces;

namespace SchoolManagement.API.Controllers.Pragyan;

/// <summary>Public "Contact Us" enquiry form of the Pragyan website.</summary>
[ApiController]
[Route("api/pragyan/contact-us")]
[AllowAnonymous]
public class PragyanContactUsController(IPragyanContactService contactService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ApiResponse>> Submit([FromBody] PragyanContactRequestDto dto, CancellationToken ct)
    {
        await contactService.SubmitAsync(dto, ct);
        return Ok(ApiResponse.Ok("Thank you! Your enquiry has been received. Our team will contact you soon."));
    }
}
