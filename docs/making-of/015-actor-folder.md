# 015: A home for characters

- **Date:** 2026-11-30
- **Status:** Done
- **Area:** content

## The goal

Give characters a place in [`AppData/`](../../src/AppData/README.md) before the first one is defined.

## What we did

Added `src/AppData/Actor/` for heroes, villains, mobs and every other character. It holds only a placeholder file so git keeps the folder.

## Decisions and trade-offs

- **No character data yet.** What a character's file contains is still to be designed. The [character lore](../lore/characters.md) is a likely starting point.

## Pictures and attachments

None.

## Verification

The solution built on Windows with zero warnings or errors. The game does not read the folder yet.

## What's next

Decide what describes a character, then add the first one.
