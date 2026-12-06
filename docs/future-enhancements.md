# Future Enhancements

These ideas are preserved for evaluation after the Version 1.0 software baseline and breadboard prototype. Listing an idea does not commit it to implementation or assign a release version.

| Idea | Purpose and anticipated behavior | Considerations and dependencies |
|---|---|---|
| Playback persistence | Restore playlist order and position across power cycles; early enhancement candidate | Durable checkpoints, abrupt power loss, changed SD contents, write wear, session recovery |
| Resume-marker playback | Replay a selected earlier track, then resume the original progression | Independent navigation and progression markers; define forward skips and repeat interaction |
| Deferred skipped tracks | Revisit skipped tracks at the end of a cycle | Track identity, completion rules, repeated skips, cycle termination, stable navigation history |
| Played-track accounting | Track completion or other explicitly defined listening events | Define played versus skipped; avoid stale events and duplicate accounting |
| Weighted shuffle | Favor favorites, infrequently played or long-unheard tracks | Persistent history, weighting and predictability |
| Artist/album/genre balancing | Increase variety in randomized playback | Metadata quality, conflicting constraints, feasible fallback |
| Desktop GUI | Provide a polished and accessible library preparation experience | Reuse CLI/core functionality; avoid duplicating business logic |
| Multiple selectable playlists | Allow selection among prepared collections | Device menu, controls, display, playlist storage format |
| SD configuration file and listening profiles | Configure advanced playback and device preferences | Versioned schema, validation, defaults and recovery |
| Customizable controls | Adapt button behavior to user preferences | Discoverability, locking, accidental actions |
| Interchangeable speaker cradle | Move playback module from arm mount to speaker dock | Mechanical and electrical interfaces, independent cradle controls |
| Replaceable display and control modules | Improve repairability and upgradeability | Connector design, fasteners, mechanical fit and compatibility |
| Replaceable connector daughterboard | Repair worn connections without replacing the core | Contact durability, alignment and service access |
| Removable earbud case holders | Carry an earbud charging case on the player or sleeve | Different case geometries, retention, weight and access |
| Powered accessory connection | Charge compatible removable accessories from the main battery | Power budget, protection, charging compatibility, safe connection and disconnection |
| Community-designed accessories | Allow downloadable 3D-printable holders and potential licensed production | Published interface dimensions, licensing, attribution, quality and creator compensation |

## Design notes

Ordering, replay, skip, repeat and persistence policies are distinct concerns. Advanced playback behaviors need not depend on shuffle being enabled. Do not introduce abstractions or tracking infrastructure solely for deferred features until a concrete requirement justifies them.

Prototype experience should determine the priority of future work.
