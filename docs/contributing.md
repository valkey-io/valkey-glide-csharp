# Contributing to Valkey GLIDE C\#

Thank you for your interest in contributing to our project. Whether it's a bug report, new feature, correction, or additional
documentation, we greatly value feedback and contributions from our community.

Please read through this document before submitting any issues or pull requests to ensure we have all the necessary
information to effectively respond to your bug report or contribution.

## Development setup

1. Fork the repository and clone your fork.
2. Install the prerequisites and build the project as described in the
   [developer guide](developer.md).
3. Create a branch for your change.
4. To add or change a command method, follow
   [Adding a New Command Method](commands.md#adding-a-new-command-method).

## Testing your changes

Run the checks relevant to your change before opening a pull request: build, format, lint, and the
unit and integration tests (see the [developer guide](developer.md#tests)). Include a regression test
when fixing a bug, and describe how you verified your changes.

## Reporting issues

Search [existing issues](https://github.com/valkey-io/valkey-glide-csharp/issues) first, then open
an issue with the matching template:

- [Bug report](https://github.com/valkey-io/valkey-glide-csharp/issues/new?template=bug-report.yml):
  include steps to reproduce, expected and actual behavior, and your environment (operating system,
  .NET version, and server version).
- [Feature
  request](https://github.com/valkey-io/valkey-glide-csharp/issues/new?template=feature-request.yml):
  describe the behavior you want and why it is useful.
- [Flaky CI
  test](https://github.com/valkey-io/valkey-glide-csharp/issues/new?template=flaky-ci-test-issue.yml):
  report a test that fails only sometimes in CI.
- [Inquiry](https://github.com/valkey-io/valkey-glide-csharp/issues/new?template=inquiry.yml): ask a
  question about the project.

Do not report security issues in public issues. Follow the [security
policy](https://github.com/valkey-io/valkey-glide-csharp/security/policy) instead.

Discuss substantial changes in an issue before starting work.

## Pull requests

Keep pull requests focused on one change. Explain the problem, your approach, and how you tested it.
Link any related issues and respond to review feedback constructively.

- Every commit needs a DCO signoff and a Conventional Commits message (see [Commits](commits.md)).
- The pull request title becomes the release notes entry.
- See [Reviewing and Merging Pull Requests](reviewing.md) for what happens after you open a pull
  request.

## Beyond code

Code is only one way to help. You can improve documentation, reproduce an issue, suggest clearer
wording, or help someone get started on the [Valkey Slack](https://valkey.io/slack/). Issues with
the [`good first issue`](https://github.com/valkey-io/valkey-glide-csharp/labels/good%20first%20issue) or
[`help wanted`](https://github.com/valkey-io/valkey-glide-csharp/labels/help%20wanted) labels are
a good place to start.

## Code of conduct

This project has adopted the [Amazon Open Source Code of
Conduct](https://aws.github.io/code-of-conduct). For more information, see the [Code of Conduct
FAQ](https://aws.github.io/code-of-conduct-faq) or contact <opensource-codeofconduct@amazon.com>
with any additional questions or comments.

## Licensing

See the [LICENSE](../LICENSE) file for our project's licensing. We will ask you to confirm the
licensing of your contribution.

## Attribution

This guide is based on the **contributing.md**. [Make your own](https://contributing.md)!
