# ADR 0008 - Physical Control Behavior

## Status

Accepted - Implementation Pending

## Context

The Wearable Audio Player is intended to be worn on
the upper arm and operated without requiring the user
to look at the device.

Physical controls may be unintentionally activated
through normal movement, contact with clothing or
contact with surrounding objects.

The display also represents a source of unnecessary
power consumption when the user is not interacting
with the device.

Control behavior must balance accessibility, ease of
operation, accidental activation prevention and
battery conservation.

## Decision

The Wearable Audio Player shall use tactile physical
controls as its primary means of playback interaction.

Normal playback operations shall not require the user
to view the display.

### Physical Control Layout

- Controls shall be distinguishable through touch.
- Controls shall be positioned to support convenient
  operation while the device is worn.
- The wearable control strip shall be oriented
  vertically along the arm.
- The control strip shall be removable and replaceable
  independently of the wearable sleeve.
- Final button placement and spacing shall be established
  through physical prototype testing.

### Button Activation

A button press followed by its release shall constitute
a complete control action.

Pressing a button shall not, by itself, execute the
associated playback command.

A continuously held button shall not repeatedly execute
its associated command unless an explicit repeat behavior
has been established for that control.

Button debouncing shall prevent a single physical
interaction from generating multiple control actions.

### Control Locking

The device shall provide a physical control lock.

When controls are locked:

- Playback commands shall not be executed.
- Existing playback shall continue normally.
- Button interactions may wake the display.
- A lock indicator shall be displayed to communicate
  that controls are locked.
- Unlocking the controls shall not execute a previously
  attempted playback command.

The control lock shall remain independent of the
current playback state.

### Display Power Management

The display shall support the following operating states:

- Active
- Dimmed
- Sleeping

The display shall automatically reduce its power
consumption after a period of user inactivity.

Display power management shall not interrupt or
otherwise modify audio playback.

Inactivity thresholds shall be established during
implementation and may become configurable in a
future release.

### Display Wake Behavior

When the display is sleeping:

- The first button interaction shall wake the display.
- The interaction used to wake the display shall not
  execute an associated playback command.
- A subsequent deliberate button interaction may
  execute its associated command if controls are
  unlocked.

The release of the button used to wake the display
shall not execute a playback command.

When controls are locked, waking the display shall
provide visual feedback without executing playback
commands.

### Separation of Responsibilities

Physical control handling shall remain separate from
core playback behavior.

The control handling component shall determine whether
a physical interaction represents a valid command.

Valid playback commands shall be submitted to the
PlaybackCoordinator.

Physical controls shall not directly manipulate the
TrackNavigator, PlaybackController or audio output
implementation.

Display management shall remain independent of core
playback state management.

## Rationale

Tactile controls allow the user to operate the player
without requiring continuous visual attention.

Press-and-release activation reduces the likelihood
of unintended or repeated playback commands.

A physical control lock provides explicit protection
against accidental activation.

Separating display wake behavior from command execution
prevents the user from unintentionally changing playback
when attempting to view the current track.

Automatic display power management reduces unnecessary
battery consumption.

Separating physical controls from playback logic allows
alternative control implementations to use the same
underlying playback engine.

This separation also supports future accessories,
including a speaker cradle with its own controls.

## Consequences

### Benefits

- Eyes-free playback operation.
- Reduced accidental command execution.
- Predictable control behavior.
- Improved battery conservation.
- Independent display and playback management.
- Support for alternative physical control modules.
- Hardware-independent testing of control behavior.

### Limitations

- Waking a sleeping display requires an additional
  interaction before executing a playback command.
- Button press and release states must be tracked.
- Button debouncing requires implementation.
- Display inactivity requires timing management.
- Physical control ergonomics require prototype testing.
- Alternative control modules must follow the established
  command behavior.

## Implementation Status

### Existing Foundations

- Centralized playback command handling through
  PlaybackCoordinator.
- Read-only playback state and selected track information.
- Hardware-independent playback logic.

### Pending

- Physical control abstraction.
- Button press and release tracking.
- Button debouncing.
- Control lock state management.
- Display state management.
- Display inactivity timing.
- Display wake behavior.
- Lock indicator feedback.
- Integration with PlaybackCoordinator.
- Physical control module integration.

### Deferred Enhancements

- Configurable display inactivity thresholds.
- Configurable control assignments.
- Alternative control modules.
- Speaker cradle control integration.

## Verification

Automated tests shall verify:

- A button press alone does not execute a command.
- A valid press-and-release interaction executes one
  command.
- A held button does not generate unintended commands.
- Locked controls do not execute playback commands.
- Locking controls does not interrupt playback.
- Unlocking controls does not execute a pending command.
- The first interaction wakes a sleeping display.
- Waking the display does not execute a playback command.
- Releasing the wake button does not execute a command.
- A subsequent interaction executes the expected command
  when controls are unlocked.
- Locked controls can wake the display without modifying
  playback.
- Display inactivity does not interrupt playback.

Physical prototype testing shall additionally verify:

- Button accessibility.
- Tactile differentiation.
- Comfortable control placement.
- Resistance to accidental activation.
- Reliable operation while the device is worn.
- Display power consumption.

Core playback foundations have been verified within
the baseline of 75 passing automated tests as of
November 29, 2026.
