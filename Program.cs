using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { service = "Validador CPF/CNPJ", version = "1.0" }));

app.MapGet("/validate/cpf/{cpf}", (string cpf) =>
{
    bool valido = Validador.ValidarCPF(cpf);
    return Results.Ok(new { tipo = "CPF", entrada = cpf, valido });
});

app.MapGet("/validate/cnpj/{cnpj}", (string cnpj) =>
{
    bool valido = Validador.ValidarCNPJ(cnpj);
    return Results.Ok(new { tipo = "CNPJ", entrada = cnpj, valido });
});

app.Run();