# HunterOfSecrets - Claude Code Guide

## Project Overview
**HunterOfSecrets** is a Unity game developed for Game Off 2024. It's a strategic exploration game where players navigate through locations, collect secrets, manage resources, and upgrade their abilities through an item and skill system.

## Tech Stack
- **Engine**: Unity (Universal Render Pipeline)
- **Language**: C#
- **Input System**: Unity's New Input System
- **UI**: TextMesh Pro

## Project Structure

### Core Directories
```
Assets/
├── Audio/                 # Audio assets and controllers
├── Font/                  # Font assets
├── Prefabs/               # Unity prefabs
├── Resources/             # Runtime-loaded resources
├── Scenes/                # Unity scenes
├── Scripts/               # All C# scripts
│   ├── Audio/            # Audio management
│   ├── Main/             # Core game logic
│   └── UI/               # User interface components
├── Settings/              # Project settings
├── Sprites/               # 2D graphics assets
└── TextMesh Pro/          # TMP settings and assets
```

## Core Game Systems

### Main Systems (Assets/Scripts/Main/)

#### GameManager.cs
- Singleton pattern managing overall game state
- Handles location navigation and round system
- Manages time-based gameplay with countdown timer
- Controls shop instance and menu flow
- Implements path traversal for location navigation
- Key properties:
  - `timeRemaining`: Tracks round time
  - `isRoundActive`: Round state flag
  - `isReturning`: Player return state
  - `fullPath`: Complete traversed path
  - `secretsPerLocation`: Collectible secrets per location

#### Player.cs
- Singleton pattern for player state management
- Manages:
  - Coins (currency)
  - Level progression
  - Backpack inventory system
  - Storage system (separate from backpack)
  - Player skills collection
  - Status effects (10 slots)
- Event-driven coin updates via `OnCoinsChanged`
- Skill activation system for different triggers

#### Item.cs
- Item system with skills and effects
- Properties tracked: name, description, cost, tier, sprite
- Skill-based functionality system

#### PlayerSkill.cs
- Character skill/ability system
- Integrates with item effects

#### Location.cs & LocationEvent.cs
- Location-based gameplay mechanics
- Event system for location interactions

#### Backpack.cs & Storage.cs
- Inventory management systems
- Separate storage for active items and warehouse

#### Shop.cs
- In-game shop functionality
- Item purchasing system

#### Tile.cs & TileManager.cs
- Tile-based navigation system
- Path management

#### GameProgress.cs
- Save/load and progression tracking

### UI Systems (Assets/Scripts/UI/)

#### MenuController.cs
- Main menu and game flow control

#### BaseStorageUI.cs
- Base class for inventory UI

#### GameBackpackUI.cs
- Active backpack interface

#### LocationUI.cs
- Location-specific UI elements

#### CoinsUI.cs
- Currency display

#### ConfirmationUI.cs
- Confirmation dialog system

#### EscapeButton.cs
- Back/exit functionality

### Audio System (Assets/Scripts/Audio/)

#### AudioController.cs
- Centralized audio management

## Game Flow

1. **Round Start**: Player begins with time limit
2. **Location Navigation**: Move through connected locations
3. **Secret Collection**: Gather secrets at each location (configurable per location)
4. **Resource Management**: Manage backpack space and items
5. **Shop Phase**: Purchase items and upgrades
6. **Return Journey**: Navigate back through visited path
7. **Round End**: Process results and prepare for next round

## Development Guidelines

### Code Patterns
- **Singletons**: GameManager and Player use singleton pattern
- **Events**: Observer pattern for UI updates (e.g., coin changes)
- **Coroutines**: Used for path traversal and timed events
- **Serialization**: Unity's SerializeField for inspector exposure

### Key Concepts
- **Skill System**: Items and player abilities use skill-based effects
- **Status System**: 10-slot array for various status effects
- **Dual Inventory**: Separate backpack (active) and storage (warehouse)
- **Path Tracking**: Complete path history maintained for return journey

### Unity-Specific
- Uses Universal Render Pipeline (URP)
- New Input System implementation
- Prefab-based architecture
- DontDestroyOnLoad for persistent managers

## Git Workflow
- **Main Branch**: `main`
- **Current Working Branch**: `bold-gould`
- **Repository**: Game Off 2024 participation

### Recent Changes
- Started work on new game loop
- Added player skill effects
- Implemented one-time-use item logic
- Added comprehensive item logic system

## Development Notes

### When Adding Features
1. Check if GameManager or Player singleton needs updates
2. Consider skill system integration for new mechanics
3. Update UI systems if adding player-facing features
4. Maintain event-driven architecture for state changes
5. Use SerializeField for designer-configurable values

### When Debugging
- GameManager controls overall game state
- Player handles all character-related data
- Check fullPath for navigation issues
- Verify isRoundActive and isReturning flags
- Monitor CurrentStatuses array for effect tracking

### Common Tasks
- **Adding Items**: Extend Item.cs, add to shop/location loot
- **New Skills**: Implement in PlayerSkill.cs, add activation trigger
- **UI Updates**: Extend BaseStorageUI or create new UI controller
- **Location Content**: Configure via Location.cs, add events via LocationEvent.cs
- **Audio**: Route through AudioController.cs singleton

## Testing & Building
- Test round flow: start → explore → shop → return → end
- Verify inventory capacity limits
- Test skill activation at different triggers
- Check time countdown behavior
- Validate path traversal and return journey

## Notes for AI Assistants
- This is a Unity C# project - use Unity-specific patterns
- Singletons (GameManager, Player) are core to architecture
- Skills and effects are primary extension points
- UI uses events for reactive updates
- Path-based navigation is central to gameplay
- Comments in code are in Ukrainian - maintain or translate as needed
