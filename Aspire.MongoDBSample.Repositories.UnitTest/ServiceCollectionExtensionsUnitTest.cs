using Aspire.MongoDBSample.Core;

using Microsoft.Extensions.DependencyInjection;

namespace Aspire.MongoDBSample.Repositories.UnitTest;

public class ServiceCollectionExtensionsUnitTest
{
	[Fact]
	public void AddMongoDBSampleRepository_RegistersRepositoryServices()
	{
		var services = new ServiceCollection().AddMongoDBSampleRepository();

		Assert.Contains(services, d => d.ServiceType == typeof(TimeProvider) && d.Lifetime == ServiceLifetime.Singleton);
		Assert.Contains(services, d => d.ServiceType == typeof(IUserIdGenerator) && d.ImplementationType == typeof(UserIdGenerator));
		Assert.Contains(services, d => d.ServiceType == typeof(IPasswordHasher) && d.ImplementationType == typeof(PasswordHasher));
		Assert.Contains(services, d => d.ServiceType == typeof(IUserRepository) && d.ImplementationType == typeof(UserRepository));
	}
}
