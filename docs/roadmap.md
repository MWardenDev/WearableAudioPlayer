# Wearable Audio Player Roadmap

The [Version 1.0 Scope](version-1.0-scope.md) defines committed deliverables and exit criteria. The [Future Enhancements](future-enhancements.md) backlog preserves uncommitted ideas.

## Phase 1 - Desktop Foundations

### Playback Engine

- [x] Track navigation
- [x] Playlist encapsulation
- [x] Playback state management
- [x] Audio output abstraction
- [x] Playback coordination
- [x] Manual track advancement
- [x] Pause and resume behavior
- [x] Initial playlist shuffling
- [x] End-of-playlist detection
- [x] Playback session identification
- [x] Natural track completion
- [x] Automatic track advancement
- [x] Outdated completion notification rejection
- [x] Sequential duplicate completion notification rejection
- [x] Playlist boundary handling
- [x] Paused completion handling
- [ ] Repeat configuration and behavior (Off, Playlist, Track)
- [ ] EveryCycle shuffle on natural repeated playlist completion
- [ ] Remove obsolete played-track accounting and reshuffle eligibility behavior
- [ ] Linear and shuffled playback validation

### Playback Reliability

- [ ] Concurrent command and notification handling
- [ ] Synchronous and reentrant audio output callback handling
- [ ] Audio output failure handling
- [ ] Event subscription lifecycle management

### Device Behavior

- [ ] Physical control abstraction
- [ ] Button press and release handling
- [ ] Control locking
- [ ] Display state management
- [ ] Display sleep and wake behavior
- [ ] Volume control behavior

### Storage and Media Preparation (CLI)

- [x] Define media preparation architecture and responsibilities (ADR 0012)
- [x] M3U and M3U8 playlist text parsing
- [ ] Playlist file reading and encoding handling
- [ ] Absolute and relative source path resolution
- [ ] Source file and format validation
- [ ] Duplicate source reference detection and rejection
- [ ] Define and document the native media contract
- [ ] Sequential track identifier assignment
- [ ] Calculated audio file and directory locations
- [ ] Native binary playlist generation and validation
- [ ] Media preparation planning without destination modification
- [ ] Storage capacity and destination conflict validation
- [ ] Safe media preparation execution
- [ ] Copied audio file verification
- [ ] Completed playlist publication
- [ ] Prepared SD card inspection and validation
- [ ] CLI command integration
- [ ] End-to-end media preparation and failure scenario validation

See [ADR 0012 — Playlist Import and Media Preparation](decisions/0012-playlist-import-and-media-preparation.md).

### Software Acceptance

- [ ] Verify scope exit criteria
- [ ] Verify prepared media integration with the playback engine
- [ ] Verify incomplete media preparation is not published as valid
- [ ] Document hardware integration contracts and known limitations
- [ ] Commit, push and tag software baseline

## Phase 2 - Breadboard Hardware Prototype

- [ ] ESP32 bring-up and integration
- [ ] SD card access
- [ ] VS1053 playback
- [ ] Physical controls
- [ ] Display integration
- [ ] Wired audio
- [ ] Bluetooth audio, pairing and reconnection
- [ ] Wired and wireless output selection
- [ ] Battery system, charging and hardware power switch
- [ ] Desktop-to-hardware behavior validation
- [ ] Direct MP3 metadata extraction evaluation
- [ ] Directory grouping and file lookup performance evaluation
- [ ] Large playlist memory consumption and responsiveness evaluation
- [ ] SD card filesystem access performance evaluation

## Phase 3 - Prototype Evaluation and Decision

- [ ] Evaluate responsiveness, audio, power consumption and usability
- [ ] Assess reliability and hardware feasibility
- [ ] Decide whether to address deficiencies, add selected features or proceed to enclosure

## Phase 4 - Wearable Device (subject to evaluation)

- [ ] Enclosure and arm-band mounting
- [ ] Power optimization
- [ ] Removable playback module
- [ ] Evaluate replaceable controls, display and modular connections

## Development Principles

- Failure-first development
- Define completion before implementation
- Hardware-independent core behavior
- Automated regression testing
- Clear separation of responsibilities
- Predictable default behavior
- Incremental implementation
- Design for future extension without premature implementation
- Preserve future ideas without expanding current scope
- Repairable, replaceable and upgradeable components
