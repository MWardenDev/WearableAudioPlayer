# Development Status

## Current Baseline

- Date: 2026-11-29
- Automated tests: 92 passing
- Failed tests: 0
- Skipped tests: 0
- Build: Successful
- Branch: feature/track-navigation
- Source code: Committed and pushed

## Previously Completed Work

- Playback coordinator encapsulation
- Constructor validation
- Empty playlist handling
- Navigation while stopped
- Playlist ownership validation
- Redundant playback protection
- End-of-playlist detection

## Last Completed Work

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

## Next Development Steps

1. Define played-track accounting requirements.
2. Implement played-track accounting.
3. Introduce repeat configuration.
4. Apply repeat policies to natural track completion.
5. Implement remaining smart shuffle behavior.
6. Validate linear and shuffled playback.

## Known Technical Limitations

- Playback commands and completion notifications currently
  assume sequential processing.
- Concurrent playback operations are not yet protected.
- Synchronous and reentrant audio output callbacks require
  additional handling and verification.
- Audio output failure handling remains pending.
- Event subscription lifecycle management remains pending.
- Natural completion currently uses continuous playback
  until configurable repeat policies are implemented.

These limitations must be addressed before the playback
subsystem is considered ready for hardware integration.

## Deferred Functionality

- SD card configuration loading
- Configurable played-track policies
- EveryCycle shuffle implementation
