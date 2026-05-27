# Quiz Api Implementation

Created the directory and added a new solution.

```
mkdir QuizApp
cd QuizApp
dotnet new sln -n QuizApp
```

The application requires 4 projects for separations of concerns

## QuizApp.Domain

This is the foundation of the application - pure c# classes that represent business entities
Quiz, Question, Answer, User will all live in here. This project should have no direct dependencies.
Other projects will have this as a dependency

## QuizApp.Data

This is the database layer. Owns the DbContext, EF configurations, migrations and repositories.
This project references domain because it uses the entities to create the database tables.

## QuizApp.Application

This is the business logic layer. Services live here and orchestrate work.

- call repositories
- apply rules
- map entities to DTOs

DTOs also live in here not in the Api layer like you might reasonably assume.

References the Data project as the services will need to call repositories.
References the Domain project as services will often:

- receive entities from Data repositories
- apply business rules to entities

## QuizApp.Api

This is the entrypoint. Controllers receive HTTP requests, then call Application services,
then return responses.
Auth config, middleware, and dependency injection all live here.

This will reference the Application project.
Never talks to Domain or Data

## The flow of a request:

HTTP Request
→ Api (Controller)
→ Application (Service)
→ Data (Repository)
→ Domain (Entity)

### Wire up the references and packages

The command to add references to other projects is:
`dotnet add {project that needs access} reference {project being accessed}`

```bash
# Add the Domain project to the Data project
dotnet add QuizApp.Data/QuizApp.Data.csproj reference QuizApp.Domain/QuizApp.Domain.csproj

# Add the Data project to the Application project
dotnet add QuizApp.Application/QuizApp.Application.csproj reference QuizApp.Data/QuizApp.Data.csproj

# Add the Domain project to the Application project
dotnet add QuizApp.Application/QuizApp.Application.csproj reference QuizApp.Domain/QuizApp.Domain.csproj

# Add the Application project to the Api project
dotnet add QuizApp.Api/QuizApp.Api.csproj reference QuizApp.Application/QuizApp.Application.csproj

# Add EF Core packages to Data
dotnet add QuizApp.Data/QuizApp.Data.csproj package Microsoft.EntityFrameworkCore
dotnet add QuizApp.Data/QuizApp.Data.csproj package Microsoft.EntityFrameworkCore.SqlServer
dotnet add QuizApp.Data/QuizApp.Data.csproj package Microsoft.EntityFrameworkCore.Tools

# Add EF design package to Api (needed for migrations CLI)
# When running `dotnet ef migrations add` from the cli, EF needs to be able to inspect
# the DbContext and entities to generate the migration.
# The design package provides the tooling that makes that possible at development time.
# It lives in the API project because that is the start-up project i.e. the one that
# EF boots up to discover the DbContext and its configuration.
# It doesn't need to live in the Data project, just the project where it gets launched
dotnet add QuizApp.Api/QuizApp.Api.csproj package Microsoft.EntityFrameworkCore.Design
```

## The following commands are used to make migrations

```bash
dotnet ef migrations add InitialCreate \
  --startup-project ./QuizApp.Api \
  --project ./QuizApp.Data \
  --context QuizDbContext

dotnet ef database update \
  --startup-project ./QuizApp.Api \
  --project ./QuizApp.Data \
  --context QuizDbContext
```
