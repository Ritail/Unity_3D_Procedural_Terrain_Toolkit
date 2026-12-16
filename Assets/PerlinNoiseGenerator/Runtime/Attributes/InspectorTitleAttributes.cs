using UnityEngine;

namespace PerlinNoiseGenerator
{
    /// <summary>
    /// [EN] Shared colors and sizes of the inspector titles. Change them here to restyle every title of the package.
    /// [FR] Couleurs et tailles partagées des titres de l'inspecteur. Modifiez-les ici pour changer le style de tous les titres du package.
    /// </summary>
    public static class InspectorTitleStyle
    {
        /// <summary>
        /// [EN] Font size of main titles.
        /// [FR] Taille de police des titres principaux.
        /// </summary>
        public const int MainTitleSize = 16;

        /// <summary>
        /// [EN] Font size of sub titles.
        /// [FR] Taille de police des sous-titres.
        /// </summary>
        public const int SubTitleSize = 12;

        /// <summary>
        /// [EN] Color of main titles (warm orange).
        /// [FR] Couleur des titres principaux (orange chaud).
        /// </summary>
        public static readonly Color MainTitleColor = new Color(1f, 0.62f, 0.2f);

        /// <summary>
        /// [EN] Color of sub titles, a lighter shade of the main title color.
        /// [FR] Couleur des sous-titres, une teinte plus claire de la couleur des titres principaux.
        /// </summary>
        public static readonly Color SubTitleColor = new Color(1f, 0.8f, 0.55f);
    }

    /// <summary>
    /// [EN] Draws a large colored section title above a field (replaces [Header] for main sections).
    /// [FR] Affiche un grand titre de section coloré au-dessus d'un champ (remplace [Header] pour les sections principales).
    /// </summary>
    public class MainTitleAttribute : PropertyAttribute
    {
        /// <summary>
        /// [EN] Text of the title.
        /// [FR] Texte du titre.
        /// </summary>
        public readonly string Text;

        /// <summary>
        /// [EN] Creates a main title.
        /// [FR] Crée un titre principal.
        /// </summary>
        /// <param name="text">[EN] Title text. [FR] Texte du titre.</param>
        public MainTitleAttribute(string text)
        {
            Text = text;
        }
    }

    /// <summary>
    /// [EN] Draws a smaller colored sub title above a field (replaces [Header] for sub sections).
    /// [FR] Affiche un sous-titre coloré plus petit au-dessus d'un champ (remplace [Header] pour les sous-sections).
    /// </summary>
    public class SubTitleAttribute : PropertyAttribute
    {
        /// <summary>
        /// [EN] Text of the sub title.
        /// [FR] Texte du sous-titre.
        /// </summary>
        public readonly string Text;

        /// <summary>
        /// [EN] Creates a sub title.
        /// [FR] Crée un sous-titre.
        /// </summary>
        /// <param name="text">[EN] Sub title text. [FR] Texte du sous-titre.</param>
        public SubTitleAttribute(string text)
        {
            Text = text;
        }
    }
}
