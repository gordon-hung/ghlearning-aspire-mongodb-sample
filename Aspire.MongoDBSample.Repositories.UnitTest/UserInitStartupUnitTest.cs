using Aspire.MongoDBSample.Core;

using NSubstitute;

namespace Aspire.MongoDBSample.Repositories.UnitTest;

public class UserInitStartupUnitTest
{
	[Fact]
	public async Task StartAsync_InitializesRepository()
	{
		var repository = Substitute.For<IUserRepository>();
		var sut = new UserInitStartup(repository);

		await sut.StartAsync(CancellationToken.None);
		await sut.StopAsync(CancellationToken.None);

		await repository.Received(1).InitializationAsync(Arg.Any<CancellationToken>());
	}
}
