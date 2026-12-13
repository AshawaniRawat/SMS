using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Features.AdmissionApplications;
using SchoolERP.Domain.Enums;
using SchoolERP.Infrastructure.Persistence.Context;

namespace SchoolERP.Infrastructure.Identity;

public sealed class AdmissionReviewerDirectory(SchoolErpDbContext db) : IAdmissionReviewerDirectory
{
    public async Task<AdmissionReviewerState> GetStateAsync(Guid userId, Guid tenantId, Guid schoolId, CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId && x.TenantId == tenantId && (x.SchoolId == null || x.SchoolId == schoolId), cancellationToken);
        if (user is null) return AdmissionReviewerState.NotFound;
        return user.IsActive && user.Status == UserAccountStatus.Active ? AdmissionReviewerState.Active : AdmissionReviewerState.Inactive;
    }
}
