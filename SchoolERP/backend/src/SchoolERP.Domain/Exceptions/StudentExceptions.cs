namespace SchoolERP.Domain.Exceptions;
public sealed class StudentArchivedReadOnlyException:DomainException{public StudentArchivedReadOnlyException():base("Student.ArchivedReadOnly"){} }
public sealed class InvalidStudentStatusTransitionException:DomainException{public InvalidStudentStatusTransitionException():base("Student.InvalidStatusTransition"){} }
