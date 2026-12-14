# Development Status

## Current Baseline

- Last verified build/test date: 2026-12-13
- Automated tests: 137 passing
- Failed tests: 0
- Skipped tests: 0
- Build: Successful
- Branch: feature/media-preparation
- Source code: Local implementation verified; pending commit and push
- Current milestone: Version 1.0 software foundation

## Previously Completed Work

- Playback coordinator encapsulation
- Constructor validation
- Empty playlist handling
- Navigation while stopped
- Playlist ownership validation
- Redundant playback protection
- End-of-playlist detection

## Previous Playback Implementation Work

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

## Media Preparation Design

The December 12, 2026 design discussion refined the existing Version 1.0 desktop media preparation requirements.

### Decisions established

- Desktop music files and source playlists remain the source of truth.
- The SD card is a reproducible, player-managed deployment medium.
- Existing third-party applications will provide playlist creation and music organization.
- M3U and M3U8 are the initial supported playlist import formats.
- Duplicate source track references will be rejected.
- Track identifiers will be sequential unsigned 32-bit integers scoped to a prepared media set.
- Audio file locations will be calculated from track identifiers using a grouped directory structure.
- The native playlist will use a versioned, fixed-width binary format.
- Media preparation will separate planning and validation from execution.
- The completed playlist will be published only after successful audio file preparation and verification.

### Deferred hardware validation

- Direct MP3 metadata extraction.
- Directory grouping and file lookup performance.
- Large playlist memory consumption and responsiveness.
- SD card filesystem access performance.

### Phase Zero outcome

Proceed with software implementation.

The remaining hardware-specific uncertainties do not prevent meaningful software development and will be evaluated during breadboard integration.

No source code changes have been made as part of this design revision.

Related decision: [ADR 0012 — Playlist Import and Media Preparation](decisions/0012-playlist-import-and-media-preparation.md).

## Last Completed Implementation Work

### M3U/M3U8 text parser — 2026-12-12

Implemented the initial playlist text parsing component in `WearableAudio.Core.Media.Import`.

Verified behavior:

- Null input rejection.
- Empty and whitespace-only content handling.
- Track reference extraction and order preservation.
- Blank line, comment and extended metadata directive handling.
- Absolute and relative path preservation.
- Windows, Unix and legacy carriage-return line ending support.
- Duplicate reference preservation for subsequent validation.
- Unicode character preservation.
- Leading byte order mark handling.
- Surrounding track reference whitespace preservation.
- Indented comment recognition.
- Embedded hash character preservation.

The parser operates on decoded text without filesystem dependencies. References beginning with a hash character, including those preceded by whitespace, are interpreted as comments.

At the completion of this implementation, playlist file reading, encoding handling, path resolution and source validation remained outstanding.

All 19 parser acceptance criteria are verified through 22 automated test cases. The complete project test suite contains 114 passing tests with no failures or skipped tests.

No external dependencies were introduced.

Related decision: [ADR 0012 — Playlist Import and Media Preparation](decisions/0012-playlist-import-and-media-preparation.md).

### M3U/M3U8 playlist file reader - 2026-12-13

Implemented playlist file reading and character encoding handling in
`WearableAudio.Core.Media.Import.M3uPlaylistFileReader`.

The file reader delegates decoded playlist content to the existing
`M3uPlaylistParser`, preserving the separation between filesystem
access, character decoding and playlist text parsing.

Verified behavior:

- M3U and M3U8 file reading.
- Case-insensitive supported file extension recognition.
- Strict UTF-8 decoding.
- UTF-8 byte order mark handling.
- International character preservation.
- Windows-1252 fallback for M3U files containing invalid UTF-8.
- Invalid UTF-8 rejection for M3U8 files.
- Empty and comment-only playlist handling.
- Track reference order and duplicate preservation.
- Null, empty and whitespace-only path rejection.
- Unsupported file extension rejection.
- Missing file and directory failure handling.

Implementation decisions:

- Standard .NET exceptions communicate argument, decoding and
  filesystem failures.
- Filesystem exceptions propagate without unnecessary interception.
- Legacy encoding handling is isolated for future extension.
- No application-wide encoding provider registration is required.
- No changes to the existing playlist text parser were required.
- Duplicate references are preserved for rejection during subsequent
  source validation.

Current limitations:

- Windows-1252 is the only supported legacy encoding fallback.
- Automatic legacy encoding detection is not implemented.
- Playlist files are read entirely into memory.
- File reading is synchronous.
- Filesystem permission and general I/O failure propagation are not
  directly covered by automated tests.

Added 23 automated test cases. The complete project test suite
contains 137 passing tests with no failures or skipped tests.

No external dependencies were introduced.

Related decision: [ADR 0012 - Playlist Import and Media Preparation](decisions/0012-playlist-import-and-media-preparation.md).

## Next Development Steps

### Media preparation

1. Implement absolute and relative source reference resolution.
2. Implement source file and format validation, including duplicate
   source reference detection and rejection.
3. Define and document the detailed native media contract.
4. Implement track identifier assignment and calculated audio file locations.
5. Implement native binary playlist generation and validation.
6. Implement media preparation planning, including storage capacity and destination conflict validation.
7. Implement media preparation execution, file verification and playlist publication.
8. Implement CLI commands for media preparation and inspection.
9. Verify the complete media preparation workflow, including failure scenarios.

### Playback engine

1. Review current repeat and shuffle abstractions; define repeat configuration and acceptance tests.
2. Implement repeat policies for natural completion.
3. Implement EveryCycle shuffle at natural repeated playlist completion only.
4. Remove obsolete played-track accounting and reshuffle eligibility behavior from the Version 1.0 implementation.
5. Validate linear and randomized playback, including manual navigation and playlist boundaries.
6. Address known playback reliability limitations.

### Software milestone completion

1. Complete hardware-independent device behavior.
2. Verify integration between prepared media and the playback engine.
3. Verify all software exit criteria.
4. Document hardware integration contracts and known limitations.
5. Commit, push and tag the software baseline before breadboard integration.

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
