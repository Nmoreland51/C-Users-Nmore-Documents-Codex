# APK Review: pkmnvr1-5.apk

## What It Is

This APK is a Unity Android build for **Pokemon VR**.

- APK package: `com.pokemon.vr`
- App version: `1.5` / version code `1`
- Main activity: `com.unity3d.player.UnityPlayerActivity`
- Unity version: `2019.2.12f1`
- Unity product/company/project: `Pokemon VR` / `MSDVR` / `uSurvival_new`
- Build style: IL2CPP Unity build, with Oculus VR enabled (`boot.config` has `vr-enabled=1` and `vr-device-list=Oculus`)
- APK size: 958.1 MiB; uncompressed payload: 5255.5 MiB

Requested Android permissions:

`android.permission.INTERNET, android.permission.RECORD_AUDIO, android.permission.MICROPHONE, android.permission.CHANGE_WIFI_MULTICAST_STATE, android.permission.MODIFY_AUDIO_SETTINGS, android.permission.BROADCAST_STICKY, android.permission.BLUETOOTH`

## Main APK Parts

| Part | Entries | Uncompressed size |
| --- | ---: | ---: |
| assets | 40557 | 5086.5 MiB |
| res | 39 | 0.4 MiB |
| lib | 38 | 157.6 MiB |
| META-INF | 3 | 9.3 MiB |
| AndroidManifest.xml | 1 | 0.0 MiB |
| classes.dex | 1 | 1.6 MiB |
| resources.arsc | 1 | 0.1 MiB |

## File Type Breakdown

| Extension/type | Entries | Uncompressed size |
| --- | ---: | ---: |
| <no_ext> | 38976 | 4485.0 MiB |
| .resource | 1000 | 109.9 MiB |
| .assets | 65 | 4.4 MiB |
| .so | 38 | 157.6 MiB |
| .split0 | 29 | 29.0 MiB |
| .split1 | 29 | 20.9 MiB |
| .png | 26 | 0.4 MiB |
| .split2 | 16 | 7.8 MiB |
| .xml | 15 | 0.0 MiB |
| .config | 7 | 0.1 MiB |
| .dat | 4 | 8.5 MiB |
| .split10 | 3 | 3.0 MiB |
| .split11 | 3 | 3.0 MiB |
| .split12 | 3 | 3.0 MiB |
| .split13 | 3 | 3.0 MiB |

Most of the payload is under `assets/bin/Data/`. The many extensionless files are Unity serialized assets / bundles named by hashes or GUID-like IDs, not friendly original filenames.

## Largest Files

| Path | Size |
| --- | ---: |
| lib/x86/libil2cpp.so | 37.6 MiB |
| lib/armeabi-v7a/libil2cpp.so | 36.6 MiB |
| lib/x86/libunity.so | 18.8 MiB |
| assets/bin/Data/globalgamemanagers | 17.5 MiB |
| assets/bin/Data/ae36be0e1de0b964b89f1c385e07176b | 16.0 MiB |
| lib/armeabi-v7a/libunity.so | 11.8 MiB |
| lib/armeabi-v7a/libAudioPluginOculusSpatializerr.so | 10.8 MiB |
| assets/bin/Data/2591532f44ee49c44b9efd86fbe26426 | 10.7 MiB |
| assets/bin/Data/2237e14ef033de9419326c58a46f0d57 | 10.7 MiB |
| lib/armeabi-v7a/libAudioPluginOculusSpatializer.so | 10.4 MiB |
| lib/armeabi-v7a/libOVRLipSync.so | 8.5 MiB |
| assets/bin/Data/Managed/Metadata/global-metadata.dat | 8.1 MiB |

## Unity Content Recovered

I parsed the Unity serialized assets far enough to recover **103,312 named Unity objects**. Object-name inventory found:

| Unity object type | Named objects recovered |
| --- | ---: |
| GameObject | 63771 |
| AnimationClip | 16154 |
| Texture2D | 8192 |
| Material | 8016 |
| Mesh | 3880 |
| MonoScript | 1943 |
| AudioClip | 998 |
| Sprite | 282 |
| Avatar | 45 |
| AnimatorController | 19 |
| TextAsset | 10 |
| MonoBehaviour | 2 |

The Unity scan includes object names and metadata, not exported meshes/textures. To export FBX/PNG/etc. would be a separate extraction pass.

## Character And Model Inventory

The character models use two main naming patterns:

- Pokemon/monster models: `PM_Monster_<Name>_<Part>`
- Human/hero/NPC models: `pmg_hero_*` and `pmg_npc_*`

Recovered model groups:

- **817** Pokemon/monster model groups
- **45** human/hero/NPC model groups

### Pokemon / Monster Sample

