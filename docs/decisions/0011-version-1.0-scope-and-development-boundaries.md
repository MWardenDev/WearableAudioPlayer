# ADR 0011: Version 1.0 Scope and Development Boundaries

- Status: Accepted
- Date: 2026-12-06

## Context

The project has a working desktop playback foundation and 92 passing tests at the last verified baseline. Discussions about played-track accounting and smart shuffle exposed multiple possible behaviors, many of which are unnecessary for an initial working player. Without explicit completion criteria, technical progress does not guarantee progression toward hardware.

## Decision

Establish an explicit Version 1.0 software scope and exit criteria, followed by breadboard hardware integration and prototype evaluation. Use a CLI and one logical library playlist. Include linear playback, initial shuffle, reshuffle on natural repeated playlist completion, and repeat modes. Defer playback persistence, played-track accounting, advanced replay/skip policies, GUI and multiple playlists.

Manual navigation must not trigger reshuffling. EveryCycle reshuffling requires natural completion of the final track with playlist repeat enabled. Reliability and safety work remain within scope.

Record future ideas independently of committed deliverables. Any scope revision must be explicit and reflected in the scope, roadmap and status documentation as appropriate.

This decision supersedes the Version 1.0 implementation expectations established in ADR 0006. Played-track accounting remains a valid future enhancement, but its implementation is no longer required before hardware integration.

## Alternatives considered

- Implement advanced shuffle and accounting before hardware: rejected for the initial milestone because it increases complexity without being required for basic playback.
- Continue feature development without a fixed milestone: rejected because completion becomes difficult to assess.
- Begin hardware immediately: not selected because essential playback behavior and known reliability gaps remain unresolved.

## Consequences

- The software milestone has measurable completion criteria.
- Played-track accounting is no longer the next development task.
- Advanced behavior remains available for future development without requiring premature implementation.
- Hardware-specific development remains necessary after the desktop milestone.
- Prototype observations inform the decision to add features or proceed to an enclosure.

## References

- [Version 1.0 Scope](../version-1.0-scope.md)
- [Future Enhancements](../future-enhancements.md)
- [ADR 0010](0010-playback-session-identity-and-natural-completion.md)
- [ADR 0006](0006-played-track-accounting.md)
