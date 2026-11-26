using Microsoft.AspNetCore.Mvc;
using SchoolERP.Application.Features.Identity;
using SchoolERP.Shared.Models;
using SchoolERP.Shared.Results;
using SchoolERP.Api.Security;
using SchoolERP.Domain.Security;
using SchoolERP.Application.Abstractions;
using SchoolERP.Application.Features.Roles;
using SchoolERP.Infrastructure.Identity;

namespace SchoolERP.Api.Controllers.v1;

// Development-only until P1-17 authorization policies can protect administrative account creation.
[ApiController]
public sealed class UserRegistrationController(IUserIdentityService identityService, IRoleManagementService roles,
    IWebHostEnvironment environment, ICurrentUser currentUser) : ControllerBase
{
    [HttpPost("api/v1/platform/users")]
    [RequirePermission(PermissionCatalog.User.Create)]
    public async Task<ActionResult<ApiResponse<UserSummaryDto>>> CreatePlatformUser(
        CreatePlatformUserRequest request, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment()) return NotFound();
        if (currentUser.TenantId.HasValue) return NotFound();
        return ToResponse(await identityService.CreatePlatformUserAsync(request, cancellationToken));
    }

    [HttpPost("api/v1/tenants/{tenantId:guid}/users")]
    [RequirePermission(PermissionCatalog.User.Create)]
    public async Task<ActionResult<ApiResponse<UserSummaryDto>>> CreateTenantUser(Guid tenantId,
        CreateTenantUserApiRequest request, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment()) return NotFound();
        if (currentUser.TenantId.HasValue && currentUser.TenantId != tenantId) return NotFound();
        var command = new CreateTenantUserRequest(tenantId, request.FirstName, request.LastName, request.Email,
            request.Password, request.SchoolId, request.CampusId, request.DisplayName, request.PhoneNumber);
        var result = await identityService.CreateTenantUserAsync(command, cancellationToken);
        if (result.IsSuccess && !currentUser.TenantId.HasValue)
        {
            var assigned = await roles.AssignSystemRoleAsync(tenantId, result.Value!.Id,
                SystemRoleCodes.TenantOwner, cancellationToken);
            if (!assigned.IsSuccess)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<UserSummaryDto>.Fail(["Tenant owner role assignment failed."], assigned.ErrorCode));
            var activated = await identityService.ActivateTenantUserAsync(tenantId, result.Value.Id, cancellationToken);
            if (!activated.IsSuccess)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<UserSummaryDto>.Fail(["Tenant owner activation failed."], activated.ErrorCode));
        }
        return ToResponse(result);
    }

    [HttpPost("api/v1/tenants/{tenantId:guid}/users/activate-by-email")]
    [RequirePermission(PermissionCatalog.Platform.ManageTenants)]
    public async Task<ActionResult<ApiResponse<bool>>> ActivateTenantUserByEmail(Guid tenantId,
        ActivateTenantUserByEmailRequest request, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment()) return NotFound();
        if (currentUser.TenantId.HasValue) return NotFound();
        var user = await identityService.FindByEmailAsync(request.Email, cancellationToken);
        if (user is null || user.TenantId != tenantId) return NotFound();
        var result = await identityService.ActivateTenantUserAsync(tenantId, user.Id, cancellationToken);
        if (result.IsSuccess) return Ok(ApiResponse<bool>.Ok(true));
        return BadRequest(ApiResponse<bool>.Fail([result.Error ?? "User activation failed."], result.ErrorCode));
    }

    private ActionResult<ApiResponse<UserSummaryDto>> ToResponse(Result<UserSummaryDto> result)
    {
        if (result.IsSuccess) return StatusCode(StatusCodes.Status201Created, ApiResponse<UserSummaryDto>.Ok(result.Value!));
        var body = ApiResponse<UserSummaryDto>.Fail([result.Error ?? "User creation failed."], result.ErrorCode);
        return result.ErrorCode switch
        {
            UserRegistrationErrorCodes.EmailAlreadyExists => Conflict(body),
            UserRegistrationErrorCodes.ScopeNotFound => NotFound(body),
            UserRegistrationErrorCodes.ScopeNotOperational => Conflict(body),
            _ => BadRequest(body)
        };
    }
}

public sealed record ActivateTenantUserByEmailRequest(string Email);
