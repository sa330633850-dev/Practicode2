using Microsoft.EntityFrameworkCore;
using TodoApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

builder.Services.AddDbContext<ToDoDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("ToDoDB"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("ToDoDB"))
    )
);

var app = builder.Build();

app.UseCors("AllowAll");


app.MapGet("/items", (ToDoDbContext db) =>
{
    return db.Items.ToList();
});

app.MapGet("/items/{id}", (ToDoDbContext db, int id) =>
{
    var item = db.Items.Find(id);
    return item is null ? Results.NotFound() : Results.Ok(item);
});

app.MapPost("/items", (ToDoDbContext db, Item item) =>
{
    db.Items.Add(item);
    db.SaveChanges();
    return Results.Ok(item);
});

app.MapPut("/items/{id}", (ToDoDbContext db, int id, Item updatedItem) =>
{
    var item = db.Items.Find(id);

    if (item == null)
        return Results.NotFound();

    item.Name = updatedItem.Name;
    item.IsComplete = updatedItem.IsComplete;

    db.SaveChanges();
    return Results.Ok(item);
});

app.MapDelete("/items/{id}", (ToDoDbContext db, int id) =>
{
    var item = db.Items.Find(id);

    if (item == null)
        return Results.NotFound();

    db.Items.Remove(item);
    db.SaveChanges();

    return Results.Ok();
});

app.Run();