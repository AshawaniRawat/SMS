namespace SchoolERP.Application.Exceptions;
public sealed class StudentAdmissionNumberConflictException:Exception{public StudentAdmissionNumberConflictException():base("Student.AdmissionNumberAlreadyExists"){} }
public sealed class StudentCodeConflictException:Exception{public StudentCodeConflictException():base("Student.StudentCodeAlreadyExists"){} }
public sealed class StudentParentUnavailableException:Exception{public StudentParentUnavailableException():base("Student.ParentUnavailable"){} }
