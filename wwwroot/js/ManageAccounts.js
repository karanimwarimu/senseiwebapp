// Replace entire ManageAccounts.js with this
document.addEventListener('DOMContentLoaded', () => {
    // DOM nodes
    const userListPage = document.getElementById('user-list-page');
    const userDetailsPage = document.getElementById('user-details-page');
    const userListBody = document.getElementById('user-list-body');
    const backToUsersButton = document.getElementById('back-to-users-button');
    const userDetailsTitle = document.getElementById('user-details-title');
    const userIdInput = document.getElementById('details-userID');
    const usernameInput = document.getElementById('details-username');
    const fullNameInput = document.getElementById('details-full-name');
    const passwordInput = document.getElementById('details-password');
    const addUserButton = document.getElementById('add-user-btn');
    const saveChangesButton = document.querySelector('.save-changes-btn');
    const confirmModal = document.getElementById('confirm-modal');
    const confirmYesBtn = document.getElementById('confirm-yes');
    const confirmNoBtn = document.getElementById('confirm-no');

    const addUserModal = document.getElementById('add-user-modal');
    const addUserForm = document.getElementById('add-user-form');
    const cancelAddUserBtn = document.getElementById('cancel-add-user-btn');
    const newUsernameInput = document.getElementById('new-username');
    const newFullNameInput = document.getElementById('new-full-name');
    const newPasswordInput = document.getElementById('new-password');
    const newActiveCheckbox = document.getElementById('new-active');

    let users = [];
    let currentUser = null;

    function showToast(message, type = 'success') {
        const toast = document.getElementById('toast');
        toast.textContent = message;
        toast.style.backgroundColor = type === 'success' ? '#22c55e' : '#ef4444';
        toast.classList.add('show');
        setTimeout(() => toast.classList.remove('show'), 3000);
    }

    function showUserList() {
        currentUser = null;
        userDetailsPage.classList.add('hidden');
        userListPage.classList.remove('hidden');
    }

    function showUserDetails(user) {
        currentUser = user;
        userDetailsTitle.textContent = `User Details - ${user.username}`;
        userIdInput.value = user.userID;
        usernameInput.value = user.username;
        fullNameInput.value = user.fullName;
        passwordInput.value = '';
        userListPage.classList.add('hidden');
        userDetailsPage.classList.remove('hidden');
    }

    // Normalize API response so front-end uses consistent keys
    function normalizeUsers(apiArray) {
        return apiArray.map(u => ({
            userID: u.userID ?? u.UserID ?? u.id ?? u.Id,
            username: u.username ?? u.UserName ?? u.Username ?? u.userName,
            fullName: u.fullName ?? u.FullName ?? u.full_name ?? '',
            isActive: (u.isActive ?? u.IsActive ?? u.active ?? false),
            dateCreated: u.dateCreated ?? u.DateCreated ?? u.created ?? null,
            password: u.password ?? ''
        }));
    }

    async function loadUsers() {
        try {
            const res = await fetch('/API/Admin/Users');
            if (!res.ok) throw new Error('Failed to fetch users');
            const data = await res.json();
            users = normalizeUsers(data);
            console.log('Users loaded:', users);
            renderUserList();
        } catch (err) {
            console.error(err);
            showToast('Failed to load users', 'error');
        }
    }

    function renderUserList() {
        userListBody.innerHTML = '';
        users.forEach(user => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
        <td>${user.userID}</td>
        <td>${escapeHtml(user.username)}</td>
        <td>${escapeHtml(user.fullName)}</td>
        <td>${user.isActive ? 'Active' : 'Disabled'}</td>
        <td>${user.dateCreated ? new Date(user.dateCreated).toLocaleDateString() : 'N/A'}</td>
        <td>
          <button class="button blue edit-user" data-id="${user.userID}">Edit</button>
          <button class="button red remove-user" data-id="${user.userID}">Remove</button>
        </td>
      `;
            userListBody.appendChild(tr);
        });
    }

    // defensive HTML escape for display
    function escapeHtml(s) {
        return s == null ? '' : String(s)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');
    }

    // Event delegation (robust: uses closest button)
    userListBody.addEventListener('click', async (e) => {
        const btn = e.target.closest('button');
        if (!btn || !btn.dataset.id) return;
        const userId = Number(btn.dataset.id);
        if (isNaN(userId)) return;

        if (btn.classList.contains('edit-user')) {
            const user = users.find(u => u.userID === userId);
            if (user) showUserDetails(user);
        } else if (btn.classList.contains('remove-user')) {
            if (!confirm('Delete this user?')) return;
            try {
                await deleteUser(userId);
                users = users.filter(u => u.userID !== userId);
                renderUserList();
                showToast('User deleted', 'success');
            } catch (err) {
                showToast('Delete failed', 'error');
            }
        }
    });

    // Delete API call
    async function deleteUser(userId) {
        const res = await fetch(`/API/Admin/DeleteUser/${userId}`, { method: 'DELETE' });
        if (!res.ok) throw new Error('Delete failed');
        return true;
    }

    // Add user UI
    addUserButton.addEventListener('click', () => addUserModal.style.display = 'flex');
    cancelAddUserBtn.addEventListener('click', () => addUserModal.style.display = 'none');

    addUserForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        const payload = {
            username: newUsernameInput.value,
            fullName: newFullNameInput.value,
            isActive: newActiveCheckbox.checked,
            password: newPasswordInput.value
        };
        try {
            const res = await fetch('/API/Admin/Users', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });
            if (!res.ok) throw new Error('Add failed');
            const added = await res.json();
            users.push(...normalizeUsers([added]));
            renderUserList();
            addUserModal.style.display = 'none';
            addUserForm.reset();
            showToast('User added', 'success');
        } catch (err) {
            console.error(err);
            showToast('Add failed', 'error');
        }
    });

    // Save (PUT) confirmation flow
    saveChangesButton.addEventListener('click', () => confirmModal.style.display = 'flex');
    confirmNoBtn.addEventListener('click', () => confirmModal.style.display = 'none');

    confirmYesBtn.addEventListener('click', async () => {
        confirmModal.style.display = 'none';
        if (!currentUser) return;
        const payload = {
            username: usernameInput.value,
            fullName: fullNameInput.value,
            password: passwordInput.value || null
        };
        try {
            const res = await fetch(`/API/Admin/Users/${currentUser.userID}`, {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });
            if (!res.ok) throw new Error('Update failed');
            const updated = await res.json();
            // merge updated into local users (normalize to ensure keys match)
            const norm = normalizeUsers([updated])[0];
            const idx = users.findIndex(u => u.userID === currentUser.userID);
            if (idx !== -1) users[idx] = { ...users[idx], ...norm };
            showToast('Changes saved', 'success');
            renderUserList();
            showUserList();
        } catch (err) {
            console.error(err);
            showToast('Save failed', 'error');
        }
    });

    backToUsersButton.addEventListener('click', showUserList);

    // initial load
    loadUsers();
});
