import { Link } from "react-router-dom";

export function AdmissionReviewQueuePage() {
  return (
    <main className="space-y-5">
      <header>
        <h1 className="text-3xl">Admission review queue</h1>
        <p className="text-muted-foreground">Review submitted, in-review, and waitlisted applications.</p>
      </header>
      <nav aria-label="Review queue filters" className="flex flex-wrap gap-3">
        <Link to="/admissions/applications?status=2">Pending review</Link>
        <Link to="/admissions/applications?status=3">Under review</Link>
        <Link to="/admissions/applications?status=8">Waitlisted</Link>
        <Link to="/admissions/applications?status=6">Approved</Link>
        <Link to="/admissions/applications?status=7">Rejected</Link>
      </nav>
      <p>Select a queue to open the scoped application list. Waiting time is calculated from the submission timestamp.</p>
    </main>
  );
}
