const loadingSpinner = document.getElementById('loadingSpinner');
const loginForm = document.getElementById('loginForm');
const signupForm = document.getElementById('signupForm');
const forgotPasswordForm = document.getElementById('forgotPasswordForm');
const authModal = document.getElementById('authModal');
const toastContainer = document.getElementById('toast-container');
const themeSwitch = document.getElementById('themeSwitch');
const virtualAssistant = document.getElementById('virtualAssistant');
const chatBox = document.getElementById('chatBox');
const chatInput = document.getElementById('chatInput');

function showLoginModal() {
    authModal.classList.add('active');
    showForm('loginForm');
}

function closeAuthModal() {
    authModal.classList.remove('active');
}

function showForm(formId) {
    document.querySelectorAll('#authModal form').forEach(el => el.classList.add('hidden'));
    document.getElementById(formId).classList.remove('hidden');
}

function toggleCompanyField() {
    const accountType = document.getElementById("accountType").value;
    const companyField = document.getElementById("companyName");
    if (accountType === "company") {
        companyField.classList.remove("hidden");
    } else {
        companyField.classList.add("hidden");
    }
}

function showToast(message) {
    const toast = document.createElement('div');
    toast.classList.add('toast');
    toast.textContent = message;
    toastContainer.appendChild(toast);
    setTimeout(() => {
        toast.remove();
    }, 3500);
}

// Custom message box function to replace alert()
function showMessage(message) {
    const modal = document.createElement('div');
    modal.classList.add('modal', 'active');
    modal.innerHTML = `
          <div class="modal-container">
            <span class="modal-close" onclick="this.parentElement.parentElement.remove()">&times;</span>
            <p style="text-align: center; margin: 20px;">${message}</p>
          </div>
        `;
    document.body.appendChild(modal);
}

function toggleTheme() {
    document.body.classList.toggle('light-theme');
    themeSwitch.classList.toggle('toggled');
}

function toggleAssistant() {
    virtualAssistant.classList.toggle('active');
}

function sendMessage() {
    const message = chatInput.value.trim();
    if (message === '') return;

    const userMessage = document.createElement('div');
    userMessage.classList.add('user-message');
    userMessage.textContent = message;
    chatBox.appendChild(userMessage);

    chatInput.value = '';
    chatBox.scrollTop = chatBox.scrollHeight;

    // Dummy assistant response
    setTimeout(() => {
        const assistantResponse = document.createElement('div');
        assistantResponse.classList.add('assistant-message');
        const lowerCaseMessage = message.toLowerCase();
        if (lowerCaseMessage.includes('hello') || lowerCaseMessage.includes('hi')) {
            assistantResponse.textContent = "Hi there! How can I assist you today?";
        } else if (lowerCaseMessage.includes('about')) {
            assistantResponse.textContent = "We are a team of visionary builders crafting next-generation digital experiences.";
        } else if (lowerCaseMessage.includes('contact')) {
            assistantResponse.textContent = "You can reach out to our support team at support@SenseiVisionaries or call us at +25759711993.";
        } else if (lowerCaseMessage.includes('edit profile')) {
            assistantResponse.textContent = "To edit your profile, click on the 'Edit Profile' button on the main page.";
        } else if (lowerCaseMessage.includes('manage account')) {
            assistantResponse.textContent = "To manage your account, click on the 'Manage Account' button on the main page.";
        } else {
            assistantResponse.textContent = "I'm sorry, I don't understand that. Can you please rephrase?";
        }
        chatBox.appendChild(assistantResponse);
        chatBox.scrollTop = chatBox.scrollHeight;
    }, 1000);
}

chatInput.addEventListener('keypress', function (e) {
    if (e.key === 'Enter') {
        sendMessage();
    }
});



signupForm.addEventListener("submit", function (e) {
    e.preventDefault();
    const password = document.getElementById("password").value;
    const email = document.getElementById("email").value;

    if (!/^[^@]+@[^@]+\.[^@]+$/.test(email)) {
        showMessage("Invalid email format!");
        return;
    }
    if (password.length < 8 || !/[A-Z]/.test(password) || !/[0-9]/.test(password) || !/[!@#$%^&*]/.test(password)) {
        showMessage("Password must be at least 8 characters and include an uppercase letter, a number, and a special character!");
        return;
    }

    closeAuthModal();
    showToast("Sign Up Successful!");
    // Here you would redirect or update the UI
});

forgotPasswordForm.addEventListener("submit", function (e) {
    e.preventDefault();
    const email = document.getElementById("forgotEmail").value;
    if (!/^[^@]+@[^@]+\.[^@]+$/.test(email)) {
        showMessage("Invalid email format!");
        return;
    }
    showMessage("Reset link sent to your email!");
    showForm("loginForm");
});