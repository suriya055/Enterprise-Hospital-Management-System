using Hospital.SharedKernel.Errors;
using Hospital.SharedKernel.Results;
using Xunit;

namespace Hospital.UnitTests.Foundation;

public sealed class ResultTests
{
    [Fact]
    public void Success_Should_Not_Have_Error()
    {
        Result result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.Equal(Error.None, result.Error);
    }

    [Fact]
    public void Failure_Should_Expose_Error()
    {
        Error error = Error.Failure("Foundation.Error", "Foundation failure.");

        Result result = Result.Failure(error);

        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }
}
