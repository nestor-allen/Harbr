using Harbr.Application.Projects.Queries.GetProjects;
using Shouldly;

namespace Harbr.UnitTests.Projects;

public class GetProjectsQueryValidatorTests
{
    private readonly GetProjectsQueryValidator _validator = new();

    [Theory]
    [InlineData(1, 1)]
    [InlineData(1, 20)]
    [InlineData(5, 100)]
    public void ValidPaging_Passes(int page, int pageSize) =>
        _validator.Validate(new GetProjectsQuery(page, pageSize)).IsValid.ShouldBeTrue();

    [Theory]
    [InlineData(0, 20)]
    [InlineData(-1, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public void InvalidPaging_Fails(int page, int pageSize) =>
        _validator.Validate(new GetProjectsQuery(page, pageSize)).IsValid.ShouldBeFalse();
}