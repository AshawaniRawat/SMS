# Parent and guardian management

`ParentGuardian` is a reusable, school-owned person record. It is deliberately separate from `Student` and from login identity: one guardian row can be related to several siblings without copying contact data, and no `ApplicationUser` relationship is introduced in P2-02.

```text
Tenant
└── School
    ├── Student A ── StudentGuardian ──┐
    └── Student B ── StudentGuardian ──┴── ParentGuardian P
```

`StudentGuardian` stores the relationship type, primary and emergency flags, co-residence, pickup authorization, display order, and a short administrative note. A unique pair prevents duplicate links. PostgreSQL's filtered unique index permits at most one primary guardian for each student. Changing primary loads all relationships and saves the old-primary/new-primary change together.

Guardians are Tenant- and School-scoped, never AcademicYear/Class/Section/Campus-scoped. A campus user can discover a guardian only through a linked student assigned to that campus. Cross-tenant, cross-school, and sibling-campus lookups return the same not-found result.

Lifecycle is Active → Inactive → Active or Archived. Archived is terminal. A linked guardian cannot be archived. Unlinking removes only `StudentGuardian`; the reusable guardian remains. An active student's sole primary relationship cannot be unlinked, and Student activation requires exactly one primary guardian.

APIs are under `/api/v1/parent-guardians` and `/api/v1/students/{studentId}/guardians`. They require the corresponding `ParentGuardian.*` and `StudentGuardian.*` permissions. Parent contact, address, employment, income, email, phone, and relationship notes are PII and must not be placed in logs or audit metadata. Future Parent Portal identity linkage belongs to P2-24; richer student addresses belong to P2-03.
