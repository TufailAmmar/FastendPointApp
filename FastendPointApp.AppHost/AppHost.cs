var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.FastendPointApp>("fastendpointapp");

builder.Build().Run();
