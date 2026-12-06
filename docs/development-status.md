# Development Status

## Current Baseline

- Last verified build/test date: 2026-11-29
- Automated tests: 92 passing
- Failed tests: 0
- Skipped tests: 0
- Build: Successful
- Branch: feature/track-navigation
- Source code: Committed and pushed at last check
- Current milestone: Version 1.0 software foundation

## Previously Completed Work

- Playback coordinator encapsulation
- Constructor validation
- Empty playlist handling
- Navigation while stopped
- Playlist ownership validation
- Redundant playback protection
- End-of-playlist detection

## Last Completed Implementation Work

- Unique playback session identification
- Playback session preservation during pause and resume
- Audio output completion notifications
- Natural track completion handling
- Automatic track advancement
- Outdated completion notification rejection
- Sequential duplicate completion notification rejection
- Continuous playlist wraparound
- Single-track playlist completion handling
- Natural completion while paused
- Manual track selection protection while paused
- New playback session creation after paused completion

Related decision: [ADR 0010](decisions/0010-playback-session-identity-and-natural-completion.md).

## Scope Revision

Version 1.0 scope defined following the December 5-6 design discussion. No source changes or new test runs are represented by this documentation revision.

- CLI only; single logical library playlist.
- Include repeat modes and EveryCycle shuffle.
- Defer played-track accounting and playback persistence.
- Complete the software acceptance criteria before expanding into hardware-specific integration.

Related decision: [ADR 0011](decisions/0011-version-1.0-scope-and-development-boundaries.md).

## Next Development Steps

1. Review current repeat and shuffle abstractions; define repeat configuration and acceptance tests.
2. Implement repeat policies for natural completion.
3. Implement EveryCycle shuffle at natural repeated playlist completion only.
4. Validate linear and randomized playback, including manual navigation and playlist boundaries.
5. Address known playback reliability limitations.
6. Complete hardware-independent device behavior and CLI media management.
7. Verify software exit criteria, document contracts and tag baseline before breadboard integration.

## Known Technical Limitations

- Playback commands and completion notifications currently assume sequential processing.
- Concurrent playback operations are not yet protected.
- Synchronous and reentrant audio output callbacks require additional handling and verification.
- Audio output failure handling remains pending.
- Event subscription lifecycle management remains pending.
- Natural completion currently uses continuous playback until configurable repeat policies are implemented.

These limitations must be addressed before the playback subsystem is considered ready for hardware integration.

## Deferred Functionality

See [Future Enhancements](future-enhancements.md) for played-track accounting, advanced shuffle policies, SD card configuration loading, playback persistence, GUI, multiple selectable playlists and other ideas. EveryCycle shuffle is now included in Version 1.0.
