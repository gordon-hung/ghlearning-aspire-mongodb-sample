using Aspire.MongoDBSample.Core.ApplicationServices;

using MediatR;

using Microsoft.Extensions.DependencyInjection;

namespace Aspire.MongoDBSample.Core.UnitTest.DependencyInjection;

public class ServiceCollectionExtensionsUnitTest
{
	[Fact]
	public void AddMongoDBSampleCore_RegistersMediatorAndHandlers()
	{
		var services = new ServiceCollection().AddMongoDBSampleCore();

		Assert.Contains(services, d => d.ServiceType == typeof(IMediator));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserAddRequest, string>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserGetByIdRequest, UserInfoResponse?>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserGetByUsernameRequest, UserInfoResponse?>));
	}
}
