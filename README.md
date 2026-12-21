# PhoneVR Project Documentation

This repository contains the product requirements, architecture, implementation plan, test strategy, and continuity notes for PhoneVR.

## Product summary

PhoneVR is a hybrid Android-phone and Windows-laptop VR system. The Infinix Note 50S 5G is the headset device. Its rear camera is the only camera used for passthrough, room tracking, and camera-based hand tracking. The laptop camera must never be used.

The phone owns immediate tracking and final display response. The Windows laptop provides optional heavy rendering, media, and application processing. The two devices communicate over USB and Wi-Fi.

## Start here

1. `PRD.md` for product scope and requirements.
2. `SYSTEM_ARCHITECTURE.md` for device responsibilities and data flow.
3. `TECHNICAL_ARCHITECTURE.md` for proposed technology choices and unresolved compatibility risks.
4. `DEVELOPMENT_ROADMAP.md` for milestone order.
5. `IMPLEMENTATION_PLAN.md` for actionable tasks.
6. `TESTING_AND_QA.md` for verification.
7. `memory.md` and `handoff.md` for project continuity.

## Documentation status

This is a design and planning baseline, not evidence that the software has been implemented or tested. Hardware compatibility, latency, performance, and API behavior must be verified on the target devices. Unknowns are labelled explicitly.

## Tool policy

Use FastSh MCP when it is available and operational. If it is unavailable, use Windows PowerShell only. Do not switch to CMD, Bash, Git Bash, or WSL. Do not claim that unavailable tools were used.

## Agent policy

Use specialised sub-agents and relevant installed skills when the execution environment supports them. If either is unavailable, report that fact and continue honestly using the available workflow. Never fabricate agent work, skill usage, test results, or device verification.
