$(function () {

    /* ==========================================================
       Error Messages (nayi language yahan add karein)
    ========================================================== */

    var messages = {
        en: {
            textOnly: "Only alphabets without spaces are allowed.",
            textSpace: "Only alphabets and spaces are allowed.",
            noSpecial: "Special characters are not allowed.",
            mobile: "Please enter a valid Indian mobile number.",
            decimal: "Please enter a valid decimal number.",
            number: "Only numbers are allowed.",
            required: "This field is required."
        },
        hi: {
            textOnly: "केवल अक्षर मान्य हैं, खाली जगह नहीं।",
            textSpace: "केवल अक्षर और खाली जगह मान्य हैं।",
            noSpecial: "विशेष चिह्न मान्य नहीं हैं।",
            mobile: "कृपया सही भारतीय मोबाइल नंबर भरें।",
            decimal: "कृपया सही दशमलव संख्या भरें।",
            number: "केवल अंक मान्य हैं।",
            required: "यह जानकारी भरना ज़रूरी है।"
        }
    };

    // <html lang="..."> se current language leta hai, na mile to English
    function msg(key) {
        var lang = (document.documentElement.lang || "en").split("-")[0].toLowerCase();
        return (messages[lang] || messages.en)[key];
    }

    /* ==========================================================
       Kisi bhi language ke digits ko 0-9 me badalna
    ========================================================== */

    function toAsciiDigits(input) {
        return input.replace(/\p{Nd}/gu, function (ch) {
            var code = ch.codePointAt(0);
            var n = 0;
            while (/\p{Nd}/u.test(String.fromCodePoint(code - n - 1))) n++;
            return String(n % 10);
        });
    }

    /* ==========================================================
       Validation Functions (all languages)
       \p{L} = akshar, \p{M} = matra/halant,
       \u200C \u200D = joiner (Indic, Urdu/Persian typing)
    ========================================================== */

    function validateOnlyAlphabets(input) {
        return /^\p{L}[\p{L}\p{M}\u200C\u200D]*$/u.test(input);
    }

    function validateAlphabetsWithSpace(input) {
        return /^\s*\p{L}[\p{L}\p{M}\u200C\u200D\s]*$/u.test(input);
    }

    function validateNoSpecialChars(input) {
        return /^\s*[\p{L}\p{N}][\p{L}\p{M}\p{N}\u200C\u200D\s]*$/u.test(input);
    }

    function validateIndianMobile(input) {
        return /^(?:\+91)?[6-9]\d{9}$/.test(toAsciiDigits(input));
    }

    function validateDecimal(input) {
        return /^(\d+(\.\d+)?|\.\d+)$/.test(toAsciiDigits(input));
    }

    function validateNumberOnly(input) {
        return /^\d+$/.test(toAsciiDigits(input));
    }

    var rules = [
        { cls: "text-only", test: validateOnlyAlphabets, key: "textOnly" },
        { cls: "textspaceonly", test: validateAlphabetsWithSpace, key: "textSpace" },
        { cls: "nospecialchars", test: validateNoSpecialChars, key: "noSpecial" },
        { cls: "indianmobile", test: validateIndianMobile, key: "mobile" },
        { cls: "decimal", test: validateDecimal, key: "decimal" },
        { cls: "number-only", test: validateNumberOnly, key: "number" }
    ];

    var ruleSelector = rules.map(function (r) { return "." + r.cls; }).join(",");

    /* ==========================================================
       Show/Hide Validation Error
    ========================================================== */

    function validateField($el) {
        $el.removeClass("is-invalid");
        $el.next(".jquery-validation-error").remove();

        var value = $el.val() || "";
        if ($.trim(value) === "") return true;

        for (var i = 0; i < rules.length; i++) {
            if ($el.hasClass(rules[i].cls) && !rules[i].test(value)) {
                $el.addClass("is-invalid");
                $("<span class='jquery-validation-error text-danger'></span>")
                    .text(msg(rules[i].key))
                    .insertAfter($el);
                return false;
            }
        }
        return true;
    }

    /* ==========================================================
       Input Restriction (numbers)
    ========================================================== */

    function setIfChanged($el, value) {
        if ($el.val() !== value) $el.val(value);
    }

    $(document).on("input compositionend", ".decimal", function (e) {
        if (e.originalEvent && e.originalEvent.isComposing) return;

        var $el = $(this);
        var value = toAsciiDigits($el.val())
            .replace(/\u066B/g, ".")          // Arabic decimal separator
            .replace(/[^0-9.]/g, "");

        var parts = value.split(".");
        if (parts.length > 2) {
            value = parts[0] + "." + parts.slice(1).join("");
        }
        setIfChanged($el, value);
    });

    $(document).on("input compositionend", ".number-only", function (e) {
        if (e.originalEvent && e.originalEvent.isComposing) return;

        var $el = $(this);
        setIfChanged($el, toAsciiDigits($el.val()).replace(/\D/g, ""));
    });

    // Mobile: field chhodte hi digits 0-9 me
    $(document).on("change", ".indianmobile", function () {
        setIfChanged($(this), toAsciiDigits($(this).val()));
    });

    /* ==========================================================
       Live Validation
    ========================================================== */

    $(document).on("input change compositionend", ruleSelector, function (e) {
        if (e.originalEvent && e.originalEvent.isComposing) return;
        validateField($(this));
    });

    /* ==========================================================
       Select2 Required Validation
    ========================================================== */

    var selectSelector = "select.form-control.select2.required";

    function validateSelect($select) {
        var $container = $select.next(".select2-container");

        $container.removeClass("is-invalid");
        $select.closest(".form-group,.mb-3").find(".select2-required-error").remove();

        var value = $select.val();
        var empty = value === null || value === "" || value.length === 0;

        if (empty) {
            $container.addClass("is-invalid");
            $("<span class='select2-required-error text-danger'></span>")
                .text(msg("required"))
                .insertAfter($container);
        }
        return !empty;
    }

    $(document).on("change", selectSelector, function () {
        var value = $(this).val();
        if (value !== null && value !== "" && value.length !== 0) {
            validateSelect($(this));
        }
    });

    /* ==========================================================
       Form Submit Validation
    ========================================================== */

    $(document).on("submit", "form", function (e) {
        var $form = $(this);
        var isValid = true;

        $form.find(selectSelector).each(function () {
            if (!validateSelect($(this))) isValid = false;
        });

        $form.find(ruleSelector).each(function () {
            if (!validateField($(this))) isValid = false;
        });

        if (!isValid) {
            e.preventDefault();

            var $first = $form.find(".is-invalid").first();
            if ($first.length) {
                $("html,body").animate({ scrollTop: $first.offset().top - 120 }, 300);
            }
        }
    });

});

