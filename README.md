# MiniHttp

Mini framework HTTP léger en C# pour apprendre et expérimenter la création d’un serveur web basique.  

---

## Fonctionnalités

- Serveur HTTP minimaliste en **C#** avec support IPv4 et IPv6
- Gestion des routes dynamiques avec paramètres (`/users/{id}`)
- Middleware pipeline pour intercepter et modifier les requêtes/réponses
- Support **GET**, **POST**, **PUT**
- Parsing de **query string** et **body** (form-data ou JSON)
- JSON serialization / désérialisation automatique pour les réponses (`BodyObject`)
- Serveur de **fichiers statiques** (`StaticFilesMiddleware`)
- Logging détaillé des requêtes (IP, méthode, path, User-Agent, Body-Length, Status)
- Gestion de **keep-alive**
- Timeout lecture/écriture sur les streams
- Memory pooling avec `ArrayPool<char>` pour la lecture du body
- Support de l’annulation via `CancellationToken`

---

## Structure

```text
MiniHttp/
│
├── Http/                 ← Classes HTTP (Request, Response, Middleware, Parser, Pipeline, Context)
├── Server/               ← Serveur, gestion des routes
├── Middlewares/          ← Middlewares (JSON, StaticFiles)
└── Program.cs            ← Exemple d’usage
```

---

## Flow d’une requête HTTP

```text
Client (curl / navigateur)
          │
          ▼
  TCP Connection (IPv4/IPv6)
          │
          ▼
    TcpListener.AcceptTcpClientAsync
          │
          ▼
   StreamReader (lecture de la requête)
          │
          ▼
  HttpRequestParser.ParseAsync
          │
          ▼
    Middlewares Pipeline
    ┌─────────────────────┐
    │ JsonMiddleware       │
    │ StaticFilesMiddleware│
    │ Logging Middleware   │
    └─────────────────────┘
          │
          ▼
      Route Matching
          │
          ▼
      Route Handler
          │
          ▼
      HttpResponse
          │
          ▼
   NetworkStream.WriteAsync
          │
          ▼
       Client receives response
```

---

## Exemple d’utilisation

```csharp
using MiniHttp.Server;
using MiniHttp.Http;
using MiniHttp.Server.Middlewares;

var server = new HttpServer(8080);

// Middlewares
server.Use(JsonMiddleware.UseJson());
server.Use(StaticFilesMiddleware.UseStaticFiles("wwwroot"));
server.Use(async (ctx, next) =>
{
    Console.WriteLine($"[Middleware] Request: {ctx.Request.Path}");
    await next();
    Console.WriteLine($"[Middleware] Response: {ctx.Response.StatusCode}");
});

// Routes
server.Map("GET", "/hello", async ctx =>
{
    ctx.Response.Body = "Hello Route!";
});

server.Map("GET", "/users/{id}", async ctx =>
{
    ctx.Response.Body = $"User ID: {ctx.Request.Headers["id"]}";
});

server.Map("POST", "/submit", async ctx =>
{
    string body = ctx.Request.Headers.TryGetValue("_Body", out var b) ? b : "";
    ctx.Response.Body = $"Received POST body: {body}";
});

server.Map("GET", "/userjson", async ctx =>
{
    ctx.Response.BodyObject = new { Id = 42, Name = "Raphael" };
});

// Lancer le serveur
await server.StartAsync();
```

---

## Test via curl

# GET simple
curl http://localhost:8080/hello

# GET avec paramètre
curl http://localhost:8080/users/123

# POST avec body
curl -X POST http://localhost:8080/submit -d "name=Raphael"

# JSON
curl http://localhost:8080/userjson

# Fichier statique
curl http://localhost:8080/index.html

---

## Notes techniques

- Les requêtes sont lues avec un timeout de 10 secondes.
- Le body est lu via ArrayPool<char> pour limiter les allocations.
- La connexion keep-alive est supportée, mais le HTTP pipelining n’est pas implémenté.
- Logging détaillé pour chaque requête : IP, méthode, path, User-Agent, Body-Length et status.
- Serveur dual-mode IPv4/IPv6 (TcpListener.DualMode = true).

## Objectifs pédagogiques

- Comprendre le fonctionnement basique d’un serveur HTTP
- Expérimenter la gestion de routes dynamiques et des middlewares
- Approfondir les concepts de network programming en C# et .NET
- Découvrir JSON serialization et lecture de fichiers statiques