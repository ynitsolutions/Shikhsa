// Services/LocalizationService.cs
namespace Shikhsa.Services
{
    public class LocalizationService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly TranslationCache _cache;

        public LocalizationService(
            IHttpContextAccessor httpContextAccessor,
            TranslationCache cache)
        {
            _httpContextAccessor = httpContextAccessor;
            _cache = cache;
        }

        private string Lang() =>
            _httpContextAccessor.HttpContext?.Session.GetString("LANGUAGE") ?? "en";

        public string Get(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return key;

            var text = _cache.Get(Lang(), key.Trim());

            return string.IsNullOrWhiteSpace(text) ? key : text;
        }

        public string Month(int month, bool shortName = false) =>
            _cache.Get(Lang(), (shortName ? "monthshort:" : "month:") + month) ?? "";

        public string Day(DayOfWeek day, bool shortName = false) =>
            _cache.Get(Lang(), (shortName ? "dayshort:" : "day:") + (int)day) ?? "";
    }
}