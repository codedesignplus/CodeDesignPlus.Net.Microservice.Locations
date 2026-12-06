using JsonSerializer = CodeDesignPlus.Net.Serializers.JsonSerializer;
using CodeDesignPlus.Net.Microservice.Locations.Infrastructure.Seeds;

namespace CodeDesignPlus.Net.Microservice.Locations.Infrastructure.Test.Seeds;

/// <summary>
/// Integridad de los JSON que siembra ms-locations, leídos del ensamblado tal como los carga
/// <see cref="LocationSeedService"/>.
///
/// Nacieron del plan 039 de pendings: las 22 comunas de Cali estaban colgadas de California (Santander), las de
/// Armenia de la Armenia de Antioquia, ninguna ciudad tenía zona horaria y 137 países apuntaban a una zona que no
/// estaba en el catálogo. Nada de eso fallaba al sembrar: los errores se veían semanas después, como un desplegable
/// vacío en la compra de una copropiedad. Estas pruebas lo cortan antes.
/// </summary>
public class SeedDataTest
{
    private static readonly Guid SantiagoDeCali = Guid.Parse("c333a94c-2431-43b0-b592-978b368ed1b0");
    private static readonly Guid California = Guid.Parse("87e1967e-3106-476c-8477-c8792b498507");
    private static readonly Guid ArmeniaQuindio = Guid.Parse("6754b2c2-200d-465f-8ce8-4f1e085fe372");
    private static readonly Guid ArmeniaAntioquia = Guid.Parse("9eb52561-d0b3-4710-811b-32b2331cd46e");

    private static List<T> Load<T>(string file)
    {
        var assembly = typeof(LocationSeedService).Assembly;
        var name = assembly.GetManifestResourceNames().Single(n => n.EndsWith(file));
        using var stream = assembly.GetManifestResourceStream(name)!;
        using var reader = new StreamReader(stream);
        return JsonSerializer.Deserialize<List<T>>(reader.ReadToEnd());
    }

    private static readonly List<CurrencySeed> Currencies = Load<CurrencySeed>("seed-currencies.json");
    private static readonly List<RegionSeed> Regions = Load<RegionSeed>("seed-regions.json");
    private static readonly List<CountrySeed> Countries = Load<CountrySeed>("seed-countries.json");
    private static readonly List<StateSeed> States = LoadAll<StateSeed>("states");
    private static readonly List<CitySeed> Cities = LoadAll<CitySeed>("cities");
    private static readonly List<LocalitySeed> Localities = LoadAll<LocalitySeed>("localities");
    private static readonly List<NeighborhoodSeed> Neighborhoods = LoadAll<NeighborhoodSeed>("neighborhoods");
    private static readonly List<TimezoneSeed> Timezones = Load<TimezoneSeed>("seed-timezones.json");

    /// <summary>
    /// Une el catálogo de todos los países sembrados, como lo siembra <see cref="LocationSeedService"/>.
    /// </summary>
    private static List<T> LoadAll<T>(string catalog) =>
        [.. LocationSeedService.SeededCountries.SelectMany(country => Load<T>($"seed-{country}-{catalog}.json"))];

    private static readonly Guid Mexico = Guid.Parse("1ae50a7e-f2a5-4e69-adc8-0f98c5664ed3");

    private static CitySeed MexicanCity(string state, string city) =>
        Cities.Single(c => c.Name == city && States.Single(s => s.Id == c.IdState).Name == state);

    [Fact]
    public void Mexico_HasItsThirtyTwoStatesAndEveryMunicipality()
    {
        var states = States.Where(x => x.IdCountry == Mexico).Select(x => x.Id).ToHashSet();

        Assert.Equal(32, states.Count);
        Assert.Equal(2478, Cities.Count(x => states.Contains(x.IdState)));
    }

