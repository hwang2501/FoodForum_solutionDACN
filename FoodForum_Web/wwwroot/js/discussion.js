const filterToggle = document.getElementById('filterToggle');
const filterDropdown = document.getElementById('filterDropdown');

if (filterToggle && filterDropdown) {
    // Toggle dropdown when button is clicked
    filterToggle.addEventListener('click', function (e) {
        e.stopPropagation();
        const icon = filterToggle.querySelector("i");
        if (icon) {
            icon.className = filterToggle.classList.contains('active') ? "bi bi-chevron-down" : "bi bi-chevron-up";
        }
        filterDropdown.classList.toggle('show');
        filterToggle.classList.toggle('active');
    });

    // Close dropdown when clicking outside
    document.addEventListener('click', function (e) {
        if (!filterDropdown.contains(e.target) && e.target !== filterToggle) {
            filterDropdown.classList.remove('show');
            filterToggle.classList.remove('active');
        }
    });

    // Prevent dropdown from closing when clicking inside
    filterDropdown.addEventListener('click', function (e) {
        e.stopPropagation();
    });
    const filterSubmitBtn = document.querySelector('.filter-submit-btn');
    if (filterSubmitBtn) {
        // Handle filter button click
        filterSubmitBtn.addEventListener('click', function () {
            // Add your filter logic here
            filterDropdown.classList.remove('show');
            filterToggle.classList.remove('active');
            const icon = filterToggle.querySelector("i");
            if (icon) {
                icon.className = "bi bi-chevron-down";
            }
        });
    }
}