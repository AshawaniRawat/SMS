namespace SchoolERP.Application.Features.AdmissionApplications;

public enum AdmissionReviewerState { NotFound, Inactive, Active }

public interface IAdmissionReviewerDirectory
{
    Task<AdmissionReviewerState> GetStateAsync(Guid userId, Guid tenantId, Guid schoolId, CancellationToken cancellationToken);
}
