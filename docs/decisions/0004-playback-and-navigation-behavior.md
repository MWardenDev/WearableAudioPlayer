# ADR 0004 - Playback and Navigation Behavior

## Status

Accepted - Partially Implemented

## Context

The Wearable Audio Player must provide predictable playback
and track navigation behavior regardless of the audio
output implementation or user interface.

Track selection and playback are separate operations.
Changing the selected track does not necessarily indicate
that the user intends to begin playback.

The player must also distinguish between manual navigation
and natural track completion.

## Decision

The playback engine shall support three playback states:

- Stopped
- Playing
- Paused

### Play Behavior

- Play while stopped shall start the selected track.
- Play while playing shall not restart playback.
- Play while paused shall resume playback if the original
  playback session remains valid.
- Play after navigating away from a paused track shall
  start the currently selected track from the beginning.
- Play with an empty playlist shall leave the player
  stopped without issuing an audio output command.

### Pause Behavior

- Pause while playing shall pause the current playback
  session.
- Pause while stopped or already paused shall have no
  effect.

### Stop Behavior

- Stop shall terminate the current playback session.
- Stop shall invalidate the ability to resume playback.
- Stop shall preserve the selected track.
- Stop while already stopped shall have no effect.

### Manual Navigation

- Next and Previous shall change the selected track when
  another track is available.
- Navigation while stopped shall not initiate playback.
- Navigation while paused shall not initiate playback.
- Navigation while playing shall start playback of the
  newly selected track.
- Changing tracks while paused shall invalidate the
  previous playback session.
- Returning to a previously paused track through manual
  navigation shall not restore the invalidated session.
- Manual navigation shall wrap around playlist boundaries.
- Navigation within an empty or single-track playlist
  shall not cause unnecessary audio output commands.

### Natural Track Completion

- Natural track completion shall be handled separately
  from manual navigation.
- Playback shall automatically advance when another track
  remains in the current playback order.
- At the end of the playback order, repeat configuration
  shall determine whether playback stops or begins
  another cycle.
- Completion notifications received while stopped shall
  be ignored.
- Completion notifications belonging to obsolete playback
  sessions shall be ignored.

## Rationale

Separating track selection from playback allows users
to browse their music without unintentionally starting
audio playback.

Preserving playback state during navigation provides
consistent and predictable behavior.

Distinguishing manual navigation from natural completion
allows users to browse the entire playlist without
interfering with automatic playback and repeat settings.

Ignoring redundant commands and obsolete notifications
reduces unintended playback changes.

## Consequences

### Benefits

- Predictable playback behavior.
- Track browsing without unwanted audio playback.
- Consistent behavior across different user interfaces.
- Protection against unintended playback restarts.
- Independent implementation of repeat and shuffle.
- Clearly defined behavior for automated testing.

### Limitations

- The playback coordinator must maintain sufficient
  information to determine whether a paused session
  remains valid.
- Natural completion requires a notification mechanism
  from the audio output implementation.
- Obsolete playback notifications must be identifiable.
- Selected track and active audio session may represent
  different tracks during paused navigation.

## Implementation Status

### Implemented

- Playback state management.
- Play, Pause, Resume and Stop behavior.
- Manual Next and Previous navigation.
- Playlist boundary wrapping.
- Resume invalidation.
- Empty playlist handling.
- Redundant playback command protection.
- End-of-playlist detection.

### Pending

- Natural track completion notifications.
- Automatic track advancement.
- Playback session identification.
- End-of-playlist repeat handling.
- Obsolete completion notification protection.

## Verification

Implemented behavior is covered by automated unit tests
within the baseline of 75 passing tests as of
November 29, 2026.

Pending behavior shall receive automated test coverage
during implementation.
