using System;
using CodeDesignPlus.Net.Microservice.Locations.Application.City.Commands.CreateCity;
using CodeDesignPlus.Net.Microservice.Locations.Application.City.Commands.DeleteCity;
using CodeDesignPlus.Net.Microservice.Locations.Application.City.Commands.UpdateCity;
using CodeDesignPlus.Net.Microservice.Locations.Application.City.DataTransferObjects;
using CodeDesignPlus.Net.Microservice.Locations.Application.Country.Commands.CreateCountry;
using CodeDesignPlus.Net.Microservice.Locations.Application.Country.Commands.DeleteCountry;
using CodeDesignPlus.Net.Microservice.Locations.Application.Country.Commands.UpdateCountry;
using CodeDesignPlus.Net.Microservice.Locations.Application.Currency.Commands.CreateCurrency;
using CodeDesignPlus.Net.Microservice.Locations.Application.Currency.Commands.DeleteCurrency;
using CodeDesignPlus.Net.Microservice.Locations.Application.Currency.Commands.UpdateCurrency;
using CodeDesignPlus.Net.Microservice.Locations.Application.Currency.DataTransferObjects;
using CodeDesignPlus.Net.Microservice.Locations.Application.Locality.Commands.CreateLocality;
using CodeDesignPlus.Net.Microservice.Locations.Application.Locality.Commands.DeleteLocality;
using CodeDesignPlus.Net.Microservice.Locations.Application.Locality.Commands.UpdateLocality;
using CodeDesignPlus.Net.Microservice.Locations.Application.Locality.DataTransferObjects;
using CodeDesignPlus.Net.Microservice.Locations.Application.Neighborhood.Commands.CreateNeighborhood;
using CodeDesignPlus.Net.Microservice.Locations.Application.Neighborhood.Commands.DeleteNeighborhood;
using CodeDesignPlus.Net.Microservice.Locations.Application.Neighborhood.Commands.UpdateNeighborhood;
using CodeDesignPlus.Net.Microservice.Locations.Application.Neighborhood.DataTransferObjects;
using CodeDesignPlus.Net.Microservice.Locations.Application.State.Commands.CreateState;
using CodeDesignPlus.Net.Microservice.Locations.Application.State.Commands.DeleteState;
using CodeDesignPlus.Net.Microservice.Locations.Application.State.Commands.UpdateState;
using CodeDesignPlus.Net.Microservice.Locations.Application.State.DataTransferObjects;
using CodeDesignPlus.Net.Microservice.Locations.Application.Timezone.Commands.CreateTimezone;
using CodeDesignPlus.Net.Microservice.Locations.Application.Timezone.Commands.UpdateTimezone;
using CodeDesignPlus.Net.Microservice.Locations.Application.Timezone.DataTransferObjects;
using CodeDesignPlus.Net.Microservice.Locations.Domain.ValueObjects;

namespace CodeDesignPlus.Net.Microservice.Locations.Rest.Test.Helpers;

public class FakeData
{
    public readonly CurrencyDto Currency;
    public readonly CountryDto Country;
    public readonly StateDto State;
    public readonly CityDto City;
    public readonly LocalityDto Locality;
    public readonly NeighborhoodDto Neighborhood;
    public readonly TimezoneDto Timezone;

    public readonly CreateCurrencyDto CreateCurrency;
    public readonly CreateCountryDto CreateCountry;
    public readonly CreateStateDto CreateState;
    public readonly CreateCityDto CreateCity;
    public readonly CreateLocalityDto CreateLocality;
    public readonly CreateNeighborhoodDto CreateNeighborhood;
    public readonly CreateTimezoneDto CreateTimezone;

    public readonly UpdateCurrencyDto UpdateCurrency;
    public readonly UpdateCountryDto UpdateCountry;
    public readonly UpdateStateDto UpdateState;
    public readonly UpdateCityDto UpdateCity;
    public readonly UpdateLocalityDto UpdateLocality;
    public readonly UpdateNeighborhoodDto UpdateNeighborhood;
    public readonly UpdateTimezoneDto UpdateTimezone;

    public readonly CreateCurrencyCommand CreateCurrencyCommand;
    public readonly CreateCountryCommand CreateCountryCommand;
    public readonly CreateStateCommand CreateStateCommand;
    public readonly CreateCityCommand CreateCityCommand;
    public readonly CreateLocalityCommand CreateLocalityCommand;
    public readonly CreateNeighborhoodCommand CreateNeighborhoodCommand;
    public readonly CreateTimezoneCommand CreateTimezoneCommand;

