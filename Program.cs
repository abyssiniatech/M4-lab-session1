



// var builder = WebApplication.CreateBuilder(args);
// var app = builder.Build();
// app.UseRouting();
// app.MapGet("/api/assessments/results", () => Results.Ok(new
// {
// courseCode = "CS-101", studentId = "S-001",
// letterGrade = "A"
// }));
// app.UseAuthentication();
// app.UseAuthorization();












var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello Server!");

app.Run();
