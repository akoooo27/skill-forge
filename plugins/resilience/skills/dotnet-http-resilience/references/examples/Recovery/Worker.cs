using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Outbound;

static class Worker
{
    public static async Task Run(string file, int port, string action, bool expired, string checkpointAt)
    {
        void Checkpoint(string stage)
        {
            if (stage != checkpointAt) return;
            Console.WriteLine(stage);
            Console.Out.Flush();
            Console.ReadLine(); // Parent kills this worker here. EOF means the parent disappeared.
            throw new InvalidOperationException("Unexpected checkpoint resume");
        }

        using var journal = new Journal(file, Checkpoint);
        var services = new ServiceCollection();
        var clock = new WorkerClock(expired);
        services.AddClients(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Catalog:AttemptMs"] = "350", ["Catalog:TotalMs"] = "850"
        }).Build(), clock);
        var http = services.AddHttpClient("payments", c => c.BaseAddress = new Uri($"http://127.0.0.1:{port}/"))
            .ConfigurePrimaryHttpMessageHandler((handler, _) => ((SocketsHttpHandler)handler).UseProxy = false);
        if (action == "lost") http.AddHttpMessageHandler(() => new LoseReply());
        using var host = services.BuildServiceProvider();
        var factory = host.GetRequiredService<IHttpClientFactory>();
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(4));

        if (action == "contend")
        {
            Console.WriteLine("ready");
            Console.Out.Flush();
            if (await Console.In.ReadLineAsync(deadline.Token) != "go")
                throw new InvalidOperationException("Missing recovery authorization");
        }
        if (action == "lookup")
        {
            if (journal.BeginLookup() is not { } pending) return;
            Checkpoint("lookup-marked");
            using var client = factory.CreateClient("payments");
            var decision = await SettlementReports.LookupAsync(client, pending, deadline.Token);
            Checkpoint("lookup-received");
            if (decision == Outcome.Confirmed) journal.Record(decision);
            return;
        }

        var payments = new Payments(factory, clock);
        await payments.SubmitAsync(journal, action is "recover" or "contend", deadline.Token);
    }

    // Inject a premature end between the transport and consumer, after a real loopback commit.
    private sealed class LoseReply : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            using var response = await base.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
            throw new HttpRequestException(HttpRequestError.ResponseEnded, "Simulated lost payment reply");
        }
    }

    // Shift only the restart's wall clock. Network deadlines still use real timers.
    private sealed class WorkerClock(bool expired) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.UtcNow.AddHours(expired ? 25 : 0);
    }
}
