# Matrimony.Mcp (Host)

The MCP (Model Context Protocol) host for AI agents. It references every brick's `Matrimony.<Brick>.Mcp` project and serves the tools over Streamable HTTP.

- Endpoint: `http://localhost:5002/mcp`
- `Program.cs` calls `Add<Brick>Mcp()` for each brick to register its business logic and infrastructure, then `Add<Brick>Tools()` to register its tools.

## Connect from Claude Code

```bash
claude mcp add --transport http matrimony http://localhost:5002/mcp
```

> Authentication and tenant resolution are not wired yet. Don't expose this server outside localhost until they are.
