# Unity 3D Procedural Terrain Toolkit

[![Unity](https://img.shields.io/badge/Unity-6000.0.30f1-black?logo=unity)](https://unity.com/releases/editor/whats-new/6000.0.30)
[![Render Pipeline](https://img.shields.io/badge/URP-17.0.3-blue)](Packages/manifest.json)
[![License](https://img.shields.io/github/license/Ritail/Unity_3D_Procedural_Terrain_Toolkit)](LICENSE)
[![Repo Size](https://img.shields.io/github/repo-size/Ritail/Unity_3D_Procedural_Terrain_Toolkit)](https://github.com/Ritail/Unity_3D_Procedural_Terrain_Toolkit)
[![Top Language](https://img.shields.io/github/languages/top/Ritail/Unity_3D_Procedural_Terrain_Toolkit)](https://github.com/Ritail/Unity_3D_Procedural_Terrain_Toolkit)

A procedural 3D terrain and props generation tool using layered Perlin noise, developed with Unity 6.
Outil de génération procédurale de terrains 3D et de props par couches de bruit de Perlin, développé avec Unity 6.

**🇬🇧 [English](#-english)** · **🇫🇷 [Français](#-français)**

---

## 🇬🇧 English

### Table of Contents

1. [Overview](#overview)
2. [Project Information](#project-information)
3. [Features](#features)
4. [Requirements](#requirements)
5. [Repository Structure](#repository-structure)
6. [Installation](#installation)
7. [Usage](#usage)
8. [Dependencies](#dependencies)
9. [Credits and License](#credits-and-license)

### Overview

**What this repository is for.** This repository contains a Unity 6 project that sculpts a Unity `Terrain` from stacked Perlin noise layers, then scatters props (trees, rocks, grass...) on it in natural-looking clusters, procedurally and from seeds.

**Goal.** Provide a reusable, self-contained, designer-friendly tool — the **Perlin Noise Generator** — together with a demo scene that shows it in action.

**What the project contains.**

- `Assets/PerlinNoiseGenerator/` — the tool itself (runtime + editor assemblies), ready to be exported as a `.unitypackage` and imported into other projects.
- `Assets/Demo/` — a demo scene with a generated terrain, a forest of low-poly trees and a water plane.
- The demo trees come from the Asset Store pack *LowPoly Forest - Lite*, which is **not included** in this repository (see [Demo assets](#demo-assets-lowpoly-forest---lite)).

The generation pipeline is:

```
Noise layers (seed, scale, amplitude, area) → averaged heightmap with blended edges → Terrain heights
→ fertility noise per prop type → height filter → seeded prop placement
```

The result depends only on the **seeds** and settings: the same seeds always produce the same world.

### Project Information

| Item | Value |
|---|---|
| Project name | Unity_3D_Procedural_Terrain_Toolkit |
| Unity version | **6000.0.30f1** (from `ProjectSettings/ProjectVersion.txt`) |
| Render pipeline | Universal Render Pipeline 17.0.3 (demo only — the tool itself works with any pipeline) |
| Namespace / Assemblies | `PerlinNoiseGenerator` / `PerlinNoiseGenerator` (runtime), `PerlinNoiseGenerator.Editor` (editor) |
| License | MIT (see [LICENSE](LICENSE)) |
| Repository size | about **1.9 MB** on GitHub (compressed Git storage, full history, measured 2026-12-16) — about **14.7 MB** of project files once cloned (84 tracked files, mostly the demo scene) |

### Features

| Part | Script | Description |
|---|---|---|
| Terrain heights | `PerlinNoiseTerrain` | Stacks several Perlin noise layers into the `Terrain` heightmap. Each layer has its own seed, scale, amplitude (negative values dig) and area. |
| Area blending | `TerrainNoiseLayer` | Each layer can cover the whole terrain or only a rectangle, with a smooth (S-curve) and/or linear fade on its edges. |
| Props scattering | `PerlinNoiseProps` | Places prefabs in "fertile" patches defined by a second Perlin noise, only between a minimum and a maximum terrain height. |
| Inspectors | `PerlinNoiseTerrainEditor`, `PerlinNoisePropsEditor` | Custom inspectors with **Generate Terrain**, **Regenerate Props** and **Clear Props** buttons (undo supported). |
| Inspector titles | `MainTitle`, `SubTitle` attributes | Coloured section titles shared by every component, styled from one place (`InspectorTitleStyle`). |

Other features:

- Deterministic generation from seeds (very large seeds are wrapped so the noise never becomes flat).
- **Realtime Update**: the terrain is regenerated live in Edit Mode on every inspector change.
- Props follow the terrain: in Play Mode, regenerating the terrain places the props again on the new heights.
- One `PerlinNoiseProps` component per kind of prop, so trees, rocks and grass each get their own settings.
- **Max Props** safety limit (default 10,000) so a high fertility never freezes Unity.
- In Edit Mode, spawned props keep their prefab link.
- Bilingual (EN / FR) tooltips on every setting.

### Requirements

| Requirement | Detail |
|---|---|
| Unity Editor | 6000.0.30f1 to open this project as-is. |
| Unity module | Terrain (`com.unity.modules.terrain`, built-in) |
| Operating system | Any platform supported by the Unity 6 Editor |

### Repository Structure

```
Unity_3D_Procedural_Terrain_Toolkit/
├── Assets/
│   ├── PerlinNoiseGenerator/                # Reusable tool (exportable)
│   │   ├── Runtime/                         # PerlinNoiseTerrain, PerlinNoiseProps, attributes + asmdef
│   │   ├── Editor/                          # Custom inspectors and title drawers + asmdef
│   │   ├── Icons/                           # Component icons
│   │   └── README.md                        # Quick-start guide (EN / FR)
│   ├── Demo/
│   │   ├── Scenes/PerlinNoiseDemo.unity     # Demo scene
│   │   ├── Terrain/DemoTerrainData.asset    # TerrainData used by the demo
│   │   └── Materials/                       # Water material and Shader Graph
│   ├── ThirdParty/                          # (not versioned) LowPoly Forest - Lite, to import yourself
│   ├── Settings/                            # URP assets and volume profiles
│   └── InputSystem_Actions.inputactions
├── Packages/                                # Package manifest and lock file
├── ProjectSettings/                         # Unity project settings
├── LICENSE
└── README.md
```

### Installation

#### Option A — Open the full project

1. Clone the repository:
   ```bash
   git clone https://github.com/Ritail/Unity_3D_Procedural_Terrain_Toolkit.git
   ```
   or download it from GitHub: **Code → Download ZIP**.
2. Open **Unity Hub → Add → Add project from disk** and select the cloned folder.
3. Open it with Unity **6000.0.30f1** (Unity Hub offers to install this version if it is missing). Unity restores the packages listed in `Packages/manifest.json` automatically on first open.

#### Demo assets (LowPoly Forest - Lite)

The demo scene uses trees from the Asset Store pack **LowPoly Forest - Lite**. Its license does not allow redistributing the files, so they are **not in this repository**. The tool itself does not need them: only the demo scene does.

Without the pack, the demo still opens and the terrain still generates, but the `Perlin Noise Props` component has empty (*Missing*) prefab slots and spawns nothing.

To get the full demo:

1. Get **LowPoly Forest - Lite** on the [Unity Asset Store](https://assetstore.unity.com/) (search for its name) and add it to your assets.
2. In Unity: **Window → Package Manager → My Assets**, select **LowPoly Forest - Lite**, then **Download** and **Import**.
3. Import at least `Models/Trees`, `Prefabs/Trees`, `Materials` and `Textures`. You can import it anywhere in `Assets` — Unity keeps the original asset IDs, so the demo scene finds the trees automatically. To match this project's layout, move the imported folder to `Assets/ThirdParty/` (this folder is ignored by Git).
4. Reopen `Assets/Demo/Scenes/PerlinNoiseDemo.unity`: the prefab slots are filled again.

You can also use any other prefabs: drag them into the **Prefabs** list of `Perlin Noise Props`.

#### Option B — Import only the tool into another project

1. **Copy the folder** `Assets/PerlinNoiseGenerator` into the target project's `Assets` folder.
2. **Unity Package**: in this project, right-click the `PerlinNoiseGenerator` folder → *Export Package...*, then import the `.unitypackage` in the other project (*Assets → Import Package → Custom Package...*).

### Usage

#### Demo scene

1. Import the demo trees first (see [Demo assets](#demo-assets-lowpoly-forest---lite)), then open `Assets/Demo/Scenes/PerlinNoiseDemo.unity`.
2. Select the `Terrain` object and change a layer's **Seed**, **Noise Scale** or **Amplitude**: with **Realtime Update** on, the terrain updates instantly.
3. Press **Regenerate Props** on the `Perlin Noise Props` component to preview the forest in Edit Mode, or press **Play**.

#### Setting up a new scene

1. Create a terrain: **GameObject → 3D Object → Terrain**.
2. Add **Add Component → Perlin Noise Generator → Perlin Noise Terrain**.
3. Add noise layers. For each one set an **Area** (in heightmap cells, e.g. `0 → 257` for the whole terrain — the inspector shows the heightmap resolution), a **Noise Scale** and an **Amplitude**.
4. Press **Generate Terrain**, or keep **Realtime Update** on.
5. Add one **Perlin Noise Generator → Perlin Noise Props** per kind of prop. Fill the **Prefabs** list, then tune **Cluster Size**, **Ground Fertility** and the **Height Limits**.
6. Press **Regenerate Props** / **Clear Props** to preview in Edit Mode; props are generated automatically on Play.

#### Inspector settings

**Perlin Noise Terrain**

| Category | Setting | Effect |
|---|---|---|
| **Update Settings** | Realtime Update | Regenerates the terrain on every inspector change. |
| **Noise Layers** | Layer Name | Label used only to find the layer in the list. |
| | Seed | Changes the noise pattern. Same seed = same terrain. |
| | Noise Scale | Size of the hills: small = many bumps, large = wide smooth hills (0.01–100). |
| | Amplitude | Height strength of the layer; negative values dig (-1–1). Layers are averaged. |
| | Area X / Area Z | Start and end of the layer, in heightmap cells. An empty area disables the layer. |
| | Smooth / Linear Blend Width | Width of the S-curve / linear fade on the area edges (0 = hard edge). |

**Perlin Noise Props**

| Category | Setting | Effect |
|---|---|---|
| **Prefabs** | Prefabs | Prefabs picked at random for each prop. |
| | Props Parent | Parent of the spawned props (empty = this object). |
| **Generation** | Seed | Changes the props layout. |
| | Cluster Size | Size of the fertile patches: small = scattered, large = big forests and big clearings. |
| | Ground Fertility | How much ground can host props (0 = none). |
| | Position Jitter | Random offset of each prop, in meters. |
| | Max Props | Safety limit (default 10,000). |
| | Min / Max Height | Props only spawn between these terrain heights (meters). |
| **Update Settings** | Realtime Update | In Play Mode, regenerates the props on change or when the terrain is regenerated. |

### Dependencies

| Scope | Dependency |
|---|---|
| Perlin Noise Generator tool | `com.unity.modules.terrain` 1.0.0 (built-in module) — only dependency |
| Full project (main packages) | `com.unity.render-pipelines.universal` 17.0.3, `com.unity.inputsystem` 1.11.2, `com.unity.ai.navigation` 2.0.5, `com.unity.ugui` 2.0.0, `com.unity.test-framework` 1.4.5, `com.unity.timeline` 1.8.7 |

The full list is in [`Packages/manifest.json`](Packages/manifest.json).

### Credits and License

- **Author:** [Ritail](https://github.com/Ritail)
- **Techniques used:** layered Perlin noise (`Mathf.PerlinNoise`), SmoothStep edge blending, noise-based density scattering.
- **Third-party assets:** low-poly trees from *LowPoly Forest - Lite* (Unity Asset Store), used by the demo scene only. Not included in this repository and not part of the tool; subject to the Unity Asset Store license.
- **License:** the code is distributed under the [MIT License](LICENSE) — Copyright (c) 2026 Ritail.

---

## 🇫🇷 Français

### Table des matières

1. [Présentation](#présentation)
2. [Informations du projet](#informations-du-projet)
3. [Fonctionnalités](#fonctionnalités)
4. [Configuration requise](#configuration-requise)
5. [Structure du repository](#structure-du-repository)
6. [Installation](#installation-1)
7. [Utilisation](#utilisation)
8. [Dépendances](#dépendances)
9. [Crédits et licence](#crédits-et-licence)

### Présentation

**À quoi sert ce repository.** Ce repository contient un projet Unity 6 qui sculpte un `Terrain` Unity en empilant des couches de bruit de Perlin, puis y disperse des props (arbres, rochers, herbe...) en groupes d'aspect naturel, de manière procédurale et à partir de seeds.

**Objectif.** Fournir un outil réutilisable, autonome et pensé pour les designers — le **Perlin Noise Generator** — accompagné d'une scène de démonstration qui le met en œuvre.

**Contenu du projet.**

- `Assets/PerlinNoiseGenerator/` — l'outil (assemblies runtime + éditeur), prêt à être exporté en `.unitypackage` et importé dans d'autres projets.
- `Assets/Demo/` — une scène de démonstration avec un terrain généré, une forêt d'arbres low-poly et un plan d'eau.
- Les arbres de la démo proviennent du pack *LowPoly Forest - Lite* de l'Asset Store, qui **n'est pas inclus** dans ce repository (voir [Assets de la démo](#assets-de-la-démo-lowpoly-forest---lite)).

Le pipeline de génération est :

```
Couches de bruit (seed, échelle, amplitude, zone) → heightmap moyennée avec bords adoucis → hauteurs du Terrain
→ bruit de fertilité par type de prop → filtre de hauteur → placement des props à partir du seed
```

Le résultat ne dépend que des **seeds** et des réglages : les mêmes seeds produisent toujours le même monde.

### Informations du projet

| Élément | Valeur |
|---|---|
| Nom du projet | Unity_3D_Procedural_Terrain_Toolkit |
| Version de Unity | **6000.0.30f1** (d'après `ProjectSettings/ProjectVersion.txt`) |
| Pipeline de rendu | Universal Render Pipeline 17.0.3 (démo uniquement — l'outil fonctionne avec tout pipeline) |
| Namespace / Assemblies | `PerlinNoiseGenerator` / `PerlinNoiseGenerator` (runtime), `PerlinNoiseGenerator.Editor` (éditeur) |
| Licence | MIT (voir [LICENSE](LICENSE)) |
| Poids du repository | environ **1,9 Mo** sur GitHub (stockage Git compressé, historique complet, mesuré le 16/12/2026) — environ **14,7 Mo** de fichiers une fois cloné (84 fichiers suivis, surtout la scène de démo) |

### Fonctionnalités

| Partie | Script | Description |
|---|---|---|
| Hauteurs du terrain | `PerlinNoiseTerrain` | Empile plusieurs couches de bruit de Perlin dans la heightmap du `Terrain`. Chaque couche a son seed, son échelle, son amplitude (négative = creuse) et sa zone. |
| Fondu des zones | `TerrainNoiseLayer` | Chaque couche couvre tout le terrain ou seulement un rectangle, avec un fondu doux (courbe en S) et/ou linéaire sur ses bords. |
| Dispersion des props | `PerlinNoiseProps` | Place des prefabs dans des zones « fertiles » définies par un second bruit de Perlin, uniquement entre une hauteur minimale et maximale. |
| Inspecteurs | `PerlinNoiseTerrainEditor`, `PerlinNoisePropsEditor` | Inspecteurs personnalisés avec les boutons **Generate Terrain**, **Regenerate Props** et **Clear Props** (Undo supporté). |
| Titres d'inspecteur | Attributs `MainTitle`, `SubTitle` | Titres de section colorés communs à tous les composants, stylés depuis un seul endroit (`InspectorTitleStyle`). |

Autres fonctionnalités :

- Génération déterministe à partir de seeds (les très grandes seeds sont ramenées dans une plage valide pour que le bruit ne soit jamais plat).
- **Realtime Update** : le terrain est régénéré en direct en Edit Mode à chaque modification dans l'inspecteur.
- Les props suivent le terrain : en Play Mode, régénérer le terrain replace les props sur les nouvelles hauteurs.
- Un composant `PerlinNoiseProps` par type de prop : arbres, rochers et herbe ont chacun leurs propres réglages.
- Limite de sécurité **Max Props** (10 000 par défaut) pour qu'une fertilité élevée ne bloque jamais Unity.
- En Edit Mode, les props créés gardent leur lien au prefab.
- Infobulles bilingues (EN / FR) sur chaque réglage.

### Configuration requise

| Prérequis | Détail |
|---|---|
| Éditeur Unity | 6000.0.30f1 pour ouvrir ce projet tel quel. |
| Module Unity | Terrain (`com.unity.modules.terrain`, intégré) |
| Système d'exploitation | Toute plateforme supportée par l'éditeur Unity 6 |

### Structure du repository

```
Unity_3D_Procedural_Terrain_Toolkit/
├── Assets/
│   ├── PerlinNoiseGenerator/                # Outil réutilisable (exportable)
│   │   ├── Runtime/                         # PerlinNoiseTerrain, PerlinNoiseProps, attributs + asmdef
│   │   ├── Editor/                          # Inspecteurs personnalisés et drawers de titres + asmdef
│   │   ├── Icons/                           # Icônes des composants
│   │   └── README.md                        # Guide de démarrage rapide (EN / FR)
│   ├── Demo/
│   │   ├── Scenes/PerlinNoiseDemo.unity     # Scène de démonstration
│   │   ├── Terrain/DemoTerrainData.asset    # TerrainData utilisé par la démo
│   │   └── Materials/                       # Matériau et Shader Graph de l'eau
│   ├── ThirdParty/                          # (non versionné) LowPoly Forest - Lite, à importer soi-même
│   ├── Settings/                            # Assets URP et profils de volume
│   └── InputSystem_Actions.inputactions
├── Packages/                                # Manifeste et lock des packages
├── ProjectSettings/                         # Paramètres du projet Unity
├── LICENSE
└── README.md
```

### Installation

#### Option A — Ouvrir le projet complet

1. Cloner le repository :
   ```bash
   git clone https://github.com/Ritail/Unity_3D_Procedural_Terrain_Toolkit.git
   ```
   ou le télécharger depuis GitHub : **Code → Download ZIP**.
2. Ouvrir **Unity Hub → Add → Add project from disk** et sélectionner le dossier cloné.
3. L'ouvrir avec Unity **6000.0.30f1** (Unity Hub propose d'installer cette version si elle est absente). Unity restaure automatiquement les packages listés dans `Packages/manifest.json` à la première ouverture.

#### Assets de la démo (LowPoly Forest - Lite)

La scène de démonstration utilise des arbres du pack **LowPoly Forest - Lite** de l'Asset Store. Sa licence n'autorise pas la redistribution des fichiers, ils **ne sont donc pas dans ce repository**. L'outil lui-même n'en a pas besoin : seule la scène de démonstration les utilise.

Sans le pack, la démo s'ouvre et le terrain se génère quand même, mais le composant `Perlin Noise Props` a des emplacements de prefabs vides (*Missing*) et ne crée rien.

Pour avoir la démo complète :

1. Récupérer **LowPoly Forest - Lite** sur l'[Unity Asset Store](https://assetstore.unity.com/) (rechercher son nom) et l'ajouter à ses assets.
2. Dans Unity : **Window → Package Manager → My Assets**, sélectionner **LowPoly Forest - Lite**, puis **Download** et **Import**.
3. Importer au minimum `Models/Trees`, `Prefabs/Trees`, `Materials` et `Textures`. L'import peut se faire n'importe où dans `Assets` — Unity conserve les identifiants d'origine des assets, la scène de démo retrouve donc les arbres automatiquement. Pour respecter l'organisation du projet, déplacer le dossier importé dans `Assets/ThirdParty/` (ce dossier est ignoré par Git).
4. Rouvrir `Assets/Demo/Scenes/PerlinNoiseDemo.unity` : les emplacements de prefabs sont de nouveau remplis.

Il est aussi possible d'utiliser n'importe quels autres prefabs : les glisser dans la liste **Prefabs** de `Perlin Noise Props`.

#### Option B — Importer uniquement l'outil dans un autre projet

1. **Copier le dossier** `Assets/PerlinNoiseGenerator` dans le dossier `Assets` du projet cible.
2. **Unity Package** : dans ce projet, clic droit sur le dossier `PerlinNoiseGenerator` → *Export Package...*, puis importer le `.unitypackage` dans l'autre projet (*Assets → Import Package → Custom Package...*).

### Utilisation

#### Scène de démonstration

1. Importer d'abord les arbres de la démo (voir [Assets de la démo](#assets-de-la-démo-lowpoly-forest---lite)), puis ouvrir `Assets/Demo/Scenes/PerlinNoiseDemo.unity`.
2. Sélectionner l'objet `Terrain` et modifier le **Seed**, le **Noise Scale** ou l'**Amplitude** d'une couche : avec **Realtime Update** actif, le terrain se met à jour instantanément.
3. Cliquer sur **Regenerate Props** dans le composant `Perlin Noise Props` pour prévisualiser la forêt en Edit Mode, ou appuyer sur **Play**.

#### Mise en place dans une nouvelle scène

1. Créer un terrain : **GameObject → 3D Object → Terrain**.
2. Ajouter **Add Component → Perlin Noise Generator → Perlin Noise Terrain**.
3. Ajouter des couches de bruit. Pour chacune, régler une **Area** (en cellules de heightmap, ex. `0 → 257` pour tout le terrain — l'inspecteur affiche la résolution de la heightmap), un **Noise Scale** et une **Amplitude**.
4. Cliquer sur **Generate Terrain**, ou laisser **Realtime Update** actif.
5. Ajouter un **Perlin Noise Generator → Perlin Noise Props** par type de prop. Remplir la liste **Prefabs**, puis régler **Cluster Size**, **Ground Fertility** et les **Height Limits**.
6. Utiliser **Regenerate Props** / **Clear Props** pour prévisualiser en Edit Mode ; les props sont générés automatiquement au Play.

#### Réglages de l'inspecteur

**Perlin Noise Terrain**

| Catégorie | Réglage | Effet |
|---|---|---|
| **Update Settings** | Realtime Update | Régénère le terrain à chaque modification dans l'inspecteur. |
| **Noise Layers** | Layer Name | Nom servant uniquement à retrouver la couche dans la liste. |
| | Seed | Change le motif du bruit. Même seed = même terrain. |
| | Noise Scale | Taille des reliefs : petit = beaucoup de bosses, grand = larges collines douces (0,01–100). |
| | Amplitude | Force de hauteur de la couche ; négatif = creuse (-1–1). Les couches sont moyennées. |
| | Area X / Area Z | Début et fin de la couche, en cellules de heightmap. Une zone vide désactive la couche. |
| | Smooth / Linear Blend Width | Largeur du fondu en S / linéaire sur les bords de la zone (0 = bord net). |

**Perlin Noise Props**

| Catégorie | Réglage | Effet |
|---|---|---|
| **Prefabs** | Prefabs | Prefabs choisis au hasard pour chaque prop. |
| | Props Parent | Parent des props créés (vide = cet objet). |
| **Generation** | Seed | Change la disposition des props. |
| | Cluster Size | Taille des zones fertiles : petit = éparpillé, grand = grandes forêts et grandes clairières. |
| | Ground Fertility | Quantité de sol pouvant accueillir des props (0 = aucun). |
| | Position Jitter | Décalage aléatoire de chaque prop, en mètres. |
| | Max Props | Limite de sécurité (10 000 par défaut). |
| | Min / Max Height | Les props n'apparaissent qu'entre ces hauteurs de terrain (mètres). |
| **Update Settings** | Realtime Update | En Play Mode, régénère les props à chaque modification ou quand le terrain est régénéré. |

### Dépendances

| Portée | Dépendance |
|---|---|
| Outil Perlin Noise Generator | `com.unity.modules.terrain` 1.0.0 (module intégré) — seule dépendance |
| Projet complet (packages principaux) | `com.unity.render-pipelines.universal` 17.0.3, `com.unity.inputsystem` 1.11.2, `com.unity.ai.navigation` 2.0.5, `com.unity.ugui` 2.0.0, `com.unity.test-framework` 1.4.5, `com.unity.timeline` 1.8.7 |

La liste complète se trouve dans [`Packages/manifest.json`](Packages/manifest.json).

### Crédits et licence

- **Auteur :** [Ritail](https://github.com/Ritail)
- **Techniques utilisées :** bruit de Perlin en couches (`Mathf.PerlinNoise`), fondu des bords par SmoothStep, dispersion par densité de bruit.
- **Assets tiers :** arbres low-poly issus de *LowPoly Forest - Lite* (Unity Asset Store), utilisés uniquement par la scène de démonstration. Non inclus dans ce repository et ne faisant pas partie de l'outil ; soumis à la licence de l'Unity Asset Store.
- **Licence :** le code est distribué sous [licence MIT](LICENSE) — Copyright (c) 2026 Ritail.
