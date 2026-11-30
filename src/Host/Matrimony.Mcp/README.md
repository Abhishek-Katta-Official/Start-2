# Matrimony.Mcp (Host)

MCP (Model Context Protocol) server for the platform. It is the AI-agent counterpart of `Matrimony.Api`: it registers the same 20 modules, but exposes them as MCP tools over the Streamable HTTP transport instead of REST endpoints.

- Endpoint: `http://localhost:5002/mcp`
- `Program.cs` registers each module's services, then each brick's tools via `Add<Brick>Tools()`.

## Connect from Claude Code

```bash
claude mcp add --transport http matrimony http://localhost:5002/mcp
```

## Add a brick's tools

1. Create `src/Mcp/Matrimony.Mcp.<Brick>` referencing `Matrimony.Modules.<Brick>`.
2. Reference it from `Matrimony.Mcp.csproj`.
3. Call `.Add<Brick>Tools()` in `Program.cs`.

> Authentication and tenant resolution are not wired yet. Don't expose this server outside localhost until they are.
