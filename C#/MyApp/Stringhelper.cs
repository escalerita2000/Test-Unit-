using System;
using System.Text.RegularExpressions;

namespace StringHelperLib
{
    public class StringHelper
    {
        /// <summary>
        /// Trunca el texto a maxLength caracteres añadiendo el sufijo.
        /// Lanza ArgumentException si maxLength es 0 o negativo.
        /// </summary>
        public string Truncate(string text, int maxLength, string suffix = "...")
        {
            if (maxLength <= 0)
                throw new ArgumentException("maxLength debe ser mayor que 0.", nameof(maxLength));

            if (text.Length <= maxLength)
                return text;

            return text.Substring(0, maxLength) + suffix;
        }

        /// <summary>
        /// Convierte el texto a slug: minúsculas, espacios→guiones,
        /// elimina caracteres no alfanuméricos.
        /// </summary>
        public string ToSlug(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // 1. Minúsculas
            string slug = text.ToLowerInvariant();

            // 2. Espacios → guión
            slug = Regex.Replace(slug, @"\s+", "-");

            // 3. Eliminar todo lo que no sea a-z, 0-9 o guión
            slug = Regex.Replace(slug, @"[^a-z0-9-]", "");

            // 4. Colapsar guiones múltiples
            slug = Regex.Replace(slug, @"-+", "-");

            // 5. Eliminar guiones al inicio/fin
            slug = slug.Trim('-');

            return slug;
        }

        /// <summary>
        /// Cuenta palabras. Texto vacío / solo espacios → 0.
        /// </summary>
        public int CountWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            return text.Trim()
                       .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                       .Length;
        }
    }
}