// $(function () {

//     /* ==========================================================
//        Helper Function : Show/Hide Validation Error
//     ========================================================== */

//     function toggleValidationError($element, isValid, errorMessage) {

//         $element.removeClass("is-invalid");
//         $element.parent().find(".jquery-validation-error").remove();

//         if (!isValid && $.trim($element.val()) !== "") {

//             $element.addClass("is-invalid");

//             $element.after(
//                 '<span class="jquery-validation-error text-danger">' +
//                 errorMessage +
//                 "</span>"
//             );

//             return false;
//         }

//         return true;
//     }

//     /* ==========================================================
//        Validation Functions
//     ========================================================== */

//     //function validateOnlyAlphabets(input) {
//     //    return /^[A-Za-z]+$/.test(input);
//     //}

//     //function validateAlphabetsWithSpace(input) {
//     //    return /^[A-Za-z\s]+$/.test(input);
//     //}

//     //function validateNoSpecialChars(input) {
//     //    return /^[A-Za-z0-9\s]+$/.test(input);
//     //}
//     // Only alphabets (any language)
//     function validateOnlyAlphabets(input) {
//         return /^\p{L}+$/u.test(input);
//     }

//     // Alphabets with spaces (any language)
//     function validateAlphabetsWithSpace(input) {
//         return /^[\p{L}\s]+$/u.test(input);
//     }

//     // Alphabets + Numbers + Spaces (any language)
//     function validateNoSpecialChars(input) {
//         return /^[\p{L}\p{N}\s]+$/u.test(input);
//     }

//     function validateIndianMobile(input) {
//         return /^(?:\+91)?[6-9]\d{9}$/.test(input);
//     }

//     function validateDecimal(input) {
//         return /^(\d+(\.\d+)?|\.\d+)$/.test(input);
//     }

//     function validateNumberOnly(input) {
//         return /^\d+$/.test(input);
//     }

//     /* ==========================================================
//        Input Restriction
//     ========================================================== */

//     // Decimal
//     $(document).on("input", ".decimal", function () {

//         var value = $(this).val();

//         value = value.replace(/[^0-9.]/g, "");

//         var parts = value.split(".");

//         if (parts.length > 2) {
//             value = parts[0] + "." + parts.slice(1).join("");
//         }

//         $(this).val(value);

//     });

//     // Number Only
//     $(document).on("input", ".number-only", function () {

//         $(this).val(
//             $(this).val().replace(/\D/g, "")
//         );

//     });

//     /* ==========================================================
//        Live Validation
//     ========================================================== */

//     $(document).on(
//         "input change",
//         ".text-only,.textspaceonly,.nospecialchars,.indianmobile,.decimal,.number-only",
//         function () {

//             var $el = $(this);

//             var value = $el.val();

//             if ($el.hasClass("text-only")) {

