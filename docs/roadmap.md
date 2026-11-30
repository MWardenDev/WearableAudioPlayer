# Wearable Audio Player Roadmap

## Phase 1 - Desktop Foundations

### Storage and Library Management

- [x] Card inspection
- [ ] Audio file discovery
- [ ] SD card preparation
- [ ] Library indexing
- [ ] File synchronization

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
- [ ] Played-track accounting
- [ ] Repeat behavior
- [ ] Smart shuffle with reshuffling between playback cycles
- [ ] Linear and shuffled playback validation

Natural completion currently uses continuous playlist playback.
Configurable repeat policies remain pending.

### Playback Reliability

- [ ] Concurrent command and notification handling
- [ ] Synchronous and reentrant audio output callback handling
- [ ] Audio output failure handling
- [ ] Event subscription lifecycle management

Playback reliability must be verified before hardware integration.

### Device Behavior

- [ ] Physical control abstraction
- [ ] Button press and release handling
- [ ] Control locking
- [ ] Display state management
- [ ] Display sleep and wake behavior

## Phase 2 - Hardware Prototype

- [ ] ESP32 bring-up and integration
- [ ] SD card access
- [ ] VS1053 playback
- [ ] Physical controls
- [ ] Display integration
- [ ] Wired audio
- [ ] Desktop-to-hardware behavior validation

## Phase 3 - Connectivity

- [ ] Bluetooth audio
- [ ] Pairing behavior
- [ ] Reconnection behavior
- [ ] Wired and wireless output selection

## Phase 4 - Wearable Device

- [ ] Battery system
- [ ] Enclosure
- [ ] Arm-band mounting
- [ ] Power optimization
- [ ] Removable playback module
- [ ] Replaceable control module
- [ ] Replaceable display module
- [ ] Modular component connections

## Future Enhancements

- SD card configuration file
- Configurable played-track policies
- Interchangeable speaker cradle
- Additional modular accessories

## Development Principles

- Failure-first development
- Hardware-independent core behavior
- Automated regression testing
- Clear separation of responsibilities
- Predictable default behavior
- Incremental implementation
- Repairable, replaceable and upgradeable components
