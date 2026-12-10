# harness-dotnet-demo
Tiny .NET 8 minimal API used to practice Harness CI/CD.

- GET /health
- GET /items
- POST /items

Run tests:  dotnet test tests/Api.Tests
Build image: docker build -t harness-dotnet-demo .