| Model/group | Rows | Example parts |
| --- | ---: | --- |
| Exeggutor | 89 | PM_Monster_Exeggutor, PM_Monster_Exeggutor_Mouth, PM_Monster_Exeggutor_Eye3, PM_Monster_Exeggutor_Eye1 |
| Gardevoir | 59 | PM_Monster_Gardevoir_Body, PM_Monster_Gardevoir_Mega1_Mouth, PM_Monster_Gardevoir_Mega1_Valentine_Body, PM_Monster_Gardevoir_Valentine_Mouth |
| Mewtwo | 57 | PM_Monster_Mewtwo_Mega1_Line_2_Body, PM_Monster_Mewtwo_Mega1_Line_2_Eye, PM_Monster_Mewtwo_Line_2_Body, PM_Monster_Mewtwo_Mega1_Eye |
| Milotic | 52 | PM_Monster_Milotic_Mouth, PM_Monster_Milotic_Mega1_queen_Eye, PM_Monster_Milotic_queen_Eye, PM_Monster_Milotic_Mega1_queen_Body |
| Rayquaza | 49 | PM_Monster_Rayquaza_Mega1_Lantern_Body, PM_Monster_Rayquaza_Lantern_Body, PM_Monster_Rayquaza_Lantern_Eye, PM_Monster_Rayquaza_Eye |
| Greninja | 48 | PM_Monster_Greninja_Eye, PM_Monster_Greninja_Mega1_new_Eye, PM_Monster_Greninja_new_Body, PM_Monster_Greninja_new_Eye |
| Lugia | 37 | PM_Monster_Lugia_white_Body, PM_Monster_Lugia_white_Eye, PM_Monster_Lugia_Eye, PM_Monster_Lugia_Mega1_white_Eye |
| Zygarde | 36 | PM_Monster_Zygarde_Body, PM_Monster_Zygarde_Mega1_Eye, PM_Monster_Zygarde_Cub, PM_Monster_Zygarde_Eye_flash |
| Ampharos | 33 | PM_Monster_Ampharos_Mega1_Eye, PM_Monster_Ampharos_Mega1_Mouth, PM_Monster_Ampharos_Mouth, PM_Monster_Ampharos_Eye |
| Pikachu | 33 | PM_Monster_Pikachu, PM_Monster_Pikachu_Mouth, PM_Monster_Pikachu_Eye, PM_Monster_Pikachu_Mega1_Body_flash |
| Scizor | 33 | PM_Monster_Scizor_Mega1_Mouth, PM_Monster_Scizor_Mega1_Body, PM_Monster_Scizor_Mega1_Eye, PM_Monster_Scizor_Mouth |
| Slowbro | 33 | PM_Monster_Slowbro_Eye_1, PM_Monster_Slowbro_Eye_2, PM_Monster_Slowbro_Mega1_Eye_A, PM_Monster_Slowbro_Mega1_Eye_B |
| Charizard | 31 | PM_Monster_Charizard_Mega1_Line_1_Eye, PM_Monster_Charizard_Eye, PM_Monster_Charizard_Mega1_Eye, PM_Monster_Charizard |
| Latias | 30 | PM_Monster_Latias_Eye, PM_Monster_Latias_Mega1_Mouth, PM_Monster_Latias_Mega1_Eye, PM_Monster_Latias_Mouth |
| Latios | 30 | PM_Monster_Latios_Mouth, PM_Monster_Latios_Mega1_Eye, PM_Monster_Latios_Mega1_Mouth, PM_Monster_Latios_Eye |
| Lunala | 30 | PM_Monster_Lunala_miracle_Body, PM_Monster_Lunala_miracle_Eye, PM_Monster_Lunala_Mouth, PM_Monster_Lunala_Eye |
| Togekiss | 30 | PM_Monster_Togekiss_Mega1_Mouth, PM_Monster_Togekiss_Mega1_Body, PM_Monster_Togekiss_Mouth, PM_Monster_Togekiss_Eye |
| Absol | 29 | PM_Monster_Absol_Mouth, PM_Monster_Absol_Mega1_Mouth, PM_Monster_Absol_Eye, PM_Monster_Absol_Mega1_Eye |
| Exeggcute | 29 | PM_Monster_Exeggcute_Eye2, PM_Monster_Exeggcute_Mouth1, PM_Monster_Exeggcute_Mouth2, PM_Monster_Exeggcute_Eye3 |
| Hoopa | 29 | PM_Monster_Hoopa_Mouth, PM_Monster_Hoopa_Eye, PM_Monster_Hoopa, PM_Monster_Hoopa_Mega1_Eye |
| RaiChu | 28 | PM_Monster_RaiChu_Mouth, PM_Monster_RaiChu_Mega1_Eye, PM_Monster_RaiChu_Mega1_Body, PM_Monster_RaiChu_Eye |
| Heracross | 27 | PM_Monster_Heracross_Mega1_Eye, PM_Monster_Heracross_Mouth, PM_Monster_Heracross_Eye, PM_Monster_Heracross |
| Pidgeot | 27 | PM_Monster_Pidgeot, PM_Monster_Pidgeot_Eye, PM_Monster_Pidgeot_Mega1_Eye, PM_Monster_Pidgeot_Mega1_Body |
| Steelix | 27 | PM_Monster_Steelix_Mega1_Eye, PM_Monster_Steelix_Eye, PM_Monster_Steelix, PM_Monster_Steelix_Mega1 |
| Venusaur | 27 | PM_Monster_Venusaur_Body01, PM_Monster_Venusaur_Eye, PM_Monster_Venusaur_Body02, PM_Monster_Venusaur_Mega1_Eye |

