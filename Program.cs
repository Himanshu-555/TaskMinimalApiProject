
using Microsoft.AspNetCore.Http.HttpResults;
using TaskMinimalApiProject.EndPoints;

namespace TaskMinimalApiProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            app.UseHttpsRedirection();

            app.UseAuthorization();

            // In Program.cs Minimal API
            /*var tasks = new List<TaskItem>()
            {
                new (1, "Learn MinimalAPI", true),
                new (2, "First MinimalAPI", false)
            };

            // Get: Show every task
            app.MapGet("/tasks", () => {
                return Results.Ok(tasks);
            });

            // Get By ID

            app.MapGet("/tasks/{id:int}", (int id) =>
            {
                var task = tasks.FirstOrDefault(x => x.id == id);

                return task is not null ? Results.Ok(task) : Results.NotFound($"ID: {id}, not found.");
            });

            // Get CompletedTask
            app.MapGet("/tasks/completed",()=>{
                var task = tasks.Where(x => x.IsCompleted == true).ToList();
                if (task.Count() == 0)
                {
                    return Results.NotFound("No any completed task as of now");
                }
                return Results.Ok(task);
            });

            // Adding New Task
            app.MapPost("/tasks", (CreateTaskRequest request) =>
            {
                int nextId = tasks.Count() > 0 ? tasks.Max(x=>x.id) + 1 : 1;
                if(string.IsNullOrWhiteSpace(request.title))
                {
                    return Results.BadRequest("Title can't be empty");
                }
                var newTask = new TaskItem(nextId, request.title, false);
                tasks.Add(newTask);
                return Results.Created("/tasks/{newTask.Id}",newTask);
            });
            // Update Task fully
            app.MapPut("/tasks/{id:int}", (int id, UpdateTaskRequest request) =>
            {
                var index = tasks.FindIndex(x=>x.id==id);
                if(index == -1)
                {
                    return Results.NotFound($"ID: {id} related task not found.");
                }
                var updatedTask = tasks[index] with {
                    title = request.Title,
                    IsCompleted = request.IsCompleted
                };
                tasks[index] = updatedTask;
                return Results.Ok(updatedTask);
            });
            // update Task Partially
            app.MapPatch("/tasks/{id:int}/complete",(int id, bool status) => { 
                var index = tasks.FindIndex(x=>x.id==id);
                if (index == -1)
                {
                    return Results.NotFound($"ID: {id} related task not found.");
                }
                var updatedTask = tasks[index] with
                {
                    IsCompleted = status
                };
                tasks[index] = updatedTask;
                return Results.Ok(updatedTask);
            });
            // delete task
            app.MapDelete("/tasks/{id:int}", (int id) =>
            {
                var task = tasks.FirstOrDefault(t => t.id == id);
                if (task is null)
                {
                    return Results.NotFound($"ID {id} related task not found.");
                }

                tasks.Remove(task);
                return Results.NoContent();
            });*/

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Saare Task routes yahan register ho gaye
            app.MapTaskEndpoints();

            app.Run();
        }
    }
    public record TaskItem(int id, string title, bool IsCompleted);
    public record CreateTaskRequest(string title);
    record UpdateTaskRequest(string Title, bool IsCompleted);
}
