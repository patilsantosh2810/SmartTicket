
// Initialize the SmartTicket distributed application builder.
var builder = DistributedApplication.CreateBuilder(args);

// External infrastructure resources will be registered here.

// SmartTicket microservices will be registered here.

// Build and run the distributed application.
builder.Build().Run();
