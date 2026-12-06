# ADR 0003 - Playback Component Ownership

## Status

Accepted

## Context

The PlaybackCoordinator originally received an externally constructed TrackNavigator. This allowed consumers to retain a reference to the navigator and change the selected track independently of the coordinator.

This could cause track selection, playback state and actual audio output to become inconsistent.

## Decision

The PlaybackCoordinator shall:

- Construct and privately own its TrackNavigator.
- Construct and privately own its PlaybackController.
- Receive its IAudioOutput implementation through constructor injection.
- Expose playback commands through its public interface.
- Expose playback state and selected track information through read-only properties.

The TrackNavigator shall retain an independent copy of the supplied track collection.

## Rationale

Centralizing playback coordination prevents consumers from bypassing the logic responsible for maintaining consistent playback behavior.

Retaining dependency injection for audio output allows the playback engine to remain independent of hardware and supports automated testing.

## Consequences

### Benefits

- Consistent track selection and playback state.
- Improved encapsulation.
- Hardware-independent playback logic.
- Tests can validate the coordinator through its public contract.

### Limitations

- Consumers cannot directly manipulate the coordinator's navigator or playback controller.
- Additional navigation capabilities must be exposed through the coordinator when required.

## Verification

- Automated playback coordinator tests.
- External playlist modification test.
- Regression testing of existing playback and navigation behavior.

Verified within the baseline of 75 passing automated tests on November 29, 2026.
