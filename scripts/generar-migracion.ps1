# Genera la migración inicial de EF Core (una sola vez) para que la BD se cree por migraciones.
# Requiere: .NET 8 SDK. Ejecutar desde la raíz de la solución.
dotnet tool install --global dotnet-ef --version 8.0.22
dotnet ef migrations add InitialCreate `
    --project src/LogiMarket.Infrastructure `
    --startup-project src/LogiMarket.Infrastructure `
    --output-dir Persistencia/Migraciones
Write-Host "Migración creada en src/LogiMarket.Infrastructure/Persistencia/Migraciones"
