\# PROJECT REGENESIS



\### Game Design — CA2: Build a 2D Game



!\[Unity](https://img.shields.io/badge/Unity-6.3\_LTS-black)

!\[Language](https://img.shields.io/badge/Language-C%23-blue)

!\[Platform](https://img.shields.io/badge/Platform-Windows-green)

!\[Status](https://img.shields.io/badge/Status-Playable\_Prototype-orange)



\## 1. Project Information



| Information | Details |

|---|---|

| Project | Project Regenesis |

| Developer | Thallyson Ranielle Gama da Silva |

| Student ID | 78097 |

| Institution | Dorset College |

| Course | Computer Science |

| Module | Game Design |

| Assessment | CA2 — Build a 2D Game |

| Game Engine | Unity 6.3 LTS |

| Programming Language | C# |

| Genre | 2D Sci-Fi Action Platformer |

| Platform | Windows PC |

| Theme | No Risk? No Reward! |



\## 2. Game Overview



Project Regenesis is a 2D science-fiction action platformer developed in Unity.



The game follows a futuristic explorer whose biological body was almost completely destroyed. Using a robotic body, the explorer travels through an alien environment to recover genetic material and improve his physical abilities.



The player must explore dangerous environments, fight alien creatures, avoid environmental hazards, collect three DNA samples and reach the extraction point to complete the mission.



\## 3. Game Objective



\- Explore the alien environment.

\- Fight hostile alien creatures.

\- Avoid crystals and falling stalactites.

\- Collect three DNA samples.

\- Unlock genetic evolution.

\- Improve movement, jumping and combat abilities.

\- Survive the SpiderBoss encounter.

\- Reach the extraction point.

\- Complete the mission.



\## 4. Controls



| Key | Action |

|---|---|

| A / Left Arrow | Move Left |

| D / Right Arrow | Move Right |

| Space | Jump |

| F | Shoot |

| E | Collect DNA |

| ESC | Pause / Resume |



\## 5. Risk and Reward System



The game was developed around the theme "No Risk? No Reward!"



The player must explore dangerous areas and face hostile creatures to obtain genetic material.



Collecting all three DNA samples unlocks genetic evolution, improving the player's movement speed, jumping ability and weapon damage.



The reward allows the player to become stronger and complete the extraction objective.



\## 6. Main Features



\### Player System



\- Horizontal movement

\- Jumping

\- Character animations

\- Directional shooting

\- Health and damage system

\- Damage cooldown

\- Death detection

\- Flashlight system



\### DNA and Progression System



\- Interactive DNA collectibles

\- DNA counter

\- Mission objective updates

\- Genetic evolution

\- Movement speed upgrade

\- Jump force upgrade

\- Weapon damage upgrade



\### Enemies and Hazards



\- Alien enemies

\- Enemy health system

\- Enemy damage system

\- SpiderBoss encounter

\- Boss fireball attacks

\- Crystal hazards

\- Falling stalactites

\- Death zones



\### Environment



\- Original 2D pixel art assets

\- Alien environment

\- Tilemap-based level design

\- Background scenery

\- Dark atmosphere

\- Dynamic player flashlight

\- Camera follow system

\- Extraction area

\- Dynamic extraction sign



\### User Interface



\- Main Menu

\- How to Play screen

\- Health display

\- DNA counter

\- Mission objective display

\- Pause Menu

\- Resume Game

\- Restart Mission

\- Mission Complete screen

\- Mission Failed screen

\- Return to Main Menu



\### Audio



\- Background music

\- Jump sound effects

\- Shooting sound effects

\- Damage sound effects

\- DNA collection feedback

\- Mission completion audio



\## 7. Implementation Checklist



| Feature | Status |

|---|---|

| Original game concept | Completed |

| Risk and reward mechanic | Implemented |

| Original 2D sprites | Implemented |

| Tilemap level design | Implemented |

| Player movement | Working |

| Player jumping | Working |

| Player animations | Implemented |

| Shooting system | Working with known issues |

| Health system | Working |

| Damage system | Working |

| DNA collection | Working |

| DNA counter | Working |

| Genetic evolution | Working |

| Movement speed upgrade | Implemented |

| Jump force upgrade | Implemented |

| Weapon damage upgrade | Implemented |

| Alien enemies | Implemented |

| Enemy health | Working |

| SpiderBoss | Working |

| Boss fireballs | Working |

| Crystal hazards | Working |

| Stalactite hazards | Working |

| Death zones | Working |

| Camera follow | Working |

| Flashlight | Working |

| Background environment | Implemented |

| Background music | Implemented |

| Sound effects | Implemented |

| Main Menu | Working |

| How to Play | Implemented |

| Pause Menu | Working |

| Resume Game | Implemented |

| Restart Mission | Implemented |

| Mission Complete | Working |

| Mission Failed | Implemented |

| Extraction sign | Working |

| Extraction logic | Working |

| Animated extraction portal | Implemented with known visual issue |

| Complete gameplay loop | Successfully completed in Unity Editor |

| Windows build | Generated |

| Minimum five-minute gameplay | Not formally verified |

| External playtesting | Not confirmed |



\## 8. Known Issues and Limitations



Project Regenesis is a playable prototype. The main gameplay loop is functional, but some issues remain in the current version.



| ID | Issue | Description | Status |

|---|---|---|---|

| BUG-13 | Projectile collision | In some areas, projectiles disappear or appear to collide with invisible terrain boundaries. | Open |

| BUG-14 | Portal visibility | The extraction portal animation does not consistently appear after collecting all three DNA samples. However, the extraction logic remains functional. | Open |

| BUG-15 | Enemy hitbox | Some projectiles disappear before visually reaching the centre of an enemy. Collider boundaries require further investigation. | Open |



The extraction sign provides visual guidance to the player and indicates whether the extraction point is available.



Despite these limitations, the player can collect the required DNA samples, reach the extraction point and successfully complete the mission.



\## 9. Development and Testing



During development, individual gameplay systems were implemented and tested progressively.



Several issues were identified and corrected, including:



\- Player movement and collision problems.

\- Projectile movement and direction.

\- DNA collection and progression.

\- Environmental damage detection.

\- Death zone behaviour.

\- Flashlight positioning and direction.

\- SpiderBoss sprite orientation.

\- Boss fireball movement.

\- Pause Menu implementation.

\- Extraction point activation.



Final testing in the Unity Editor demonstrated that the player could collect all three DNA samples and reach the Mission Complete screen.



Further testing and refinement would be required to resolve the remaining visual and collision issues.



\## 10. Software and Tools



| Tool | Purpose |

|---|---|

| Unity 6.3 LTS | Game development |

| C# | Gameplay programming |

| Visual Studio | Script development |

| Piskel | Pixel art and sprite creation |

| Figma | Interface and level design |

| GitHub | Source control and project hosting |



\## 11. How to Run the Game



\### Windows Build



1\. Open the Releases section of this repository.

2\. Download the Windows build ZIP file.

3\. Extract the entire ZIP file into a folder.

4\. Open ProjectRegenesis.exe.

5\. Select Play from the Main Menu.



All files included in the Windows build must remain together.



\### Unity Project



1\. Clone or download this repository.

2\. Open Unity Hub.

3\. Select Add Project.

4\. Select the downloaded project folder.

5\. Open the project using Unity 6.3 LTS.

6\. Open the MainMenu scene.

7\. Press Play.



Unity will regenerate the required Library and temporary files.



\## 12. Future Improvements



\- Improve projectile collision detection.

\- Refine enemy hitboxes.

\- Correct the extraction portal animation.

\- Improve enemy behaviour.

\- Balance combat difficulty.

\- Improve level navigation.

\- Conduct additional external playtesting.

\- Expand the genetic evolution system.

\- Introduce additional environments and enemy types.



\## 13. Development Status



Playable academic prototype developed for the Game Design CA2 assessment at Dorset College.



The main gameplay loop has been implemented, including exploration, combat, DNA collection, genetic evolution and mission extraction.



Some visual and collision issues remain documented for future development.



\## 14. Developer



Thallyson Ranielle Gama da Silva



Student ID: 78097



Computer Science — Dorset College



Project Regenesis — 2026



\## Game Screenshots



\### Main Menu



!\[Main Menu](./Screenshots/MainMenu.png)



\### Gameplay



!\[Gameplay](./Screenshots/Gameplay.png)



\### Boss Battle



!\[Boss Battle](./Screenshots/SpiderBoss.png)



\### Mission Complete



!\[Mission Complete](./Screenshots/MissionComplete.png)

