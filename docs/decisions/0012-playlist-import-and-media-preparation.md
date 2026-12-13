# ADR 0012 — Playlist Import and Media Preparation

## Status

Accepted — 2026-12-12

## Context

Version 1.0 requires the desktop utility to prepare audio files and playlist information for consumption by the physical audio player.

The player is intended primarily as a playback device with limited physical controls. Music organization and playlist management will be performed on a desktop computer.

Existing third-party applications provide playlist creation functionality. Implementing a dedicated playlist editor is not necessary to satisfy the Version 1.0 requirements.

The target hardware has limited computational and memory resources compared with the desktop computer. Media preparation should therefore perform computationally expensive operations on the desktop wherever practical.

## Decision

### Source of truth

The desktop music collection and its associated playlists are the authoritative sources of media.

The SD card is a prepared deployment medium and is not the source of truth.

A prepared media set must be reproducible from the original music files and source playlist.

The preparation process must not modify the original music files or source playlist.

### Playlist import

Version 1.0 will support M3U and M3U8 playlists containing references to local MP3 files.

The import process will:

- Preserve the source playlist order.
- Resolve absolute and relative file paths.
- Handle standard playlist comments and extended metadata directives.
- Validate referenced audio files.
- Report unsupported or invalid references.
- Reject duplicate references to the same resolved source file.

Duplicate handling will not silently alter the source playlist.

Configurable duplicate handling and support for repeated playlist entries are deferred.

### Track identity

Track identifiers will be unsigned 32-bit integers assigned sequentially during media preparation, starting at 1.

Identifiers must be unique within a prepared media set.

Identifiers are not guaranteed to remain stable between exports.

Rebuilding a media set requires regenerating its associated playlist and any dependent indexes.

The physical player will not assign or modify track identifiers.

### Physical media organization

Audio files will retain their original MP3 content but will be stored using calculated filenames and directory locations.

Track identifiers will be represented as eight-character hexadecimal filenames.

Files will be grouped into directories using integer division of the track identifier by 1,000.

Directory identifiers will be represented as seven-character hexadecimal names.

For example:

`music/0000000/00000001.mp3`

`music/0000001/000003E8.mp3`

The player must be able to calculate the location of an audio file directly from its track identifier without requiring a separate file location index.

The directory grouping size is provisional and subject to hardware performance validation.

### Native playlist format

The prepared playlist will use a versioned binary format containing fixed-width track identifiers in playback order.

Multi-byte numeric values will use little-endian byte ordering.

The format must support direct access to an individual playlist entry without requiring the entire playlist to be loaded into memory.

The detailed binary layout will be documented as part of the media contract.

A separate library index is not required for Version 1.0.

### Media metadata

The initial hardware implementation will evaluate reading metadata directly from MP3 files.

The decision to introduce a separate metadata index is deferred until hardware testing establishes whether one is necessary.

### Media preparation and validation

Media preparation will be divided into planning and execution.

Planning must not modify the destination media.

Before execution, the preparation utility must validate:

- Source playlist references.
- Supported audio formats.
- Duplicate source references.
- Non-empty playlist contents.
- Available destination capacity.
- Destination file conflicts.

Execution will:

1. Establish a destination state that cannot be mistaken for a successfully prepared media set.
2. Copy the required audio files.
3. Verify the existence and expected sizes of the copied files.
4. Generate and validate the native playlist.
5. Publish the completed playlist only after successful media preparation.

An existing prepared playlist must be invalidated before modifying its associated audio files.

The utility must not silently overwrite or delete existing destination content.

Failed or interrupted preparation must be reported accurately and must not intentionally publish an incomplete media set as valid.

Version 1.0 does not guarantee transactional recovery from filesystem corruption or unexpected power loss.

### Player responsibilities

During normal Version 1.0 operation, the player will consume prepared media without modifying it.

The player will not:

- Interpret third-party playlist formats.
- Organize the music library.
- Discover and incorporate manually added audio files.
- Maintain persistent track identities across media exports.

## Consequences

### Positive

- Reduced firmware complexity.
- Predictable audio file locations.
- Reduced indexing and parsing requirements on the player.
- Reproducible prepared media.
- Independence from third-party playlist management applications.
- Ability to introduce additional import formats without changing the native playback contract.

### Trade-offs

- Prepared SD cards use a player-specific organization.
- Original audio filenames and directory structures are not preserved on the card.
- Binary playlists require an inspection utility or documented format interpretation.
- Rebuilding media may change track identifiers.
- Duplicate playlist entries are not supported in Version 1.0.

## Deferred decisions and validation

The following items will be evaluated during subsequent development or hardware integration:

- MP3 metadata extraction performance and reliability.
- Directory grouping performance.
- Large playlist memory requirements.
- SD card filesystem access performance.
- Persistent track identities.
- Incremental synchronization.
- Configurable duplicate handling.
- Multiple selectable playlists.
- Additional playlist import formats.
- Graphical playlist management.

## Phase Zero outcome

Proceed with implementation.

Sufficient architectural decisions have been made to begin playlist import and media preparation development.

Remaining hardware-specific uncertainties do not prevent meaningful software development and will be addressed when the appropriate hardware is available.

## Related decisions

- ADR 0011 — Version 1.0 Scope and Development Boundaries.
