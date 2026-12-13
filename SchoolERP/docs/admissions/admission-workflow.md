# Admission workflow

P2-06 adds controlled review and decision handling to `AdmissionApplication`. A decision never creates a Student, guardian, enrollment, section, roll number, fee, or admission number.

## Lifecycle

```text
Draft -> Submitted -> UnderReview -> Approved
  |          |             |------> Rejected
  |          |             |------> Waitlisted -> Approved / Rejected / Withdrawn
  |          |             `------> Withdrawn
  |          `--------------------> Withdrawn
  `--------------------------------> Cancelled
```

Applications must be submitted and placed under review before a decision. Approved, Rejected, Withdrawn, and Cancelled are terminal in P2-06. Waitlisted applications remain read-only but may be approved, rejected, or withdrawn.

## Reviewer and decision metadata

`ReviewerUserId` is an optional assignment. Starting review auto-assigns the authenticated user when no reviewer exists and records `ReviewStartedAt`. Decisions take their actor exclusively from the authenticated user and record `DecisionByUserId`, `DecisionAt`, an optional/required reason according to the action, and internal remarks. Rejection and waitlisting require a reason; approval does not.

Decision reason and remarks are internal administrative data. They must not be copied to public portals, structured logs, or general audit metadata.

## API and permissions

- `POST /api/v1/admission-applications/{id}/assign-reviewer` — `AdmissionApplication.AssignReviewer`
- `POST /api/v1/admission-applications/{id}/start-review` — `AdmissionApplication.MarkUnderReview`
- `POST /api/v1/admission-applications/{id}/approve` — `AdmissionApplication.Approve`
- `POST /api/v1/admission-applications/{id}/reject` — `AdmissionApplication.Reject`
- `POST /api/v1/admission-applications/{id}/waitlist` — `AdmissionApplication.Waitlist`
- Existing withdraw endpoint also accepts Waitlisted applications.

All operations reuse the application Tenant, School, and optional Campus scope. Foreign resources are not exposed. Approval revalidates Academic Year, applied Class, and Campus availability.

## Audit and future conversion

Audit action names cover reviewer assignment/unassignment, review start, approval, rejection, and waitlisting. Safe metadata consists of IDs, old/new status, and hierarchy identifiers; decision text and applicant PII are excluded.

P2-07 may replace application numbering. A later phase converts an Approved application into Student-related records; that conversion is deliberately outside this workflow.
