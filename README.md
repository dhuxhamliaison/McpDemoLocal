# MCP Demo Local

## Model context protocol inspector

Change directory to the root of this project:

``` bash
cd "C:\Users\{YourUsername}\source\repos\McpDemoLocal"
```

Command to launch the inspector:

``` bash
npx @modelcontextprotocol/inspector@latest dotnet run --project McpDemoLocal.csproj
```

## Adding the MCP Server to VS Code

`mcp.json` code snippet:

```json
{
  "servers": {
    "McpDemoLocal": {
      "type": "stdio",
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "C:\\Users\\{YourUsername}\\source\\repos\\McpDemoLocal\\McpDemoLocal.csproj"
      ]
    }
  },
  "inputs": []
}
```