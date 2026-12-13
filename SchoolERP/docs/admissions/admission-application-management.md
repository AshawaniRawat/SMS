# Admission application management

`AdmissionApplication` is a formal applicant snapshot, not a Student. It can originate directly or from one qualified `AdmissionEnquiry`. Conversion copies prospect, contact, Campus, AcademicYear and class values so later enquiry edits cannot rewrite the formal record. It creates neither Student nor ParentGuardian and assigns no Section.

Application numbers are backend-generated `APP-` identifiers, unique within a School. A filtered unique index on `admission_enquiry_id` ensures an enquiry can produce at most one application even under concurrent requests. Conversion creates the Draft application and marks its enquiry `ApplicationStarted` in the same database save.

Draft applications are editable and may be submitted or cancelled. Submitted applications are read-only and may move to UnderReview or Withdrawn. UnderReview may be withdrawn; decision states belong to P2-06. Withdrawn and Cancelled are terminal.

Tenant filtering, mandatory School predicates, and derived Campus filtering protect every query. AcademicYear must be Draft/Active and the applied class must belong to that year and School. Sensitive religion, category, Aadhaar reference, notes, and applicant contact values must not be written to logs or audit metadata.

APIs are exposed through `/api/v1/admission-applications`; enquiry conversion uses `/api/v1/admission-enquiries/{id}/create-application`. Future P2-06 adds review decisions. Future conversion to Student, guardians, and enrollment remains outside this module.
