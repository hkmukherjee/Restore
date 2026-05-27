using Microsoft.EntityFrameworkCore;
using Restore.API.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<StoreContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default"));
});

var app = builder.Build();

app.MapControllers();

DBInitializer.InitDb(app);

app.Run();
