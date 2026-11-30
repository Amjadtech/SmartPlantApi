SMARTPLANT – US04: GEM MÅLINGER I DATABASE

US04 er tilføjet oven på den kode, der lå i den ZIP-fil, du sendte.
De eksisterende klasser SensorDataController.cs, SensorReading.cs og
SensorDataRequest.cs samt de eksisterende tests er bevaret uændret.

HVAD US04 GØR
- POST /api/SensorMeasurements modtager jordfugtighed, lysniveau og tidspunkt.
- Jordfugtighed skal være mellem 0 og 100 procent.
- Lysniveau skal være 0 eller højere.
- Begge målinger gemmes som separate rækker i MySQL med sensortype, værdi og tidspunkt.
- GET /api/SensorMeasurements henter målingerne igen.
- Ved databasefejl returneres HTTP 500 med en fejlbesked.

NYE FILER
- SmartPlantApi/Models/SensorMeasurement.cs
- SmartPlantApi/Repositories/ISensorMeasurementRepository.cs
- SmartPlantApi/Repositories/SensorMeasurementRepository.cs
- SmartPlantApi/Controllers/SensorMeasurementsController.cs
- SmartPlantApi/Database/US04_CreateTable.sql
- SmartPlant.UnitTests/SensorMeasurementsControllerTests.cs

NØDVENDIGE INTEGRATIONER
- Program.cs: registrerer det nye repository i Dependency Injection.
- SmartPlantApi.csproj: tilføjer MySqlConnector-pakken.
- appsettings.json: indeholder connection string-eksempel.
Disse ændringer er nødvendige for at den nye kode kan forbindes til MySQL.

SÅDAN STARTER DU
1. Åbn SmartPlantApi.slnx i Rider.
2. Åbn SmartPlantApi/Database/US04_CreateTable.sql i MySQL Workbench.
3. Kør SQL-scriptet. Det opretter databasen smartplant og tabellen SensorMeasurements.
4. Åbn SmartPlantApi/appsettings.json.
5. Ret Server, Port, Database, User ID og Password, så de passer til din lokale MySQL.
   Password-værdien i filen er kun en pladsholder og skal udskiftes.
6. I Rider: restore NuGet-pakker og byg løsningen.
7. Kør tests i SmartPlant.UnitTests.
8. Start SmartPlantApi.

POST-TEST I POSTMAN
Metode: POST
URL: https://localhost:<API-PORT>/api/SensorMeasurements
Body -> raw -> JSON:
{
  "soilMoisturePercent": 45,
  "lightLevelLux": 600,
  "recordedAt": "2026-11-30T10:00:00Z"
}
Forventet: HTTP 200 og en besked om, at målingerne er gemt.
Der indsættes to rækker: SoilMoisture og LightLevel.

GET-TEST I POSTMAN
Metode: GET
URL: https://localhost:<API-PORT>/api/SensorMeasurements
Forventet: HTTP 200 og en liste over gemte målinger.

KONTROL I MYSQL WORKBENCH
USE smartplant;
SELECT * FROM SensorMeasurements ORDER BY RecordedAt DESC;

SAMMENHÆNG MED ANDRE USER STORIES
US04 leverer de gemte målinger og et GET-endpoint, som senere user stories
om dashboard og målehistorik (bl.a. US13 og US14) kan bruge. Denne løsning
implementerer kun US04; den implementerer ikke grafer eller dashboardet.

VIGTIGT
Den lokale MySQL-forbindelse skal sættes op på din computer. Jeg kan ikke
bekræfte forbindelsen til din lokale MySQL-server herfra.