    /// <summary>
    /// México tiene varias zonas: cada municipio lleva la suya, y la frontera norte sigue el horario de verano de
    /// Estados Unidos (pendings/791).
    /// </summary>
    [Theory]
    [InlineData("Baja California", "Tijuana", "America/Tijuana")]
    [InlineData("Sonora", "Hermosillo", "America/Hermosillo")]
    [InlineData("Sinaloa", "Mazatlán", "America/Mazatlan")]
    [InlineData("Nayarit", "Bahía de Banderas", "America/Bahia_Banderas")]
    [InlineData("Chihuahua", "Chihuahua", "America/Chihuahua")]
    [InlineData("Chihuahua", "Juárez", "America/Ciudad_Juarez")]
    [InlineData("Chihuahua", "Ojinaga", "America/Ojinaga")]
    [InlineData("Nuevo León", "Monterrey", "America/Monterrey")]
    [InlineData("Tamaulipas", "Reynosa", "America/Matamoros")]
    [InlineData("Coahuila de Zaragoza", "Piedras Negras", "America/Matamoros")]
    [InlineData("Yucatán", "Mérida", "America/Merida")]
    [InlineData("Quintana Roo", "Benito Juárez", "America/Cancun")]
    [InlineData("Ciudad de México", "Cuauhtémoc", "America/Mexico_City")]
    [InlineData("Jalisco", "Guadalajara", "America/Mexico_City")]
    public void MexicanMunicipalities_CarryTheirOwnTimezone(string state, string city, string timezone)
    {
        Assert.Equal(timezone, MexicanCity(state, city).Timezone);
    }

    /// <summary>
    /// Cancún es una localidad del municipio Benito Juárez, y sus colonias cuelgan de ella.
    /// </summary>
    [Fact]
    public void Cancun_IsAnUrbanLocalityOfBenitoJuarez_WithItsColonias()
    {
        var benitoJuarez = MexicanCity("Quintana Roo", "Benito Juárez");
        var cancun = Localities.Single(x => x.IdCity == benitoJuarez.Id && x.Name == "Cancún");

        Assert.True(Neighborhoods.Count(x => x.IdLocality == cancun.Id) > 100);
    }

    [Fact]
    public void Ids_AreUniqueInEachCatalog()
    {
        Assert.Equal(Currencies.Count, Currencies.Select(x => x.Id).Distinct().Count());
        Assert.Equal(Regions.Count, Regions.Select(x => x.Id).Distinct().Count());
        Assert.Equal(Countries.Count, Countries.Select(x => x.Id).Distinct().Count());
        Assert.Equal(States.Count, States.Select(x => x.Id).Distinct().Count());
        Assert.Equal(Cities.Count, Cities.Select(x => x.Id).Distinct().Count());
        Assert.Equal(Localities.Count, Localities.Select(x => x.Id).Distinct().Count());
        Assert.Equal(Neighborhoods.Count, Neighborhoods.Select(x => x.Id).Distinct().Count());
        Assert.Equal(Timezones.Count, Timezones.Select(x => x.Id).Distinct().Count());
    }

    [Fact]
    public void EveryChild_PointsToAParentThatExists()
    {
        var currencies = Currencies.Select(x => x.Id).ToHashSet();
        var countries = Countries.Select(x => x.Id).ToHashSet();
        var states = States.Select(x => x.Id).ToHashSet();
        var cities = Cities.Select(x => x.Id).ToHashSet();
        var localities = Localities.Select(x => x.Id).ToHashSet();

        Assert.Empty(Countries.Where(x => !currencies.Contains(x.IdCurrency)).Select(x => x.Alpha2));
        Assert.Empty(States.Where(x => !countries.Contains(x.IdCountry)).Select(x => x.Name));
        Assert.Empty(Cities.Where(x => !states.Contains(x.IdState)).Select(x => x.Name));
        Assert.Empty(Localities.Where(x => !cities.Contains(x.IdCity)).Select(x => x.Name));
        Assert.Empty(Neighborhoods.Where(x => !localities.Contains(x.IdLocality)).Select(x => x.Name));
    }

