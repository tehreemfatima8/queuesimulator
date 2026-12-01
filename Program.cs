// Program.cs - the only job of this file is to connect the page (UI) to the logic.
// The page sends the user's settings, the Logic folder does ALL the calculations, and the page draws the answer.
using QueueSim.Logic;

var app = WebApplication.CreateBuilder(args).Build();

app.UseDefaultFiles();   // serves wwwroot/index.html
app.UseStaticFiles(new StaticFileOptions
{
    // never show an old copy of the page
    OnPrepareResponse = c => c.Context.Response.Headers["Cache-Control"] = "no-store"
});

// Bad numbers are refused with a clear message (HTTP 400) before anything is calculated.
IResult Guard(Settings s, Func<object> work)
{
    var problems = Validator.Check(s);
    return problems.Count > 0 ? Results.Text("Please fix: " + string.Join(" ", problems), statusCode: 400)
                              : Results.Ok(work());
}

app.MapPost("/api/preview", (Settings s) => Guard(s, () => Simulator.GetPreview(s)));   // utilization and basic metrics
app.MapPost("/api/run", (Settings s) => Guard(s, () => Simulator.Run(s)));              // the full simulation

app.Lifetime.ApplicationStarted.Register(() =>
{
    Console.WriteLine("Simulator running. Opening http://localhost:5000 (press Ctrl+C here to stop).");
    try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("http://localhost:5000") { UseShellExecute = true }); }
    catch { /* if the browser does not open, open the address yourself */ }
});
app.Run("http://localhost:5000");
