using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.Linq;

namespace WebFamilyBackend
{
    // Modelo de requisição (classe simples em vez de record, para compatibilidade)
    public class LoginRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            // Endpoint inicial de teste
            app.MapGet("/", () => "Hello World!");

            // "Banco de dados" em memória
            var users = new Dictionary<string, string>
            {
                { "admin", "1234" },
                { "user", "senha" }
            };

            var groups = new Dictionary<string, List<string>>
            {
                { "admins", new List<string> { "admin" } },
                { "users", new List<string> { "user" } }
            };

            // Endpoint de login (sempre retorna JSON)
            app.MapPost("/login", (LoginRequest loginData) =>
            {
                if (users.TryGetValue(loginData.Username, out var password) &&
                    password == loginData.Password)
                {
                    return Results.Ok(new { success = true, message = "Login realizado com sucesso" });
                }

                // Retorna 401 com JSON explicativo
                return Results.Json(new { success = false, message = "Usuário ou senha inválidos" }, statusCode: 401);
            });

            // Endpoint para listar grupos
            app.MapGet("/groups", () =>
            {
                return Results.Ok(groups.Select(g => new { Group = g.Key, Members = g.Value }));
            });

            // Endpoint para adicionar usuário a grupo (sempre retorna JSON)
            app.MapPost("/groups/{group}/add/{user}", (string group, string user) =>
            {
                if (!groups.ContainsKey(group))
                    return Results.Json(new { success = false, message = "Grupo não encontrado" }, statusCode: 404);

                if (!users.ContainsKey(user))
                    return Results.Json(new { success = false, message = "Usuário não encontrado" }, statusCode: 404);

                groups[group].Add(user);
                return Results.Ok(new { success = true, message = $"Usuário {user} adicionado ao grupo {group}" });
            });

            app.Run();
        }
    }
}
