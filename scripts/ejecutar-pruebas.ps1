# Compila y ejecuta todas las pruebas (xUnit + SQLite temporal por prueba).
dotnet restore
dotnet build -c Release
dotnet test -c Release --no-build
