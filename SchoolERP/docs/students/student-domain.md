# Student domain foundation (P2-01)

`Student` is the permanent learner identity within one tenant and school. It may reference a primary campus, but it deliberately has no academic year, class, section, or roll number. Session placement belongs to the future `StudentEnrollment` aggregate.

Student codes are backend-generated immutable identifiers. Admission numbers are supplied by authorized administrators, immutable through normal profile editing, and unique per school. The database also enforces school-scoped uniqueness. Full Aadhaar numbers and student documents are not stored; only an optional four-digit reference is supported.

Normal API access resolves the current school from authenticated claims and returns 404 for foreign school or campus resources. Campus-scoped users see only students assigned to their campus; school-wide students are not exposed to them. List responses never contain religion, category, Aadhaar reference, or notes. Details return those values only under `Student.ViewSensitive`.

Lifecycle: Draft → Active; Active → Inactive, Withdrawn, Transferred, or Graduated; Inactive → Active, Withdrawn, Transferred, or Archived; terminal outcomes may be archived. Archived records are read-only. Activation requires an admission date, an active school, and an active assigned campus. No delete or restore endpoint exists.

Routes are under `/api/v1/students`. Profile editing cannot change tenant, school, campus, student code, admission number, or status. Lifecycle endpoints have separate permissions. Audit records contain stable identifiers, status changes, and safe profile fields; contact, religion, category, Aadhaar reference, and notes are excluded from snapshots.
