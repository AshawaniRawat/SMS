import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { PlatformDashboardPage } from "@/features/platform-dashboard/pages/PlatformDashboardPage";
import { PermissionRoute } from "./PermissionRoute";
import { AppLayout } from "@/components/layout/AppLayout";
import { SchoolDashboardPage } from "@/features/dashboard/pages/SchoolDashboardPage";
import { LoginPage } from "@/pages/LoginPage";
import { SchoolProfilePage } from "@/features/school-profile/pages/SchoolProfilePage";
import { CampusListPage } from "@/features/campuses/pages/CampusListPage";
import { CampusCreatePage } from "@/features/campuses/pages/CampusCreatePage";
import { CampusDetailsPage } from "@/features/campuses/pages/CampusDetailsPage";
import { CampusEditPage } from "@/features/campuses/pages/CampusEditPage";
import {
  AcademicYearListPage,
  AcademicYearCreatePage,
  AcademicYearDetailsPage,
  AcademicYearEditPage,
} from "@/features/academic-years/academicYears";
import {
  SchoolClassListPage,
  SchoolClassCreatePage,
  SchoolClassDetailsPage,
  SchoolClassEditPage,
} from "@/features/classes/schoolClasses";
import {
  ClassSectionListPage,
  ClassSectionCreatePage,
  ClassSectionDetailsPage,
  ClassSectionEditPage,
} from "@/features/sections/classSections";
import { SubjectListPage, SubjectCreatePage, SubjectDetailsPage, SubjectEditPage, ClassSubjectsPage } from "@/features/subjects/subjects";
import { DepartmentListPage, DepartmentCreatePage, DepartmentDetailsPage, DepartmentEditPage } from "@/features/departments/pages/DepartmentPages";
import { HouseListPage, HouseCreatePage, HouseDetailsPage, HouseEditPage } from "@/features/houses/pages/HousePages";
import { CalendarListPage, CalendarCreatePage, CalendarDetailsPage, CalendarEditPage } from "@/features/school-calendar/pages/CalendarPages";
import { UnauthorizedPage } from "@/pages/UnauthorizedPage";
import { NotFoundPage } from "@/pages/NotFoundPage";
import { AuditLogListPage } from "@/features/audit/pages/AuditLogListPage";
import { session } from "@/auth/session";
import { TenantManagementPage } from "@/features/tenants/TenantManagementPage";
import { StudentListPage,StudentCreatePage,StudentDetailsPage,StudentEditPage } from "@/features/students/StudentPages";
import { ParentGuardianListPage,ParentGuardianCreatePage,ParentGuardianDetailsPage,ParentGuardianEditPage } from "@/features/guardians/guardians";
import { AdmissionEnquiryListPage,AdmissionEnquiryCreatePage,AdmissionEnquiryDetailsPage,AdmissionEnquiryEditPage } from "@/features/admission-enquiries/AdmissionEnquiryPages";
import { AdmissionApplicationListPage,AdmissionApplicationCreatePage,AdmissionApplicationDetailsPage,AdmissionApplicationEditPage } from "@/features/admission-applications/AdmissionApplicationPages";
import { AdmissionReviewQueuePage } from "@/features/admission-applications/AdmissionReviewQueuePage";
function HomeRoute(){if(!session.token())return <Navigate to="/login" replace/>;return <Navigate to={session.isPlatformUser()?"/platform/dashboard":"/dashboard"} replace/>;}
export function AppRouter() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<AppLayout />}>
          <Route path="/" element={<HomeRoute/>}/>
          <Route
            element={<PermissionRoute permission="School.ViewDashboard" />}
          >
            <Route path="/dashboard" element={<SchoolDashboardPage />} />
          </Route>
          <Route element={<PermissionRoute permission="School.View" />}>
            <Route path="/settings/school" element={<SchoolProfilePage />} />
          </Route>
          <Route element={<PermissionRoute permission="Campus.View" />}>
            <Route path="/campuses" element={<CampusListPage />} />
            <Route path="/campuses/:id" element={<CampusDetailsPage />} />
            <Route path="/campuses/:id/edit" element={<CampusEditPage />} />
          </Route>
          <Route element={<PermissionRoute permission="Campus.Create" />}>
            <Route path="/campuses/new" element={<CampusCreatePage />} />
          </Route>
          <Route element={<PermissionRoute permission="AcademicYear.View" />}>
            <Route path="/academic-years" element={<AcademicYearListPage />} />
            <Route
              path="/academic-years/:id"
              element={<AcademicYearDetailsPage />}
            />
            <Route
              path="/academic-years/:id/edit"
              element={<AcademicYearEditPage />}
            />
          </Route>
          <Route element={<PermissionRoute permission="AcademicYear.Create" />}>
            <Route
              path="/academic-years/new"
              element={<AcademicYearCreatePage />}
            />
          </Route>
          <Route element={<PermissionRoute permission="Class.View" />}>
            <Route path="/classes" element={<SchoolClassListPage />} />
            <Route path="/classes/:id" element={<SchoolClassDetailsPage />} />
          </Route>
          <Route element={<PermissionRoute permission="Class.Edit" />}>
            <Route path="/classes/:id/edit" element={<SchoolClassEditPage />} />
          </Route>
          <Route element={<PermissionRoute permission="Class.Create" />}>
            <Route path="/classes/new" element={<SchoolClassCreatePage />} />
          </Route>
          <Route element={<PermissionRoute permission="Section.View" />}>
            <Route path="/sections" element={<ClassSectionListPage />} />
            <Route path="/sections/:id" element={<ClassSectionDetailsPage />} />
          </Route>
          <Route element={<PermissionRoute permission="Section.Create" />}>
            <Route
              path="/classes/:classId/sections/new"
              element={<ClassSectionCreatePage />}
            />
          </Route>
          <Route element={<PermissionRoute permission="Section.Edit" />}>
            <Route
              path="/sections/:id/edit"
              element={<ClassSectionEditPage />}
            />
          </Route>
          <Route element={<PermissionRoute permission="Subject.View" />}>
            <Route path="/subjects" element={<SubjectListPage />} />
            <Route path="/subjects/:id" element={<SubjectDetailsPage />} />
            <Route path="/classes/:classId/subjects" element={<ClassSubjectsPage />} />
          </Route>
          <Route element={<PermissionRoute permission="Subject.Create" />}>
            <Route path="/subjects/new" element={<SubjectCreatePage />} />
          </Route>
          <Route element={<PermissionRoute permission="Subject.Edit" />}>
            <Route path="/subjects/:id/edit" element={<SubjectEditPage />} />
          </Route>
          <Route element={<PermissionRoute permission="Department.View" />}>
            <Route path="/departments" element={<DepartmentListPage />} />
            <Route path="/departments/:id" element={<DepartmentDetailsPage />} />
          </Route>
          <Route element={<PermissionRoute permission="Department.Create" />}>
            <Route path="/departments/new" element={<DepartmentCreatePage />} />
          </Route>
          <Route element={<PermissionRoute permission="Department.Edit" />}>
            <Route path="/departments/:id/edit" element={<DepartmentEditPage />} />
          </Route>
          <Route element={<PermissionRoute permission="House.View" />}>
            <Route path="/houses" element={<HouseListPage />} />
            <Route path="/houses/:id" element={<HouseDetailsPage />} />
          </Route>
          <Route element={<PermissionRoute permission="House.Create" />}>
            <Route path="/houses/new" element={<HouseCreatePage />} />
          </Route>
          <Route element={<PermissionRoute permission="House.Edit" />}>
            <Route path="/houses/:id/edit" element={<HouseEditPage />} />
          </Route>
          <Route element={<PermissionRoute permission="Calendar.View" />}><Route path="/calendar" element={<CalendarListPage/>}/><Route path="/calendar/:id" element={<CalendarDetailsPage/>}/></Route>
          <Route element={<PermissionRoute permission="Calendar.Create" />}><Route path="/calendar/new" element={<CalendarCreatePage/>}/></Route>
          <Route element={<PermissionRoute permission="Calendar.Edit" />}><Route path="/calendar/:id/edit" element={<CalendarEditPage/>}/></Route>
          <Route element={<PermissionRoute permission="Student.View" />}><Route path="/students" element={<StudentListPage/>}/><Route path="/students/:id" element={<StudentDetailsPage/>}/></Route>
          <Route element={<PermissionRoute permission="Student.Create" />}><Route path="/students/new" element={<StudentCreatePage/>}/></Route>
          <Route element={<PermissionRoute permission="Student.Edit" />}><Route path="/students/:id/edit" element={<StudentEditPage/>}/></Route>
          <Route element={<PermissionRoute permission="ParentGuardian.View" />}><Route path="/parent-guardians" element={<ParentGuardianListPage/>}/><Route path="/parent-guardians/:id" element={<ParentGuardianDetailsPage/>}/></Route>
          <Route element={<PermissionRoute permission="ParentGuardian.Create" />}><Route path="/parent-guardians/new" element={<ParentGuardianCreatePage/>}/></Route>
          <Route element={<PermissionRoute permission="ParentGuardian.Edit" />}><Route path="/parent-guardians/:id/edit" element={<ParentGuardianEditPage/>}/></Route>
          <Route element={<PermissionRoute permission="AdmissionEnquiry.View" />}><Route path="/admissions/enquiries" element={<AdmissionEnquiryListPage/>}/><Route path="/admissions/enquiries/:id" element={<AdmissionEnquiryDetailsPage/>}/></Route>
          <Route element={<PermissionRoute permission="AdmissionEnquiry.Create" />}><Route path="/admissions/enquiries/new" element={<AdmissionEnquiryCreatePage/>}/></Route>
          <Route element={<PermissionRoute permission="AdmissionEnquiry.Edit" />}><Route path="/admissions/enquiries/:id/edit" element={<AdmissionEnquiryEditPage/>}/></Route>
          <Route element={<PermissionRoute permission="AdmissionApplication.View" />}><Route path="/admissions/applications" element={<AdmissionApplicationListPage/>}/><Route path="/admissions/applications/:id" element={<AdmissionApplicationDetailsPage/>}/><Route path="/admissions/review" element={<AdmissionReviewQueuePage/>}/></Route>
          <Route element={<PermissionRoute permission="AdmissionApplication.Create" />}><Route path="/admissions/applications/new" element={<AdmissionApplicationCreatePage/>}/></Route>
          <Route element={<PermissionRoute permission="AdmissionApplication.Edit" />}><Route path="/admissions/applications/:id/edit" element={<AdmissionApplicationEditPage/>}/></Route>
          <Route
            element={<PermissionRoute permission="Platform.ViewDashboard" />}
          >
            <Route
              path="/platform/dashboard"
              element={<PlatformDashboardPage />}
            />
          </Route>
          <Route element={<PermissionRoute permission="Platform.ManageTenants" />}><Route path="/platform/tenants" element={<TenantManagementPage/>}/></Route>
          <Route element={<PermissionRoute permission="Audit.View" />}><Route path="/audit-logs" element={<AuditLogListPage/>}/></Route>
          <Route element={<PermissionRoute permission="Audit.PlatformView" />}><Route path="/platform/audit-logs" element={<AuditLogListPage/>}/></Route>
        </Route>
        <Route path="/login" element={<LoginPage />} />
        <Route path="/unauthorized" element={<UnauthorizedPage />} />
        <Route path="/not-found" element={<NotFoundPage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Routes>
    </BrowserRouter>
  );
}
