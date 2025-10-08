
    let isEditing = false;
let currentStream = null;
let tempImageData = null;

// Theme toggle functionality
function toggleTheme() {
    const toggle = document.querySelector('.theme-toggle');
    const body = document.body;

    toggle.classList.toggle('active');
    body.classList.toggle('light-theme');
}

// Profile editing
function toggleEdit() {
    isEditing = !isEditing;
    const inputs = document.querySelectorAll('.form-input, .form-select, .form-textarea');
    const editBtn = document.getElementById('editBtn');
    const saveBtn = document.getElementById('saveBtn');

    inputs.forEach(input => {
        if (input.tagName === 'SELECT') {
            input.disabled = !isEditing;
        } else {
            input.readOnly = !isEditing;
        }
    });

    if (isEditing) {
        editBtn.classList.add('hidden');
        saveBtn.classList.remove('hidden');
        inputs[0].focus();
    } else {
        editBtn.classList.remove('hidden');
        saveBtn.classList.add('hidden');
    }
}

function saveProfile(e) {
    // This will be handled by C# - just toggle UI for now
    e.preventDefault(); // stop double-post
    document.getElementById("language").disabled = false; // ✅ enable select before submit
    document.getElementById("profileForm").submit();

}
function saveProfile(e) {
    e.preventDefault();  // stops duplicate navigation
    document.getElementById("language").disabled = false;
    //preparePhotoForSave(); // include photo in hidden input
    document.getElementById("profileForm").submit();
}

function goBack() {
    // This will be handled by C#
    console.log('Back button clicked - C# will handle navigation');
}

// Profile picture modal
function openProfileModal() {
    const modal = document.getElementById('profileModal');
    const profileImage = document.getElementById('profileImage');
    const previewImage = document.getElementById('previewImage');
    const previewInitial = document.getElementById('previewInitial');

    // Copy current profile image to preview
    if (!profileImage.classList.contains('hidden')) {
        previewImage.src = profileImage.src;
        previewImage.classList.remove('hidden');
        previewInitial.classList.add('hidden');
    } else {
        previewImage.classList.add('hidden');
        previewInitial.classList.remove('hidden');
        previewInitial.textContent = document.getElementById('profileInitial').textContent;
    }

    modal.classList.add('show');
}

function closeProfileModal() {
    const modal = document.getElementById('profileModal');
    modal.classList.remove('show');
    stopCamera();
    tempImageData = null;
}

// File upload
function uploadFromFile() {
    document.getElementById('fileInput').click();
}

document.getElementById('fileInput').addEventListener('change', function (e) {
    const file = e.target.files[0];
    if (file) {
        const reader = new FileReader();
        reader.onload = function (e) {
            const previewImage = document.getElementById('previewImage');
            const previewInitial = document.getElementById('previewInitial');

            previewImage.src = e.target.result;
            previewImage.classList.remove('hidden');
            previewInitial.classList.add('hidden');

            tempImageData = e.target.result;
        };
        reader.readAsDataURL(file);
    }
});

// Camera functionality
function startCamera() {
    const video = document.getElementById('video');
    const captureBtn = document.getElementById('captureBtn');
    const cameraControls = document.getElementById('cameraControls');

    navigator.mediaDevices.getUserMedia({
        video: {
            facingMode: 'user',
            width: { ideal: 640 },
            height: { ideal: 480 }
        }
    })
        .then(stream => {
            currentStream = stream;
            video.srcObject = stream;
            video.classList.remove('hidden');
            captureBtn.classList.add('hidden');
            cameraControls.classList.remove('hidden');
        })
        .catch(err => {
            console.error('Error accessing camera:', err);
            alert('Could not access camera. Please check permissions.');
        });
}

function takePhoto() {
    const video = document.getElementById('video');
    const canvas = document.getElementById('canvas');
    const previewImage = document.getElementById('previewImage');
    const previewInitial = document.getElementById('previewInitial');

    canvas.width = video.videoWidth;
    canvas.height = video.videoHeight;

    const ctx = canvas.getContext('2d');
    ctx.drawImage(video, 0, 0);

    const imageData = canvas.toDataURL('image/jpeg', 0.8);

    previewImage.src = imageData;
    previewImage.classList.remove('hidden');
    previewInitial.classList.add('hidden');

    tempImageData = imageData;
    stopCamera();
}

function stopCamera() {
    const video = document.getElementById('video');
    const captureBtn = document.getElementById('captureBtn');
    const cameraControls = document.getElementById('cameraControls');

    if (currentStream) {
        currentStream.getTracks().forEach(track => track.stop());
        currentStream = null;
    }

    video.classList.add('hidden');
    captureBtn.classList.remove('hidden');
    cameraControls.classList.add('hidden');
}

// Remove photo
function removePhoto() {
    const previewImage = document.getElementById('previewImage');
    const previewInitial = document.getElementById('previewInitial');

    previewImage.classList.add('hidden');
    previewInitial.classList.remove('hidden');
    previewInitial.textContent = document.getElementById('name').value.charAt(0).toUpperCase() || 'U';

    tempImageData = null;
}

// Save photo
function savePhoto() {
    const profileImage = document.getElementById('profileImage');
    const profileInitial = document.getElementById('profileInitial');
    const previewImage = document.getElementById('previewImage');
    const previewInitial = document.getElementById('previewInitial');

    if (tempImageData) {
        profileImage.src = tempImageData;
        profileImage.classList.remove('hidden');
        profileInitial.classList.add('hidden');
    } else if (previewImage.classList.contains('hidden')) {
        profileImage.classList.add('hidden');
        profileInitial.classList.remove('hidden');
        profileInitial.textContent = previewInitial.textContent;
    }

    closeProfileModal();

    // Here you would normally send the image data to C# backend
    console.log('Photo saved - C# will handle the upload');
}

// Update profile initial when name changes
document.getElementById('name').addEventListener('input', function () {
    const name = this.value;
    const initial = name.charAt(0).toUpperCase() || 'U';
    document.getElementById('profileInitial').textContent = initial;
    document.getElementById('previewInitial').textContent = initial;
});

// Close modal when clicking outside
document.getElementById('profileModal').addEventListener('click', function (e) {
    if (e.target === this) {
        closeProfileModal();
    }
});


function preparePhotoForSave() {
    // Put the tempImageData into hidden input
    const hiddenInput = document.getElementById("photoData");
    if (tempImageData) {
        hiddenInput.value = tempImageData;
    } else {
        hiddenInput.value = '';
    }

    // Keep your UI logic (preview, modal close)
    savePhoto(); // this already handles updating profile image & closing modal
}
