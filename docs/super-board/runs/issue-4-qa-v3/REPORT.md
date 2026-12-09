# QA report · issue #4 · v3

- PR: #5 · head `ac64ba0` · base `staging`
- Verdict: ✅ pass (AC1 device check stays manual)
- Reason for v3: reviewer bounce (Gate 1) for an unresolved `[builder] [blocker]` thread; builder round 3 resolved it. No code change since v2.

| AC | Result | Proof |
|---|---|---|
| AC1 Android/iOS builds at 60 from first scene, one place | code-verified, not on device | `ManagersBootstrap.cs:17-19`: `targetFrameRate = 60` inside `#if (UNITY_ANDROID \|\| UNITY_IOS) && !UNITY_EDITOR`, in the `BeforeSceneLoad` method; only write in `Assets/` (grep) |
| AC2 WebGL, desktop, Editor do not change it | ✅ pass | define gate compiles the line out for those targets |
| AC3 `unity-verify.sh` exits 0 | ✅ pass | `unity-verify.log`: exit=0, 126 s |
| AC4 no `.asmdef`, scene, prefab, ProjectSettings change | ✅ pass | non-docs diff vs `origin/main` = `ManagersBootstrap.cs` only |

## Notes
- `[builder] [blocker]` thread is resolved (verified via GraphQL).
- Two PR author-note threads (`key=mobile-only-fps`, `key=file-summary`) still describe `isMobilePlatform`, which the code no longer uses. Stale wording, not a defect; Reviewer may want the builder to refresh them.
- Security pass: 0 findings (constant assignment, no input, I/O, secrets or network).
- Test gaps: Medium, no automated test for AC1 (no test assembly; asmdef is an owner decision). On-device FPS check stays manual.
