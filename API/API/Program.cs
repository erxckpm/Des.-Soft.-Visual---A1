
using API.Data;
using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDataContext>();

var app = builder.Build();

app.MapGet("/", () => "Erick");

// GET: listar todos os chamados
app.MapGet("/api/chamado/listar", ([FromServices] AppDataContext ctx) =>
{
    var chamados = ctx.Chamados.ToList();

    if (chamados.Any())
    {
        return Results.Ok(chamados);
    }

    return Results.NotFound("Nenhum chamado encontrado");
});

// POST: cadastrar chamado
app.MapPost("/api/chamado/cadastrar", ([FromServices] AppDataContext ctx, [FromBody] Chamado chamado) =>
{
    chamado.Id = 0;
    chamado.CriadoEm = DateTime.Now;
    chamado.Status = "Aberto";

    ctx.Chamados.Add(chamado);
    ctx.SaveChanges();

    return Results.Created("", chamado);
});

// PATCH: alterar status do chamado
app.MapPatch("/api/chamado/alterar/{id}", ([FromServices] AppDataContext ctx, [FromRoute] int id) =>
{
    var chamado = ctx.Chamados.Find(id);

    if (chamado == null)
    {
        return Results.NotFound("Chamado não encontrado");
    }

    if (chamado.Status == "Aberto")
    {
        chamado.Status = "Em atendimento";
    }
    else if (chamado.Status == "Em atendimento")
    {
        chamado.Status = "Resolvido";
    }

    ctx.SaveChanges();

    return Results.Ok(chamado);
});

// GET: listar chamados não resolvidos
app.MapGet("/api/chamado/naoresolvidos", ([FromServices] AppDataContext ctx) =>
{
    var chamados = ctx.Chamados
        .Where(c => c.Status == "Aberto" || c.Status == "Em atendimento")
        .ToList();

    if (chamados.Any())
    {
        return Results.Ok(chamados);
    }

    return Results.NotFound("Nenhum chamado não resolvido encontrado");
});

// GET: listar chamados resolvidos
app.MapGet("/api/chamado/resolvidos", ([FromServices] AppDataContext ctx) =>
{
    var chamados = ctx.Chamados
        .Where(c => c.Status == "Resolvido")
        .ToList();

    if (chamados.Any())
    {
        return Results.Ok(chamados);
    }

    return Results.NotFound("Nenhum chamado resolvido encontrado");
});

app.Run();
