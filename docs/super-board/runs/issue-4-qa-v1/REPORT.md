# QA report · issue #4 · v1

- PR: #5 · head `7f30102` · base `staging`
- Verdict: ❌ fail (AC2)

| AC | Result | Proof |
|---|---|---|
| AC1 mobile builds at 60 from first scene, one place | not verified on device | code: `ManagersBootstrap.cs:16-19` runs at `BeforeSceneLoad`; no device build in this lane |
| AC2 WebGL, desktop, Editor do not change `targetFrameRate` | ❌ fail | `ManagersBootstrap.cs:16` guards on `Application.isMobilePlatform`, which Unity documents as true for a Web build running in a mobile browser |
| AC3 `bash .claude/bin/unity-verify.sh` exits 0 | ✅ pass | `unity-verify.log`: exit=0, 178 s |
| AC4 no `.asmdef`, scene, prefab, ProjectSettings change | ✅ pass | `git diff --name-only origin/staging...7f30102` = 1 `.cs` file |

## AC2 failure
- Unity 6000.3 docs, `Application.isMobilePlatform`: when targeting WebAssembly in a browser it can
  return true or false depending on whether the browser runs on a mobile device.
  https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/application/ismobileplatform
- The project ships a WebGL build (README "Play in your browser"). A player opening it on a phone
  gets `targetFrameRate = 60`, which the ticket says WebGL must not get.
- Fixed looks like: gate on the build platform, not the device, e.g.
  `#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR` or
  `Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer`.

## Security pass
pr-security-review: 0 findings (8 added lines set a constant frame rate; no input, I/O, secrets or network).

## Test gaps
- High: AC2 WebGL-on-mobile branch, witness = Web build in a mobile browser, expected = no
  `targetFrameRate` write. Needs app code changed; no test assembly exists (asmdef is an owner decision).
- Medium (not written): no automated test for AC1; on-device FPS check stays manual.
