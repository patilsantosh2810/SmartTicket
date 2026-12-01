
var builder = DistributedApplication.CreateBuilder(args);

// External infrastructure resources will be registered here.

// SmartTicket microservices will be registered here.

builder.Build().Run();
