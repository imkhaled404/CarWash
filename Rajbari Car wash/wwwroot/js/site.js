$(document).ready(function() {
    // Close Highlight Bar
    $('.close-highlight').on('click', function() {
        $('.highlight-bar').slideUp();
    });

    // Handle Navbar transparency on scroll if needed
    $(window).scroll(function() {
        if ($(this).scrollTop() > 50) {
            $('.navbar').addClass('navbar-scrolled');
        } else {
            $('.navbar').removeClass('navbar-scrolled');
        }
    });

    // YouTube Autoplay fix if needed (though iframe param should work)
    // Optional: Pre-fill location search
    $('#search-location').on('focus', function() {
        // Show suggestions if implemented
    });
});
