using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shikhsa.Attributes;
using Shikhsa.Data;
using Shikhsa.Models;
using Shikhsa.Services;
using Shikhsa.ViewModels;

namespace Shikhsa.Controllers
{
    public class LocalizationController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;
        public readonly EmailService _emailService;
        public readonly NotificationService _notificationService;
        private readonly LookupService _lookup;
        private readonly TranslationCache _cache;
        public LocalizationController( ApplicationDbContext context,UserManager<ApplicationUser> userManager,PermissionService permissionService, IWebHostEnvironment env, EmailService emailService, NotificationService notificationService, LookupService lookup, TranslationCache cache) 
            : base(userManager, permissionService, context, emailService, lookup)
        {
            _context = context;
            _cache = cache;
        }
        //public IActionResult ChangeLanguage(string lang)
        //{
        //    if (string.IsNullOrWhiteSpace(lang))
        //    {
        //        lang = "en";
        //    }

        //    HttpContext.Session.SetString(
        //        "LANGUAGE",
        //        lang);

        //    string returnUrl =
        //        Request.Headers["Referer"].ToString();

        //    if (string.IsNullOrWhiteSpace(returnUrl))
        //    {
        //        return RedirectToAction(
        //            "Index",
        //            "Dashboard");
        //    }

        //    return Redirect(returnUrl);
        //}
        [AllowAnonymous]
        [SkipPermission]
        public IActionResult ChangeLanguage(string lang)
        {
            if (string.IsNullOrWhiteSpace(lang))
            {
                lang = "en";
            }

            HttpContext.Session.SetString("LANGUAGE", lang);

            var referer = Request.Headers["Referer"].ToString();

            // Sirf apni hi site par wapas bhejein
            if (Uri.TryCreate(referer, UriKind.Absolute, out var uri) &&
                string.Equals(uri.Authority, Request.Host.Value, StringComparison.OrdinalIgnoreCase))
            {
                return LocalRedirect(uri.PathAndQuery);
            }

            return RedirectToAction("Index", "Dashboard");
        }
        //public async Task<IActionResult> Index()
        //{
        //    var languages = await _context.Languages
        //        .Where(x => x.IsActive)
        //        .ToListAsync();

        //    ViewBag.Languages = languages;


        //    var translationKeys = await _context.Translations
        //        .Select(x => x.KeyName)
        //        .Distinct()
        //        .ToListAsync();


        //    List<TranslationGridVM> model = new();

        //    foreach (var key in translationKeys)
        //    {
        //        TranslationGridVM vm =
        //            new TranslationGridVM();

        //        vm.KeyName = key;

        //        foreach (var lang in languages)
        //        {
        //            var value = await _context.Translations
        //                .Where(x =>
        //                    x.KeyName == key &&
        //                    x.LanguageId == lang.LanguageId)
        //                .Select(x => x.TranslatedText)
        //                .FirstOrDefaultAsync();

        //            vm.Translations.Add(
        //                lang.LanguageCode,
        //                value ?? "");
        //        }

        //        model.Add(vm);
        //    }

