var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("beautysalon-api", "../BeautySalon.Api/BeautySalon.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();