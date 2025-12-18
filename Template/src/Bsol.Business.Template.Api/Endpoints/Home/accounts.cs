using FastEndpoints;

namespace Bsol.Template.Api.Endpoints.Home;

public class Accounts: EndpointWithoutRequest<EmptyResponse>
{
    public override void Configure()
    {
        Get("/");
        AllowAnonymous();
    }
    public override Task HandleAsync(CancellationToken cancellationToken)
    {
        var result = _me
        return Task.CompletedTask;
    }
}
