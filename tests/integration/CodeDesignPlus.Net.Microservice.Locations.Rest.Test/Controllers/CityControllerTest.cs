using System;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Locations.Application.City.DataTransferObjects;
using CodeDesignPlus.Net.Microservice.Locations.Rest.Test.Helpers;
using Ductus.FluentDocker.Commands;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace CodeDesignPlus.Net.Microservice.Locations.Rest.Test.Controllers;

public class CityControllerTest : ServerBase<Program>, IClassFixture<Server<Program>>
{
    private readonly FakeData fakeData = new();

    public CityControllerTest(Server<Program> server) : base(server)
    {
        server.InMemoryCollection = (x) =>
        {
            x.Add("Vault:Enable", "false");
            x.Add("Vault:Address", "http://localhost:8200");
            x.Add("Vault:Token", "root");
            x.Add("Solution", "CodeDesignPlus");
            x.Add("AppName", "my-test");
            x.Add("RabbitMQ:UserName", "guest");
            x.Add("RabbitMQ:Password", "guest");
            x.Add("Security:ValidAudiences:0", Guid.NewGuid().ToString());
            x.Add("Security:ValidIssuer", "https://login.microsoftonline.com/00000000-0000-0000-0000-000000000000/v2.0");
            x.Add("ServiceBus:Enable", "false");
            x.Add("RabbitMQ:Enable", "true");
            // The compose stack does not wait for RabbitMQ to accept connections; give the first connection up to 50 s.
            x.Add("RabbitMQ:RetryInterval", "5000");
        };
    }

    [Fact]
    public async Task GetCities_ReturnOk()
    {
        await Client.CreateCityAsync(fakeData);

        var response = await Client.RequestAsync($"http://localhost/api/City?filters=IdState={fakeData.CreateCity.IdState}", null, HttpMethod.Get);

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();

        var cities = JsonSerializer.Deserialize<Pagination<CityDto>>(json);

        Assert.NotNull(cities);
        Assert.NotEmpty(cities.Data);
        Assert.Contains(cities.Data, x => x.Id == fakeData.CreateCity.Id);
    }

    [Fact]
    public async Task GetCityById_ReturnOk()
    {
        await Client.CreateCityAsync(fakeData);

        var response = await Client.RequestAsync($"http://localhost/api/City/{fakeData.CreateCity.Id}", null, HttpMethod.Get);

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();

        var city = JsonSerializer.Deserialize<CityDto>(json);

        Assert.NotNull(city);
        Assert.Equal(fakeData.CreateCity.Id, city.Id);
        Assert.Equal(fakeData.CreateCity.Name, city.Name);
        Assert.Equal(fakeData.CreateCity.IdState, city.IdState);
        Assert.Equal(fakeData.CreateCity.Timezone, city.Timezone);
    }

    [Fact]
    public async Task CreateCity_ReturnNoContent()
    {
        await Client.CreateStateAsync(fakeData);
        
        var data = fakeData.CreateCity;

        var json = JsonSerializer.Serialize(data);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await Client.RequestAsync("http://localhost/api/City", content, HttpMethod.Post);

        var city = await Client.GetRecordAsync<CityDto>("City", data.Id);

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        Assert.Equal(data.Id, city.Id);
        Assert.Equal(data.Name, city.Name);
        Assert.Equal(data.IdState, city.IdState);
        Assert.Equal(data.Timezone, city.Timezone);
    }

    [Fact]
    public async Task UpdateCity_ReturnNoContent()
    {
        await Client.CreateCityAsync(fakeData);

        var data = fakeData.UpdateCity;

        var json = JsonSerializer.Serialize(data);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await Client.RequestAsync($"http://localhost/api/City/{fakeData.CreateCity.Id}", content, HttpMethod.Put);

        var city = await Client.GetRecordAsync<CityDto>("City", data.Id);

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        Assert.Equal(data.Id, city.Id);
        Assert.Equal(data.Name, city.Name);
        Assert.Equal(data.IdState, city.IdState);
        Assert.Equal(data.Timezone, city.Timezone);
    }

    [Fact]
    public async Task DeleteCity_ReturnNoContent()
    {
        await Client.CreateCityAsync(fakeData);

        var response = await Client.RequestAsync($"http://localhost/api/City/{fakeData.CreateCity.Id}", null, HttpMethod.Delete);

        Assert.NotNull(response);
        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}