# Contributing to JustLoaded

Thanks for your interest in JustLoaded! This guide explains how to set up the project and
how we work, so your contribution can be merged quickly.

By participating you agree to follow our [Code of Conduct](CODE_OF_CONDUCT.md).

## Ways to contribute

- **Report a bug**: open an issue with the bug report template. A minimal reproduction
  helps a lot.
- **Suggest a feature**: open an issue with the feature request template and describe the
  use case, not only the solution.
- **Improve documentation**: fixes to the README, examples and XML docs are always welcome.
- **Write code**: pick an issue labelled `good first issue` or `help wanted`, comment that
  you are working on it, and open a pull request.

For larger changes, open an issue first so we can agree on the approach before you spend
time on it.

## Development setup

Requirements: the [.NET 10 SDK](https://dotnet.microsoft.com/download). Any IDE works
(Rider, Visual Studio, VS Code with C# Dev Kit).

Contributions go through forks:

1. Fork the repository on GitHub.
2. Clone your fork and add the main repository as `upstream`:

   ```sh
   git clone https://github.com/<your-username>/JustLoaded.git
   cd JustLoaded
   git remote add upstream https://github.com/LubieKakao1212/JustLoaded.git
   ```

3. Create a branch for your change from an up-to-date `master`:

   ```sh
   git fetch upstream
   git switch -c feat/my-change upstream/master
   ```

4. Build and run the tests. The first build also installs a git hook that formats your
   code on every commit:

   ```sh
   dotnet build
   dotnet test
   ```

## Project layout

| Directory | Contents |
| --- | --- |
| `JustLoaded.*` | Library projects, one NuGet package each |
| `Tests/` | Test projects |
| `Examples/` | Runnable example projects |
| `.github/workflows/` | CI: tests on every PR, build and publish on release |

## Coding guidelines

- Formatting is automatic: the pre-commit hook formats staged files with `dotnet format`
  (K&R braces, settings in `.editorconfig`). To format the whole repository by hand, run
  `dotnet format whitespace --folder`.
- Add XML doc comments (`///`) to new public APIs.
- Add or update tests for behaviour you change.

## Commits

We use [Conventional Commits](https://www.conventionalcommits.org/):

```
<type>(<optional scope>): <short summary in imperative mood>
```

Common types: `feat`, `fix`, `docs`, `test`, `refactor`, `perf`, `ci`, `build`, `chore`.
Examples:

```
feat(loading): add phase that registers content from JSON files
fix(filesystem): handle trailing slashes in relative paths
docs: add Unity integration guide
```

Keep commits small and focused: one logical change per commit.

## Pull requests

- Keep pull requests small. Several small PRs are easier to review than one large one.
- Push the branch to your fork and open the pull request against `master` of the main
  repository.
- Make sure `dotnet build` and `dotnet test` pass locally. CI runs the tests on every PR.
- Fill in the pull request template and link the issue you are solving (`Closes #123`).
- Write the PR title in the Conventional Commits format.

## Questions

If something is unclear, open an issue and ask. Questions often show where the docs need
improving.