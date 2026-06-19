# Architecture v0.3 Clean Rebuild

This rebuild intentionally removes mixed prototype files from earlier iterations.

Important cleanup decisions:

- There is only one `ScriptureReference` type: `Domain.Study.ScriptureReference`.
- Scripture links use `ScriptureConnection`.
- Source links use `SourceConnection`.
- The workspace is `Domain.Workspace.ResearchWorkspace`.
- The old flat `Entities` and `ValueObjects` prototype folders are no longer used.

This avoids alternating compiler errors caused by stale classes that expected older factory methods or older type names.
