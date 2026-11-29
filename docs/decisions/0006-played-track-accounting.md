# ADR 0006 - Played-Track Accounting

## Status

Accepted - Partially Implemented

## Context

The Wearable Audio Player must maintain information about
which tracks have been played during a playback cycle.

Users may have different expectations regarding what
constitutes a played track, particularly when a track is
skipped before playback has completed.

Track selection alone does not indicate that a track
has been played.

A consistent accounting policy is needed to support
future smart shuffle functionality without interfering
with normal playback and navigation behavior.

## Decision

Played-track accounting shall remain independent of
track selection, shuffle mode and repeat configuration.

Three played-track policies have been identified for
future configuration.

### CompletedOnly

A track shall be considered played only when playback
completes naturally.

### Started

A track shall be considered played when playback
successfully begins, regardless of whether playback
subsequently completes.

### CompletedOrSkipped

A track shall be considered played when:

- Playback completes naturally.
- The user deliberately navigates away from a track
  that has begun playback.
- The user deliberately navigates away from a valid
  paused playback session.

### Default Policy

CompletedOrSkipped shall be the default played-track
accounting policy.

The initial implementation shall support this policy.
Alternative policies may be introduced through future
configuration capabilities.

### Navigation Without Playback

Tracks selected through manual navigation shall not
automatically be considered played.

Navigation while stopped shall not mark tracks as played.

Navigation while paused shall only mark a track as
played if the selected track represents a valid
paused playback session.

For example:

1. Playback begins on track A.
2. Playback is paused.
3. Next is pressed, selecting track B.
4. Next is pressed again, selecting track C.

Under the CompletedOrSkipped policy, only track A
shall be marked as played.

Track B was selected but never played.

### Additional Accounting Rules

- Pause shall not independently mark a track as played.
- Resume shall not independently mark a track as played.
- Stop shall not independently mark a track as played.
- Repeated accounting of the same track shall not
  increase the number of unique played tracks.
- Navigation that does not change the selected track
  shall not be treated as a deliberate skip.
- Obsolete playback completion notifications shall
  not affect played-track accounting.

### Playback Cycle Management

Played-track accounting shall provide information
needed to determine whether all tracks have been
played or deliberately dismissed during a cycle.

Played-track cycle completion and reaching the end
of the current navigation order shall remain separate
concepts.

Basic linear and shuffled playback shall not depend
on advanced played-track accounting to determine
when repeat behavior occurs.

The resetting and use of played-track history for
advanced shuffle cycles shall be established during
the implementation of EveryCycle shuffle behavior.

## Rationale

Different users have different expectations regarding
skipped and partially played tracks.

The CompletedOrSkipped policy provides a reasonable
default because deliberately skipping a track generally
indicates that the user does not wish to hear that
track again during the current shuffle cycle.

Separating track selection from played-track accounting
prevents ordinary playlist browsing from incorrectly
affecting playback history.

Supporting configurable policies in the future allows
users to select their preferred behavior without
requiring changes to the underlying navigation model.

## Consequences

### Benefits

- Predictable default accounting behavior.
- Accurate distinction between selected and played tracks.
- Protection against incorrectly recording browsed tracks.
- Support for future configurable playback preferences.
- Foundation for advanced shuffle functionality.
- Independence from shuffle and repeat configuration.

### Limitations

- The playback coordinator must distinguish between
  selected tracks and actual playback sessions.
- Paused navigation requires additional consideration
  when determining whether a track was deliberately
  skipped.
- Natural playback completion requires a reliable
  notification mechanism.
- Advanced shuffle requires additional cycle management.
- Alternative accounting policies require future
  implementation and testing.

## Implementation Status

### Implemented

- Storage of unique played-track identifiers.
- Marking the currently selected track as played.
- Querying whether a track has been played.
- Counting unique played tracks.
- Detecting played-track cycle completion.

### Pending

- Integration of played-track accounting with the
  playback coordinator.
- Accounting for natural track completion.
- Accounting for deliberate track skipping.
- Accounting for valid paused playback sessions.
- Protection against obsolete completion notifications.

### Deferred Enhancements

- Configurable played-track policies.
- Loading played-track preferences from an SD card
  configuration file.
- Advanced shuffle cycle management.
- Resetting played-track history between advanced
  shuffle cycles.

## Verification

Existing played-track tracking capabilities are included
within the baseline of 75 passing automated tests as of
November 29, 2026.

Additional automated tests shall verify:

- Natural completion marks a track as played.
- Deliberate skipping marks a playing track as played.
- Skipping a valid paused track marks it as played.
- Navigation while stopped does not mark tracks as played.
- Browsing unplayed tracks while paused does not mark
  those tracks as played.
- Pause and Stop do not independently mark tracks
  as played.
- Unchanged navigation does not mark tracks as played.
- Duplicate accounting does not inflate played-track
  counts.
- Obsolete completion notifications do not modify
  played-track history.

Alternative accounting policies and advanced shuffle
cycle behavior shall receive automated test coverage
when implemented.
