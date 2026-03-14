// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function submitForm(name) {
    // Get the form element
    const form = document.getElementById(name);

    // Submit the form
    form.submit();
}

function onEnter(e, name) {
    if (e.value == "") {
        return;
    }
    // Get the form element
    const form = document.getElementById(name);
    // Submit the form
    form.submit();
}

const inputGroups = document.querySelectorAll(".input-group");

if (inputGroups && inputGroups.length > 0) {
    inputGroups.forEach((group) => {
        const passwordInput = group.querySelector(".password");
        const toggleBtn = group.querySelector(".toggle-password");
        if (!passwordInput || !toggleBtn) {
            return;
        }
        const icon = toggleBtn.querySelector('i');
        if (!icon) {
            return;
        }
        toggleBtn.addEventListener('click', () => {
            const type = passwordInput.getAttribute('type') === 'password' ? 'text' : 'password';
            passwordInput.setAttribute('type', type);

            // đổi icon
            icon.classList.toggle('bi-eye');
            icon.classList.toggle('bi-eye-slash');
        });
    });
}

const fileImageInput = document.getElementById("fileImageInput");
if (fileImageInput) {
    fileImageInput.addEventListener("change", function (event) {
        const file = event.target.files[0];
        if (file) {
            const reader = new FileReader();
            reader.onload = function (e) {
                const previewImage = document.getElementById("previewImage");
                if (previewImage) {
                    previewImage.src = e.target.result;
                    previewImage.style.display = "block"; // Show the image
                }
            };
            reader.readAsDataURL(file);
        }
    });
}

function setUpVideoPlayClick(videoWrapper) {
    const videoOverlay = videoWrapper.querySelector(".video-overlay");
    const playButton = videoWrapper.querySelector(".play-button");
    const youtubeVideo = videoWrapper.querySelector(".youtube-video");

    if (videoOverlay && playButton && youtubeVideo) {
        playButton.addEventListener("click", () => {
            // Hide overlay
            videoOverlay.style.display = "none";

            // Show and load video
            youtubeVideo.style.display = "block";
            youtubeVideo.src = youtubeVideo.getAttribute("data-src");
        });
        videoOverlay.addEventListener("click", () => {
            // Hide overlay
            videoOverlay.style.display = "none";

            // Show and load video
            youtubeVideo.style.display = "block";
            youtubeVideo.src = youtubeVideo.getAttribute("data-src");
        });
    }
}

const videoWrappers = document.querySelectorAll(".video-wrapper");
if (videoWrappers) {
    videoWrappers.forEach((videoWrapper) => setUpVideoPlayClick(videoWrapper));
}

// Gallery functionality
const thumbnails = document.querySelectorAll(".thumbnail");
const mainImageContainer = document.querySelector(".main-image");
if (thumbnails && mainImageContainer) {
    thumbnails.forEach((thumbnail) => {
        thumbnail.addEventListener("click", function () {
            // Remove active class from all thumbnails
            thumbnails.forEach((t) => t.classList.remove("active"));

            // Add active class to clicked thumbnail
            this.classList.add("active");

            const videoId = this.getAttribute("data-videoId");
            if (videoId) {
                const title = this.getAttribute("data-title") || "Youtube Video";
                const imageSrc = this.getAttribute("data-image");
                if (mainImageContainer) {
                    mainImageContainer.innerHTML = `<div class="video-wrapper">
                                <div class="video-overlay">
                                    <img src="${imageSrc}" alt="${title}">
                                    <div class="play-button">
                                        <i class="bi bi-play-fill"></i>
                                    </div>
                                </div>
                                <iframe class="youtube-video none-display" src=""
                                    data-src="https://www.youtube.com/embed/${videoId}?autoplay=1"
                                    title="${title}" frameborder="0"
                                    allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
                                    allowfullscreen>
                                </iframe>
                            </div>`;
                    const newVideoWrapper =
                        mainImageContainer.querySelector(".video-wrapper");
                    setUpVideoPlayClick(newVideoWrapper);
                }
            } else {
                // Update main image
                const newImageSrc = this.getAttribute("data-image");
                if (mainImageContainer && newImageSrc) {
                    mainImageContainer.innerHTML = `<img src="${newImageSrc}" alt="Preview Image" />`;
                }
            }
        });
    });
}

const uploadZone = document.getElementById('uploadZone');
const fileInput = document.getElementById('fileInput');
const chooseBtn = document.getElementById('chooseBtn');
const addMoreBtn = document.getElementById('addMoreBtn');
const imagesGrid = document.getElementById('imagesGrid');
const uploadPrompt = document.getElementById('uploadPrompt');
const uploadCounter = document.getElementById('uploadCounter');
const imageCount = document.getElementById('imageCount');

