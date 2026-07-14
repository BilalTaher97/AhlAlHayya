/**
 * auth.register.js
 * Handles all client-side interactivity for the Registration page:
 *  - Image preview
 *  - Password visibility toggle
 *  - Required-fields progress counter
 *  - AJAX real-time uniqueness check (email & phone)
 *  - Client-side validation before submit
 *  - Loading state on submit
 */

"use strict";

// ─────────────────────────────────────────────────────────────────────────────
//  Image Preview
// ─────────────────────────────────────────────────────────────────────────────

/**
 * Reads a selected file and shows it in the target <img> element.
 * @param {string} inputId       - ID of the <input type="file">
 * @param {string} imgId         - ID of the <img> preview element
 * @param {string} placeholderId - ID of the placeholder element to hide
 */
function previewFile(inputId, imgId, placeholderId) {
    const file        = document.getElementById(inputId).files[0];
    const preview     = document.getElementById(imgId);
    const placeholder = document.getElementById(placeholderId);

    if (!file) return;

    const reader = new FileReader();
    reader.addEventListener("load", function () {
        preview.src = reader.result;
        preview.classList.remove("hidden");
        if (placeholder) placeholder.classList.add("hidden");
    });
    reader.readAsDataURL(file);
}

// ─────────────────────────────────────────────────────────────────────────────
//  Password Visibility Toggle
// ─────────────────────────────────────────────────────────────────────────────

/**
 * Toggles a password input between type="password" and type="text".
 * @param {string} id - The input element's ID
 */
function togglePasswordVisibility(id) {
    const input = document.getElementById(id);
    input.type = input.type === "password" ? "text" : "password";
}

// ─────────────────────────────────────────────────────────────────────────────
//  Required-fields counter
// ─────────────────────────────────────────────────────────────────────────────

(function initRequiredCounter() {
    const REQUIRED_IDS = ["fullName", "username", "email", "phone", "password", "confirmPassword", "terms"];
    const counter      = document.getElementById("requiredCounter");
    if (!counter) return;

    function updateCounter() {
        let filled = 0;
        REQUIRED_IDS.forEach(id => {
            const el = document.getElementById(id);
            if (!el) return;
            if (el.type === "checkbox") { if (el.checked) filled++; }
            else if (el.value.trim()) filled++;
        });
        counter.textContent = `تم ملء ${filled} من ${REQUIRED_IDS.length} حقول مطلوبة`;
    }

    REQUIRED_IDS.forEach(id => {
        const el = document.getElementById(id);
        if (el) el.addEventListener("input", updateCounter);
    });

    // Also listen on checkbox change
    const terms = document.getElementById("terms");
    if (terms) terms.addEventListener("change", updateCounter);
})();

// ─────────────────────────────────────────────────────────────────────────────
//  AJAX: Real-time uniqueness checks (email & phone)
// ─────────────────────────────────────────────────────────────────────────────

let emailCheckTimer = null;
let phoneCheckTimer = null;

function showFieldMessage(spanId, message, isError) {
    const span = document.getElementById(spanId);
    if (!span) return;
    span.textContent = message;
    span.style.color = isError ? "#ef4444" : "#10B981";
    span.classList.remove("hidden");
}

function hideFieldMessage(spanId) {
    const span = document.getElementById(spanId);
    if (span) span.classList.add("hidden");
}

const emailInput = document.getElementById("email");
if (emailInput) {
    emailInput.addEventListener("blur", function () {
        const val = emailInput.value.trim();
        if (!val) return;

        clearTimeout(emailCheckTimer);
        emailCheckTimer = setTimeout(async () => {
            try {
                const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
                const res   = await fetch("/auth/check-email", {
                    method:  "POST",
                    headers: {
                        "Content-Type":              "application/json",
                        "RequestVerificationToken":  token || ""
                    },
                    body: JSON.stringify(val)
                });
                const data = await res.json();
                if (data.taken) {
                    showFieldMessage("emailCheck", "⚠️ هذا البريد الإلكتروني مسجل بالفعل.", true);
                } else {
                    showFieldMessage("emailCheck", "✅ البريد الإلكتروني متاح.", false);
                }
            } catch {
                hideFieldMessage("emailCheck");
            }
        }, 500);
    });

    emailInput.addEventListener("focus", () => hideFieldMessage("emailCheck"));
}

const phoneInput = document.getElementById("phone");
if (phoneInput) {
    phoneInput.addEventListener("blur", function () {
        const val = phoneInput.value.trim();
        if (!val) return;

        clearTimeout(phoneCheckTimer);
        phoneCheckTimer = setTimeout(async () => {
            try {
                const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
                const res   = await fetch("/auth/check-phone", {
                    method:  "POST",
                    headers: {
                        "Content-Type":             "application/json",
                        "RequestVerificationToken": token || ""
                    },
                    body: JSON.stringify(val)
                });
                const data = await res.json();
                if (data.taken) {
                    showFieldMessage("phoneCheck", "⚠️ رقم الهاتف مسجل بالفعل.", true);
                } else {
                    showFieldMessage("phoneCheck", "✅ رقم الهاتف متاح.", false);
                }
            } catch {
                hideFieldMessage("phoneCheck");
            }
        }, 500);
    });

    phoneInput.addEventListener("focus", () => hideFieldMessage("phoneCheck"));
}

// ─────────────────────────────────────────────────────────────────────────────
//  Client-side validation & loading state on submit
// ─────────────────────────────────────────────────────────────────────────────

const registerForm = document.getElementById("registerForm");
if (registerForm) {
    registerForm.addEventListener("submit", function (e) {
        let valid = true;

        // Password match check
        const pwd  = document.getElementById("password").value;
        const cpwd = document.getElementById("confirmPassword").value;
        if (pwd !== cpwd) {
            e.preventDefault();
            showFieldMessage("confirmPassword",
                "⚠️ كلمتا المرور غير متطابقتين.", true);
            valid = false;
        }

        // Terms check
        const terms = document.getElementById("terms");
        if (terms && !terms.checked) {
            e.preventDefault();
            alert("يجب الموافقة على شروط الخدمة للمتابعة.");
            valid = false;
        }

        // Loading state
        if (valid) {
            const btn = document.getElementById("registerBtn");
            if (btn) {
                btn.disabled     = true;
                btn.textContent  = "جاري إنشاء الحساب...";
            }
        }
    });
}
