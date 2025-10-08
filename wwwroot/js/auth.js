// auth.js

const loadingSpinner = document.getElementById('loadingSpinner');
const loginForm = document.getElementById('loginForm');
const signupForm = document.getElementById('signupForm');
const forgotPasswordForm = document.getElementById('forgotPasswordForm');
const dummyPage = document.getElementById('dummyPage');
const toastContainer = document.getElementById('toast-container');

// ---- Show / hide forms ----
function showForm(formId) {
    document.querySelectorAll('form, #dummyPage').forEach(el => el.classList.add('hidden'));
    document.getElementById(formId).classList.remove('hidden');
}

// ---- Toggle company field in signup ----
function toggleCompanyField() {
    const accountType = document.querySelector('[name="AccountType"]').value;
    const companyField = document.querySelector('[name="CompanyName"]');
    companyField.classList.toggle("hidden", accountType !== "company");
}

// ---- Toast notifications ----
function showToast(message) {
    const toast = document.createElement('div');
    toast.classList.add('toast');
    toast.textContent = message;
    toastContainer.appendChild(toast);
    setTimeout(() => toast.remove(), 3000);
}

// ---- Loading spinner ----
function showLoading(show) {
    const forms = [loginForm, signupForm, forgotPasswordForm];
    if (show) {
        loadingSpinner.classList.add('show');
        forms.forEach(f => f.style.opacity = '0.5');
    } else {
        loadingSpinner.classList.remove('show');
        forms.forEach(f => f.style.opacity = '1');
    }
}

// ---- Attach handlers once DOM is ready ----
window.addEventListener("DOMContentLoaded", () => {
    // Default to login form
    showForm("loginForm");

    // ---- Login ----
    loginForm.addEventListener("submit", function (e) {
        e.preventDefault();
        showLoading(true);
        setTimeout(() => {
            showLoading(false);
            showForm("dummyPage");
            showToast("Login Successful!");
        }, 1500);
    });

    // ---- Signup ----
    signupForm.addEventListener("submit", function (e) {
        e.preventDefault();
        showLoading(true);
        setTimeout(() => {
            showLoading(false);
            showForm("dummyPage");
            showToast("Sign Up Successful!");
        }, 1500);
    });

    // ---- Forgot Password ----
    forgotPasswordForm.addEventListener("submit", function (e) {
        e.preventDefault();
        showLoading(true);
        setTimeout(() => {
            showLoading(false);
            showForm("loginForm");
            showToast("Reset link sent to your email!");
        }, 1200);
    });
});