### Human / NPC Sample

| Model/group | Rows | Example parts |
| --- | ---: | --- |
| pmg_npc_professoroak | 16 | pmg_npc_professoroak_body, pmg_npc_professoroak, pmg_npc_professoroak@Anim03 |
| pmg_npc_camper | 9 | pmg_npc_camper_body, pmg_npc_camper |
| pmg_npc_lass | 9 | pmg_npc_lass_body, pmg_npc_lass |
| pmg_hero_chase | 8 | pmg_hero_chase_body, pmg_hero_chase, pmg_hero_chase_bones |
| pmg_npc_bugcather | 7 | pmg_npc_bugcather_body, pmg_npc_bugcather |
| pmg_npc_hiker | 7 | pmg_npc_hiker_body, pmg_npc_hiker |
| pmg_hero_brock | 5 | pmg_hero_brock_body, pmg_hero_brock_bones |
| pmg_hero_elaine | 5 | pmg_hero_elaine_body, pmg_hero_elaine_bones |
| pmg_hero_james | 5 | pmg_hero_james_body, pmg_hero_james_bones |
| pmg_hero_jessie | 5 | pmg_hero_jessie_body, pmg_hero_jessie_bones |
| pmg_hero_misty | 5 | pmg_hero_misty_body, pmg_hero_misty_bones |
| pmg_hero_red | 5 | pmg_hero_red_body, pmg_hero_red_bones |
| pmg_npc_archer | 5 | pmg_npc_archer_body, pmg_npc_archer |
| pmg_npc_beauty | 5 | pmg_npc_beauty_body, pmg_npc_beauty |
| pmg_npc_blaine | 5 | pmg_npc_blaine_body, pmg_npc_blaine |
| pmg_npc_blue | 5 | pmg_npc_blue_body, pmg_npc_blue |
| pmg_npc_brock | 5 | pmg_npc_brock_body, pmg_npc_brock |
| pmg_npc_bruno | 5 | pmg_npc_bruno_body, pmg_npc_bruno |
| pmg_npc_erika | 5 | pmg_npc_erika_body, pmg_npc_erika |
| pmg_npc_gentleman | 5 | pmg_npc_gentleman_body, pmg_npc_gentleman |
| pmg_npc_giovanni | 5 | pmg_npc_giovanni_body, pmg_npc_giovanni |
| pmg_npc_green | 5 | pmg_npc_green_body, pmg_npc_green |
| pmg_npc_gymguide | 5 | pmg_npc_gymguide_body, pmg_npc_gymguide |
| pmg_npc_james | 5 | pmg_npc_james_body, pmg_npc_james |
| pmg_npc_jessie | 5 | pmg_npc_jessie_body, pmg_npc_jessie |

Full character model inventory is in:

- `character_model_inventory.csv`
- `character_model_inventory.json`

## Script Files / Code

There are **no readable C# source files** in the APK. This is an IL2CPP build:

- Managed metadata: `assets/bin/Data/Managed/Metadata/global-metadata.dat`
- Native script bodies: `lib/armeabi-v7a/libil2cpp.so` and `lib/x86/libil2cpp.so`
- Java/Dalvik wrapper: `classes.dex`, likely mostly Unity Android activity/bootstrap code

The Unity metadata still exposes many script/class names. Top recovered `MonoScript` names include:

