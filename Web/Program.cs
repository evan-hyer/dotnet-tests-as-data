var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
var app = builder.Build();
app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapGet("/health", () => Results.Ok());
app.MapPost("/api/credits", (Claim claim) =>
{
    if (claim.FeeCents is < 1 or > 100000 || claim.Minutes is < 0 or > 44640)
        return Results.Problem(statusCode: 400, title: "Check monthly fee and outage duration");

    return Results.Ok(CreditPolicy.Quote(claim));
});
app.Run();

record Claim(int FeeCents, int Minutes, bool Planned);
record Quote(string Reason, int CreditCents);

static class CreditPolicy
{
    public static Quote Quote(Claim claim)
    {
        if (claim.Planned) return new("maintenance", 0);
        if (claim.Minutes < 60) return new("belowMinimum", 0);

        var rate = claim.Minutes >= 240 ? 0.25m : 0.10m;
        var cents = (int)Math.Round(claim.FeeCents * rate, MidpointRounding.AwayFromZero);
        return cents > 2000 ? new("capped", 2000)
            : new(rate == 0.25m ? "extended" : "standard", cents);
    }
}
