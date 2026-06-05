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

## Relationships

### One-to-Many

EF Core can recognise One-To-Many relationsips using naming conventions and navigation properties.

In this project, a Question entity may have many Answers. Many Answers may only belong to one Question.

In this relationship the foreign key lives in the Answers table.

Here are the entity definitions before creating the relationsip:

```csharp
public class Question : BaseDomainModel
{
    public required string Body { get; set; }
}

public class Answer : BaseDomainModel
{
    public required string Body { get; set; }
    public required bool IsCorrect { get; set; }
    public int QuestionId { get; set; }
}
```

The Answer entity has the QuestionId column. While this creates the
relationship in the database, all this provides is `answers.QuestionId`.
EF Core is an ORM which can provide a lot more useful facilities through the
use of navigation properties.

```csharp
public class Question : BaseDomainModel
{
    public required string Body { get; set; }
    public ICollection<Answer>? Answers { get; set; }
}

public class Answer : BaseDomainModel
{
    public required string Body { get; set; }
    public required bool IsCorrect { get; set; }
    public int QuestionId { get; set; }
    public Question? Question { get; set; }
}
```

The Question entity now has an `ICollection<T> Answers` navigation property.
The Answer entity now has a `Question` navigation property.

Navigation property definition:
A property on an entity type whose value references another entity (reference navigation) or a collection of entities (collection navigation), allowing traversal of a relationship within the object model.

EF Core can infer the relationsip when the appropriate naming convention is used.

`public Question question {get; set;}`

EF Core will look for foreign key properties matching these patterns:

`<QuestionNavigationName>Id`
or
`<PrincipalEntityTypeName>Id`

So if the navigation property is named `Question` it will look for `QuestionId`

or

if the the navigation property has a different name then the entity type name can be used

```csharp
public Question ParentQuestion { get; set; } // Question is the type name -> QuestionId
public int QuestionId { get; set; }
```

Here's an example of an incorrectly named forign key to navigation property

```csharp
public Question Question { get; set; } // Navigation property
public int ParentQuestionId { get; set; } // FK property, but does not meet EF core conventions for the Question navigation
```

## CRUD OPERATIONS

### Find by Primary Key

```c#
var user = await context.Users.FindAsync(1);
```

### Get the First Matching Record

```c#
var user = await context.Users
    .FirstOrDefaultAsync(u => u.Email == "test@example.com");
```

### Expect Exactly One Record

```c#
var user = await context.Users
    .SingleOrDefaultAsync(u => u.Email == "test@example.com");
```

### Get Multiple records

Use `Where()` combined with execution method `ToListAsync`

```c#
var activeUsers = await context.Users
    .Where(u => u.IsActive)
    .ToListAsync();
```

### Include Related Data

Load navigation properties with `Include()`.

```c#
var question = await context.Questions
    .Include(q => q.Answers)
    .FirstOrDefaultAsync(o => o.Id == 1);
```

# The Typical HTTP Pipeline

```csharp
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors();              // if used
app.UseAuthentication();    // if used
app.UseAuthorization();     // if used

app.MapControllers();
app.Run();
```

## DTOs

Request DTO - what the client sends to the api
Response DTO - what the api sends to the client

QuizApp.Api/
├── DTOs/
│ ├── Requests/
│ │ └── CreateQuizRequest.cs ← what the client sends
│ └── Responses/
│ └── QuizResponse.cs ← what you send back
├── Controllers/
│ └── QuizzesController.cs ← handles HTTP
├── Middleware/
│ └── ExceptionMiddleware.cs ← catches unhandled errors
└── Program.cs