| MonoScript/class name | Count |
| --- | ---: |
| AssemblyInfo | 7 |
| PlayerController | 4 |
| Player | 3 |
| MoveData | 3 |
| PlatformManager | 3 |
| MoveDatabase | 3 |
| PokemonDatabase | 3 |
| Utils | 3 |
| P2PManager | 3 |
| PacketRouter | 2 |
| Pokemon | 2 |
| Message | 2 |
| Item | 2 |
| NetworkManager | 2 |
| NetworkConnection | 2 |
| RemotePlayer | 2 |
| SyncList | 2 |
| NetworkTransform | 2 |
| NetworkReader | 2 |
| NetworkProximityChecker | 2 |
| PokemonData | 2 |
| Timer | 2 |
| VoipManager | 2 |
| Jetbrains | 2 |
| NetworkMessages | 2 |
| Resampler | 2 |
| LogFilter | 2 |
| LocalClient | 2 |
| NetworkStartPosition | 2 |
| NetworkManagerHUD | 2 |
| NetworkWriter | 2 |
| NetworkLobbyManager | 2 |
| NetworkLobbyPlayer | 2 |
| VREyeRaycaster | 2 |
| NetworkServer | 2 |
| LocalConnections | 2 |
| Channels | 2 |
| NetworkBehaviour | 2 |
| Move | 2 |
| AudioManager | 2 |
| Hand | 2 |
| NetworkAnimator | 2 |
| DotNetCompatibility | 2 |
| UNetwork | 2 |
| Client | 2 |
| RoomManager | 2 |
| Messages | 2 |
| ClientScene | 2 |
| NetworkIdentity | 2 |
| ImageTests | 2 |
| NetworkClient | 2 |
| Server | 2 |
| DataEntry | 2 |
| CustomAttributes | 2 |
| Interactable | 2 |
| MatchmakingManager | 2 |
| OVRConfig | 1 |
| AnalyticsEventTracker | 1 |
| DOTweenComponent | 1 |
| StyledMonoBehaviour | 1 |

Additional metadata string dumps are in:

- `monoscript_names.csv`
- `global_metadata_strings.txt`
- `possible_game_script_and_class_names.txt`

## Scenes / Levels

Build settings reference about **67 Unity scenes**, including:

- `Assets/uSurvival/Scenes/_preload.unity`
- `Assets/uSurvival/Scenes/lobby.unity`
- `Assets/uSurvival/Scenes/Worlds/World.unity`
- `Assets/uSurvival/Scenes/WorldsV2/1.unity`
- `Assets/uSurvival/Scenes/WorldsV2/2.unity`
- `Assets/uSurvival/Scenes/WorldsV2/3.unity`
- `Assets/uSurvival/Scenes/WorldsV2/4.unity`
- `Assets/uSurvival/Scenes/WorldsV2/5.unity`
- `Assets/uSurvival/Scenes/WorldsV2/6.unity`
- `Assets/uSurvival/Scenes/WorldsV2/7.unity`
- `Assets/uSurvival/Scenes/WorldsV2/8.unity`
- `Assets/uSurvival/Scenes/WorldsV2/9.unity`
- `Assets/uSurvival/Scenes/WorldsV2/10.unity`
- `Assets/uSurvival/Scenes/WorldsV2/11.unity`
- `Assets/uSurvival/Scenes/WorldsV2/12.unity`
- `Assets/uSurvival/Scenes/WorldsV2/13.unity`
- `Assets/uSurvival/Scenes/WorldsV2/14.unity`
- `Assets/uSurvival/Scenes/WorldsV2/15.unity`
- `Assets/uSurvival/Scenes/WorldsV2/16.unity`
- `Assets/uSurvival/Scenes/WorldsV2/17.unity`

The scene list shows a project rooted around `Assets/uSurvival/Scenes/`, with lobby, overworld, Kanto-style gyms, wild battle maps, Poke Center/Market, Oak Lab, and world-numbered scenes.

## Other Notable Assets

- Oculus/VR native libraries: `libAudioPluginOculusSpatializer*.so`, `libOVRLipSync.so`, Oculus/OVR strings in metadata
- Large number of Pokemon animations: animation clips are named like `idle_238`, `move_110`, `hurt_292`, `dead_400`, etc.
- Many Pokeball/object assets, such as `ob0201_00_masterball`, `ob0204_00_monsterball`, `ob0216_00_cherishball`, etc.
- Environment/map object naming appears in scene assets, for example `pmg_obj_shitou_*`, ship pieces, Poke Center assets, and gym/world scenes.

## Generated Inventory Files

- `APK_REVIEW.md` - this report
- `apk_file_inventory.csv` - every file inside the APK with sizes and extension bucket
- `apk_breakdown_summary.json` - top-level and extension summaries
- `android_manifest_info.json` - decoded manifest info
- `unity_global_settings.json` - Unity player/build settings
- `unity_objects_inventory.csv` - recovered named Unity objects
- `unity_inventory_summary_from_csv.json` - object-type summaries
- `character_model_inventory.csv` - concise character model list
- `character_model_inventory.json` - detailed character model list with parts and sources
- `monoscript_names.csv` - recovered MonoScript names
- `global_metadata_strings.txt` - printable strings from IL2CPP metadata
- `possible_game_script_and_class_names.txt` - rough filtered game-code-ish names from metadata

## Notes / Limits

This review is static: I did not run the APK, patch it, or modify the original file. Because this is IL2CPP, script implementation code is compiled into native libraries; recovering readable source would require a heavier IL2CPP reverse-engineering pass and still would not reproduce original `.cs` files exactly.