//                 toggleValidationError(
//                     $el,
//                     validateOnlyAlphabets(value),
//                     "Only alphabets without spaces are allowed."
//                 );

//             }

//             else if ($el.hasClass("textspaceonly")) {

//                 toggleValidationError(
//                     $el,
//                     validateAlphabetsWithSpace(value),
//                     "Only alphabets and spaces are allowed."
//                 );

//             }

//             else if ($el.hasClass("nospecialchars")) {

//                 toggleValidationError(
//                     $el,
//                     validateNoSpecialChars(value),
//                     "Special characters are not allowed."
//                 );

//             }

//             else if ($el.hasClass("indianmobile")) {

//                 toggleValidationError(
//                     $el,
//                     validateIndianMobile(value),
//                     "Please enter a valid Indian mobile number."
//                 );

//             }

//             else if ($el.hasClass("decimal")) {

//                 toggleValidationError(
//                     $el,
//                     validateDecimal(value),
//                     "Please enter a valid decimal number."
//                 );

//             }

//             else if ($el.hasClass("number-only")) {

//                 toggleValidationError(
//                     $el,
//                     validateNumberOnly(value),
//                     "Only numbers are allowed."
//                 );

//             }

//         });

//     /* ==========================================================
//        Select2 Required Validation
//     ========================================================== */

//     $(document).on("change", "select.form-control.select2.required", function () {

//         var $select = $(this);

//         if ($select.val() !== "" && $select.val() !== null) {

//             var $container = $select.next(".select2-container");

//             $container.removeClass("is-invalid");

//             $container
//                 .find(".select2-selection")
//                 .removeClass("is-invalid");

//             $select
//                 .closest(".form-group,.mb-3")
//                 .find(".select2-required-error")
//                 .remove();

//         }

//     });

//     /* ==========================================================
//        Form Submit Validation
//     ========================================================== */

//     $(document).on("submit", "form", function (e) {

//         var $form = $(this);

//         var isValid = true;

//         /* -----------------------------
//            Select2 Required
//         ----------------------------- */

//         $form.find("select.form-control.select2.required").each(function () {

//             var $select = $(this);

//             var $container = $select.next(".select2-container");

//             $container.removeClass("is-invalid");

//             $select
//                 .closest(".form-group,.mb-3")
//                 .find(".select2-required-error")
//                 .remove();

//             if ($select.val() === "" || $select.val() === null) {

//                 isValid = false;

//                 $container.addClass("is-invalid");

//                 $container.after(
//                     '<span class="select2-required-error text-danger">This field is required.</span>'
//                 );

//             }

//         });

//         /* -----------------------------
//            Text Only
//         ----------------------------- */

//         $form.find(".text-only").each(function () {

//             if (!toggleValidationError($(this),
//                 validateOnlyAlphabets($(this).val()),
//                 "Only alphabets without spaces are allowed.")) {

//                 isValid = false;

//             }

//         });

//         /* -----------------------------
//            Text With Space
//         ----------------------------- */

//         $form.find(".textspaceonly").each(function () {

//             if (!toggleValidationError($(this),
//                 validateAlphabetsWithSpace($(this).val()),
//                 "Only alphabets and spaces are allowed.")) {

//                 isValid = false;

//             }

//         });

//         /* -----------------------------
//            No Special Characters
//         ----------------------------- */

//         $form.find(".nospecialchars").each(function () {

//             if (!toggleValidationError($(this),
//                 validateNoSpecialChars($(this).val()),
//                 "Special characters are not allowed.")) {

//                 isValid = false;

//             }

//         });

//         /* -----------------------------
//            Mobile
//         ----------------------------- */

//         $form.find(".indianmobile").each(function () {

//             if (!toggleValidationError($(this),
//                 validateIndianMobile($(this).val()),
//                 "Please enter a valid Indian mobile number.")) {

//                 isValid = false;

//             }

//         });

//         /* -----------------------------
//            Decimal
//         ----------------------------- */

//         $form.find(".decimal").each(function () {

//             if (!toggleValidationError($(this),
//                 validateDecimal($(this).val()),
//                 "Please enter a valid decimal number.")) {

//                 isValid = false;

//             }

//         });

//         /* -----------------------------
//            Number Only
//         ----------------------------- */

//         $form.find(".number-only").each(function () {

//             if (!toggleValidationError($(this),
//                 validateNumberOnly($(this).val()),
//                 "Only numbers are allowed.")) {

//                 isValid = false;

//             }

//         });

//         /* -----------------------------
//            Stop Submit
//         ----------------------------- */

//         if (!isValid) {

//             e.preventDefault();

//             $("html,body").animate({

//                 scrollTop:
//                     $form.find(".is-invalid").first().offset().top - 120

//             }, 300);

//         }

//     });

// });