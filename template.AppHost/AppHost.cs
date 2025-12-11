var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.template_Web>("template-web");

builder.Build().Run();
