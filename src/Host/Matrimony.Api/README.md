# Matrimony.Api (Host)

The REST host. It references every brick's `Matrimony.<Brick>.Api` project.

- `Program.cs` calls `Add<Brick>Api()` for each brick to register its business logic and infrastructure, then `Map<Brick>Endpoints()` to map its routes.
- Swagger UI: `https://localhost:7001/swagger` in Development.

To add a brick: reference its `.Api` project here, then add `.Add<Brick>Api()` and `.Map<Brick>Endpoints()` in `Program.cs`.
