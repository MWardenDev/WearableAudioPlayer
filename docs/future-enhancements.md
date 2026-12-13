# Future Enhancements

These ideas are preserved for evaluation after the Version 1.0 software baseline and breadboard prototype. Listing an idea does not commit it to implementation or assign a release version.

| Idea | Purpose and anticipated behavior | Considerations and dependencies |
|---|---|---|
| Playback persistence | Restore playlist order and position across power cycles; early enhancement candidate | Durable checkpoints, abrupt power loss, changed SD contents, write wear, session recovery |
| Resume-marker playback | Replay a selected earlier track, then resume the original progression | Independent navigation and progression markers; define forward skips and repeat interaction |
| Deferred skipped tracks | Revisit skipped tracks at the end of a cycle | Track identity, completion rules, repeated skips, cycle termination, stable navigation history |
| Played-track accounting | Track completion or other explicitly defined listening events | Define played versus skipped; avoid stale events and duplicate accounting |
| Independent random shuffle | Select tracks randomly with the possibility of repeated selections before all tracks have played | Define repeat interaction, immediate repetition policy and distinction from cycle-based and smart shuffle |
| Weighted shuffle | Favor favorites, infrequently played or long-unheard tracks | Persistent history, weighting and predictability |
| Artist/album/genre balancing | Increase variety in randomized playback | Metadata quality, conflicting constraints, feasible fallback |
| Desktop GUI | Provide a polished and accessible library preparation experience | Reuse CLI/core functionality; avoid duplicating business logic |
| Multiple selectable playlists | Allow selection among prepared collections | Device menu, controls, display, playlist storage format |
| Additional playlist import formats | Import playlists from formats beyond M3U and M3U8 | Format specifications, path resolution and compatibility testing |
| Desktop playlist editor | Create, modify and organize playlists without requiring third-party applications | Reuse existing media preparation functionality |
| Configurable duplicate handling | Allow users to select how repeated source track references are handled | Distinguish track identity from playlist entry identity; define shuffle and repeat behavior |
| Persistent track identities | Preserve track identity across media exports | Identity generation, source file changes, playback persistence and listening history |
| Incremental media synchronization | Update prepared media without rebuilding the entire collection | Change detection, consistent indexes, safe deletion, recovery and persistent identities |
| Prepared metadata index | Provide efficient access to song title, artist, album and other metadata if required | Dependent on direct MP3 metadata extraction testing during hardware integration |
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

Track identity and playlist entry identity may become separate concepts when repeated playlist entries or multiple playlists are introduced. Version 1.0 intentionally avoids this additional complexity.

Media preparation optimizations should be driven by demonstrated requirements and measured hardware limitations. Do not introduce persistent identities, metadata indexes or incremental synchronization solely in anticipation of future functionality.

Prototype experience should determine the priority of future work.
