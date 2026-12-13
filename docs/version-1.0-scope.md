# Version 1.0 Scope

## Purpose

Deliver a reliable software foundation, demonstrate it on breadboard hardware, and evaluate the resulting player before committing to additional functionality or a wearable enclosure.

## Software deliverables

### Desktop CLI

- Inspect and validate prepared SD card contents.
- Import existing M3U and M3U8 playlists referencing local MP3 files.
- Resolve absolute and relative source file paths.
- Preserve the source playlist order.
- Validate source files and reject duplicate track references.
- Plan media preparation without modifying the destination.
- Validate available storage capacity and identify destination conflicts before execution.
- Prepare audio files using the documented track identification and directory structure.
- Generate the native, versioned binary playlist.
- Verify copied audio files before publishing the completed playlist.
- Prevent unintended modification or loss of source and destination data.
- Treat the prepared media as one logical playlist.

The desktop music collection and source playlists remain the source of truth. The SD card is a reproducible, player-managed deployment medium.

Playlist creation and music organization will be performed using existing third-party desktop applications.

A graphical interface, dedicated playlist editor, incremental synchronization, configurable duplicate handling and multiple selectable playlists are out of scope.

See [ADR 0012 — Playlist Import and Media Preparation](decisions/0012-playlist-import-and-media-preparation.md).

### Playback engine

- Play, pause, resume, stop, next, and previous.
- Linear playback by default.
- Shuffle modes: Off, Once, EveryCycle (provisional implementation names).
- Randomized orders contain each playlist track exactly once; manual navigation does not reorder the playlist.
- Repeat modes: Off (default), Playlist, Track.
- Natural completion advances to the next track unless Repeat Track applies.
- At natural completion of the final track, Repeat Off stops; Repeat Playlist starts another cycle; Repeat Track replays the current track.
- EveryCycle reshuffles only when the final track completes naturally and Repeat Playlist is active.
- Manual next/previous wrap at playlist boundaries without reshuffling, independently of repeat mode.
- A repeated randomized cycle may begin with the same track that ended the previous cycle.
- Preserve existing playback session identity, stale/duplicate completion protection, and paused-completion behavior.

### Reliability

- Protect concurrent commands and completion notifications.
- Handle synchronous and reentrant audio output callbacks.
- Handle audio output failures without inconsistent playback state.
- Manage event subscription lifecycles.
- Validate linear and shuffled playback, repeat policies, empty and single-track playlists, and existing regression scenarios.

### Hardware-independent device behavior

- Physical control abstraction and press/release handling.
- Volume control behavior.
- Control locking, display state, sleep and wake.
- Preserve the established two-stage wake/action behavior and prevent locked controls from performing playback actions.

### Software exit criteria

- All agreed software deliverables implemented and verified by automated tests or documented acceptance checks.
- All automated tests passing; no unresolved critical reliability issues.
- CLI successfully imports, validates, prepares and verifies media from a supported source playlist.
- Prepared media conforms to the documented firmware contract.
- Failed or interrupted media preparation does not intentionally publish an incomplete media set as valid.
- Hardware-independent control and display behavior verified.
- Hardware integration contracts and known limitations documented.
- Source committed, pushed and tagged as the software baseline.

The .NET implementation is a behavioral reference, not firmware that can be deployed directly to the ESP32. Hardware-specific implementation and validation belong to the next milestone.

## Breadboard milestone

- ESP32 integration, microSD access and audio decoding.
- Wired headphones and Bluetooth headphones, including pairing, reconnection and output selection.
- OLED display and physical tactile controls.
- Battery power, charging and true hardware power switch.
- Validate prepared media and playback behavior against the software reference.
- Demonstrate actual music playback, controls and both audio paths; evaluate power, responsiveness, reliability and usability.
- Evaluate direct MP3 metadata extraction for display purposes.
- Evaluate directory grouping and audio file lookup performance.
- Evaluate memory consumption and responsiveness with large playlists.

Hardware feasibility, electrical safety and audio routing must be verified during integration. A breadboard is not a wearable-ready device.

## Prototype evaluation and next decision

After breadboard validation, decide whether to address deficiencies, implement a prioritized enhancement, or proceed toward a safe, enclosed, usable wearable unit. Enclosure, arm mounting and modular mechanical connections are subsequent work, not software-exit requirements.

## Scope boundaries

Playback persistence across power cycles, played-track accounting, advanced replay and skip policies, GUI, dedicated playlist editing, additional playlist import formats, incremental media synchronization, persistent track identities, configurable duplicate handling, multiple selectable playlists and other future enhancements are deferred. See [Future Enhancements](future-enhancements.md).

New ideas go into the backlog. Change the baseline explicitly only to satisfy an existing requirement, correct a defect, address reliability or safety, or approve a deliberate scope revision. Do not silently expand the current milestone.
