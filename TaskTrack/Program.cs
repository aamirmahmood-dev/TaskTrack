using Microsoft.EntityFrameworkCore;
using TaskTrack.Commands;
using TaskTrack.DbContext;
using TaskTrack.Gateways;
using TaskTrack.Interfaces;
using TaskTrack.Queries;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<TaskTrackDbContext>(config => config.UseInMemoryDatabase("TaskTrackList"));
builder.Services.AddScoped<IWorkerTaskGateway, WorkerTaskGateway>();
builder.Services.AddScoped<IGetWorkerTaskList, GetWorkerTaskList>();
builder.Services.AddScoped<IGetWorkerTaskById, GetWorkerTaskById>();
builder.Services.AddScoped<IAddWorkerTask, AddWorkerTask>();
builder.Services.AddScoped<IUpdateWorkerTask, UpdateWorkerTask>();
builder.Services.AddScoped<IDeleteWorkerTask, DeleteWorkerTask>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
