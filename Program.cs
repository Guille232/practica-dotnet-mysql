using MySql.Data.MySqlClient;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Obtener la cadena de conexión desde las variables de entorno de Docker
string connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING") 
    ?? "Server=localhost;Database=practicadb;Uid=root;Pwd=rootpassword;";

app.MapGet("/", () => {
    string estadoDb;

    try
    {
        using (var connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            estadoDb = "✅ Conexión a MySQL exitosa y activa.";
        }
    }
    catch (Exception ex)
    {
        estadoDb = $"❌ Error al conectar a MySQL: {ex.Message}";
    }

    return Results.Content($@"
        <html>
        <head>
            <title>Práctica .NET + MySQL</title>
            <style>
                body {{ font-family: Arial, sans-serif; text-align: center; margin-top: 50px; background-color: #f4f6f9; }}
                .card {{ display: inline-block; padding: 20px; background: white; border-radius: 8px; box-shadow: 0 4px 8px rgba(0,0,0,0.1); }}
                h1 {{ color: #007acc; }}
                .status {{ font-weight: bold; font-size: 1.2em; margin-top: 15px; }}
            </style>
        </head>
        <body>
            <div class='card'>
                <h1>¡Hola Mundo desde .NET 8 Web API!</h1>
                <p>Asignación de Orquestación y Contenedores.</p>
                <div class='status'>{estadoDb}</div>
            </div>
        </body>
        </html>", "text/html");
});

app.Run("http://0.0.0.0:80");