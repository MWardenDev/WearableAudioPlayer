# ADR 0007 - Configuration Management

## Status

Accepted - Implementation Deferred

## Context

The Wearable Audio Player must provide predictable
behavior while allowing users to customize their
playback experience.

Different users may have different preferences regarding
shuffle, repeat and played-track accounting.

The player uses removable SD cards for music storage.
Storing playback preferences on the SD card provides
an opportunity to associate configuration settings
with individual music collections.

Configuration management must not introduce unnecessary
complexity or prevent normal operation when configuration
information is unavailable or invalid.

## Decision

The Wearable Audio Player shall support optional
configuration information stored on the SD card.

The player shall remain fully functional without a
configuration file by using established default settings.

### Default Configuration

The following default playback settings shall apply:

- ShuffleMode: Off
- Repeat: Off
- PlayedTrackPolicy: CompletedOrSkipped

These defaults shall provide a predictable linear
playthrough without requiring user configuration.

### Configuration Storage

The SD card shall serve as the initial storage location
for user-defined playback preferences.

This approach shall allow different SD cards to contain
different playback configurations.

JSON is the proposed configuration file format.

The proposed configuration filename is player.json,
located in the root directory of the SD card.

The final file format, filename and configuration
schema shall be established during implementation.

### Configuration Handling

- A missing configuration file shall not be treated
  as an error.
- Missing optional settings shall use their established
  default values.
- Invalid individual settings shall fall back to their
  established default values.
- An unreadable or malformed configuration file shall
  result in the use of default settings.
- Configuration problems shall generate appropriate
  diagnostic information.
- Configuration problems shall not prevent normal
  playback when the audio library remains accessible.

### Configuration Independence

Configuration loading and validation shall remain
separate from core playback logic.

Playback components shall receive validated settings
without requiring direct knowledge of:

- SD card storage.
- Configuration file locations.
- Configuration file formats.
- Configuration parsing.
- Configuration validation.

This separation shall allow playback preferences to
be supplied through alternative mechanisms in future
implementations.

### Configuration Extensibility

The configuration model should accommodate additional
settings as device capabilities are introduced.

Potential future configuration areas include:

- Display sleep and dimming behavior.
- Power management.
- Physical control preferences.
- Bluetooth connection preferences.
- Audio output preferences.
- Advanced shuffle behavior.

Individual configuration settings shall not introduce
dependencies between otherwise independent features.

For example, selecting EveryCycle shuffle shall not
automatically enable repeat.

## Rationale

Storing configuration information on the SD card
allows playback preferences to remain associated
with a particular music collection.

Providing sensible defaults ensures that users can
operate the player without understanding or modifying
configuration files.

Separating configuration management from playback
logic reduces coupling and allows configuration
capabilities to evolve independently.

Graceful handling of invalid configuration improves
device reliability and prevents minor configuration
errors from making the player unusable.

Deferring configuration file implementation allows
the initial playback engine to be completed without
introducing unnecessary development complexity.

## Consequences

### Benefits

- Predictable behavior without configuration.
- Customizable playback preferences.
- Portable playback configuration.
- Independent configuration for different SD cards.
- Reduced coupling between storage and playback logic.
- Graceful recovery from configuration errors.
- Support for future device capabilities.

### Limitations

- Different SD cards may produce different player
  behavior.
- Configuration loading and validation require
  additional implementation and testing.
- Configuration schema changes may require backward
  compatibility considerations.
- Diagnostic information must be accessible without
  unnecessarily interrupting the user.
- Future device-specific settings may require storage
  independent of the SD card.

## Implementation Status

### Implemented

- ShuffleMode enumeration.
- Default linear navigation behavior.
- Constructor-based shuffle configuration.

### Pending for Version 1.0

- Repeat configuration within the playback engine.
- Default CompletedOrSkipped accounting behavior.
- Hardware-independent playback settings.

### Deferred Enhancements

- SD card configuration file loading.
- Configuration parsing and validation.
- Configuration diagnostic reporting.
- Configurable played-track policies.
- Configuration schema versioning.
- User interfaces for modifying configuration.
- Persistent device-specific settings.

## Verification

Configuration-independent playback behavior is included
within the baseline of 75 passing automated tests
as of November 29, 2026.

Future configuration implementation shall include
automated tests verifying:

- Default behavior without a configuration file.
- Successful loading of valid configuration.
- Default values for missing optional settings.
- Default values for invalid individual settings.
- Graceful handling of malformed configuration files.
- Graceful handling of unreadable configuration files.
- Appropriate diagnostic reporting.
- Independence of shuffle and repeat settings.
- Continued playback despite configuration errors.
- Independence of playback logic from configuration
  storage and file formats.
