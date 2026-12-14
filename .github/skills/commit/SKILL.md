---
name: commit
description: "Review pending git changes, split them by concern, and create commits using the project's message format. Use when the user asks to commit changes, or runs /commit with an optional note."
disable-model-invocation: true
---
1. Run `git status --short` and `git --no-pager diff --stat`. Read the full diff only where intent is unclear.
2. If secrets or credentials appear in the changes (connection strings, API keys, `.env`, `appsettings*.json` with secrets), stop and warn the user. Do not commit.
3. Unrelated changes -> split into separate commits by concern.
4. Message (English, imperative): `<type>(<scope>): <summary <=72 chars>`, then exactly one blank line, then the body.
   Types: feat, fix, refactor, perf, test, docs, style, chore, build, ci.
   Scopes: wpf, app, infra, shared, tests, docs, ci.
   Body: one `- ` item per change, short, imperative, no file lists, no code.
   Layout:
   ```text
   fix(infra): skip reparse points during folder scan

   - Ignore symbolic links and junctions in the scanner
   - Add a test for a junction loop
   ```
   **Author information is forbidden in every form**: never write an author, co-author, signer, name, email, or username in the message, in the subject, body, or any trailer (`Co-authored-by`, `Signed-off-by`, `Author:`, `Reviewed-by`, and similar). Never use `git commit -s`, `--author`, or `--trailer`. The last line is always a `- ` item.
   Write the message to a temp file and use `git commit -F <file>` so the blank line is preserved. Delete the temp file afterwards.
5. `git add` relevant files, then `git commit`. Do not push unless asked.
6. Before committing, check the message file for author information (see step 4). If any is present, remove it and rewrite the file first. Never commit with it.

Use any note the user gave with the command (e.g. `/commit fix login retry`) as context for the message.