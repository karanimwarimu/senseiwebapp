const loadingSpinner = document.getElementById('loadingSpinner');
const loginForm = document.getElementById('loginForm');
const signupForm = document.getElementById('signupForm');
const forgotPasswordForm = document.getElementById('forgotPasswordForm');
const toastContainer = document.getElementById('toast-container');

// ---- Show / hide forms ----
function showForm(formId) {
    document.querySelectorAll('form').forEach(el => el.classList.add('hidden'));
    document.getElementById(formId).classList.remove('hidden');
}

// ---- Toggle company field in signup ----
function toggleCompanyField() {
    const accountType = document.querySelector('[name="AccountType"]').value;
    const companyField = document.querySelector('[name="CompanyName"]');
    companyField.classList.toggle("hidden", accountType !== "company");
}

// ---- Toast notifications ----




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

// ---- Attach once DOM is ready ----
window.addEventListener("DOMContentLoaded", () => {
    // Default to login form
    showForm("loginForm");

    // Let forms POST normally to backend (no preventDefault)
    [loginForm, signupForm, forgotPasswordForm].forEach(form => {
        form.addEventListener("submit", function () {
            showLoading(true);
        });
    });
});
