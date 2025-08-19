#!/bin/bash
set -e

echo "Starting Migration..."
dotnet ef database update --project ../BlazorWebApp/BlazorWebApp.csproj --startup-project ../BlazorWebApp/BlazorWebApp.csproj

echo "Starting Tests..."
dotnet test --no-build
