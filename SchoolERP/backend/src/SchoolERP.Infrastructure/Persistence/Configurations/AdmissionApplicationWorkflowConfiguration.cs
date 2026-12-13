using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Entities;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public sealed class AdmissionApplicationWorkflowConfiguration : IEntityTypeConfiguration<AdmissionApplication>
{
    public void Configure(EntityTypeBuilder<AdmissionApplication> builder)
    {
        builder.Property(x => x.ReviewerUserId).HasColumnName("reviewer_user_id");
        builder.Property(x => x.ReviewStartedAt).HasColumnName("review_started_at");
        builder.Property(x => x.DecisionByUserId).HasColumnName("decision_by_user_id");
        builder.Property(x => x.DecisionAt).HasColumnName("decision_at");
        builder.Property(x => x.DecisionReason).HasColumnName("decision_reason").HasMaxLength(500);
        builder.Property(x => x.DecisionRemarks).HasColumnName("decision_remarks").HasMaxLength(2000);

        builder.HasIndex(x => new { x.SchoolId, x.ReviewerUserId, x.Status })
            .HasDatabaseName("ix_admission_applications_school_reviewer_status");
        builder.HasIndex(x => x.DecisionAt).HasDatabaseName("ix_admission_applications_decision_at");
        builder.HasIndex(x => x.DecisionByUserId).HasDatabaseName("ix_admission_applications_decision_by");
    }
}
