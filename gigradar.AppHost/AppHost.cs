var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.gigradar_Web>("gigradar-web");

builder.Build().Run();
