using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PerlinNoiseGenerator.EditorTools
{
    /// <summary>
    /// [EN] Inspector of <see cref="PerlinNoiseTerrain"/>: default fields plus a "Generate" button.
    /// [FR] Inspecteur de <see cref="PerlinNoiseTerrain"/> : champs par défaut plus un bouton "Générer".
    /// </summary>
    [CustomEditor(typeof(PerlinNoiseTerrain))]
    public class PerlinNoiseTerrainEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox(
                "EN: Add noise layers, then press Generate (or keep Realtime Update on).\n" +
                "FR : Ajoutez des couches de bruit, puis cliquez sur Generate (ou gardez Realtime Update actif).",
                MessageType.Info);

            PerlinNoiseTerrain mainTerrain = (PerlinNoiseTerrain)target;
            EditorGUILayout.LabelField(
                $"Heightmap resolution: {mainTerrain.HeightmapResolution}  = max value of Area X / Area Z",
                EditorStyles.miniLabel);

            DrawDefaultInspector();

            EditorGUILayout.Space(10f);
            if (GUILayout.Button("Generate Terrain", GUILayout.Height(30f)))
            {
                foreach (Object selected in targets)
                {
                    PerlinNoiseTerrain terrain = (PerlinNoiseTerrain)selected;
                    TerrainData terrainData = terrain.GetComponent<Terrain>().terrainData;
                    if (terrainData != null)
                    {
                        Undo.RegisterCompleteObjectUndo(terrainData, "Generate Terrain");
                    }

                    terrain.Generate();
                }
            }
        }
    }

    /// <summary>
    /// [EN] Inspector of <see cref="PerlinNoiseProps"/>: default fields plus "Regenerate" and "Clear" buttons usable in Edit Mode.
    /// [FR] Inspecteur de <see cref="PerlinNoiseProps"/> : champs par défaut plus des boutons "Régénérer" et "Vider" utilisables en Edit Mode.
    /// </summary>
    [CustomEditor(typeof(PerlinNoiseProps))]
    public class PerlinNoisePropsEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox(
                "EN: Props are spawned on Play. Use the buttons to preview them in Edit Mode.\n" +
                "FR : Les props sont créés au Play. Utilisez les boutons pour les prévisualiser en Edit Mode.",
                MessageType.Info);

            DrawDefaultInspector();

            EditorGUILayout.Space(10f);
            EditorGUILayout.LabelField($"Spawned props: {((PerlinNoiseProps)target).SpawnedCount}", EditorStyles.miniLabel);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Regenerate Props", GUILayout.Height(30f)))
                {
                    foreach (Object selected in targets)
                    {
                        PerlinNoiseProps props = (PerlinNoiseProps)selected;
                        props.Regenerate();
                        MarkDirty(props);
                    }
                }

                if (GUILayout.Button("Clear Props", GUILayout.Height(30f)))
                {
                    foreach (Object selected in targets)
                    {
                        PerlinNoiseProps props = (PerlinNoiseProps)selected;
                        props.Clear();
                        MarkDirty(props);
                    }
                }
            }
        }

        private static void MarkDirty(PerlinNoiseProps props)
        {
            if (Application.isPlaying)
            {
                return;
            }

            EditorUtility.SetDirty(props);
            EditorSceneManager.MarkSceneDirty(props.gameObject.scene);
        }
    }
}