if (uploadZone && fileInput && chooseBtn && addMoreBtn && imagesGrid && uploadPrompt && uploadCounter && imageCount) {
    window.selectedFiles = [];
    window.bannerItemIndex = 0;
    const validExtensions = ['image/jpeg', 'image/png', 'image/jpg'];
    const validNameExt = ['.jpg', '.jpeg', '.png'];

    // Click handlers
    chooseBtn.addEventListener('click', () => fileInput.click());
    addMoreBtn.addEventListener('click', () => fileInput.click());
    uploadZone.addEventListener('click', (e) => {
        if (e.target === uploadZone) {
            fileInput.click();
        }
    });
    imagesGrid.addEventListener("click", () => fileInput.click());

    // File input change
    fileInput.addEventListener('change', (e) => {
        handleFiles(e.target.files);
    });

    // Drag and drop
    uploadZone.addEventListener('dragover', (e) => {
        e.preventDefault();
        uploadZone.classList.add('drag-over');
    });

    uploadZone.addEventListener('dragleave', () => {
        uploadZone.classList.remove('drag-over');
    });

    uploadZone.addEventListener('drop', (e) => {
        e.preventDefault();
        uploadZone.classList.remove('drag-over');
        handleFiles(e.dataTransfer.files);
    });

    function handleFiles(files) {
        const newFiles = Array.from(files).filter(file => {
            const mimeType = file.type.toLowerCase();
            if (mimeType && mimeType.length > 0) {
                if (!file.type.startsWith('image/')) return false;
                if (!validExtensions.includes(mimeType)) return false;
            } else {
                const name = file.name.toLowerCase();
                const hasValidExt = validNameExt.some(ext => name.endsWith(ext));

                if (!hasValidExt) return false;
            }
            const isDuplicate = window.selectedFiles.some(f =>
                f.name === file.name && f.size === file.size
            );
            return !isDuplicate;
        });

        window.selectedFiles = [...window.selectedFiles, ...newFiles];
        updateUI();
    }

    function updateUI() {
        fileInputSync();
        if (window.selectedFiles.length > 0) {
            //  Hide upload prompt and show images inside container
            uploadPrompt.classList.add('hidden');
            uploadCounter.classList.remove('hidden');
            addMoreBtn.classList.remove('hidden');
            imagesGrid.classList.remove('hidden');
            uploadZone.classList.add('has-images');

            imageCount.textContent = window.selectedFiles.length;
            renderImages();
        } else {
            //  Show upload prompt when no images
            uploadPrompt.classList.remove('hidden');
            uploadCounter.classList.add('hidden');
            addMoreBtn.classList.add('hidden');
            imagesGrid.classList.add('hidden');
            uploadZone.classList.remove('has-images');
        }
    }

    function renderImages() {
        imagesGrid.innerHTML = '';
        const bannerIndexInput = document.getElementById("bannerIndex");
        window.selectedFiles.forEach((file, index) => {
            const reader = new FileReader();

            reader.onload = (e) => {
                const imageItem = document.createElement('div');
                imageItem.className = 'image-item';
                imageItem.setAttribute('data-index', index);
                const bannerSpan = index == window.bannerItemIndex ? `<span class="banner-tag"><i class="bi bi-star-fill"></i> Ảnh đại diện</span>` :`<span class="choose-banner" data-index="${index}"><i class="bi bi-star-fill"></i></span>`;
                imageItem.innerHTML = `
    <img src="${e.target.result}" alt="${file.name}">
        <button type="button" class="remove-btn" onclick="removeImage(${index})">&times;</button>
        ${bannerSpan}`;
                imagesGrid.appendChild(imageItem);
                imageItem.addEventListener("click", (e) => {
                    e.stopPropagation();
                });
                const bannerSpanElement = imageItem.querySelector(".choose-banner");
                if (bannerSpanElement) {
                    bannerSpanElement.addEventListener("click", () => {
                        const index = bannerSpanElement.getAttribute("data-index");
                        window.bannerItemIndex = index;
                        if (bannerIndexInput) {
                            bannerIndexInput.value = index;
                        }
                        updateUI();
                    });
                }
            };

            reader.readAsDataURL(file);
        });
    }

    function fileInputSync() {
        if (!window.selectedFiles || window.selectedFiles.length == 0) {
            return;
        }
        const dt = new DataTransfer();
        window.selectedFiles.forEach(f => dt.items.add(f));
        fileInput.files = dt.files;
    }

    function removeImage(index) {
        const imageItem = document.querySelector(`.image-item[data-index="${index}"]`);
        if (imageItem) {
            imageItem.classList.add('fade-out');

            setTimeout(() => {
                window.selectedFiles.splice(index, 1);
                updateUI();
            }, 300);
        } else {
            window.selectedFiles.splice(index, 1);
            updateUI();
        }
    }
    // Make removeImage available globally
    window.removeImage = removeImage;
}

async function fetchAllFiles(galleriesData) {
    // Lấy ra các imageUrl để đưa vào selectedFiles
    const fetchPromises = galleriesData.map(async (item) => {
        if (item.ImageUrl) {
            const normalizedPath = item.ImageUrl.replace(/\\/g, '/');
            return await fetch('/img/' + item.ImageUrl)
                .then(response => response.blob())
                .then(blob => {
                    // tạo File object từ Blob (giữ name giống file gốc)
                    return new File([blob], normalizedPath, { type: blob.type });
                })
                .catch(err => console.error('Failed to fetch image as Blob:', err));
        }
    });
    const files = await Promise.all(fetchPromises);
    handleFiles(files);
}