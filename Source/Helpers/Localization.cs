using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace DebugMod.Helpers
{
    internal static class Localization
    {
        private const string EnglishResource = "DebugMod.Languages.en.json";
        private const string ChineseResource = "DebugMod.Languages.zh.json";

        private static Dictionary<string, string> _english;
        private static Dictionary<string, string> _chinese;
        private static readonly HashSet<string> MissingKeys = new HashSet<string>();
        private static Font _chineseFont;
        private static bool _fontWarningLogged;
        private static bool _languageWarningLogged;

        internal static string Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;

            Dictionary<string, string> active = IsSimplifiedChinese ? Chinese : English;
            if (active.TryGetValue(key, out string value)) return value;
            if (English.TryGetValue(key, out value)) return value;

            if (MissingKeys.Add(key))
            {
                DebugMod.instance?.LogWarn($"Missing localization key: {key}");
            }

            return key;
        }

        internal static bool IsSimplifiedChinese
        {
            get
            {
                UiLanguageMode mode = DebugMod.settings?.UiLanguage ?? UiLanguageMode.English;
                if (mode == UiLanguageMode.SimplifiedChinese) return true;
                if (mode != UiLanguageMode.FollowGame) return false;

                try
                {
                    return global::Language.Language.CurrentLanguage().ToString()
                        .StartsWith("ZH", StringComparison.OrdinalIgnoreCase);
                }
                catch (Exception exception)
                {
                    if (!_languageWarningLogged)
                    {
                        _languageWarningLogged = true;
                        DebugMod.instance?.LogWarn("Unable to read the game language, using English: " + exception.Message);
                    }
                    return false;
                }
            }
        }

        internal static Font GetUiFont(Font fallback = null)
        {
            if (!IsSimplifiedChinese) return fallback ?? FindLoadedFont(false);
            if (_chineseFont != null) return _chineseFont;

            try
            {
                _chineseFont = FindLoadedFont(true) ?? FindInstalledFont();
            }
            catch (Exception exception)
            {
                DebugMod.instance?.LogWarn("Unable to load a Chinese UI font: " + exception.Message);
            }
            if (_chineseFont != null) return _chineseFont;

            if (!_fontWarningLogged)
            {
                _fontWarningLogged = true;
                DebugMod.instance?.LogWarn("No Chinese-capable UI font found; falling back to the default font.");
            }

            return fallback ?? FindLoadedFont(false);
        }

        private static Dictionary<string, string> English => _english ?? (_english = Load(EnglishResource));
        private static Dictionary<string, string> Chinese => _chinese ?? (_chinese = Load(ChineseResource));

        private static Dictionary<string, string> Load(string resourceName)
        {
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                using Stream stream = assembly.GetManifestResourceStream(resourceName);
                if (stream == null) throw new FileNotFoundException("Embedded language resource not found", resourceName);
                using StreamReader reader = new StreamReader(stream);
                return ParseFlatStringTable(reader.ReadToEnd());
            }
            catch (Exception exception)
            {
                DebugMod.instance?.LogError($"Unable to load {resourceName}: {exception}");
                return new Dictionary<string, string>();
            }
        }

        private static Dictionary<string, string> ParseFlatStringTable(string json)
        {
            Dictionary<string, string> values = new Dictionary<string, string>();
            int index = 0;
            SkipWhitespace(json, ref index);
            Expect(json, ref index, '{');
            SkipWhitespace(json, ref index);
            if (index < json.Length && json[index] == '}')
            {
                index++;
                SkipWhitespace(json, ref index);
                if (index != json.Length) throw new FormatException("Unexpected text after localization table");
                return values;
            }

            while (true)
            {
                string key = ReadString(json, ref index);
                SkipWhitespace(json, ref index);
                Expect(json, ref index, ':');
                SkipWhitespace(json, ref index);
                values[key] = ReadString(json, ref index);
                SkipWhitespace(json, ref index);

                if (index < json.Length && json[index] == ',')
                {
                    index++;
                    SkipWhitespace(json, ref index);
                    continue;
                }

                Expect(json, ref index, '}');
                SkipWhitespace(json, ref index);
                if (index != json.Length) throw new FormatException("Unexpected text after localization table");
                return values;
            }
        }

        private static string ReadString(string json, ref int index)
        {
            Expect(json, ref index, '"');
            StringBuilder value = new StringBuilder();
            while (index < json.Length)
            {
                char character = json[index++];
                if (character == '"') return value.ToString();
                if (character != '\\')
                {
                    value.Append(character);
                    continue;
                }

                if (index >= json.Length) break;
                character = json[index++];
                switch (character)
                {
                    case '"': value.Append('"'); break;
                    case '\\': value.Append('\\'); break;
                    case '/': value.Append('/'); break;
                    case 'b': value.Append('\b'); break;
                    case 'f': value.Append('\f'); break;
                    case 'n': value.Append('\n'); break;
                    case 'r': value.Append('\r'); break;
                    case 't': value.Append('\t'); break;
                    case 'u':
                        if (index + 4 > json.Length) throw new FormatException("Incomplete Unicode escape");
                        value.Append((char)Convert.ToInt32(json.Substring(index, 4), 16));
                        index += 4;
                        break;
                    default: throw new FormatException("Unsupported escape sequence");
                }
            }

            throw new FormatException("Unterminated localization string");
        }

        private static void SkipWhitespace(string json, ref int index)
        {
            while (index < json.Length && char.IsWhiteSpace(json[index])) index++;
        }

        private static void Expect(string json, ref int index, char expected)
        {
            if (index >= json.Length || json[index] != expected)
                throw new FormatException("Expected '" + expected + "' in localization table");
            index++;
        }

        private static Font FindLoadedFont(bool requireChinese)
        {
            Font first = null;
            foreach (Font font in Resources.FindObjectsOfTypeAll<Font>())
            {
                if (font == null || (requireChinese && !font.HasCharacter('中'))) continue;
                if (string.Equals(font.name, "ARIAL", StringComparison.OrdinalIgnoreCase)) return font;
                if (first == null) first = font;
            }

            return first;
        }

        private static Font FindInstalledFont()
        {
            string[] preferred = { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "Arial" };
            string[] installed = Font.GetOSInstalledFontNames();

            foreach (string candidate in preferred)
            {
                foreach (string available in installed)
                {
                    if (string.Equals(candidate, available, StringComparison.OrdinalIgnoreCase))
                    {
                        return Font.CreateDynamicFontFromOSFont(available, 13);
                    }
                }
            }

            return null;
        }
    }
}