    [Fact]
    public void CaliAndArmeniaComunas_HangFromTheRightCity()
    {
        // Emparejar por nombre sin el departamento colgó las comunas de Cali de California y las de Armenia (Quindío)
        // de la Armenia de Antioquia.
        Assert.Empty(Localities.Where(x => x.IdCity == California || x.IdCity == ArmeniaAntioquia).Select(x => x.Name));
        Assert.Equal(22, Localities.Count(x => x.IdCity == SantiagoDeCali));
        Assert.Equal(10, Localities.Count(x => x.IdCity == ArmeniaQuindio));
    }

    [Fact]
    public void EveryTimezoneReference_ExistsInTheTimezoneCatalog()
    {
        // País y ciudad guardan la zona por NOMBRE: una zona que no está en el catálogo deja vacío su desplegable.
        var timezones = Timezones.Select(x => x.Name).ToHashSet();

        Assert.Empty(Countries.Where(x => !timezones.Contains(x.Timezone)).Select(x => $"{x.Alpha2}: {x.Timezone}"));
        Assert.Empty(Cities.Where(x => string.IsNullOrEmpty(x.Timezone) || !timezones.Contains(x.Timezone)).Select(x => x.Name));
    }

    [Fact]
    public void EveryCountryRegion_ExistsInTheRegionCatalog()
    {
        // El país guarda región y subregión como texto: tienen que coincidir con el catálogo, en español.
        var subregions = Regions.SelectMany(r => r.SubRegions.Select(s => (r.Name, s))).ToHashSet();

        Assert.Empty(Countries.Where(x => !subregions.Contains((x.Region!, x.SubRegion!))).Select(x => $"{x.Alpha2}: {x.Region} / {x.SubRegion}"));
    }

    [Fact]
    public void TextsAreInSpanish_NotTheOldEnglishSeed()
    {
        // Los nombres en inglés se veían en la compra y en la organización (plan 045).
        Assert.Contains(Countries, x => x.Alpha2 == "CO" && x.Name == "Colombia");
        Assert.Contains(Countries, x => x.Alpha2 == "US" && x.Name == "Estados Unidos");
        Assert.Contains(Currencies, x => x.Code == "COP" && x.Name == "Peso colombiano");
        Assert.DoesNotContain(Regions, x => new[] { "Americas", "Europe", "Africa", "Oceania", "Antarctic" }.Contains(x.Name));
        Assert.DoesNotContain(Countries, x => x.Region == "Unknown" || x.SubRegion == "Unknown");
        Assert.Contains(Localities, x => x.Name == "Usaquén");
    }

    [Fact]
    public void BogotaLocalities_HaveTheirCadastralNeighborhoods()
    {
        // La siembra salía solo de «Barrio legalizado» (SDP), que cubre la periferia: Teusaquillo y La Candelaria tenían
        // un barrio y el comprador no encontraba el suyo (plan 129). Ahora se suman los sectores catastrales de la UAECD.
        var bogota = Guid.Parse("12c2e22b-87ec-4cc5-bc33-6899d4b43c38");
        var localities = Localities.Where(x => x.IdCity == bogota).ToDictionary(x => x.Id, x => x.Name);
        var counts = Neighborhoods.Where(x => localities.ContainsKey(x.IdLocality))
            .GroupBy(x => localities[x.IdLocality]).ToDictionary(g => g.Key, g => g.Count());

        Assert.Equal(20, localities.Count);
        Assert.Empty(localities.Values.Where(name => counts.GetValueOrDefault(name) < 8));
        Assert.True(counts["Teusaquillo"] >= 30);

        bool In(string neighborhood, string locality) =>
            Neighborhoods.Any(x => x.Name == neighborhood && localities.GetValueOrDefault(x.IdLocality) == locality);

        Assert.True(In("Montevideo", "Fontibón"));
        Assert.True(In("Chicó Norte", "Chapinero"));
        Assert.True(In("Galerías", "Teusaquillo"));
    }

