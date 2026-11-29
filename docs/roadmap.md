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
- [ ] Natural track completion
- [ ] Automatic track advancement
- [ ] Repeat behavior
- [ ] Played-track accounting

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
- Smart shuffle with reshuffling between playback cycles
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
