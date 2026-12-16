using UnityEditor;
using UnityEngine;

namespace PerlinNoiseGenerator.EditorTools
{
    /// <summary>
    /// [EN] Shared drawing code for the main and sub titles.
    /// [FR] Code de dessin commun aux titres principaux et aux sous-titres.
    /// </summary>
    internal static class InspectorTitleRenderer
    {
        private const float TopSpacing = 8f;
        private const float BottomSpacing = 2f;

        /// <summary>
        /// [EN] Total height used by a title of the given font size.
        /// [FR] Hauteur totale occupée par un titre de la taille de police donnée.
        /// </summary>
        public static float GetHeight(int fontSize)
        {
            return TopSpacing + fontSize + 6f + BottomSpacing;
        }

        /// <summary>
        /// [EN] Draws a bold colored title in the given rect.
        /// [FR] Dessine un titre gras et coloré dans le rectangle donné.
        /// </summary>
        public static void Draw(Rect position, string text, int fontSize, Color color)
        {
            GUIStyle style = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = fontSize,
                normal = { textColor = color }
            };

            position.yMin += TopSpacing;
            position.yMax -= BottomSpacing;
            EditorGUI.LabelField(EditorGUI.IndentedRect(position), text, style);
        }
    }

    /// <summary>
    /// [EN] Draws <see cref="MainTitleAttribute"/> in the inspector.
    /// [FR] Dessine <see cref="MainTitleAttribute"/> dans l'inspecteur.
    /// </summary>
    [CustomPropertyDrawer(typeof(MainTitleAttribute))]
    public class MainTitleDrawer : DecoratorDrawer
    {
        public override float GetHeight()
        {
            return InspectorTitleRenderer.GetHeight(InspectorTitleStyle.MainTitleSize);
        }

        public override void OnGUI(Rect position)
        {
            MainTitleAttribute title = (MainTitleAttribute)attribute;
            InspectorTitleRenderer.Draw(position, title.Text, InspectorTitleStyle.MainTitleSize, InspectorTitleStyle.MainTitleColor);
        }
    }

    /// <summary>
    /// [EN] Draws <see cref="SubTitleAttribute"/> in the inspector.
    /// [FR] Dessine <see cref="SubTitleAttribute"/> dans l'inspecteur.
    /// </summary>
    [CustomPropertyDrawer(typeof(SubTitleAttribute))]
    public class SubTitleDrawer : DecoratorDrawer
    {
        public override float GetHeight()
        {
            return InspectorTitleRenderer.GetHeight(InspectorTitleStyle.SubTitleSize);
        }

        public override void OnGUI(Rect position)
        {
            SubTitleAttribute title = (SubTitleAttribute)attribute;
            InspectorTitleRenderer.Draw(position, title.Text, InspectorTitleStyle.SubTitleSize, InspectorTitleStyle.SubTitleColor);
        }
    }
}
