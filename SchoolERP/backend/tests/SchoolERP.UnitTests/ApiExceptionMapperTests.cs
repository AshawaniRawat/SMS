using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using SchoolERP.Api.ErrorHandling;
using SchoolERP.Application.Exceptions;
using SchoolERP.Domain.Exceptions;
using Xunit;

namespace SchoolERP.UnitTests;

public sealed class ApiExceptionMapperTests
{
    private readonly ApiExceptionMapper _mapper = new();

    [Fact]
    public void Validation_is_grouped_camel_case_and_deduplicated()
    {
        var result = _mapper.Map(new ValidationException([new ValidationFailure("Name", "Required"), new ValidationFailure("Name", "Required"), new ValidationFailure("Email", "Invalid")]));
        Assert.Equal((400, ErrorCodes.ValidationFailed), (result.StatusCode, result.Code));
        Assert.Equal(["Required"], result.Errors!["name"]);
        Assert.Equal(["Invalid"], result.Errors["email"]);
    }

    [Fact]
    public void Not_found_is_safe_and_specific()
    {
        var result = _mapper.Map(new ResourceNotFoundException("Campus"));
        Assert.Equal((404, "Campus.NotFound", "Campus not found."), (result.StatusCode, result.Code, result.Message));
    }

    [Fact]
    public void Conflict_is_409()
    {
        var result = _mapper.Map(new HouseCodeConflictException());
        Assert.Equal((409, "House.CodeAlreadyExists"), (result.StatusCode, result.Code));
    }

    [Fact]
    public void Admission_application_duplicate_conversion_is_409()
    {
        var result = _mapper.Map(new DomainException("AdmissionApplication.EnquiryAlreadyConverted"));
        Assert.Equal((409, "AdmissionApplication.EnquiryAlreadyConverted"), (result.StatusCode, result.Code));
    }

    [Fact]
    public void Concurrency_is_409()
    {
        var result = _mapper.Map(new DbUpdateConcurrencyException("database detail"));
        Assert.Equal((409, ErrorCodes.Concurrency), (result.StatusCode, result.Code));
        Assert.DoesNotContain("database", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Unknown_exception_does_not_expose_message()
    {
        var result = _mapper.Map(new Exception("sensitive internal detail at C:\\secret.cs"));
        Assert.Equal((500, ErrorCodes.Unexpected, "An unexpected error occurred."), (result.StatusCode, result.Code, result.Message));
        Assert.DoesNotContain("sensitive", result.Message);
    }
}
