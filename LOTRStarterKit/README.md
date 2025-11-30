# LOTR Starter Kit

A practice mod for learning Bannerlord modding, designed to demonstrate the core systems needed for a Lord of the Rings total conversion mod.

## Project Structure

```
LOTRStarterKit/
├── LOTRStarterKit.csproj    # Project configuration
├── SubModule.xml            # Mod manifest (loaded by game)
├── LOTRSubModule.cs         # Main entry point
├── Behaviors/
│   └── LOTRCampaignBehavior.cs  # Campaign logic and events
├── Patches/
│   └── ExamplePatches.cs    # Harmony patches for modifying game behavior
└── ModuleData/
    ├── spcultures.xml       # Gondorian culture definition
    ├── npccharacters.xml    # Troop tree (Recruit → Elite units)
    └── items.xml            # Custom weapons and armor
```

## Features Demonstrated

### 1. Custom Culture (Gondor)
- Full culture definition with name lists
- Cultural feats and bonuses
- NPC references for towns/villages

### 2. Troop Tree
```
Gondor Recruit
├── Gondor Footman
│   ├── Gondor Swordsman → Veteran Swordsman → Tower Guard
│   ├── Gondor Spearman → Pikeman → Guard of the Citadel
│   └── Gondor Squire → Knight → Swan Knight of Dol Amroth
└── Gondor Archer → Marksman → Ithilien Ranger
```

### 3. Custom Items
- Sword of the White Tower
- Spear of Gondor
- Bow of Ithilien
- Helm of the Tower Guard
- Cuirass of Gondor
- Shield of the White Tree
- Andúril (legendary weapon placeholder)

### 4. C# Systems
- **LOTRSubModule**: Main entry point, Harmony initialization
- **LOTRCampaignBehavior**: Event handling, game logic hooks
- **ExamplePatches**: Harmony patch templates

## Building

```bash
cd LOTRStarterKit
dotnet build
```

The build automatically copies:
- DLL → `Bannerlord/Modules/LOTRStarterKit/bin/Win64_Shipping_Client/`
- SubModule.xml → `Bannerlord/Modules/LOTRStarterKit/`
- ModuleData/* → `Bannerlord/Modules/LOTRStarterKit/ModuleData/`

## Testing

1. Build the project
2. Launch Bannerlord
3. Enable "LOTR Starter Kit" in the launcher
4. Start a campaign - you should see "Welcome to Middle-earth!" message

## Next Steps

- [ ] Add Rohan culture and troops
- [ ] Add Mordor/Orc culture and troops
- [ ] Create custom 3D models for armor/weapons
- [ ] Implement faction relationships
- [ ] Add custom dialogs and quests
- [ ] Create Middle-earth map

## Resources

- [Bannerlord Modding Documentation](https://docs.bannerlordmodding.com/)
- [TaleWorlds Forums](https://forums.taleworlds.com/index.php?forums/mount-blade-ii-bannerlord-modding.531/)
- [Kingdoms of Arda Discord](https://discord.gg/kingdomsofarda)

## License

This is a learning project. Not affiliated with Kingdoms of Arda or any official LOTR license holders.

