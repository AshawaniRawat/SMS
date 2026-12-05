# Admission enquiry management

An `AdmissionEnquiry` is a pre-admission lead owned by a Tenant and School. It may target an optional Campus, one required AcademicYear, and an optional class in that year. It is not a Student, does not create a ParentGuardian, and has no persisted AdmissionApplication reference in P2-04.

Enquiry numbers are backend-generated and unique per School. The lifecycle is New → Contacted/FollowUp → Qualified → ApplicationStarted → Closed, with NotInterested and Lost closure paths. Closed records are terminal. `AdmissionEnquiryFollowUp` is append-only and records a type, timestamp, safe summary, actor, and optional next date.

Campus users see only enquiries for their Campus; null-campus enquiries stay in the school-wide pool. APIs must additionally enforce School and Tenant scope. Contact fields, internal notes, and follow-up summaries are PII and must not be copied into logs or audit metadata.

Future P2-05 conversion will create an AdmissionApplication from a qualified enquiry and then mark the enquiry ApplicationStarted; P2-04 never creates Students or applications.
