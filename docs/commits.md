# Commits

Requirements for commits and pull request titles in the Valkey GLIDE C# client.

## Developer Certificate of Origin (DCO) Signoff

All commits MUST include a DCO signoff to certify authorship and license compliance. Pull
requests are checked for proper signoffs, and commits without them are rejected.

- Required signoff line (must appear at the end of every commit message):

  ```text
  Signed-off-by: Your Name <your.email@example.com>
  ```

- How to add signoffs:
  - Automatic (recommended): `git commit -s -m "<message>"`
  - Configure Git to always sign off: `git config --global format.signOff true`
  - Amend last commit to add signoff: `git commit --amend --signoff --no-edit`
  - Multiple commits missing signoffs: `git rebase -i HEAD~n --signoff`

## Conventional Commit Format

Use [Conventional Commits](https://www.conventionalcommits.org/) for commit messages and pull
request titles. The pull request title becomes the release notes entry, so use a lowercase type.

Example:

  ```text
  feat(config): add ReadFrom parsing support

  - Implement ParseReadFromStrategy method
  - Add validation for ReadFrom strategy and AZ parameter combinations

  Addresses GitHub issue #26

  Signed-off-by: Your Name <your.email@example.com>
  ```
