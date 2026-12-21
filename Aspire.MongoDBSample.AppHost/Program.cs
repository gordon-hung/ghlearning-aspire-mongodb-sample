var builder = DistributedApplication.CreateBuilder(args);

var mongo = builder.AddMongoDB("mongo");
var mongodb = mongo.AddDatabase("mongodb");

builder.AddDotnetProject("aspire-mongodbsample-restful", "../Aspire.MongoDBSample.RESTful/Aspire.MongoDBSample.RESTful.csproj").WithReference(mongodb);

builder.Build().Run();
