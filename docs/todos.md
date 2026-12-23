# TODOs

A TODO comment marks work that is deferred to a later change. In this project, each TODO
comment must reference an open GitHub issue to ensure that the deferred work is tracked.

## Format

Write each TODO in one of these formats:

- `TODO #<issue>: <description>` for an issue in this repository.
- `TODO <owner>/<repo>#<issue>: <description>` for an issue in another repository.

The description summarizes the proposed change, and must be at least 10 characters long.

Examples:

```csharp
// TODO #472: Auto-generate this enum from the Rust source.
// TODO valkey-io/valkey-glide#7312: Bump to Valkey 9.2.0 once released.
```

```markdown
<!-- TODO #246: Remove this note once RetryStrategy is separated from its FFI struct. -->
```

## Adding a TODO

1. Create a GitHub issue for the deferred work, or find an existing open issue.
2. Add the TODO next to the code or text that the issue changes.
3. Link the issue from the pull request that adds the TODO.

## Checks

- **Command**: the `task check:todos` command checks that every TODO uses the format above and references an open issue (see [Checks](developer.md#checks)).
- **Workflow**: the [check-todos](../.github/workflows/check-todos.yml) workflow runs the same check on each pull request. It also fails if the pull request
closes an issue that a TODO still references. Before you close an issue, resolve each TODO that references it, or point the TODO to a new issue for the remaining work.

## See also

- [`dev/scripts/check_todos.py`](../dev/scripts/check_todos.py).
