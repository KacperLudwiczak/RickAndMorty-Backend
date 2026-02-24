# Rick and Morty Backend API

A backend application written in C# that integrates with the public [Rick and Morty API](https://rickandmortyapi.com/documentation/). 

## Technologies
* **Language / Framework:** C#, .NET
* **Testing:** xUnit, Moq
* **Containerization:** Docker

## Requirements
To run the project on your local machine, you will need:
* [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed
* [Docker Desktop](https://www.docker.com/products/docker-desktop/) to run it in a container.

## How to run the project?

### Option A: Run locally
1. Clone the repository to your local machine.
2. Open a terminal in the root directory (where the `.sln` file is located).
3. Execute the following commands:
   dotnet restore
   dotnet run --project RickAndMortyBackend.Api

### Option B: Run via Docker
1. Ensure Docker Desktop is running.
2. Open a terminal in the root directory.
3. Build the application:
   docker build -t rickandmortybackend-api .
4. Run the container:
   docker run -p 8080:8080 rickandmortybackend-api
5. The application will be available at http://localhost:8080.

## Unit Tests
The project includes a suite of unit tests verifying controller logic, external service mocking, and input validation.
To run the tests, execute the following command in the terminal:
   dotnet test