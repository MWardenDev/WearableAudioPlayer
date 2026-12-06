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

### Storage and Library Management (CLI)

- [x] Card inspection
- [ ] Audio file discovery and format validation
- [ ] SD card preparation
- [ ] Library indexing (single logical playlist)
- [ ] File synchronization

### Software Acceptance

- [ ] Verify scope exit criteria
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
