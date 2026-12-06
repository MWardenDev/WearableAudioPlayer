# ADR 0001 - Desktop-First Development

## Status

Accepted

## Context

The Wearable Audio Player is intended to operate as an embedded hardware device using an ESP32 microcontroller.

Developing application behavior directly on embedded hardware introduces additional complexity when diagnosing failures. Software defects, hardware limitations, wiring problems and communication failures can produce similar symptoms.

A development approach is needed that allows application behavior to be established and validated independently of the target hardware.

## Decision

The project shall follow a desktop-first development approach using C# and .NET 10.

The desktop implementation shall:

- Establish expected application behavior.
- Separate core business logic from hardware-specific implementations.
- Use interfaces to represent hardware-dependent operations.
- Use xUnit for automated testing.
- Apply failure-first development principles.
- Serve as a behavioral reference for the embedded implementation.

Hardware-specific functionality shall be introduced incrementally after the corresponding application behavior has been established.

## Rationale

Developing and testing application behavior in a desktop environment provides:

- Faster development and verification cycles.
- Easier debugging and failure isolation.
- Automated regression testing.
- Earlier identification of design problems.
- Reduced dependency on hardware availability.
- Clearer separation between application behavior and hardware operation.

This approach allows development to continue even when hardware components are unavailable or not fully operational.

## Consequences

### Benefits

- Core functionality can be validated independently of hardware.
- Expected behavior is established before embedded implementation.
- Software and hardware failures can be investigated separately.
- Automated tests provide executable documentation of application requirements.

### Limitations

- Some application logic may require reimplementation in a language supported by the embedded platform.
- Desktop tests cannot validate hardware timing, memory constraints, power consumption or electrical behavior.
- Hardware-specific testing remains necessary.
- The desktop and embedded implementations must remain behaviorally consistent.

## Verification

- Successful execution of automated unit tests.
- Independent testing of core application components.
- Use of simulated hardware implementations.
- Future validation of embedded behavior against established desktop requirements.

The desktop-first approach has produced a baseline of 75 passing automated tests as of November 29, 2026.
