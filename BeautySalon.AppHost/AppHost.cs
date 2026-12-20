var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql")
    .WithImageTag("8.4")
    .WithDataVolume("beautysalon-mysql-data");

var database = mysql.AddDatabase("beautysalon");

var nats = builder.AddNats("nats")
    .WithJetStream()
    .WithDataVolume("beautysalon-nats-data");

var stream = builder.AddParameter("AppointmentStream");
var subject = builder.AddParameter("AppointmentSubject");
var consumer = builder.AddParameter("AppointmentConsumer");

var api = builder.AddProject<Projects.BeautySalon_Api>("beautysalon-api")
    .WithReference(database)
    .WithReference(nats)
    .WithEnvironment("Nats__Stream", stream)
    .WithEnvironment("Nats__Subject", subject)
    .WithEnvironment("Nats__Consumer", consumer)
    .WaitFor(database)
    .WaitFor(nats)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.BeautySalon_Generator>("beautysalon-generator")
    .WithReference(nats)
    .WithEnvironment("Nats__Stream", stream)
    .WithEnvironment("Nats__Subject", subject)
    .WaitFor(nats)
    .WaitFor(api)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
