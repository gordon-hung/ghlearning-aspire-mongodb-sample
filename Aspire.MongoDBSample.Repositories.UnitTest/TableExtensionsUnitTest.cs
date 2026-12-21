using Aspire.MongoDBSample.Repositories.Extensions;
using Aspire.MongoDBSample.Repositories.Models;

namespace Aspire.MongoDBSample.Repositories.UnitTest;

public class TableExtensionsUnitTest
{
	[Fact]
	public void GetTableName_WithTableAttribute_ReturnsAttributeName()
		=> Assert.Equal("user", typeof(User).GetTableName());

	[Fact]
	public void GetTableName_WithoutTableAttribute_ReturnsTypeName()
		=> Assert.Equal(nameof(TableExtensionsUnitTest), typeof(TableExtensionsUnitTest).GetTableName());
}
