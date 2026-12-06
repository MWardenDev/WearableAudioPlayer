# ADR 0002 - Audio Output Abstraction

## Status

Accepted

## Context

The Wearable Audio Player is intended to support both wired
and Bluetooth audio playback.

The core playback engine must manage playback behavior
without depending on a particular audio device, hardware
platform or communication protocol.

Directly coupling playback logic to physical audio hardware
would complicate automated testing, hardware replacement
and future expansion.

## Decision

Audio output operations shall be abstracted through the
IAudioOutput interface.

The PlaybackCoordinator shall receive an IAudioOutput
implementation through constructor injection.

The playback engine shall determine when audio operations
occur without requiring knowledge of how those operations
are performed.

The audio output abstraction shall support:

- Starting playback of a selected track.
- Pausing playback.
- Resuming playback.
- Stopping playback.

Additional capabilities, including playback completion
notification, shall be introduced as requirements are
established.

Hardware-specific implementations shall be responsible
for translating these operations into the appropriate
commands for their respective audio devices.

Automated tests shall use FakeAudioOutput to verify
interactions between the playback coordinator and the
audio output abstraction.

## Rationale

Separating playback decisions from audio output
implementation allows each component to evolve
independently.

This separation supports:

- Hardware-independent playback logic.
- Automated verification of audio commands.
- Incremental hardware integration.
- Easier isolation of software and hardware failures.
- Alternative audio output implementations.
- Future hardware replacement and upgrades.

This approach also supports the project's modular
electronics philosophy by reducing dependencies between
application logic and physical components.

## Consequences

### Benefits

- Playback behavior can be tested without physical audio
  hardware.
- Audio output implementations can be replaced without
  modifying core playback logic.
- Hardware-specific complexity remains outside the
  playback engine.
- Audio commands can be verified independently of actual
  sound production.

### Limitations

- The audio output interface must evolve as additional
  playback requirements are identified.
- Hardware-specific failures must be communicated
  appropriately to the playback engine.
- Simulated audio output cannot validate actual sound
  quality, hardware timing or Bluetooth reliability.
- Physical hardware integration testing remains necessary.

## Verification

- Automated testing using FakeAudioOutput.
- Verification of Play, Pause, Resume and Stop commands.
- Verification of audio output behavior during manual
  track navigation.
- Verification that redundant playback commands do not
  restart audio.
- Future validation using physical audio hardware.

The existing audio output abstraction has been verified
within the baseline of 75 passing automated tests as of
November 29, 2026.
