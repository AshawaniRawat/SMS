import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Link, useNavigate, useParams } from "react-router-dom";
import { httpClient } from "@/api/httpClient";
import { session } from "@/auth/session";
const statuses: Record<number, string> = {
  1: "Draft",
  2: "Submitted",
  3: "Under review",
  4: "Withdrawn",
  5: "Cancelled",
  6: "Approved",
  7: "Rejected",
  8: "Waitlisted",
};
const schema = z.object({
  campusId: z.string().optional(),
  academicYearId: z.uuid(),
  appliedClassId: z.uuid(),
  studentFirstName: z.string().min(1).max(100),
  studentMiddleName: z.string().max(100).optional(),
  studentLastName: z.string().min(1).max(100),
  preferredName: z.string().max(100).optional(),
  dateOfBirth: z.string().min(1),
  gender: z.number(),
  bloodGroup: z.number().optional(),
  parentName: z.string().min(1).max(200),
  primaryPhone: z.string().min(1).max(30),
  alternatePhone: z.string().max(30).optional(),
  email: z.union([z.literal(""), z.email()]),
  nationality: z.string().max(100).optional(),
  motherTongue: z.string().max(100).optional(),
  religion: z.string().max(100).optional(),
  category: z.string().max(100).optional(),
  aadhaarLast4: z.union([z.literal(""), z.string().regex(/^\d{4}$/)]),
  applicationDate: z.string().optional(),
  source: z.string().max(100).optional(),
  notes: z.string().max(2000).optional(),
});
type Input = z.infer<typeof schema>;
type App = Input & {
  id: string;
  applicationNumber: string;
  studentFullName: string;
  academicYearName: string;
  appliedClassName: string;
  campusName?: string | null;
  status: number;
  origin: string;
  admissionEnquiryId?: string | null;
  sourceEnquiryNumber?: string | null;
  createdAt: string;
  submittedAt?: string | null;
  reviewStartedAt?: string | null;
  decisionAt?: string | null;
  decisionReason?: string | null;
  decisionRemarks?: string | null;
};
type Page = { items: App[] };
const u = <T,>(x: { data: { data: T } }) => x.data.data;
const api = {
  list: async (p: URLSearchParams) =>
    u<Page>(await httpClient.get("/v1/admission-applications?" + p)),
  get: async (id: string) =>
    u<App>(await httpClient.get(`/v1/admission-applications/${id}`)),
  create: async (x: Input) =>
    u<App>(await httpClient.post("/v1/admission-applications", clean(x))),
  update: async (id: string, x: Input) =>
    u<App>(await httpClient.put(`/v1/admission-applications/${id}`, clean(x))),
  action: async (id: string, a: string, b: unknown = {}) =>
    u<App>(await httpClient.post(`/v1/admission-applications/${id}/${a}`, b)),
};
function clean(x: Input) {
  return {
    ...x,
    campusId: x.campusId || null,
    aadhaarLast4: x.aadhaarLast4 || null,
    email: x.email || null,
    applicationDate: x.applicationDate || null,
  };
}
export function AdmissionApplicationListPage() {
  const [s, setS] = useState("");
  const q = useQuery({
    queryKey: ["admission-applications", s],
    queryFn: () => api.list(new URLSearchParams({ search: s })),
  });
  return (
    <main className="space-y-5">
      <header className="flex justify-between">
        <h1 className="text-3xl">Admission applications</h1>
        {session.hasPermission("AdmissionApplication.Create") && (
          <Link to="/admissions/applications/new">Create application</Link>
        )}
      </header>
      <input
        aria-label="Search applications"
        className="w-full rounded border p-2"
        value={s}
        onChange={(e) => setS(e.target.value)}
        placeholder="Application, applicant, parent or phone"
      />
      {!q.data?.items.length ? (
        <p>No admission applications found.</p>
      ) : (
        <div className="overflow-x-auto rounded border">
          <table className="w-full">
            <thead>
              <tr>
                {[
                  "Application #",
                  "Applicant",
                  "Parent",
                  "Class",
                  "Academic year",
                  "Origin",
                  "Status",
                ].map((x) => (
                  <th className="p-3 text-left" key={x}>
                    {x}
                  </th>
                ))}
              </tr>
            </thead>
            <tbody>
              {q.data.items.map((x) => (
                <tr className="border-t" key={x.id}>
                  <td className="p-3">
                    <Link to={`/admissions/applications/${x.id}`}>
                      {x.applicationNumber}
                    </Link>
                  </td>
                  <td>{x.studentFullName}</td>
                  <td>{x.parentName}</td>
                  <td>{x.appliedClassName}</td>
                  <td>{x.academicYearName}</td>
                  <td>{x.origin}</td>
                  <td>{statuses[x.status]}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </main>
  );
}
function Form({
  value,
  onSave,
  busy,
}: {
  value?: App;
  onSave: (x: Input) => void;
  busy: boolean;
}) {
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<Input>({
    resolver: zodResolver(schema),
    defaultValues:
      value ?? ({ gender: 1, aadhaarLast4: "", email: "" } as Input),
  });
  const fields: Array<[keyof Input, string, string?]> = [
    ["studentFirstName", "First name"],
    ["studentMiddleName", "Middle name"],
    ["studentLastName", "Last name"],
    ["preferredName", "Preferred name"],
    ["dateOfBirth", "Date of birth", "date"],
    ["parentName", "Parent name"],
    ["primaryPhone", "Primary phone"],
    ["alternatePhone", "Alternate phone"],
    ["email", "Email", "email"],
    ["campusId", "Campus ID"],
    ["academicYearId", "Academic year ID"],
    ["appliedClassId", "Applied class ID"],
    ["applicationDate", "Application date", "date"],
    ["nationality", "Nationality"],
    ["motherTongue", "Mother tongue"],
    ["religion", "Religion"],
    ["category", "Category"],
    ["aadhaarLast4", "Aadhaar last 4"],
    ["source", "Source"],
  ];
  return (
    <form
      className="grid gap-4 rounded border p-6 md:grid-cols-2"
      onSubmit={handleSubmit(onSave)}
    >
      {fields.map(([k, l, t]) => (
        <label key={k}>
          {l}
          <input
            type={t}
            className="mt-1 w-full rounded border p-2"
            {...register(k)}
          />
          {errors[k] && <span role="alert">{errors[k]?.message}</span>}
        </label>
      ))}
      <label>
        Gender
        <select {...register("gender", { valueAsNumber: true })}>
          <option value="1">Male</option>
          <option value="2">Female</option>
          <option value="3">Other</option>
          <option value="4">Prefer not to say</option>
        </select>
      </label>
      <label className="md:col-span-2">
        Notes
        <textarea
          className="w-full rounded border p-2"
          {...register("notes")}
        />
      </label>
      <button
        disabled={busy}
        className="rounded bg-primary p-3 text-primary-foreground md:col-span-2"
      >
        Save application
      </button>
    </form>
  );
}
export function AdmissionApplicationCreatePage() {
  const nav = useNavigate();
  const m = useMutation({
    mutationFn: api.create,
    onSuccess: (x) => nav(`/admissions/applications/${x.id}`),
  });
  return (
    <main>
      <h1 className="text-3xl">Create admission application</h1>
      <Form busy={m.isPending} onSave={(x) => m.mutate(x)} />
    </main>
  );
}
export function AdmissionApplicationEditPage() {
  const { id = "" } = useParams();
  const q = useQuery({
    queryKey: ["admission-application", id],
    queryFn: () => api.get(id),
  });
  const nav = useNavigate();
  const m = useMutation({
    mutationFn: (x: Input) => api.update(id, x),
    onSuccess: (x) => nav(`/admissions/applications/${x.id}`),
  });
  return (
    <main>
      <h1 className="text-3xl">Edit application</h1>
      {q.data && (
        <Form value={q.data} busy={m.isPending} onSave={(x) => m.mutate(x)} />
      )}
    </main>
  );
}
export function AdmissionApplicationDetailsPage() {
  const { id = "" } = useParams();
  const qc = useQueryClient();
  const q = useQuery({
    queryKey: ["admission-application", id],
    queryFn: () => api.get(id),
  });
  const m = useMutation({
    mutationFn: ({ a, b }: { a: string; b?: unknown }) => api.action(id, a, b),
    onSuccess: () =>
      qc.invalidateQueries({ queryKey: ["admission-application", id] }),
  });
  if (!q.data) return <p>Loading…</p>;
  const x = q.data;
  return (
    <main className="space-y-5">
      <header>
        <h1 className="text-3xl">
          {x.applicationNumber} · {x.studentFullName}
        </h1>
        <p>
          {statuses[x.status]} · {x.appliedClassName} · {x.academicYearName} ·{" "}
          {x.origin}
        </p>
      </header>
      <div className="flex gap-3">
        {x.status === 1 &&
          session.hasPermission("AdmissionApplication.Edit") && (
            <Link to={`/admissions/applications/${id}/edit`}>Edit</Link>
          )}
        {x.status === 1 &&
          session.hasPermission("AdmissionApplication.Submit") && (
            <button
              onClick={() =>
                confirm(
                  "After submission this application is read-only. Continue?",
                ) && m.mutate({ a: "submit" })
              }
            >
              Submit
            </button>
          )}
        {x.status === 2 &&
          session.hasPermission("AdmissionApplication.MarkUnderReview") && (
            <button onClick={() => m.mutate({ a: "start-review" })}>
              Start review
            </button>
          )}
        {(x.status === 3 || x.status === 8) && session.hasPermission("AdmissionApplication.Approve") && (
          <button onClick={() => confirm("Approve this application? Approval does not create a student yet.") && m.mutate({ a: "approve", b: { remarks: null } })}>Approve application</button>
        )}
        {(x.status === 3 || x.status === 8) && session.hasPermission("AdmissionApplication.Reject") && (
          <button onClick={() => { const reason=prompt("Rejection reason (required)"); if(reason?.trim()) m.mutate({ a: "reject", b: { reason, remarks: null } }); }}>Reject application</button>
        )}
        {x.status === 3 && session.hasPermission("AdmissionApplication.Waitlist") && (
          <button onClick={() => { const reason=prompt("Waitlist reason (required)"); if(reason?.trim()) m.mutate({ a: "waitlist", b: { reason, remarks: null } }); }}>Move to waitlist</button>
        )}
      </div>
      <section className="grid gap-3 rounded border p-6 md:grid-cols-2">
        <p>Parent: {x.parentName}</p>
        <p>Phone: {x.primaryPhone}</p>
        <p>Email: {x.email || "—"}</p>
        <p>Campus: {x.campusName || "School-level"}</p>
        {x.sourceEnquiryNumber && (
          <p>
            Source enquiry:{" "}
            <Link to={`/admissions/enquiries/${x.admissionEnquiryId}`}>
              {x.sourceEnquiryNumber}
            </Link>
          </p>
        )}
        <p className="md:col-span-2">Notes: {x.notes || "—"}</p>
      </section>
      <section className="rounded border p-6" aria-labelledby="decision-heading">
        <h2 id="decision-heading" className="text-xl">Admission decision</h2>
        <ol className="mt-3 space-y-2">
          <li>Created: {new Date(x.createdAt).toLocaleString()}</li>
          {x.submittedAt && <li>Submitted: {new Date(x.submittedAt).toLocaleString()}</li>}
          {x.reviewStartedAt && <li>Review started: {new Date(x.reviewStartedAt).toLocaleString()}</li>}
          {x.decisionAt && <li>Decision: {statuses[x.status]} on {new Date(x.decisionAt).toLocaleString()}</li>}
        </ol>
        {x.decisionReason && <p className="mt-3">Internal reason: {x.decisionReason}</p>}
        {x.decisionRemarks && <p>Internal remarks: {x.decisionRemarks}</p>}
      </section>
    </main>
  );
}
