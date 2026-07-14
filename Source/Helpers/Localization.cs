using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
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
                return JsonConvert.DeserializeObject<Dictionary<string, string>>(reader.ReadToEnd())
                    ?? new Dictionary<string, string>();
            }
            catch (Exception exception)
            {
                DebugMod.instance?.LogError($"Unable to load {resourceName}: {exception}");
                return new Dictionary<string, string>();
            }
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
