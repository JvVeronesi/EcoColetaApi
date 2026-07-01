using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EcoColetaApi.ViewModels;
using Xunit;

namespace EcoColetaApi.Tests;

public class ApiEndpointsTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task PontosColeta_Get_DeveRetornar200()
    {
        var response = await _client.GetAsync("/api/pontos-coleta");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Alertas_Get_DeveRetornar200()
    {
        var response = await _client.GetAsync("/api/alertas");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task DashboardResumo_Get_DeveRetornar200()
    {
        var response = await _client.GetAsync("/api/dashboard/resumo");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Auth_PostToken_DeveRetornar200()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/token", new AuthRequestViewModel
        {
            Usuario = "admin",
            Senha = "Eco@123"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Residuos_Post_DeveRetornar200()
    {
        await AutenticarAsync();

        var response = await _client.PostAsJsonAsync("/api/residuos", new RegistrarResiduoViewModel
        {
            PontoColetaId = 1,
            TipoResiduoId = 1,
            QuantidadeKg = 10
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Coletas_Post_DeveRetornar200()
    {
        await AutenticarAsync();

        var response = await _client.PostAsJsonAsync("/api/coletas", new RegistrarColetaViewModel
        {
            PontoColetaId = 1,
            Status = "Realizada",
            Observacao = "Coleta de rotina."
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task AutenticarAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/token", new AuthRequestViewModel
        {
            Usuario = "admin",
            Senha = "Eco@123"
        });
        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<AuthResponseViewModel>();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);
    }
}