    public readonly UpdateCurrencyCommand UpdateCurrencyCommand;
    public readonly UpdateCountryCommand UpdateCountryCommand;
    public readonly UpdateStateCommand UpdateStateCommand;
    public readonly UpdateCityCommand UpdateCityCommand;
    public readonly UpdateLocalityCommand UpdateLocalityCommand;
    public readonly UpdateNeighborhoodCommand UpdateNeighborhoodCommand;
    public readonly UpdateTimezoneCommand UpdateTimezoneCommand;

    public FakeData()
    {

        Currency = new()
        {
            Id = Guid.NewGuid(),
            Name = "Dollar",
            Code = "USD",
            NumericCode = 840,
            DecimalDigits = 2,
            Symbol = "$"
        };

        Country = new()
        {
            Id = Guid.NewGuid(),
            Name = "United States",
            Alpha2 = "US",
            Alpha3 = "USA",
            Capital = "Washington",
            IdCurrency = Currency.Id,
            Code = "103",
            PhoneCode = "+1",
            Timezone = "America/New_York",
            NameNative = "United States",
            Region = "Americas",
            SubRegion = "North America",
            Latitude = 37.0902,
            Longitude = -95.7129,
            Flag = "https://flagcdn.com/us.svg",
            IsActive = true,
        };

        State = new()
        {
            Id = Guid.NewGuid(),
            Name = "New York",
            Code = "NY",
            IdCountry = Country.Id
        };

        City = new()
        {
            Id = Guid.NewGuid(),
            Name = "New York City",
            Timezone = "America/New_York",
            IdState = State.Id
        };

        Locality = new()
        {
            Id = Guid.NewGuid(),
            Name = "Manhattan",
            IdCity = City.Id
        };

        Neighborhood = new()
        {
            Id = Guid.NewGuid(),
            Name = "Upper East Side",
            IdLocality = Locality.Id
        };

        // Una zona que ningún país ni ciudad sembrados usa: con una sembrada (antes «America/New_York», la de
        // Estados Unidos), borrarla dependía de ganarle la carrera a la siembra de fondo (pendings/791).
        Timezone = new()
        {
            Id = Guid.NewGuid(),
            Name = "Pacific/Chatham",
            Aliases = ["NZ-CHAT"],
            CurrentOffset = "+12:45",
            Offsets = ["+12:45", "+13:45"],
            IsActive = true,
            Location = Location.Create("NZ", "New Zealand", -43.9535, -176.5597)
        };


        CreateCurrency = new()
        {
            Id = Currency.Id,
            Name = Currency.Name,
            Code = Currency.Code,
            NumericCode = Currency.NumericCode,
            DecimalDigits = Currency.DecimalDigits,
            Symbol = Currency.Symbol
        };


        CreateCountry = new()
        {
            Id = Country.Id,
            Name = Country.Name,
            Alpha2 = Country.Alpha2,
            Alpha3 = Country.Alpha3,
            Capital = Country.Capital,
            IdCurrency = Country.IdCurrency,
            Code = Country.Code,
            PhoneCode = Country.PhoneCode,
            Timezone = Country.Timezone,
            NameNative = Country.NameNative,
            Region = Country.Region,
            SubRegion = Country.SubRegion,
            Latitude = Country.Latitude,
            Longitude = Country.Longitude,
            Flag = Country.Flag,
            IsActive = Country.IsActive
        };

        CreateState = new()
        {
            Id = State.Id,
            Name = State.Name,
            Code = State.Code,
            IdCountry = State.IdCountry
        };

        CreateCity = new()
        {
            Id = City.Id,
            Name = City.Name,
            Timezone = City.Timezone,
            IdState = City.IdState
        };

        CreateLocality = new()
        {
            Name = Locality.Name,
            Id = Locality.Id,
            IdCity = Locality.IdCity
        };

        CreateNeighborhood = new()
        {
            Name = Neighborhood.Name,
            Id = Neighborhood.Id,
            IdLocality = Neighborhood.IdLocality
        };

        CreateTimezone = new()
        {
            Id = Timezone.Id,
            Name = Timezone.Name,
            Aliases = Timezone.Aliases,
            Location = Timezone.Location,
            Offsets = Timezone.Offsets,
            CurrentOffset = Timezone.CurrentOffset,
            IsActive = Timezone.IsActive
        };

        UpdateCurrency = new()
        {
            Id = Currency.Id,
            Name = "Pesos",
            Code = "COP",
            NumericCode = 170,
            DecimalDigits = 2,
            Symbol = "$",
            IsActive = true
        };


        UpdateCountry = new()
        {
            Id = Country.Id,
            Name = "Colombia",
            Alpha2 = "CO",
            Alpha3 = "COL",
            Capital = "Bogotá",
            Code = "106",
            PhoneCode = "+57",
            IdCurrency = Country.IdCurrency,
            Timezone = "America/Bogota",
            NameNative = "Colombia",
            Region = "Americas",
            SubRegion = "South America",
            Latitude = 4.5709,
            Longitude = -74.2973,
            Flag = "https://flagcdn.com/co.svg",
            IsActive = true
        };

        UpdateState = new()
        {
            Id = State.Id,
            Name = "Bogotá",
            Code = "BO",
            IdCountry = State.IdCountry,
            IsActive = true
        };

        UpdateCity = new()
        {
            Id = City.Id,
            Name = "Bogotá",
            IdState = City.IdState,
            Timezone = "America/Bogota",
            IsActive = true,
        };

        UpdateLocality = new()
        {
            Id = Locality.Id,
            Name = "Puente Aranda",
            IdCity = Locality.IdCity,
            IsActive = true
        };

        UpdateNeighborhood = new()
        {
            Id = Neighborhood.Id,
            Name = "Galán",
            IdLocality = Neighborhood.IdLocality,
            IsActive = true
        };

        UpdateTimezone = new()
        {
            Id = Timezone.Id,
            Name = "America/Bogota",
            Aliases = [],
            CurrentOffset = "-05 (-05)",
            Location = Location.Create("CO", "Colombia", 4.5709, -74.2973),
            Offsets = ["-05"]
        };

        CreateCurrencyCommand = new(Currency.Id, Currency.Name, Currency.Code, Currency.NumericCode, Currency.DecimalDigits, Currency.Symbol);

        CreateCountryCommand = new(Country.Id, CreateCountry.Name, CreateCountry.Alpha2, CreateCountry.Alpha3, CreateCountry.Code, CreateCountry.PhoneCode, CreateCountry.Capital, CreateCountry.IdCurrency, CreateCountry.Timezone, CreateCountry.NameNative, CreateCountry.Region, CreateCountry.SubRegion, CreateCountry.Latitude, CreateCountry.Longitude, CreateCountry.Flag, CreateCountry.IsActive);

        CreateStateCommand = new(State.Id, State.IdCountry, CreateState.Code, CreateState.Name);

        CreateCityCommand = new(City.Id, State.Id, City.Name, City.Timezone);

        CreateLocalityCommand = new(Locality.Id, Locality.Name, Locality.IdCity);

        CreateNeighborhoodCommand = new(Neighborhood.Id, Neighborhood.Name, Neighborhood.IdLocality);

        CreateTimezoneCommand = new(Timezone.Id, Timezone.Name, Timezone.Aliases, Timezone.Location, Timezone.Offsets, Timezone.CurrentOffset, Timezone.IsActive);


        UpdateCurrencyCommand = new(UpdateCurrency.Id, UpdateCurrency.Name, UpdateCurrency.Code, UpdateCurrency.NumericCode, UpdateCurrency.DecimalDigits, UpdateCurrency.Symbol, UpdateCurrency.IsActive);

        UpdateCountryCommand = new(UpdateCountry.Id, UpdateCountry.Name, UpdateCountry.Alpha2, UpdateCountry.Alpha3, UpdateCountry.Code, UpdateCountry.PhoneCode, UpdateCountry.Capital, UpdateCountry.IdCurrency, UpdateCountry.Timezone, UpdateCountry.NameNative, UpdateCountry.Region, UpdateCountry.SubRegion, UpdateCountry.Latitude, UpdateCountry.Longitude, UpdateCountry.Flag, UpdateCountry.IsActive);

        UpdateStateCommand = new(UpdateState.Id, UpdateState.IdCountry, UpdateState.Code, UpdateState.Name, UpdateState.IsActive);

        UpdateCityCommand = new(UpdateCity.Id, UpdateCity.Id, UpdateCity.Name, UpdateCity.Timezone, UpdateCity.IsActive);

        UpdateLocalityCommand = new(UpdateLocality.Id, UpdateLocality.Name, UpdateLocality.IdCity, UpdateLocality.IsActive);

        UpdateNeighborhoodCommand = new(UpdateNeighborhood.Id, UpdateNeighborhood.Name, UpdateNeighborhood.IdLocality, UpdateNeighborhood.IsActive);

        UpdateTimezoneCommand = new(UpdateTimezone.Id, UpdateTimezone.Name, UpdateTimezone.Aliases, UpdateTimezone.Location, UpdateTimezone.Offsets, UpdateTimezone.CurrentOffset, true);
    }

}
