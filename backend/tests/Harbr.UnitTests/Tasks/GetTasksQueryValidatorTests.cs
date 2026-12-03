using Harbr.Application.Tasks.Queries.GetTasks;
using Shouldly;

namespace Harbr.UnitTests.Tasks;

public class GetTasksQueryValidatorTests
{
    private readonly GetTasksQueryValidator _validator = new();

    [Theory]
    [InlineData(1, 1)]
    [InlineData(1, 100)]
    public void ValidPaging_Passes(int page, int pageSize) =>
        _validator.Validate(new GetTasksQuery(Guid.NewGuid(), Page: page, PageSize: pageSize))
            .IsValid.ShouldBeTrue();

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public void InvalidPaging_Fails(int page, int pageSize) =>
        _validator.Validate(new GetTasksQuery(Guid.NewGuid(), Page: page, PageSize: pageSize))
            .IsValid.ShouldBeFalse();
}