"""Generates the Mexico seeds for ms-locations (pendings/791).

States, municipalities (cities) and urban localities come from INEGI (Catalogo Unico de Claves Geoestadisticas);
neighborhoods (colonias) come from the SEPOMEX postal code catalog, linked to the INEGI urban locality whose name
matches the SEPOMEX city within the same municipality. Ids are deterministic (uuid5) so every environment gets the
same ids.

Usage: python -I gen_mx_seeds.py <inegi_dir> <sepomex_txt> <seeds_dir>
"""
import collections
import glob
import json
import os
import sys
import unicodedata
import uuid

inegi_dir, sepomex_txt, seeds_dir = sys.argv[1], sys.argv[2], sys.argv[3]

NS = uuid.UUID("7a1f0d2e-5b8c-4e3a-9f61-2d4c8b7e9a10")
MEXICO = "1ae50a7e-f2a5-4e69-adc8-0f98c5664ed3"


def uid(kind, key):
    return str(uuid.uuid5(NS, f"mx-{kind}-{key}"))


def norm(text):
    text = unicodedata.normalize("NFKD", text).encode("ascii", "ignore").decode().lower()
    return " ".join(text.replace(".", " ").replace(",", " ").split())


# IANA zone by state (INEGI cve_ent), and the municipalities that differ from their state (tzdb zone.tab and the
# 2022 Ley del Sistema de Horario: the northern border follows US daylight saving time).
STATE_ZONE = {
    "01": "America/Mexico_City", "02": "America/Tijuana", "03": "America/Mazatlan", "04": "America/Merida",
    "05": "America/Monterrey", "06": "America/Mexico_City", "07": "America/Mexico_City", "08": "America/Chihuahua",
    "09": "America/Mexico_City", "10": "America/Monterrey", "11": "America/Mexico_City", "12": "America/Mexico_City",
    "13": "America/Mexico_City", "14": "America/Mexico_City", "15": "America/Mexico_City", "16": "America/Mexico_City",
    "17": "America/Mexico_City", "18": "America/Mazatlan", "19": "America/Monterrey", "20": "America/Mexico_City",
    "21": "America/Mexico_City", "22": "America/Mexico_City", "23": "America/Cancun", "24": "America/Mexico_City",
    "25": "America/Mazatlan", "26": "America/Hermosillo", "27": "America/Mexico_City", "28": "America/Monterrey",
    "29": "America/Mexico_City", "30": "America/Mexico_City", "31": "America/Merida", "32": "America/Mexico_City",
}
MUNICIPALITY_ZONE = {
    "08": {"juarez": "America/Ciudad_Juarez", "ascension": "America/Ciudad_Juarez", "janos": "America/Ciudad_Juarez",
           "guadalupe": "America/Ciudad_Juarez", "praxedis g guerrero": "America/Ciudad_Juarez",
           "ojinaga": "America/Ojinaga", "manuel benavides": "America/Ojinaga", "coyame del sotol": "America/Ojinaga"},
    "05": {n: "America/Matamoros" for n in ["acuna", "guerrero", "hidalgo", "jimenez", "nava", "ocampo", "piedras negras", "zaragoza"]},
    "19": {"anahuac": "America/Matamoros"},
    "28": {n: "America/Matamoros" for n in ["camargo", "guerrero", "gustavo diaz ordaz", "matamoros", "mier", "miguel aleman",
                                             "nuevo laredo", "reynosa", "rio bravo", "valle hermoso"]},
    "18": {"bahia de banderas": "America/Bahia_Banderas"},
}


def load(path):
    return json.load(open(path, encoding="utf-8-sig"))["datos"]


states = load(os.path.join(inegi_dir, "estados.json"))
municipalities = [m for f in sorted(glob.glob(os.path.join(inegi_dir, "mun-*.json"))) for m in load(f)]
localities = [l for f in sorted(glob.glob(os.path.join(inegi_dir, "loc", "*.json"))) for l in load(f)]

seed_states = [{"id": uid("state", s["cve_ent"]), "idCountry": MEXICO, "code": s["cve_ent"], "name": s["nomgeo"]} for s in states]

seed_cities, used_exceptions = [], set()
for m in municipalities:
    exceptions = MUNICIPALITY_ZONE.get(m["cve_ent"], {})
    zone = exceptions.get(norm(m["nomgeo"]))
    if zone:
        used_exceptions.add((m["cve_ent"], norm(m["nomgeo"])))
    seed_cities.append({"id": uid("city", m["cvegeo"]), "idState": uid("state", m["cve_ent"]), "name": m["nomgeo"],
                        "timezone": zone or STATE_ZONE[m["cve_ent"]]})

expected = {(e, n) for e, names in MUNICIPALITY_ZONE.items() for n in names}
missing = expected - used_exceptions
assert not missing, f"border municipalities not found in INEGI: {sorted(missing)}"

