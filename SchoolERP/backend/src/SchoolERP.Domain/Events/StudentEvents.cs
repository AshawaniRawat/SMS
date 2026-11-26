namespace SchoolERP.Domain.Events;
public sealed record StudentCreatedDomainEvent(Guid StudentId,Guid SchoolId,Guid TenantId,DateTime OccurredAt):DomainEvent(OccurredAt);
public sealed record StudentUpdatedDomainEvent(Guid StudentId,Guid SchoolId,Guid TenantId,DateTime OccurredAt):DomainEvent(OccurredAt);
public sealed record StudentActivatedDomainEvent(Guid StudentId,Guid SchoolId,Guid TenantId,DateTime OccurredAt):DomainEvent(OccurredAt);
public sealed record StudentInactivatedDomainEvent(Guid StudentId,Guid SchoolId,Guid TenantId,DateTime OccurredAt):DomainEvent(OccurredAt);
public sealed record StudentWithdrawnDomainEvent(Guid StudentId,Guid SchoolId,Guid TenantId,DateTime OccurredAt):DomainEvent(OccurredAt);
public sealed record StudentTransferredDomainEvent(Guid StudentId,Guid SchoolId,Guid TenantId,DateTime OccurredAt):DomainEvent(OccurredAt);
public sealed record StudentGraduatedDomainEvent(Guid StudentId,Guid SchoolId,Guid TenantId,DateTime OccurredAt):DomainEvent(OccurredAt);
public sealed record StudentArchivedDomainEvent(Guid StudentId,Guid SchoolId,Guid TenantId,DateTime OccurredAt):DomainEvent(OccurredAt);
