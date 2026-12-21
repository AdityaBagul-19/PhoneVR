# Agent Instructions

## Mission

Create and maintain accurate, implementation-ready PhoneVR documentation and software without inventing test results or ignoring project constraints.

## Required workflow

1. Read `memory.md` and `handoff.md` before starting or resuming work.
2. Inspect existing files before editing.
3. Discover available skills and read relevant skill instructions before using them.
4. Use specialised sub-agents for independent work when the environment supports them.
5. Assign one integrator to resolve conflicts and own final consistency.
6. After every completed task, update both `memory.md` and `handoff.md`.
7. Validate changes and record actual results.
8. Do not mark tests passed unless executed and evidenced.

## Tool priority

1. Check whether FastSh MCP is available and operational.
2. If available, use it for supported shell and project operations.
3. If unavailable or execution fails, use Windows PowerShell only.
4. Do not use CMD, Bash, Git Bash, or WSL.
5. Do not repeatedly retry unavailable FastSh.
6. Do not stop solely because FastSh is unavailable.

## Skills

Use relevant installed skills when available. Never invent a skill or claim it was used if unavailable. If no relevant skill exists, continue with established engineering practice and record the limitation.

## Non-negotiable product constraints

- The Infinix phone rear camera is the only camera source.
- Never use the laptop camera.
- Phone owns immediate head tracking and final display response.
- Laptop is optional heavy processing, not a dependency for local head response.
- Support goals include USB and Wi-Fi communication.
- Cinema Mode and Real Room Mode share media playback state.
- Basic interactions should continue without laptop when locally supported.
- Camera, hand, room, and usage data are not uploaded by default.
- Treat hardware compatibility and performance as unverified until tested.

## Error-resolution loop

For every error:
1. Capture the exact error and reproduction steps.
2. Identify the root cause.
3. Assign it to the responsible agent or fix it directly.
4. Apply the smallest correct fix.
5. Re-run the failed check.
6. Run relevant regression checks.
7. Update bug log, memory, and handoff.
8. If blocked by unavailable hardware/tool/access, mark BLOCKED and state the required next action.

Do not hide, bypass, or relabel failed checks as passed.

## Documentation rules

Keep facts, proposals, assumptions, and unknowns separate. Use stable requirement IDs. Keep architecture and PRD consistent. Preserve existing useful work. Do not begin full application implementation when the assigned task is documentation only.