        //    return View(model);
        //}
        public async Task<IActionResult> Index()
        {
            var languages = await _context.Languages
                .AsNoTracking()
                .Where(x => x.IsActive)
                .ToListAsync();

            ViewBag.Languages = languages;

            var rows = await _context.Translations
                .AsNoTracking()
                .Select(x => new { x.KeyName, x.LanguageId, x.TranslatedText })
                .ToListAsync();

            var model = rows
                .GroupBy(x => x.KeyName)
                .OrderBy(g => g.Key)
                .Select(g =>
                {
                    var vm = new TranslationGridVM { KeyName = g.Key };

                    foreach (var lang in languages)
                    {
                        vm.Translations[lang.LanguageCode] =
                            g.FirstOrDefault(r => r.LanguageId == lang.LanguageId)?.TranslatedText ?? "";
                    }

                    return vm;
                })
                .ToList();

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> SaveIndex(List<TranslationGridVM> model)
        {
            var languages = await _context.Languages
                .Where(x => x.IsActive)
                .ToListAsync();


            foreach (var item in model)
            {
                if (string.IsNullOrWhiteSpace(item.KeyName))
                    continue;


                foreach (var lang in languages)
                {
                    string value =
                        item.Translations.ContainsKey(
                            lang.LanguageCode)
                        ? item.Translations[lang.LanguageCode]
                        : "";


                    var existing = await _context.Translations
                        .FirstOrDefaultAsync(x =>
                            x.KeyName == item.KeyName &&
                            x.LanguageId == lang.LanguageId);

                    if (existing == null)
                    {
                        _context.Translations.Add(
                            new Translation
                            {
                                KeyName = item.KeyName,
                                LanguageId = lang.LanguageId,
                                TranslatedText = value
                            });
                    }
                    else
                    {
                        existing.TranslatedText = value;
                    }
                }
            }

            await _context.SaveChangesAsync();

            SuccessMessage("Saved Successfully");

            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateIndex([FromBody] TranslationUpdateVM model)
        {
            var newKey = model.KeyName?.Trim();
            var oldKey = model.OldKeyName?.Trim();

            if (string.IsNullOrWhiteSpace(newKey))
                return Json(new { success = false, message = "Word Key is required" });

            // Key ka naam badla hai to pehle rename
            if (!string.IsNullOrEmpty(oldKey) && oldKey != newKey)
            {
                bool exists = await _context.Translations.AnyAsync(x => x.KeyName == newKey);
                if (exists)
                    return Json(new { success = false, message = "This Word Key already exists" });

                var oldRows = await _context.Translations
                    .Where(x => x.KeyName == oldKey)
                    .ToListAsync();

                foreach (var r in oldRows)
                {
                    r.KeyName = newKey;
                    r.UpdatedBy = User.Identity?.Name;
                    r.UpdatedDate = DateTime.Now;
                }
            }

            var languages = await _context.Languages.Where(x => x.IsActive).ToListAsync();

            foreach (var lang in languages)
            {
                model.Translations.TryGetValue(lang.LanguageCode, out var text);
                text ??= "";

                var existing = await _context.Translations
                    .FirstOrDefaultAsync(x => x.KeyName == newKey && x.LanguageId == lang.LanguageId);

                if (existing == null)
                {
                    _context.Translations.Add(new Translation
                    {
                        KeyName = newKey,
                        LanguageId = lang.LanguageId,
                        TranslatedText = text,
                        AddedBy = User.Identity?.Name,
                        AddedDate = DateTime.Now,
                        IsActive = true
                    });
                }
                else
                {
                    existing.TranslatedText = text;
                    existing.UpdatedBy = User.Identity?.Name;
                    existing.UpdatedDate = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Updated Successfully" });
        }
        public async Task<IActionResult> Languages()
        {
            var data = await _context.Languages
                .OrderBy(x => x.LanguageName)
                .ToListAsync();

            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> SaveLanguages(List<Language> model)
        {
            foreach (var item in model)
            {
                // ============================================
                // VALIDATION
                // ============================================

                if (string.IsNullOrWhiteSpace(
                    item.LanguageName))
                    continue;

                if (string.IsNullOrWhiteSpace(
                    item.LanguageCode))
                    continue;


                // ============================================
                // UPDATE
                // ============================================

                if (item.LanguageId > 0)
                {
                    var existing =
                        await _context.Languages
                        .FirstOrDefaultAsync(x =>
                            x.LanguageId ==
                            item.LanguageId);

                    if (existing != null)
                    {
                        existing.LanguageName =
                            item.LanguageName;

                        existing.LanguageCode =
                            item.LanguageCode;

                        existing.IsDefault =
                            item.IsDefault;

                        existing.IsActive =
                            item.IsActive;

                        existing.UpdatedDate =
                            DateTime.Now;
                        existing.UpdatedBy =
                            User.Identity.Name;

                    }
                }

                // ============================================
                // INSERT
                // ============================================

                else
                {
                    _context.Languages.Add(
                        new Language
                        {
                            LanguageName =
                                item.LanguageName,

                            LanguageCode =
                                item.LanguageCode,

                            IsDefault =
                                item.IsDefault,

                            IsActive =
                                item.IsActive,

                            AddedDate =
                                DateTime.Now,
                            AddedBy =User.Identity.Name
                        });
                }
            }


            // ============================================
            // ONLY ONE DEFAULT LANGUAGE
            // ============================================

            var defaultLanguages =
                await _context.Languages
                .Where(x => x.IsDefault)
                .ToListAsync();

            if (defaultLanguages.Count > 1)
            {
                bool first = true;

                foreach (var lang in defaultLanguages)
                {
                    if (first)
                    {
                        first = false;
                        continue;
                    }

                    lang.IsDefault = false;
                }
            }


            await _context.SaveChangesAsync();

            SuccessMessage("Languages Saved Successfully");

            return RedirectToAction("Languages");
        }
      
        public async Task<IActionResult> Inactive(int id)
        {
            var data = await _context.Languages
                .FirstOrDefaultAsync(x =>
                    x.LanguageId == id);

            if (data != null)
            {
                data.IsActive = false;

                data.UpdatedDate =
                    DateTime.Now;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Languages");
        }

        public async Task<IActionResult> Active(int id)
        {
            var data = await _context.Languages
                .FirstOrDefaultAsync(x =>
                    x.LanguageId == id);

            if (data != null)
            {
                data.IsActive = true;

                data.UpdatedDate =
                    DateTime.Now;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Languages");
        }
        public async Task<IActionResult> DeleteLanguages(int id)
        {
            var data = await _context.Languages
                .FirstOrDefaultAsync(x => x.LanguageId == id);

            if (data != null)
            {
                data.IsActive = !data.IsActive;
                data.UpdatedDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Languages");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,YN IT Solutions")]
        [SkipPermission]
        public IActionResult RefreshCache()
        {
            _cache.Reload();
            SuccessMessage("Translation cache refreshed");
            return RedirectToAction("Index");
        }

    }
}