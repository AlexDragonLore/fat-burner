# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

`motivator-bot` — a .NET project. No source files exist yet beyond the initial commit.

## Commands

Once the project structure is established, standard .NET commands apply:

```bash
dotnet build          # Build the solution
dotnet run            # Run the project
dotnet test           # Run all tests
dotnet test --filter "FullyQualifiedName~TestName"  # Run a single test
dotnet lint           # If a linter (e.g. dotnet-format) is configured
dotnet format         # Format code
```

Update this file as the project structure and tooling are defined.
