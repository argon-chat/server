namespace ArgonSharedLogicTest;

using Argon.Services.Ion;
using ion.runtime;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Ion cancels a unary call when its caller hangs up. The grains behind the services commit first and
/// notify, audit or grant afterwards, so that token must not get as far as a service.
/// </summary>
[TestFixture]
public class IonCallDetachmentTests
{
    [Test]
    public async Task A_caller_that_hangs_up_does_not_cancel_the_service()
    {
        ArgonRequestContext.Set(new ArgonRequestContextData
        {
            Ip         = "127.0.0.1",
            Region     = "XX",
            Ray        = "ray",
            ClientName = "test",
            AppId      = null,
            SessionId  = null,
            MachineId  = null,
            UserId     = null,
            Scope      = new ServiceCollection().BuildServiceProvider()
        });

        using var caller = new CancellationTokenSource();
        CancellationToken? seen = null;

        await new ArgonOrleansInterceptor().InvokeAsync(null!, (_, token) =>
        {
            caller.Cancel();
            seen = token;
            return Task.CompletedTask;
        }, caller.Token);

        Assert.That(seen, Is.Not.Null);
        Assert.That(seen!.Value.IsCancellationRequested, Is.False);
    }
}
