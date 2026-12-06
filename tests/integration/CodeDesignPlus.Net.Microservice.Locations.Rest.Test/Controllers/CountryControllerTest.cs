using System;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Locations.Application.Country.DataTransferObjects;
using CodeDesignPlus.Net.Microservice.Locations.Rest.Test.Helpers;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace CodeDesignPlus.Net.Microservice.Locations.Rest.Test.Controllers;

public class CountryControllerTest : ServerBase<Program>, IClassFixture<Server<Program>>
{
    private readonly FakeData fakeData = new();

    public CountryControllerTest(Server<Program> server) : base(server)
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
    public async Task GetCountries_ReturnOk()
    {
        await Client.CreateCountryAsync(fakeData);
        
        var response = await Client.RequestAsync("http://localhost/api/Country", null, HttpMethod.Get);

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();

        var countries = JsonSerializer.Deserialize<Pagination<CountryDto>>(json);

        Assert.NotNull(countries);
        Assert.NotEmpty(countries.Data);
        Assert.Contains(countries.Data, x => x.Id == this.fakeData.CreateCountry.Id);
    }

    [Fact]
    public async Task GetCountryById_ReturnOk()
    {
        await Client.CreateCountryAsync(fakeData);

        var response = await Client.RequestAsync($"http://localhost/api/Country/{fakeData.CreateCountry.Id}", null, HttpMethod.Get);

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();

        var country = JsonSerializer.Deserialize<CountryDto>(json);

        Assert.NotNull(country);
        Assert.Equal(this.fakeData.CreateCountry.Id, country.Id);
        Assert.Equal(this.fakeData.CreateCountry.Name, country.Name);
        Assert.Equal(this.fakeData.CreateCountry.Alpha2, country.Alpha2);
        Assert.Equal(this.fakeData.CreateCountry.Alpha3, country.Alpha3);
        Assert.Equal(this.fakeData.CreateCountry.Code, country.Code);
        Assert.Equal(this.fakeData.CreateCountry.Capital, country.Capital);
        Assert.Equal(this.fakeData.CreateCountry.IdCurrency, country.IdCurrency);
        Assert.Equal(this.fakeData.CreateCountry.Timezone, country.Timezone);

    }

    [Fact]
    public async Task CreateCountry_ReturnNoContent()
    {
        await Client.CreateCurrencyAsync(fakeData);

        var data = this.fakeData.CreateCountry;

        var json = JsonSerializer.Serialize(data);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await Client.RequestAsync("http://localhost/api/Country", content, HttpMethod.Post);

        var country = await Client.GetRecordAsync<CountryDto>("Country", data.Id);

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        Assert.Equal(data.Id, country.Id);
        Assert.Equal(data.Name, country.Name);
        Assert.Equal(data.Name, country.Name);
        Assert.Equal(data.Alpha2, country.Alpha2);
        Assert.Equal(data.Alpha3, country.Alpha3);
        Assert.Equal(data.Code, country.Code);
        Assert.Equal(data.Capital, country.Capital);
        Assert.Equal(data.IdCurrency, country.IdCurrency);
        Assert.Equal(data.Timezone, country.Timezone);
    }

    [Fact]
    public async Task UpdateCountry_ReturnNoContent()
    {
        await Client.CreateCountryAsync(fakeData);

        var data = this.fakeData.UpdateCountry;

        var json = JsonSerializer.Serialize(data);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await Client.RequestAsync($"http://localhost/api/Country/{fakeData.CreateCountry.Id}", content, HttpMethod.Put);

        var country = await Client.GetRecordAsync<CountryDto>("Country", data.Id);

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        Assert.Equal(data.Id, country.Id);
        Assert.Equal(data.Name, country.Name);
        Assert.Equal(data.Name, country.Name);
        Assert.Equal(data.Alpha2, country.Alpha2);
        Assert.Equal(data.Alpha3, country.Alpha3);
        Assert.Equal(data.Code, country.Code);
        Assert.Equal(data.Capital, country.Capital);
        Assert.Equal(data.IdCurrency, country.IdCurrency);
        Assert.Equal(data.Timezone, country.Timezone);
    }

    [Fact]
    public async Task DeleteCountry_ReturnNoContent()
    {
        await Client.CreateCountryAsync(fakeData);

        var response = await Client.RequestAsync($"http://localhost/api/Country/{fakeData.CreateCountry.Id}", null, HttpMethod.Delete);

        Assert.NotNull(response);
        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}