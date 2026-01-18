# Satellite management - Project .NET Framework

* Naam: Xander Vervoort
* studentennummer: 0173546-13
* Academiejaar: 2025-2026
* Klasgroep: INF202A
* Onderwerp: Planet * - * Satellite * - 1 Manufacturer

## Sprint 1

```mermaid
classDiagram
    direction LR
    class Planet{
        +int id
        +string name 
        +double mass 
        +DateTime discoverDate
        +PlanetType planetType
        +ICollection<Satellite> observingSatellites
    }
    class Satellite{
        +int id
        +string name
        +bool isOperational
        +DateTime launchDate
        +double? orbitPeriod
        +Manufacturer manufacturer
        +ICollection<Planet> observedPlanets
    }
    class Manufacturer{
        +int vat
        +string name
        +string abbreviation
        +string owner
        +DateTime yearFounded
        +ICollection<Satellite> producedSatellites
    }
    
    Planet "*" -- "*" Satellite
    Satellite "*" -- "1" Manufacturer
```
## Sprint 3
### 1. Beide zoekcriteria ingevuld
```sql
SELECT "s"."SatelliteId", "s"."IsOperational", "s"."LaunchDate", "s"."Name", "s"."OrbitPeriod"
FROM "Satellites" AS "s"
WHERE "s"."LaunchDate" > @__launchdate_Value_0 AND "s"."IsOperational" = @__isOperational_Value_1
  ```
### 2. Enkel zoeken op launch date
```sql
SELECT "s"."SatelliteId", "s"."IsOperational", "s"."LaunchDate", "s"."Name", "s"."OrbitPeriod"
FROM "Satellites" AS "s"
WHERE "s"."LaunchDate" > @__launchdate_Value_0
  ```
### 3. Enkel zoeken op operation
```sql
SELECT "s"."SatelliteId", "s"."IsOperational", "s"."LaunchDate", "s"."Name", "s"."OrbitPeriod"
FROM "Satellites" AS "s"
WHERE "s"."IsOperational" = @__isOperational_Value_0
  ```
### 4. Beide zoekcriteria leeg
```sql
SELECT "s"."SatelliteId", "s"."IsOperational", "s"."LaunchDate", "s"."Name", "s"."OrbitPeriod"
FROM "Satellites" AS "s"
  ```

## Sprint 4

## Domain Model

```mermaid
classDiagram
    class Planet {
        int PlanetId
        string Name
        double Mass
        DateTime DiscoverDate
        PlanetType PlanetType
        ICollection<Observation> Observations
    }

    class Satellite {
        int SatelliteId
        string Name
        bool IsOperational
        DateTime LaunchDate
        double? OrbitPeriod
        Manufacturer Manufacturer
        ICollection<Observation> Observations
    }

    class Manufacturer {
        int ManufacturerId
        string Name
        string Owner
        DateTime FoundingDate
        string Abbreviation
        ICollection<Satellite> ProducedSatellites
    }

    class Observation {
        int ObservationId
        Planet Planet
        Satellite Satellite
        DateTime ObservationDate
        int Priority
        ObservationType Observationtype
    }


    Planet "1" -- "0..*" Observation
    Observation "0..*" -- "1" Satellite
    Manufacturer "1" -- "0..*" Satellite 
```

## Sprint 6

### Nieuwe Manufacturer

#### Request

```http request
POST https://localhost:7154/api/Manufacturers
Content-Type: application/json

{
  "name": "SpaceX",
  "owner": "Elon Musk",
  "foundingDate": "2002-03-14T00:00:00Z",
  "abbreviation": "SPX"
}
```

#### Response

```http request
HTTP/2 201 Created
content-type: application/json; charset=utf-8
date: Sun, 28 Dec 2025 15:45:40 GMT
server: Kestrel
location: https://localhost:7154/api/Manufacturers/5
x-http2-stream-id: 3
transfer-encoding: chunked

{
  "id": 5,
  "name": "SpaceX",
  "abbreviation": "SPX",
  "owner": "Elon Musk",
  "foundingDate": "2002-03-14T00:00:00Z"
}
Response file saved.
> 2025-12-28T164541.201.json
```

