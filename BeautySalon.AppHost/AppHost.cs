var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql")
    .WithImageTag("8.4")
    .WithDataVolume("beautysalon-mysql-data-ef10");

var database = mysql.AddDatabase("beautysalon");

builder.AddProject<Projects.BeautySalon_Api>("beautysalon-api")
    .WithReference(database)
    .WaitFor(database)
    .WithHttpHealthCheck("/health");

builder.Build().Run();