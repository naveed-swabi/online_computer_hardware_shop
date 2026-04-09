// Site wide JavaScript

// Update cart count
function updateCartCount() {
    $.get('/Cart/GetCount', function (data) {
        $('#cartCount').text(data);
    });
}

// Load categories for dropdown
$(document).ready(function () {
    $.get('/api/categories', function (categories) {
        var dropdown = $('#categoriesDropdown');
        categories.forEach(function (category) {
            dropdown.append(`<li><a class="dropdown-item" href="/Products?category=${category}">${category}</a></li>`);
        });
    });
});

// Toastr configuration
toastr.options = {
    "closeButton": true,
    "progressBar": true,
    "positionClass": "toast-top-right",
    "showDuration": "300",
    "hideDuration": "1000",
    "timeOut": "5000",
    "extendedTimeOut": "1000"
};

// Auto logout warning
var inactivityTime = function () {
    var time;
    window.onload = resetTimer;
    document.onmousemove = resetTimer;
    document.onkeypress = resetTimer;

    function logout() {
        $.post('/Account/Logout', function () {
            window.location.href = '/';
        });
    }

    function resetTimer() {
        clearTimeout(time);
        time = setTimeout(logout, 3600000); // 1 hour
    }
};

// Enable if user is logged in
if ($('body').data('user-authenticated')) {
    inactivityTime();
}