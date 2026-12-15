namespace TaskMinimalApiProject.EndPoints
{
    public static class TaskEndpoints
    {
        // In-memory data (abhi database nahi hai isliye yahan rakha hai)
        private static readonly List<TaskItem> _tasks =
        [
            new(1, "Learn MinimalAPI", true),
        new(2, "First MinimalAPI", false)
        ];

        // 'this IEndpointRouteBuilder app' likhne se yeh method Program.cs mein app.MapTaskEndpoints() ban kar dikhega
        public static void MapTaskEndpoints(this IEndpointRouteBuilder app)
        {
            // MapGroup se "/tasks" prefix ek hi baar likhna padta hai
            var group = app.MapGroup("/tasks")
                           .WithTags("Tasks");

            group.MapGet("/", GetAllTasks);
            group.MapGet("/{id:int}", GetTaskById);
            group.MapGet("/completed", GetCompletedTasks);
            group.MapPost("/", CreateTask);
            group.MapPut("/{id:int}", UpdateTask);
            group.MapPatch("/{id:int}/complete", ToggleTaskComplete);
            group.MapDelete("/{id:int}", DeleteTask);
        }

        private static IResult GetAllTasks()
        {
            return Results.Ok(_tasks);
        }

        private static IResult GetTaskById(int id)
        {
            var task = _tasks.FirstOrDefault(x => x.id == id);
            return task is not null
                ? Results.Ok(task)
                : Results.NotFound($"ID: {id} related task not found.");
        }

        private static IResult GetCompletedTasks()
        {
            var completed = _tasks.Where(x => x.IsCompleted).ToList();
            return Results.Ok(completed);
        }

        private static IResult CreateTask(CreateTaskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.title))
            {
                return Results.BadRequest("Title can't be empty.");
            }

            int nextId = _tasks.Count > 0 ? _tasks.Max(x => x.id) + 1 : 1;
            var newTask = new TaskItem(nextId, request.title, false);
            _tasks.Add(newTask);

            return Results.Created($"/tasks/{newTask.id}", newTask);
        }

        private static IResult UpdateTask(int id, UpdateTaskRequest request)
        {
            var index = _tasks.FindIndex(x => x.id == id);
            if (index == -1)
            {
                return Results.NotFound($"ID: {id} related task not found.");
            }

            var updatedTask = _tasks[index] with
            {
                title = request.Title,
                IsCompleted = request.IsCompleted
            };

            _tasks[index] = updatedTask;
            return Results.Ok(updatedTask);
        }

        private static IResult ToggleTaskComplete(int id, bool status = true)
        {
            var index = _tasks.FindIndex(x => x.id == id);
            if (index == -1)
            {
                return Results.NotFound($"ID: {id} related task not found.");
            }

            var updatedTask = _tasks[index] with
            {
                IsCompleted = status
            };

            _tasks[index] = updatedTask;
            return Results.Ok(updatedTask);
        }

        private static IResult DeleteTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.id == id);
            if (task is null)
            {
                return Results.NotFound($"ID: {id} related task not found.");
            }

            _tasks.Remove(task);
            return Results.NoContent();
        }
    }
}
