using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace PerlinNoiseGenerator
{
    /// <summary>
    /// [EN] Scatters prefabs (trees, rocks, grass...) on a Terrain using Perlin noise.
    /// Props appear in "fertile" patches and only between a minimum and a maximum height.
    /// [FR] Disperse des prefabs (arbres, rochers, herbe...) sur un Terrain avec du bruit de Perlin.
    /// Les props apparaissent dans des zones "fertiles" et seulement entre une hauteur minimale et maximale.
    /// </summary>
    [RequireComponent(typeof(Terrain))]
    [DefaultExecutionOrder(100)] // EN: After PerlinNoiseTerrain, so props use the new heights. FR: Après PerlinNoiseTerrain, pour utiliser les nouvelles hauteurs.
    [AddComponentMenu("Perlin Noise Generator/Perlin Noise Props")]
    public class PerlinNoiseProps : MonoBehaviour
    {
        private const float MinClusterSize = 0.01f;
        private const int MaxPropsLimit = 50000;

        [MainTitle("🔮 Prefabs")]
        [Tooltip("EN: Prefabs picked at random for each prop.\nFR: Prefabs choisis au hasard pour chaque prop.")]
        [FormerlySerializedAs("_prefabs")]
        [SerializeField] private List<GameObject> _prefabs = new List<GameObject>();

        [Tooltip("EN: Parent of the spawned props. Leave empty to use this object.\nFR: Parent des props créés. Laisser vide pour utiliser cet objet.")]
        [FormerlySerializedAs("_parents")]
        [SerializeField] private GameObject _propsParent;

        [MainTitle("🌍 Generation")]
        [SubTitle("🌱 Seed")]
        [Tooltip("EN: Changes the props layout. Same seed = same result.\nFR: Change la disposition des props. Même seed = même résultat.")]
        [FormerlySerializedAs("_seed")]
        [SerializeField] private int _seed;

        [SubTitle("🌳 Clusters")]
        [Tooltip("EN: Size of the fertile patches. Small = scattered props, large = big forests and big empty areas.\nFR: Taille des zones fertiles. Petit = props éparpillés, grand = grandes forêts et grandes zones vides.")]
        [FormerlySerializedAs("_density")]
        [Range(0.01f, 10f)] [SerializeField] private float _clusterSize = 1f;

        [Tooltip("EN: How much of the ground can host props. 0 = none, higher = more props.\nFR: Quantité de sol pouvant accueillir des props. 0 = aucun, plus haut = plus de props.")]
        [FormerlySerializedAs("_groundFertility")]
        [Range(0f, 5f)] [SerializeField] private float _groundFertility = 1.5f;

        [Tooltip("EN: Random offset applied to each prop position, in meters.\nFR: Décalage aléatoire appliqué à la position de chaque prop, en mètres.")]
        [Range(0f, 5f)] [SerializeField] private float _positionJitter = 1.5f;

        [Tooltip("EN: Safety limit: generation stops after this many props, to avoid freezing Unity.\nFR: Limite de sécurité : la génération s'arrête après ce nombre de props, pour éviter de bloquer Unity.")]
        [Range(1, MaxPropsLimit)] [SerializeField] private int _maxProps = 10000;

        [SubTitle("⛰️ Height Limits")]
        [Tooltip("EN: Props are not spawned below this terrain height (meters).\nFR: Aucun prop n'est créé sous cette hauteur de terrain (mètres).")]
        [FormerlySerializedAs("_minHeight")]
        [SerializeField] private float _minHeight;

        [Tooltip("EN: Props are not spawned above this terrain height (meters).\nFR: Aucun prop n'est créé au-dessus de cette hauteur de terrain (mètres).")]
        [FormerlySerializedAs("_maxHeight")]
        [SerializeField] private float _maxHeight = 100f;

        [MainTitle("⚙️ Update Settings")]
        [Tooltip("EN: In Play Mode, regenerate the props when a value is changed in the inspector or when the terrain is regenerated.\nFR: En Play Mode, régénère les props quand une valeur est modifiée dans l'inspecteur ou quand le terrain est régénéré.")]
        [SerializeField] private bool _isRealtimeUpdateActive = true;

        // EN: Serialized so props generated in Edit Mode can still be cleared later.
        // FR: Sérialisée pour que les props générés en Edit Mode puissent être supprimés plus tard.
        [SerializeField, HideInInspector] private List<GameObject> _spawnedProps = new List<GameObject>();

        // EN: Component that spawned the props of the list. If the values are pasted on another component, that copy must not destroy them.
        // FR: Composant qui a créé les props de la liste. Si les valeurs sont collées sur un autre composant, cette copie ne doit pas les détruire.
        [SerializeField, HideInInspector] private PerlinNoiseProps _spawnedPropsOwner;

        private Terrain _terrain;
        private PerlinNoiseTerrain _terrainGenerator;
        private bool _isDirty;

        /// <summary>
        /// [EN] Terrain the props are placed on (cached on first use).
        /// [FR] Terrain sur lequel les props sont placés (mis en cache à la première utilisation).
        /// </summary>
        private Terrain TargetTerrain => _terrain != null ? _terrain : _terrain = GetComponent<Terrain>();

        /// <summary>
        /// [EN] Number of props currently spawned.
        /// [FR] Nombre de props actuellement créés.
        /// </summary>
        public int SpawnedCount => _spawnedProps.Count;

        private void OnEnable()
        {
            // EN: Follow the terrain: when it is regenerated, the props are placed again on the new heights.
            // FR: Suivre le terrain : quand il est régénéré, les props sont replacés sur les nouvelles hauteurs.
            _terrainGenerator = GetComponent<PerlinNoiseTerrain>();
            if (_terrainGenerator != null)
            {
                _terrainGenerator.Generated += OnTerrainGenerated;
            }
        }

        private void OnDisable()
        {
            if (_terrainGenerator != null)
            {
                _terrainGenerator.Generated -= OnTerrainGenerated;
            }
        }

        private void Start()
        {
            Regenerate();
        }

        private void OnTerrainGenerated()
        {
            _isDirty = _isRealtimeUpdateActive && Application.isPlaying;
        }

        private void OnValidate()
        {
            _maxHeight = Mathf.Max(_maxHeight, _minHeight);
            _isDirty = _isRealtimeUpdateActive && Application.isPlaying;
        }

        private void Update()
        {
            if (_isDirty)
            {
                _isDirty = false;
                Regenerate();
            }
        }

        /// <summary>
        /// [EN] Removes the current props and spawns a new set.
        /// [FR] Supprime les props actuels et en crée un nouveau jeu.
        /// </summary>
        [ContextMenu("Regenerate Props")]
        public void Regenerate()
        {
            Clear();
            Generate();
            _isDirty = false;
        }

        /// <summary>
        /// [EN] Destroys every prop spawned by this component.
        /// [FR] Détruit tous les props créés par ce composant.
        /// </summary>
        [ContextMenu("Clear Props")]
        public void Clear()
        {
            bool isOwner = _spawnedPropsOwner == null || _spawnedPropsOwner == this;
            foreach (GameObject prop in _spawnedProps)
            {
                if (prop == null || !isOwner)
                {
                    continue;
                }

                if (Application.isPlaying)
                {
                    Destroy(prop);
                }
                else
                {
                    DestroyImmediate(prop);
                }
            }

            _spawnedProps.Clear();
            _spawnedPropsOwner = this;
        }

        /// <summary>
        /// [EN] Spawns props on the terrain. Call <see cref="Clear"/> first to avoid duplicates.
        /// [FR] Crée les props sur le terrain. Appeler <see cref="Clear"/> avant pour éviter les doublons.
        /// </summary>
        public void Generate()
        {
            TerrainData terrainData = TargetTerrain.terrainData;
            List<GameObject> validPrefabs = _prefabs == null ? new List<GameObject>() : _prefabs.FindAll(prefab => prefab != null);
            if (terrainData == null || validPrefabs.Count == 0)
            {
                Debug.LogWarning($"[{nameof(PerlinNoiseProps)}] Missing TerrainData or prefabs on {name}.", this);
                return;
            }

            // EN: Seeded random so the same settings always give the same result.
            // FR: Aléatoire initialisé avec la seed pour que les mêmes réglages donnent toujours le même résultat.
            System.Random random = new System.Random(_seed);
            int seedOffset = PerlinNoiseTerrain.ToNoiseOffset(_seed);
            _spawnedPropsOwner = this;
            Transform parent = _propsParent != null ? _propsParent.transform : transform;
            Vector3 terrainOrigin = TargetTerrain.GetPosition();
            Vector3 terrainSize = terrainData.size;
            int resolution = terrainData.heightmapResolution;
            float clusterSize = Mathf.Max(_clusterSize, MinClusterSize);

            for (int x = 0; x < resolution; x++)
            {
                for (int z = 0; z < resolution; z++)
                {
                    float noise = Mathf.PerlinNoise(seedOffset + x / clusterSize, seedOffset + z / clusterSize);
                    if (noise * _groundFertility < 1f)
                    {
                        continue;
                    }

                    // EN: Clamped so the jitter never pushes a prop off the terrain edge.
                    // FR: Limité pour que le décalage ne pousse jamais un prop hors du bord du terrain.
                    float localX = Mathf.Clamp(x / (float)(resolution - 1) * terrainSize.x + RandomRange(random, -_positionJitter, _positionJitter), 0f, terrainSize.x);
                    float localZ = Mathf.Clamp(z / (float)(resolution - 1) * terrainSize.z + RandomRange(random, -_positionJitter, _positionJitter), 0f, terrainSize.z);
                    Vector3 position = terrainOrigin + new Vector3(localX, 0f, localZ);

                    float height = TargetTerrain.SampleHeight(position);
                    if (height < _minHeight || height > _maxHeight)
                    {
                        continue;
                    }

                    GameObject prefab = validPrefabs[random.Next(validPrefabs.Count)];
                    position.y = terrainOrigin.y + height;
                    Quaternion rotation = Quaternion.Euler(0f, RandomRange(random, 0f, 360f), 0f);
                    _spawnedProps.Add(SpawnProp(prefab, position, rotation, parent));

                    if (_spawnedProps.Count >= _maxProps)
                    {
                        Debug.LogWarning($"[{nameof(PerlinNoiseProps)}] Max Props ({_maxProps}) reached on {name}: lower Ground Fertility or raise Max Props.", this);
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// [EN] Instantiates a prop. In Edit Mode the prefab link is kept, so prefab changes still apply.
        /// [FR] Instancie un prop. En Edit Mode le lien au prefab est conservé, les modifications du prefab s'appliquent donc toujours.
        /// </summary>
        private static GameObject SpawnProp(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying && UnityEditor.PrefabUtility.IsPartOfPrefabAsset(prefab))
            {
                GameObject instance = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab, parent);
                instance.transform.SetPositionAndRotation(position, rotation);
                return instance;
            }
#endif
            return Instantiate(prefab, position, rotation, parent);
        }

        private static float RandomRange(System.Random random, float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }
    }
}
