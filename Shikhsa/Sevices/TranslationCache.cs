// Services/TranslationCache.cs
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Shikhsa.Data;

namespace Shikhsa.Services
{
    /// <summary>
    /// Saari translations ek baar DB se memory mein load hoti hain.
    /// Sirf Clear() / Reload() bulane par ya app restart par dobara DB jaata hai.
    /// </summary>
    public class TranslationCache
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly object _lock = new();

        // language code -> (key -> text)
        private volatile Dictionary<string, Dictionary<string, string>>? _data;

        public TranslationCache(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public string? Get(string lang, string key)
        {
            var data = _data ?? Load();

            return data.TryGetValue(lang, out var words) &&
                   words.TryGetValue(key, out var text)
                ? text
                : null;
        }

        /// <summary>Cache khali karta hai; agli request par DB se dobara load hoga.</summary>
        public void Clear() => _data = null;

        /// <summary>Abhi turant DB se dobara load karta hai.</summary>
        public void Reload()
        {
            lock (_lock)
            {
                _data = null;
                Load();
            }
        }

        private Dictionary<string, Dictionary<string, string>> Load()
        {
            lock (_lock)
            {
                if (_data != null) return _data;

                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var result = new Dictionary<string, Dictionary<string, string>>(
                    StringComparer.OrdinalIgnoreCase);

                // 1) Languages + months / weekdays (culture se)
                var langCodes = db.Languages.AsNoTracking()
                    .Where(x => x.IsActive)
                    .Select(x => x.LanguageCode)
                    .ToList();

                foreach (var code in langCodes)
                {
                    var words = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    result[code] = words;

                    CultureInfo culture;
                    try { culture = CultureInfo.GetCultureInfo(code); }
                    catch (CultureNotFoundException) { continue; }

                    var dtf = culture.DateTimeFormat;

                    for (int m = 1; m <= 12; m++)
                    {
                        words[$"month:{m}"] = dtf.GetMonthName(m);
                        words[$"monthshort:{m}"] = dtf.GetAbbreviatedMonthName(m);
                    }

                    for (int d = 0; d < 7; d++)
                    {
                        words[$"day:{d}"] = dtf.GetDayName((DayOfWeek)d);
                        words[$"dayshort:{d}"] = dtf.GetAbbreviatedDayName((DayOfWeek)d);
                    }
                }

                // 2) Translations table (built-in values ko override karti hai)
                var rows = db.Translations.AsNoTracking()
                    .Where(x => x.IsActive)
                    .Select(x => new { x.Language.LanguageCode, x.KeyName, x.TranslatedText })
                    .ToList();

                foreach (var r in rows)
                {
                    if (string.IsNullOrWhiteSpace(r.TranslatedText)) continue;

                    if (!result.TryGetValue(r.LanguageCode, out var words))
                    {
                        words = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        result[r.LanguageCode] = words;
                    }

                    words[r.KeyName.Trim()] = r.TranslatedText;
                }

                _data = result;
                return result;
            }
        }
    }
}