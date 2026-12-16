using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace PerlinNoiseGenerator
{
    /// <summary>
    /// [EN] Generates the heights of a Unity Terrain by stacking several Perlin noise layers.
    /// Each layer can cover the whole terrain or only an area, with soft edges.
    /// [FR] Génère les hauteurs d'un Terrain Unity en empilant plusieurs couches de bruit de Perlin.
    /// Chaque couche peut couvrir tout le terrain ou seulement une zone, avec des bords adoucis.
    /// </summary>
    [RequireComponent(typeof(Terrain))]
    [ExecuteAlways]
    [AddComponentMenu("Perlin Noise Generator/Perlin Noise Terrain")]
    public class PerlinNoiseTerrain : MonoBehaviour
    {
        private const float MinNoiseScale = 0.01f;
        private const int SeedRange = 100001;

        [MainTitle("⚙️ Update Settings")]
        [Tooltip("EN: Regenerate the terrain every time a value is changed in the inspector.\nFR: Régénère le terrain à chaque modification d'une valeur dans l'inspecteur.")]
        [FormerlySerializedAs("_isRealtimeUpdateActive")]
        [SerializeField] private bool _isRealtimeUpdateActive = true;

        [MainTitle("🗻 Noise Layers")]
        [Tooltip("EN: Noise layers added together to build the terrain. Their result is averaged.\nFR: Couches de bruit additionnées pour construire le terrain. Leur résultat est moyenné.")]
        [FormerlySerializedAs("_parameters")]
        [SerializeField] private List<TerrainNoiseLayer> _noiseLayers = new List<TerrainNoiseLayer>();

        private Terrain _terrain;

        /// <summary>
        /// [EN] Raised after the heights have been written into the terrain (used by <see cref="PerlinNoiseProps"/> to follow the terrain).
        /// [FR] Déclenché après l'écriture des hauteurs dans le terrain (utilisé par <see cref="PerlinNoiseProps"/> pour suivre le terrain).
        /// </summary>
        public event Action Generated;

        /// <summary>
        /// [EN] Terrain component this script writes into (cached on first use).
        /// [FR] Composant Terrain dans lequel ce script écrit (mis en cache à la première utilisation).
        /// </summary>
        private Terrain TargetTerrain => _terrain != null ? _terrain : _terrain = GetComponent<Terrain>();

        /// <summary>
        /// [EN] Heightmap resolution of the terrain: the maximum value of an Area.
        /// [FR] Résolution de la heightmap du terrain : la valeur maximale d'une Area.
        /// </summary>
        public int HeightmapResolution => TargetTerrain.terrainData != null ? TargetTerrain.terrainData.heightmapResolution : 0;

        private void Start()
        {
            // EN: In Edit Mode the TerrainData asset is only rewritten when Realtime Update is on.
            // FR: En Edit Mode, l'asset TerrainData n'est réécrit que si Realtime Update est actif.
            if (Application.isPlaying || _isRealtimeUpdateActive)
            {
                Generate();
            }
        }

        private void OnValidate()
        {
            if (!_isRealtimeUpdateActive)
            {
                return;
            }

#if UNITY_EDITOR
            // EN: Heights can't be written during OnValidate, so the generation is delayed to the next editor tick.
            // FR: Les hauteurs ne peuvent pas être écrites pendant OnValidate, la génération est donc reportée au prochain tick de l'éditeur.
            UnityEditor.EditorApplication.delayCall -= GenerateIfAlive;
            UnityEditor.EditorApplication.delayCall += GenerateIfAlive;
#endif
        }

        /// <summary>
        /// [EN] Brings any seed into a range where float precision stays good (huge seeds used to give a flat result).
        /// Seeds between -100000 and 100000 are unchanged.
        /// [FR] Ramène n'importe quelle seed dans une plage où la précision des floats reste bonne (les très grandes seeds donnaient un résultat plat).
        /// Les seeds entre -100000 et 100000 ne changent pas.
        /// </summary>
        public static int ToNoiseOffset(int seed)
        {
            return seed % SeedRange;
        }

        private void GenerateIfAlive()
        {
            if (this != null && isActiveAndEnabled)
            {
                Generate();
            }
        }

        /// <summary>
        /// [EN] Computes every noise layer and writes the result into the terrain heightmap.
        /// [FR] Calcule chaque couche de bruit et écrit le résultat dans la heightmap du terrain.
        /// </summary>
        [ContextMenu("Generate Terrain")]
        public void Generate()
        {
            TerrainData terrainData = TargetTerrain.terrainData;
            if (terrainData == null)
            {
                Debug.LogWarning($"[{nameof(PerlinNoiseTerrain)}] No TerrainData assigned on {name}.", this);
                return;
            }

            int resolution = terrainData.heightmapResolution;
            // EN: Unity heightmaps are indexed [z, x].
            // FR: Les heightmaps Unity sont indexées [z, x].
            float[,] heights = new float[resolution, resolution];

            // EN: Layers with an empty area are ignored, so adding a new layer does not flatten the others.
            // FR: Les couches avec une zone vide sont ignorées, ajouter une couche ne réduit donc pas les autres.
            List<TerrainNoiseLayer> activeLayers = _noiseLayers.FindAll(layer => layer.HasArea);
            foreach (TerrainNoiseLayer layer in activeLayers)
            {
                AddLayer(heights, layer, resolution, layer.Amplitude / activeLayers.Count);
            }

            terrainData.SetHeights(0, 0, heights);
            Generated?.Invoke();
        }

        /// <summary>
        /// [EN] Adds one noise layer to the heights array, limited to the layer area.
        /// [FR] Ajoute une couche de bruit au tableau de hauteurs, limitée à la zone de la couche.
        /// </summary>
        private static void AddLayer(float[,] heights, TerrainNoiseLayer layer, int resolution, float weight)
        {
            float noiseScale = Mathf.Max(layer.NoiseScale, MinNoiseScale);
            int seed = ToNoiseOffset(layer.Seed);

            int minX = Mathf.Clamp(layer.AreaX.x, 0, resolution);
            int maxX = Mathf.Clamp(layer.AreaX.y, 0, resolution);
            int minZ = Mathf.Clamp(layer.AreaZ.x, 0, resolution);
            int maxZ = Mathf.Clamp(layer.AreaZ.y, 0, resolution);

            for (int x = minX; x < maxX; x++)
            {
                for (int z = minZ; z < maxZ; z++)
                {
                    float noise = Mathf.PerlinNoise((seed + x) / noiseScale, (seed + z) / noiseScale);

                    float edgeFactor = GetEdgeFactor(x, layer.AreaX, layer.SmoothBlendWidth, true)
                                     * GetEdgeFactor(z, layer.AreaZ, layer.SmoothBlendWidth, true)
                                     * GetEdgeFactor(x, layer.AreaX, layer.LinearBlendWidth, false)
                                     * GetEdgeFactor(z, layer.AreaZ, layer.LinearBlendWidth, false);

                    heights[z, x] += noise * weight * edgeFactor;
                }
            }
        }

        /// <summary>
        /// [EN] Returns 0 on the area border and 1 once <paramref name="blendWidth"/> cells inside it.
        /// [FR] Renvoie 0 sur le bord de la zone et 1 à <paramref name="blendWidth"/> cellules à l'intérieur.
        /// </summary>
        /// <param name="index">[EN] Cell index on one axis. [FR] Index de la cellule sur un axe.</param>
        /// <param name="area">[EN] Area start (x) and end (y). [FR] Début (x) et fin (y) de la zone.</param>
        /// <param name="blendWidth">[EN] Width of the fade, in cells. [FR] Largeur du fondu, en cellules.</param>
        /// <param name="isSmooth">[EN] SmoothStep curve if true, linear otherwise. [FR] Courbe SmoothStep si vrai, linéaire sinon.</param>
        private static float GetEdgeFactor(int index, Vector2Int area, float blendWidth, bool isSmooth)
        {
            if (blendWidth <= 0f)
            {
                return 1f;
            }

            float distanceToEdge = Mathf.Min(index - area.x, area.y - index);
            float progress = Mathf.Clamp01(distanceToEdge / blendWidth);
            return isSmooth ? Mathf.SmoothStep(0f, 1f, progress) : progress;
        }
    }

    /// <summary>
    /// [EN] Settings of one Perlin noise layer of <see cref="PerlinNoiseTerrain"/>.
    /// [FR] Réglages d'une couche de bruit de Perlin de <see cref="PerlinNoiseTerrain"/>.
    /// </summary>
    [Serializable]
    public struct TerrainNoiseLayer
    {
        [SubTitle("🌱 Seed")]
        [Tooltip("EN: Name of the layer, only used to find it in the list.\nFR: Nom de la couche, sert uniquement à la retrouver dans la liste.")]
        [FormerlySerializedAs("SeedName")]
        public string LayerName;

        [Tooltip("EN: Changes the noise pattern. Same seed = same terrain.\nFR: Change le motif du bruit. Même seed = même terrain.")]
        public int Seed;

        [SubTitle("📡 Perlin Noise")]
        [Tooltip("EN: Size of the hills. Small = many small bumps, large = wide smooth hills.\nFR: Taille des reliefs. Petit = beaucoup de petites bosses, grand = larges collines douces.")]
        [FormerlySerializedAs("Frequency")]
        [Range(0.01f, 100f)] public float NoiseScale;

        [Tooltip("EN: Height strength of the layer. Negative values dig into the terrain.\nFR: Force de hauteur de la couche. Les valeurs négatives creusent le terrain.")]
        [FormerlySerializedAs("Scope")]
        [Range(-1f, 1f)] public float Amplitude;

        [SubTitle("📏 Area (heightmap cells)")]
        [Tooltip("EN: Start (x) and end (y) of the layer on the X axis, in heightmap cells.\nFR: Début (x) et fin (y) de la couche sur l'axe X, en cellules de heightmap.")]
        [FormerlySerializedAs("SizeX")]
        public Vector2Int AreaX;

        [Tooltip("EN: Start (x) and end (y) of the layer on the Z axis, in heightmap cells.\nFR: Début (x) et fin (y) de la couche sur l'axe Z, en cellules de heightmap.")]
        [FormerlySerializedAs("SizeZ")]
        public Vector2Int AreaZ;

        [SubTitle("🎨 Edge Blending")]
        [Tooltip("EN: Width of a smooth (S-curve) fade on the area edges. 0 = hard edge.\nFR: Largeur d'un fondu doux (courbe en S) sur les bords de la zone. 0 = bord net.")]
        [FormerlySerializedAs("BlendingSmooth")]
        [Range(0f, 30f)] public float SmoothBlendWidth;

        [Tooltip("EN: Width of a linear fade on the area edges. 0 = hard edge.\nFR: Largeur d'un fondu linéaire sur les bords de la zone. 0 = bord net.")]
        [FormerlySerializedAs("BlendingLerp")]
        [Range(0f, 30f)] public float LinearBlendWidth;

        /// <summary>
        /// [EN] True when the area covers at least one cell and the layer has an effect.
        /// [FR] Vrai quand la zone couvre au moins une cellule et que la couche a un effet.
        /// </summary>
        public bool HasArea => AreaX.y > AreaX.x && AreaZ.y > AreaZ.x && AreaX.y > 0 && AreaZ.y > 0;
    }
}
