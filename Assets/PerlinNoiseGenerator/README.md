# Perlin Noise Generator

## EN
1. Add **Perlin Noise Terrain** (`Add Component > Perlin Noise Generator`) on a GameObject with a `Terrain`.
2. Add noise layers. For each one set an **Area** (heightmap cells, e.g. `0 → 257`), a **Noise Scale** and an **Amplitude**.
3. Press **Generate Terrain**, or keep **Realtime Update** on to see each change live.
4. Add one **Perlin Noise Props** per kind of prop (trees, rocks, grass...). Fill the prefab list, then tune
   **Cluster Size**, **Ground Fertility** and the **Height Limits**.
5. Props spawn on Play. Use **Regenerate Props** / **Clear Props** to preview them in Edit Mode.

6. **Max Props** is a safety limit (default 10000) so a high fertility never freezes Unity.
7. In Play Mode, props follow the terrain: regenerating the terrain places them again.

Same seed + same settings = same world.

To export: right-click the `PerlinNoiseGenerator` folder > **Export Package...**

## FR
1. Ajoutez **Perlin Noise Terrain** (`Add Component > Perlin Noise Generator`) sur un GameObject possédant un `Terrain`.
2. Ajoutez des couches de bruit. Pour chacune, réglez une **Area** (en cellules de heightmap, ex. `0 → 257`), un **Noise Scale** et une **Amplitude**.
3. Cliquez sur **Generate Terrain**, ou laissez **Realtime Update** actif pour voir chaque changement en direct.
4. Ajoutez un **Perlin Noise Props** par type de prop (arbres, rochers, herbe...). Remplissez la liste de prefabs, puis réglez
   **Cluster Size**, **Ground Fertility** et les **Height Limits**.
5. Les props sont créés au Play. Utilisez **Regenerate Props** / **Clear Props** pour les prévisualiser en Edit Mode.

6. **Max Props** est une limite de sécurité (10000 par défaut) pour qu'une fertilité élevée ne bloque jamais Unity.
7. En Play Mode, les props suivent le terrain : régénérer le terrain les replace.

Même seed + mêmes réglages = même monde.

Pour exporter : clic droit sur le dossier `PerlinNoiseGenerator` > **Export Package...**
