using MinimalApiMongo.Models;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var client = new MongoClient("mongodb://localhost:27018"); //Verificar el puerto de docker

var database = client.GetDatabase("Mondodb_Curso");

Console.WriteLine("Bases de datos:");

var dbs = client.ListDatabaseNames().ToList();

//foreach (var db in dbs)
//{
//    Console.WriteLine(db);
//}

//Console.WriteLine("Colecciones:");

var collections = database.ListCollectionNames().ToList();

foreach (var col in collections)
{
    Console.WriteLine(col);
}

var collection = database.GetCollection<Usuarios>("Usuarios");

app.MapGet("/Api/GetUsuarios", async () =>
{
    var usuarios = await collection
        .Find(_ => true)
        .ToListAsync();

    return usuarios;
});

app.MapPost("Api/InsertUsuarios", async (Usuarios user) =>
{
    await collection.InsertOneAsync(user);

    return Results.Ok(new
    {
        message = "Usuario insertado correctamente",
        data = user
    });
});

app.MapPost("Api/ModificarUsuarios", async (Usuarios user) =>
{
    var find_person = await collection.Find(x => x.id == user.id).FirstOrDefaultAsync();
    if (find_person != null)
    {
        user._id = find_person._id;
        await collection.ReplaceOneAsync(d => d._id == find_person._id, user);
        return Results.Ok(new
        {
            message = "Usuario modificado",
            data = user
        });
    }
    return Results.BadRequest(new
    {
        message = "Usuario no encontrado",
        data = user.id
    });
});

app.MapDelete("Api/EliminarUsuarios", async (int id) =>
{
    var find_person = await collection.Find(x => x.id == id).FirstOrDefaultAsync();
    if (find_person != null)
    {
        await collection.DeleteOneAsync(d => d._id == find_person._id);
        return Results.Ok(new
        {
            message = "Usuario Eliminado",
            data = id
        });
    }
    return Results.BadRequest(new
    {
        message = "Usuario no encontrado",
        data = id
    });
});

app.MapGet("Api/GetUsuario", async (int id) =>
{
    var find_user = await collection.Find(x => x.id == id).FirstOrDefaultAsync();
    if(find_user != null)
    {
        return Results.Ok(new
        {
            message = "Usuario encontrado",
            data = find_user
        });
    }
    return Results.BadRequest(new
    {
        message = "Usuario no encontrado",
        data = id
    });
});

app.Run();