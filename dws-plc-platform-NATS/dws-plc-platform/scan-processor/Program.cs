
using Messaging;
using Persistence;


var natsUrl = Environment.GetEnvironmentVariable("NATS_URL");
var pgConn = Environment.GetEnvironmentVariable("PG_CONN");

var writer = new PostgresWriter(pgConn);
var consumer = new NatsConsumer(natsUrl, writer);
consumer.Start();
