using SchoolERP.Domain.Entities;
using SchoolERP.Domain.Enums;
using SchoolERP.Domain.Exceptions;
using Xunit;

namespace SchoolERP.UnitTests;

public sealed class AdmissionWorkflowTests
{
    private static readonly DateTime Now = new(2026, 12, 13, 8, 0, 0, DateTimeKind.Utc);
    private static AdmissionApplication Draft() => AdmissionApplication.CreateDirect(Guid.NewGuid(),Guid.NewGuid(),null,"APP-WORKFLOW",Guid.NewGuid(),Guid.NewGuid(),"Aarav",null,"Kumar",null,new(2015,8,12),Gender.Male,null,"Rajesh","+91 9000000000",null,null,"Indian",null,null,null,null,new(2026,12,13),"WalkIn",null,Now);
    private static AdmissionApplication UnderReview(out Guid reviewer){var x=Draft();x.Submit(Now);reviewer=Guid.NewGuid();x.StartReview(reviewer,Now);return x;}

    [Fact] public void Start_review_assigns_reviewer_and_timestamp(){var x=Draft();x.Submit(Now);var reviewer=Guid.NewGuid();x.StartReview(reviewer,Now);Assert.Equal(AdmissionApplicationStatus.UnderReview,x.Status);Assert.Equal(reviewer,x.ReviewerUserId);Assert.Equal(Now,x.ReviewStartedAt);}
    [Fact] public void Under_review_can_be_approved(){var x=UnderReview(out _);var actor=Guid.NewGuid();x.Approve(actor,"Eligible",Now);Assert.Equal(AdmissionApplicationStatus.Approved,x.Status);Assert.Equal(actor,x.DecisionByUserId);Assert.Equal(Now,x.DecisionAt);}
    [Fact] public void Waitlist_can_be_approved_and_latest_decision_wins(){var x=UnderReview(out _);x.Waitlist(Guid.NewGuid(),"Seats pending",null,Now);var actor=Guid.NewGuid();var later=Now.AddDays(1);x.Approve(actor,"Seat released",later);Assert.Equal(AdmissionApplicationStatus.Approved,x.Status);Assert.Equal(actor,x.DecisionByUserId);Assert.Equal(later,x.DecisionAt);Assert.Null(x.DecisionReason);}
    [Fact] public void Rejection_requires_reason(){var x=UnderReview(out _);Assert.Throws<DomainException>(()=>x.Reject(Guid.NewGuid()," ",null,Now));}
    [Fact] public void Draft_and_submitted_cannot_bypass_review(){var draft=Draft();Assert.Throws<DomainException>(()=>draft.Approve(Guid.NewGuid(),null,Now));draft.Submit(Now);Assert.Throws<DomainException>(()=>draft.Approve(Guid.NewGuid(),null,Now));}
    [Fact] public void Waitlisted_can_be_withdrawn_but_approved_is_terminal(){var x=UnderReview(out _);x.Waitlist(Guid.NewGuid(),"Seats pending",null,Now);x.Withdraw("Family decision",Now);Assert.Equal(AdmissionApplicationStatus.Withdrawn,x.Status);var approved=UnderReview(out _);approved.Approve(Guid.NewGuid(),null,Now);Assert.Throws<DomainException>(()=>approved.Withdraw("No",Now));Assert.Throws<DomainException>(()=>approved.Reject(Guid.NewGuid(),"No",null,Now));}
    [Fact] public void Approval_does_not_create_student_relationships(){var x=UnderReview(out _);x.Approve(Guid.NewGuid(),null,Now);Assert.DoesNotContain("StudentId",typeof(AdmissionApplication).GetProperties().Select(p=>p.Name));}
}
