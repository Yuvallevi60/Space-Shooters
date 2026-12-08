# QA report · issue #4 · v2

- PR: #5 · head `db0ff38` · base `staging`
- Verdict: ✅ pass (AC1 device check stays manual)

| AC | Result | Proof |
|---|---|---|
| AC1 Android/iOS builds at 60 from first scene, one place | code-verified, not on device | `ManagersBootstrap.cs:14-16`: `Application.targetFrameRate = 60` inside `#if (UNITY_ANDROID \|\| UNITY_IOS) && !UNITY_EDITOR`, in the `BeforeSceneLoad` method, the only write in `Assets/` |
| AC2 WebGL, desktop, Editor do not change `targetFrameRate` | ✅ pass | the define gate compiles the line out for WebGL (any browser), Standalone and Editor; v1 failure (`isMobilePlatform`) is gone |
| AC3 `bash .claude/bin/unity-verify.sh` exits 0 | ✅ pass | `unity-verify.log`: exit=0, 173 s |
| AC4 no `.asmdef`, scene, prefab, ProjectSettings change | ✅ pass | `git diff --name-only origin/staging...HEAD` outside docs = `ManagersBootstrap.cs` only |

## Notes
- Batchmode compile runs for the Windows target, so the Android branch is compiled out in that
  check; it is one assignment of an `int` constant to `Application.targetFrameRate`, so the risk is low.
- Security pass (pr-security-review): 0 findings; the diff sets a constant, no input, I/O, secrets or network.
- Test gaps: Medium, no automated test for AC1 (no test assembly; asmdef is an owner decision). On-device FPS check stays manual.