    [Theory]
    [InlineData("MEDELLÍN")]
    [InlineData("SANTIAGO DE CALI")]
    [InlineData("BARRANQUILLA")]
    [InlineData("CARTAGENA DE INDIAS")]
    [InlineData("BUCARAMANGA")]
    [InlineData("PEREIRA")]
    [InlineData("MANIZALES")]
    [InlineData("IBAGUÉ")]
    [InlineData("VILLAVICENCIO")]
    [InlineData("PASTO")]
    [InlineData("ARMENIA")]
    [InlineData("POPAYÁN")]
    [InlineData("VALLEDUPAR")]
    public void CitiesWithOfficialSource_HaveNeighborhoodsInEveryComuna(string city)
    {
        // Solo Bogotá tenía barrios; las demás ciudades con comunas tenían cero (pendings/130). Neiva, Cúcuta, Santa
        // Marta y Montería no publican una fuente oficial descargable y se quedan sin barrios a propósito.
        var cityIds = Cities.Where(x => x.Name == city).Select(x => x.Id).ToHashSet();
        var comunas = Localities.Where(x => cityIds.Contains(x.IdCity)).ToList();
        var withNeighborhoods = Neighborhoods.Select(x => x.IdLocality).ToHashSet();

        Assert.NotEmpty(comunas);
        Assert.Empty(comunas.Where(x => !withNeighborhoods.Contains(x.Id)).Select(x => x.Name));
    }

    [Fact]
    public void Comunas_MatchTheCurrentOfficialDivision()
    {
        // Pereira: la comuna 19 es El Poblado (Belmonte es un barrio de Olímpica). Manizales tiene 12 comunas y
        // Villavicencio 10 desde el Acuerdo 03 de 2021 (pendings/130).
        IEnumerable<string> ComunasOf(string city)
        {
            var ids = Cities.Where(x => x.Name == city).Select(x => x.Id).ToHashSet();
            return Localities.Where(x => ids.Contains(x.IdCity)).Select(x => x.Name);
        }

        Assert.Contains("El Poblado", ComunasOf("PEREIRA"));
        Assert.DoesNotContain("Belmonte", ComunasOf("PEREIRA"));
        Assert.Equal(12, ComunasOf("MANIZALES").Count());
        Assert.Contains("Nuevo Horizonte", ComunasOf("MANIZALES"));
        Assert.Equal(10, ComunasOf("VILLAVICENCIO").Count());
    }

    [Fact]
    public void NeighborhoodNames_HaveAccentsAndUppercaseRomanNumerals()
    {
        // Los barrios los ve el comprador al elegir su dirección. La fuente venía sin tildes, con «Iii» por «III»,
        // guiones bajos por espacios y espacios dobles (plan 053).
        var unaccented = new HashSet<string>
        {
            "Bogota", "Calderon", "Paraiso", "Jose", "Maria", "Cristobal", "Rincon", "Urbanizacion", "Jardin", "Belen",
            "Bolivar", "Fontibon", "Engativa", "Usaquen", "Toberin", "Republica", "Lopez", "Gomez", "Martin", "Ines",
        };
        var lowercaseRomans = new HashSet<string> { "Ii", "Iii", "Iv", "Vi", "Vii", "Ix" };

        var words = Neighborhoods.SelectMany(x => x.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(w => (x.Name, Word: w.Trim(',', '.', '(', ')', ':', '"'))));

        Assert.Empty(words.Where(p => unaccented.Contains(p.Word) || lowercaseRomans.Contains(p.Word)).Select(p => p.Name));
        Assert.Empty(Neighborhoods.Where(x => x.Name.Contains('_') || x.Name.Contains("  ") || x.Name != x.Name.Trim()).Select(x => x.Name));
        Assert.Contains(Neighborhoods, x => x.Name == "Bosque Calderón Tejada");
        Assert.Contains(Neighborhoods, x => x.Name == "El Paraíso");
    }
}
