using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using NHunspell;

namespace SlovoV2.Services
{
    /// <summary>
    /// Provides spell checking capabilities using Hunspell dictionaries.
    /// Supports Russian and English languages.
    /// </summary>
    public class SpellCheckService : IDisposable
    {
        private readonly ConcurrentDictionary<string, Hunspell> _hunspellInstances = new();
        private readonly string _dictionaryPath;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="SpellCheckService"/> class.
        /// </summary>
        public SpellCheckService()
        {
            // Dictionaries are stored in the "Dictionaries" subfolder next to the executable
            _dictionaryPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Dictionaries");

            // Ensure the dictionary directory exists
            Directory.CreateDirectory(_dictionaryPath);
        }

        /// <summary>
        /// Checks if a word is spelled correctly for the specified language.
        /// </summary>
        public bool CheckSpelling(string word, string language)
        {
            if (string.IsNullOrEmpty(word) || _disposed)
                return true;

            // Skip words that are numbers, punctuation-only, or very short
            if (word.Length <= 1 || IsNonWord(word))
                return true;

            try
            {
                var hunspell = GetHunspell(language);
                if (hunspell == null)
                    return true;

                lock (hunspell)
                {
                    return hunspell.Spell(word);
                }
            }
            catch
            {
                return true;
            }
        }

        /// <summary>
        /// Gets spelling suggestions for a misspelled word.
        /// </summary>
        public List<string> GetSuggestions(string word, string language)
        {
            if (string.IsNullOrEmpty(word) || _disposed)
                return new List<string>();

            try
            {
                var hunspell = GetHunspell(language);
                if (hunspell == null)
                    return new List<string>();

                lock (hunspell)
                {
                    return hunspell.Suggest(word) ?? new List<string>();
                }
            }
            catch
            {
                return new List<string>();
            }
        }

        /// <summary>
        /// Adds a word to the custom dictionary for the specified language.
        /// </summary>
        public void AddToDictionary(string word, string language)
        {
            if (string.IsNullOrEmpty(word) || _disposed)
                return;

            try
            {
                var hunspell = GetHunspell(language);
                hunspell?.Add(word);
            }
            catch
            {
                // Silently ignore
            }
        }

        /// <summary>
        /// Gets the Hunspell instance for the specified language.
        /// </summary>
        private Hunspell? GetHunspell(string language)
        {
            if (string.IsNullOrEmpty(language))
                return null;

            var langKey = GetDictionaryKey(language);
            if (langKey == null)
                return null;

            if (_hunspellInstances.TryGetValue(langKey, out var existing))
                return existing;

            try
            {
                var affFile = Path.Combine(_dictionaryPath, $"{langKey}.aff");
                var dicFile = Path.Combine(_dictionaryPath, $"{langKey}.dic");

                if (!File.Exists(affFile) || !File.Exists(dicFile))
                    return null;

                var hunspell = new Hunspell(affFile, dicFile);
                _hunspellInstances[langKey] = hunspell;
                return hunspell;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Maps a culture code to a Hunspell dictionary key.
        /// </summary>
        private static string? GetDictionaryKey(string language)
        {
            try
            {
                var culture = CultureInfo.GetCultureInfo(language);
                var twoLetter = culture.TwoLetterISOLanguageName;

                return twoLetter switch
                {
                    "ru" => "ru_RU",
                    "en" => "en_US",
                    _ => null
                };
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Determines if a word is non-text (numbers, symbols, etc.) and should be skipped.
        /// </summary>
        private static bool IsNonWord(string word)
        {
            foreach (char c in word)
            {
                if (char.IsLetter(c))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Checks if dictionaries are available for the specified language.
        /// </summary>
        public bool IsLanguageSupported(string language)
        {
            var key = GetDictionaryKey(language);
            if (key == null) return false;

            var affFile = Path.Combine(_dictionaryPath, $"{key}.aff");
            var dicFile = Path.Combine(_dictionaryPath, $"{key}.dic");
            return File.Exists(affFile) && File.Exists(dicFile);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            foreach (var hunspell in _hunspellInstances.Values)
            {
                try { hunspell.Dispose(); } catch { }
            }
            _hunspellInstances.Clear();
        }
    }
}