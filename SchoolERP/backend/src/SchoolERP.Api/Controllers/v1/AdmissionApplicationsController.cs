using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolERP.Api.Security;
using SchoolERP.Application.Common.Pagination;
using SchoolERP.Application.Features.AdmissionApplications;
using SchoolERP.Domain.Enums;
using SchoolERP.Domain.Security;
using SchoolERP.Shared.Models;

namespace SchoolERP.Api.Controllers.v1;

[ApiController,Authorize,Route("api/v1/admission-applications"),Tags("Admission Applications")]
public sealed class AdmissionApplicationsController(IAdmissionApplicationService service):ControllerBase
{
 [HttpGet,RequirePermission(PermissionCatalog.AdmissionApplication.View)] public async Task<ActionResult<ApiResponse<PagedResult<AdmissionApplicationListItemDto>>>>List(int pageNumber=1,int pageSize=20,string? search=null,AdmissionApplicationStatus? status=null,Guid? academicYearId=null,Guid? appliedClassId=null,Guid? campusId=null,string? origin=null,CancellationToken ct=default)=>Ok(ApiResponse<PagedResult<AdmissionApplicationListItemDto>>.Ok(await service.ListAsync(pageNumber,pageSize,search,status,academicYearId,appliedClassId,campusId,origin,ct)));
 [HttpGet("{id:guid}"),RequirePermission(PermissionCatalog.AdmissionApplication.View)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>Get(Guid id,CancellationToken ct)=>Result(await service.GetAsync(id,ct));
 [HttpPost,RequirePermission(PermissionCatalog.AdmissionApplication.Create)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>Create(AdmissionApplicationRequest r,CancellationToken ct){var x=await service.CreateAsync(r,ct);return Created($"/api/v1/admission-applications/{x.Id}",ApiResponse<AdmissionApplicationDetailsDto>.Ok(x));}
 [HttpPut("{id:guid}"),RequirePermission(PermissionCatalog.AdmissionApplication.Edit)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>Update(Guid id,AdmissionApplicationRequest r,CancellationToken ct)=>Result(await service.UpdateAsync(id,r,ct));
 [HttpPost("{id:guid}/submit"),RequirePermission(PermissionCatalog.AdmissionApplication.Submit)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>Submit(Guid id,CancellationToken ct)=>Result(await service.SubmitAsync(id,ct));
 [HttpPost("{id:guid}/mark-under-review"),RequirePermission(PermissionCatalog.AdmissionApplication.MarkUnderReview)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>Review(Guid id,CancellationToken ct)=>Result(await service.StartReviewAsync(id,ct));
 [HttpPost("{id:guid}/start-review"),RequirePermission(PermissionCatalog.AdmissionApplication.MarkUnderReview)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>StartReview(Guid id,CancellationToken ct)=>Result(await service.StartReviewAsync(id,ct));
 [HttpPost("{id:guid}/assign-reviewer"),RequirePermission(PermissionCatalog.AdmissionApplication.AssignReviewer)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>AssignReviewer(Guid id,AssignReviewerRequest r,CancellationToken ct)=>Result(await service.AssignReviewerAsync(id,r.ReviewerUserId,ct));
 [HttpPost("{id:guid}/approve"),RequirePermission(PermissionCatalog.AdmissionApplication.Approve)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>Approve(Guid id,ApprovalRequest r,CancellationToken ct)=>Result(await service.ApproveAsync(id,r.Remarks,ct));
 [HttpPost("{id:guid}/reject"),RequirePermission(PermissionCatalog.AdmissionApplication.Reject)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>Reject(Guid id,DecisionRequest r,CancellationToken ct)=>Result(await service.RejectAsync(id,r.Reason,r.Remarks,ct));
 [HttpPost("{id:guid}/waitlist"),RequirePermission(PermissionCatalog.AdmissionApplication.Waitlist)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>Waitlist(Guid id,DecisionRequest r,CancellationToken ct)=>Result(await service.WaitlistAsync(id,r.Reason,r.Remarks,ct));
 [HttpPost("{id:guid}/withdraw"),RequirePermission(PermissionCatalog.AdmissionApplication.Withdraw)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>Withdraw(Guid id,ReasonRequest r,CancellationToken ct)=>Result(await service.WithdrawAsync(id,r.Reason,ct));
 [HttpPost("{id:guid}/cancel"),RequirePermission(PermissionCatalog.AdmissionApplication.Cancel)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>Cancel(Guid id,ReasonRequest r,CancellationToken ct)=>Result(await service.CancelAsync(id,r.Reason,ct));
 private ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>Result(AdmissionApplicationDetailsDto? x)=>x is null?NotFound():Ok(ApiResponse<AdmissionApplicationDetailsDto>.Ok(x));
}

[ApiController,Authorize,Route("api/v1/admission-enquiries/{enquiryId:guid}/create-application"),Tags("Admission Applications")]
public sealed class AdmissionEnquiryConversionController(IAdmissionApplicationService service):ControllerBase
{
 [HttpPost,RequirePermission(PermissionCatalog.AdmissionApplication.ConvertFromEnquiry)] public async Task<ActionResult<ApiResponse<AdmissionApplicationDetailsDto>>>Create(Guid enquiryId,CreateApplicationFromEnquiryRequest r,CancellationToken ct){var x=await service.ConvertAsync(enquiryId,r,ct);return x is null?NotFound():Created($"/api/v1/admission-applications/{x.Id}",ApiResponse<AdmissionApplicationDetailsDto>.Ok(x));}
}
