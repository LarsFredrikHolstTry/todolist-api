using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<TodoDbContext>(options =>
	options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

// get all todo items
app.MapGet("/api/todoitems", async (TodoDbContext db) =>
  await db.Todos.ToListAsync());

app.MapGet("/api/todoitems/{id}", async (int id, TodoDbContext db) =>
  await db.Todos.FindAsync(id) is TodoItem item ? Results.Ok(item) : Results.NotFound());

// add new todo item
app.MapPost("/api/todoitems", async (TodoItem item, TodoDbContext db) =>
{
  db.Todos.Add(item);
  await db.SaveChangesAsync();
  return Results.Created($"/api/todoitems/{item.Id}", item);
});

// update todo item
app.MapPut("/api/todoitems/{id}", async (int id, TodoItem input, TodoDbContext db) =>
{
	var item = await db.Todos.FindAsync(id);
	if (item is null) return Results.NotFound();
	item.Name = input.Name;
	item.IsComplete = input.IsComplete;
	await db.SaveChangesAsync();
	return Results.NoContent();
});

// delete todo item
app.MapDelete("/api/todoitems/{id}", async (int id, TodoDbContext db) =>
{
	var item = await db.Todos.FindAsync(id);
	if (item is null) return Results.NotFound();
	db.Todos.Remove(item);
	await db.SaveChangesAsync();
	return Results.NoContent();
});

app.Run();

class TodoItem
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public bool IsComplete { get; set; }
}

class TodoDbContext : DbContext
{
	public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }
	public DbSet<TodoItem> Todos => Set<TodoItem>();
}
