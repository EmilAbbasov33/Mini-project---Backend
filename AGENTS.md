# Notes for AI coding assistants

Project: eLEARNING, ASP.NET Core MVC (.NET 10) in `ElearningMVC/`. See `README.md` for setup.

## Code knowledge graph (graphify)

This project may be explored with [graphify](https://github.com/Graphify-Labs/graphify), which builds a
queryable knowledge graph of the code in `graphify-out/` (`graph.json`, `graph.html`, `GRAPH_REPORT.md`).

- Build it offline and for free: `graphify extract . --code-only`, then `graphify cluster-only .`
- After code changes: `graphify update .`
- Query it: `graphify query "<question>"`, `graphify path "A" "B"`, `graphify explain "Node"`
- If `graphify-out/graph.json` exists, check the graph before searching the whole repo for architecture questions.
  Prefer plain search for a single "where is X defined" lookup.
- The package on PyPI is `graphifyy` (double y). Other `graphify*` packages are not related.

**`graphify-out/` is a local, generated folder. NEVER commit or push it.** The repository does not track a
`.gitignore`, so keep it out of git locally: add the line `graphify-out/` to `.git/info/exclude` (this file is
never pushed) before you build the graph, and check that `git status` does not list it. Never `git add -f` it
and never copy its files into tracked folders. If it shows up in `git status`, stop and fix the exclude rule
instead of committing it.

## Working rules

- Replies and discussion with the project owner are in Azerbaijani; code, comments and commit messages are in English.
- Commit messages: short subject, then a body with **What** and **How**. No AI attribution lines.
- Push only when the owner explicitly asks.
- Every schema change needs an EF Core migration. Build with `dotnet build ElearningMVC --configuration Release`; it must end with 0 warnings and 0 errors (warnings are errors).
- Never put passwords or secrets in code or in tracked files. The seed passwords come from user-secrets (`Seed:AdminPassword`, `Seed:MemberPassword`).
- Keep each file's existing encoding (UTF-8 BOM) and line endings (CRLF).