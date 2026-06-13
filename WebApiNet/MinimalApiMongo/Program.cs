using Microsoft.IdentityModel.Tokens;
using MinimalApiMongo.Models;
using MongoDB.Driver;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 9.0.2

string key = "ClaveSuperSecretaDeMuchaLongitud";//llave key de inicio
//Agregar
builder.Services.AddAuthorization();

//Para retornar el token
builder.Services.AddAuthentication("Bearer").AddJwtBearer(opt =>
{
    var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
    var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256Signature);

    opt.RequireHttpsMetadata = false;
    opt.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateAudience = false,
        ValidateIssuer = false,
        IssuerSigningKey = signingKey,
    };
});

//Para validar y generar un token desde net
//PM> dotnet user-jwts create

var app = builder.Build();

//Para generar un token agregar
app.UseAuthentication();
app.UseAuthorization();

var client = new MongoClient("mongodb://localhost:27017"); //Verificar el puerto de docker
var database = client.GetDatabase("Mondodb_Curso");

Console.WriteLine("Bases de datos:");
var dbs = client.ListDatabaseNames().ToList();

//Token
app.MapGet("/Api/TestToken", () => "Hello desde token").RequireAuthorization();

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
var collectionkey = database.GetCollection<JWT_KEYS>("JWT_KEYS");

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

app.MapGet("Api/Auth/{User}/{Pass}", async (string user, string pass) =>
{
    if (user == "admin" && pass == "admin")
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var byteKey = Encoding.UTF8.GetBytes(key);
        var tokenDesc = new SecurityTokenDescriptor
        {
            //Clamps
            Subject = new System.Security.Claims.ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.Name, user)
            }),
            Expires = DateTime.UtcNow.AddDays(1),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(byteKey), 
                SecurityAlgorithms.HmacSha256Signature
            )
        };

        var token = tokenHandler.CreateToken(tokenDesc);

        JWT_KEYS insertKey = new JWT_KEYS()
        {
            keys = tokenHandler.WriteToken(token),
            User = user,
            Create = DateTime.Now,
            Expire = tokenDesc.Expires.Value
        };
        await collectionkey.InsertOneAsync(insertKey);

        return Results.Ok(new
        {
            message = "Usuario encontrado",
            data = tokenHandler.WriteToken(token)
        });
    }
    else
    {
        return Results.BadRequest(new
        {
            message = "Usuario no encontrado",
            data = user
        });
    }
});

app.MapGet("/Api/HolaUsuario", (ClaimsPrincipal user) => $"Hola {user.Identity?.Name}").RequireAuthorization();

app.Run();