# ADR 0005 - Shuffle and Repeat Independence

## Status

Accepted - Partially Implemented

## Context

The Wearable Audio Player must support different playback
orders and behaviors when reaching the end of a playlist.

Shuffle determines the order in which tracks are played.
Repeat determines whether another playback cycle begins
when the current cycle ends.

Combining these responsibilities would introduce unnecessary
dependencies and potentially unexpected playback behavior.

## Decision

Shuffle and repeat shall be independent playback settings.

Changing either setting shall not automatically change
the value of the other.

### Shuffle Modes

Off:
- Tracks shall be played in their original playlist order.

Once:
- Tracks shall be shuffled at the beginning of playback.
- Subsequent playback cycles shall retain the same
  shuffled order.

EveryCycle:
- Tracks shall be shuffled for the initial playback cycle.
- A new shuffle shall occur when another automatic
  playback cycle begins.
- This mode shall not automatically enable repeat.

### Repeat Behavior

Off:
- Playback shall stop when the current playback order
  has been completed.

On:
- Playback shall begin another cycle when the current
  playback order has been completed.
- The shuffle setting shall determine the playback
  order of the new cycle.

### Default Settings

The default playback configuration shall be:

- Shuffle: Off
- Repeat: Off

These defaults shall provide a predictable linear
playthrough consistent with traditional audio players.

### Playlist Size

Shuffle and repeat behavior shall remain consistent
regardless of the number of tracks in a playlist.

A single-track playlist shall follow the same repeat
rules as a multiple-track playlist.

An empty playlist shall not initiate playback regardless
of shuffle or repeat settings.

### Manual Navigation

Manual Next and Previous operations shall continue to
wrap around playlist boundaries independently of repeat
configuration.

Manual navigation shall not, by itself, trigger a new
shuffle cycle.

## Rationale

Shuffle and repeat address separate user preferences.

Maintaining their independence allows all combinations
of playback order and repetition to remain valid without
introducing special-case configuration rules.

This separation also allows advanced shuffle behavior
to be implemented without modifying basic repeat
functionality.

Predictable defaults reduce unexpected behavior and
provide an experience familiar to users of traditional
audio playback devices.

## Consequences

### Benefits

- Predictable default playback behavior.
- Independent configuration of shuffle and repeat.
- Consistent behavior across different playlist sizes.
- Reduced conditional complexity.
- Simplified automated testing.
- Incremental implementation of advanced shuffle behavior.

### Limitations

- The playback engine must distinguish manual navigation
  from natural track completion.
- The end of the playback order must be detectable.
- Advanced shuffle behavior requires additional
  playback cycle management.
- Repeat and shuffle combinations must be independently
  verified.

## Implementation Status

### Implemented

- ShuffleMode enumeration.
- Linear playlist navigation.
- Initial playlist shuffling.
- Manual navigation wrapping.
- End-of-playlist detection.

### Pending for Version 1.0

- Natural track completion.
- Automatic track advancement.
- Repeat configuration.
- Repeat of the existing playback order.
- Stopping at the end of the playback order.

### Deferred Enhancements

- EveryCycle shuffle behavior.
- Advanced played-track accounting for smart shuffle.
- Loading playback preferences from an SD card
  configuration file.

## Verification

Existing navigation and initial shuffle behavior have
been verified within the baseline of 75 passing
automated tests as of November 29, 2026.

Additional automated tests shall verify:

- Linear playback with repeat disabled.
- Linear playback with repeat enabled.
- Shuffled playback with repeat disabled.
- Shuffled playback with repeat enabled.
- Single-track playlist behavior.
- Empty playlist behavior.
- Independence of shuffle and repeat settings.
- Manual navigation independently of repeat settings.

Advanced shuffle cycle behavior shall receive automated
test coverage when implemented.
