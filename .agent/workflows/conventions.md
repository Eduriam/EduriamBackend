---
description: Eduriam backend coding conventions and project structure reference
---

# Eduriam Backend Conventions

## Project Structure
```
src/Eduriam.Data        — Entities, EF configs, DbContext, exceptions, constants
src/Eduriam.Application — Service interfaces + implementations, models/DTOs, mappers
src/Eduriam.Api         — Controllers, CMS area, middleware, DI registration
```

## Solution & Build
- Solution file: `Eduriam.slnx`
// turbo
- Build: `dotnet build Eduriam.slnx`
- Migrations: `dotnet ef migrations add <Name> --project src/Eduriam.Data --startup-project src/Eduriam.Api`

## Data Model Hierarchy
Course → Chapter (1:N) → Section (1:N) → Lesson (1:N) → Atom (M:N via LessonAtom)

## Entity Conventions
- Define max length constants directly on entity classes: `public const int NameMaxLength = 200;`
- **No data annotations** on entity properties — constraints enforced via Fluent API only
- Singular naming for join entities (e.g. `LessonAtom`, not `LessonAtoms`)
- Navigation properties use `ICollection<T>`

## EF Core Configurations
- One `IEntityTypeConfiguration<T>` per entity in `src/Eduriam.Data/Configuration/`
- Use Fluent API referencing entity constants: `.HasMaxLength(Course.NameMaxLength)`
- Relationships: `.HasOne().WithMany().HasForeignKey().OnDelete(DeleteBehavior.Restrict)`
- All configurations applied via `modelBuilder.ApplyConfigurationsFromAssembly()` in `AppDbContext`

## DbContext
- File: `src/Eduriam.Data/Data/AppDbContenxt.cs` (note: typo in filename is intentional/existing)
- Add `DbSet<T>` for every new entity

## Service Layer
- Interface in `src/Eduriam.Application/Services/I{Name}Service.cs`
- Implementation in `src/Eduriam.Application/Services/Implementations/{Name}Service.cs`
- Services use `AppDbContext` directly (no repository pattern)
- `ICurrentUserContext` for accessing current user ID
- Register in `src/Eduriam.Application/Extensions/ServiceCollectionExtensions.cs` → `AddApplicationServices()`
- Create methods return `Task<int>` (created entity ID)

## CMS API Architecture (`cms-api/`)

### Base
- Base controller: `BaseCmsApiController` at route `cms-api/[controller]`
- Auth: `[Authorize(AuthenticationSchemes = "CmsBearer")]` (inherited from base)
- Swagger group: `cms`

### Routing Pattern
Flat routes at `cms-api/[controller]` — no nested controller overrides:

```
POST   cms-api/chapters            ← parentId (courseId) in request body
GET    cms-api/chapters?courseId=5  ← parent filter as query param
GET    cms-api/chapters/{id}
PUT    cms-api/chapters/{id}
DELETE cms-api/chapters/{id}
```

Nesting allowed **only** for sub-resource actions when it adds clarity (max 3 levels):
```
PUT    cms-api/atoms/{atomId}/lessons/{lessonId}  ← links atom to lesson
```

### HTTP Status Codes
| Operation | Response |
|-----------|----------|
| **Create (POST)** | `201 Created` with `{ id }` body + `Location` header via `CreatedAtAction` |
| **Get (GET)** | `200 OK` |
| **Update (PUT)** | `204 No Content` |
| **Delete (DELETE)** | `204 No Content` |

### CMS DTOs
- Located in `src/Eduriam.Api/Areas/Cms/Models/`
- Separate `Create{Name}Model` and `Update{Name}Model`
- Use data annotations referencing entity constants: `[MaxLength(Chapter.NameMaxLength)]`
- **Value types** (`int`, `bool`) must be **nullable** (`int?`) with `[Required]` to prevent JSON default bypass
- Create models include parent FK (e.g. `CreateChapterModel.CourseId`)

### Controller Pattern
```csharp
[HttpPost]
public async Task<ActionResult> Create(CreateXModel model)
{
    var entity = new X { Name = model.Name, Order = model.Order!.Value };
    var id = await service.CreateAsync(model.ParentId!.Value, entity);
    return CreatedAtAction(nameof(Get), new { xId = id }, new { id });
}
```

## User-Facing API (`api/`)
- Base controller: `BaseApiController` at route `api/[controller]`
- Auth: JWT Bearer (default scheme)
- Swagger group: `v1`

## Error Handling
- `InvalidIdException` for not-found entities
- `UserNotInCourseException` for enrollment checks
- Handled globally by `CustomExceptionHandler`

## Queries Across Hierarchy
When filtering by a non-direct ancestor, traverse the navigation chain:
```csharp
.Where(l => l.Section.Chapter.CourseId == courseId)
```

## Validation Strategy
- CMS API DTOs: Data annotations for input validation
- Entity layer: Constants only (no annotations)
- EF layer: Fluent API for database constraints
- Future: FluentValidation referencing entity constants
