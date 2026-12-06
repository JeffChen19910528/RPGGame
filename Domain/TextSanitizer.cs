using System.Globalization;
using System.Text;

namespace RPGGame.Domain
{
    /// <summary>Cleans untrusted text (keyboard input, save files) before it reaches the terminal.</summary>
    public static class TextSanitizer
    {
        /// <summary>
        /// Removes control/format characters (ANSI escapes, bidi overrides) and invalid surrogates,
        /// trims, and limits the length without splitting a surrogate pair.
        /// </summary>
        public static string CleanName(string? input, int maxLength = GameConstants.MaxPlayerNameLength)
        {
            if (string.IsNullOrEmpty(input)) return "";

            var sb = new StringBuilder(maxLength);
            foreach (Rune rune in input.EnumerateRunes())
            {
                if (rune == Rune.ReplacementChar) continue;
                var category = Rune.GetUnicodeCategory(rune);
                if (category is UnicodeCategory.Control or UnicodeCategory.Format
                    or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator)
                    continue;
                if (sb.Length == 0 && Rune.IsWhiteSpace(rune)) continue;
                if (sb.Length + rune.Utf16SequenceLength > maxLength) break;
                sb.Append(rune.ToString());
            }
            return sb.ToString().TrimEnd();
        }
    }
}
