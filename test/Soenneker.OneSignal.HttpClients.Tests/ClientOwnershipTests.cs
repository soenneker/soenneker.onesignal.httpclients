using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Utils.HttpClientCache;

namespace Soenneker.OneSignal.HttpClients.Tests;

public sealed class ClientOwnershipTests
{
    [Test]
    public async Task DisposingOneProviderPreservesAnotherProvidersClient(CancellationToken cancellationToken)
    {
        using var cache = new HttpClientCache();
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        config["OneSignal:ApiKey"] = "test-key";
        await using var surviving = new OneSignalOpenApiHttpClient(cache, config);
        var client = await surviving.Get(cancellationToken);
        using (var other = new OneSignalOpenApiHttpClient(cache, config))
            _ = await other.Get(cancellationToken);

        if (!ReferenceEquals(client, await surviving.Get(cancellationToken)))
            throw new InvalidOperationException("Disposing another provider evicted this client's cache entry.");
        client.CancelPendingRequests();
    }
}