urban = [l for l in localities if l["ambito"].upper() == "URBANO"]
seed_localities = [{"id": uid("locality", l["cvegeo"]), "idCity": uid("city", l["cve_ent"] + l["cve_mun"]), "name": l["nomgeo"]} for l in urban]

# Cabecera municipal de cada municipio, cuando es urbana.
urban_keys = {l["cvegeo"] for l in localities if l["ambito"].upper() == "URBANO"}
seat = {m["cvegeo"]: m["cvegeo"] + m["cve_cab"] for m in municipalities if m["cvegeo"] + m["cve_cab"] in urban_keys}

# Urban localities by municipality and normalized name, to hang each SEPOMEX colonia from one of them.
by_name = collections.defaultdict(dict)
for l in urban:
    by_name[l["cve_ent"] + l["cve_mun"]][norm(l["nomgeo"])] = l["cvegeo"]

# Las mismas correcciones que se aplicaron a los barrios de Colombia (plan 053): tildes que faltan y romanos en mayuscula.
ACCENTS = {"Bogota": "Bogotá", "Calderon": "Calderón", "Paraiso": "Paraíso", "Jose": "José", "Maria": "María",
           "Cristobal": "Cristóbal", "Rincon": "Rincón", "Urbanizacion": "Urbanización", "Jardin": "Jardín", "Belen": "Belén",
           "Bolivar": "Bolívar", "Fontibon": "Fontibón", "Engativa": "Engativá", "Usaquen": "Usaquén", "Toberin": "Toberín",
           "Republica": "República", "Lopez": "López", "Gomez": "Gómez", "Martin": "Martín", "Ines": "Inés"}
ROMANS = {"Ii": "II", "Iii": "III", "Iv": "IV", "Vi": "VI", "Vii": "VII", "Ix": "IX"}


def fix_spelling(name):
    words = []
    for word in name.replace("_", " ").split(" "):
        core = word.strip(',.():"')
        fixed = ACCENTS.get(core) or ROMANS.get(core)
        words.append(word.replace(core, fixed) if fixed else word)
    return " ".join(w for w in words if w)


lines = open(sepomex_txt, encoding="latin-1").read().splitlines()
header = lines[1].split("|")
rows = [dict(zip(header, line.split("|"))) for line in lines[2:]]

seed_neighborhoods, seen, unmatched = [], set(), collections.Counter()
for r in rows:
    municipality = r["c_estado"] + r["c_mnpio"]
    candidates = by_name.get(municipality, {})
    city = norm(r["d_ciudad"]) if r["d_ciudad"] else None
    locality = candidates.get(city) if city else None
    if locality is None and city:
        # El mismo lugar escrito distinto: «Tlalnepantla de Baz» y «Tlalnepantla». Solo si hay un unico candidato.
        partial = [v for k, v in candidates.items() if k in city or city in k]
        locality = partial[0] if len(partial) == 1 else None
    if locality is None and r["c_estado"] == "09" and len(candidates) == 1:
        # CDMX: SEPOMEX dice «Ciudad de México» y el INEGI nombra la localidad urbana como la alcaldia; hay una por alcaldia.
        locality = next(iter(candidates.values()))
    if locality is None and r["d_zona"] == "Urbano":
        # Colonia urbana sin ciudad en SEPOMEX: va a la cabecera municipal, la localidad urbana principal del municipio.
        locality = seat.get(municipality)
    if locality is None:
        unmatched["urbano" if r["d_zona"] == "Urbano" else "rural"] += 1
        continue
    name = fix_spelling(" ".join(r["d_asenta"].split()))
    key = (locality, name.lower())
    if key in seen or not name:
        continue
    seen.add(key)
    seed_neighborhoods.append({"id": uid("neighborhood", f"{locality}-{r['id_asenta_cpcons']}-{name.lower()}"),
                               "idLocality": uid("locality", locality), "name": name[:100]})

for name, data in [("seed-mx-states.json", seed_states), ("seed-mx-cities.json", seed_cities),
                   ("seed-mx-localities.json", seed_localities), ("seed-mx-neighborhoods.json", seed_neighborhoods)]:
    with open(os.path.join(seeds_dir, name), "w", encoding="utf-8", newline="\n") as f:
        json.dump(data, f, ensure_ascii=False, indent=2)
        f.write("\n")

zones = collections.Counter(c["timezone"] for c in seed_cities)
used_localities = len({n["idLocality"] for n in seed_neighborhoods})
print(f"states {len(seed_states)} cities {len(seed_cities)} urban localities {len(seed_localities)} "
      f"(with colonias {used_localities}) neighborhoods {len(seed_neighborhoods)}")
print("unmatched SEPOMEX rows", dict(unmatched))
print("zones", dict(zones))
