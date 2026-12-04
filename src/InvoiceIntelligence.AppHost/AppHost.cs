using Projects;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<InvoiceIntelligence_Api>("api");

builder.Build().Run();
