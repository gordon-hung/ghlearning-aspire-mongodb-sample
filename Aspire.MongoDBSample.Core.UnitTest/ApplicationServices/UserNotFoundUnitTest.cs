using Aspire.MongoDBSample.Core.ApplicationServices;
using Aspire.MongoDBSample.Core.Models;

using NSubstitute;

namespace Aspire.MongoDBSample.Core.UnitTest.ApplicationServices;

public class UserNotFoundUnitTest
{
	[Fact]
	public async Task GetById_WhenUserDoesNotExist_ReturnsNull()
	{
		var repository = Substitute.For<IUserRepository>();
		repository.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((UserInfo?)null);

		var actual = await new UserGetByIdRequestHandler(repository).Handle(new UserGetByIdRequest("MISSING"), CancellationToken.None);

		Assert.Null(actual);
		await repository.Received(1).GetByIdAsync("missing", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetByUsername_WhenUserDoesNotExist_ReturnsNull()
	{
		var repository = Substitute.For<IUserRepository>();
		repository.GetByUsernameAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((UserInfo?)null);

		var actual = await new UserGetByUsernameRequestHandler(repository).Handle(new UserGetByUsernameRequest("Nobody"), CancellationToken.None);

		Assert.Null(actual);
		await repository.Received(1).GetByUsernameAsync("nobody", Arg.Any<CancellationToken>());
	}
}
