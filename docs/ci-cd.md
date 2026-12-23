# CI/CD Test Matrices

The [test workflow](../.github/workflows/test.yml) runs the tests on many combinations of operating
system, server version, and .NET version. This set of combinations is the _test matrix_. The files
in [`.github/json_matrices/`](../.github/json_matrices/) define the test matrix.

Each test run uses a _profile_. The profile selects which combinations the run tests.

## Files

| File                                                                     | Contents                                                                 |
| ------------------------------------------------------------------------ | ------------------------------------------------------------------------ |
| [`os-matrix.json`](../.github/json_matrices/os-matrix.json)              | Operating systems and the GitHub machines (runners) that run the tests.  |
| [`server-matrix.json`](../.github/json_matrices/server-matrix.json)      | Valkey and Redis server versions.                                        |
| [`version-matrix.json`](../.github/json_matrices/version-matrix.json)    | .NET SDK versions.                                                       |
| [`profiles.json`](../.github/json_matrices/profiles.json)                | The profiles and their settings (for example, test filters).             |
| [`load_matrices.py`](../.github/json_matrices/load_matrices.py)          | Selects the entries for one profile and gives them to the test workflow. |

## Profiles

Each entry in a matrix file has a `profiles` list. The list names the profiles that include the
entry.

| Profile    | Tests                                         | Used by                                                                                                                                                            |
| ---------- | --------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `standard` | All tests on the most common combinations.    | The [CI workflow](../.github/workflows/ci.yml), for each pull request and each push to a `main`, `release-*`, or `v*` branch.                                      |
| `full`     | All tests on all combinations.                | The [nightly workflow](../.github/workflows/nightly.yml), each day or when started manually, and the [CD workflow](../.github/workflows/cd.yml), before a release. |

## Example

This entry in `os-matrix.json` adds Ubuntu 24.04 on x86-64 to both profiles:

```json
{
    "os": "ubuntu",
    "runner": "ubuntu-24.04",
    "target": "x86_64-unknown-linux-gnu",
    "profiles": [ "standard", "full"]
}
```

An entry with `"profiles": ["full"]` runs only in the `full` profile.

To add or change a test combination, edit the entry in the matrix file and set its `profiles` list.
