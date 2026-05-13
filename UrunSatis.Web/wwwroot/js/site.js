$(function () {
    function refreshNav() {
        var token = sessionStorage.getItem('portal_token');
        var email = sessionStorage.getItem('portal_email') || '';
        $('#nav-auth-guest').toggleClass('d-none', !!token);
        $('#nav-auth-user').toggleClass('d-none', !token);
        $('#nav-user-email').text(email);
        var admin = false;
        try {
            admin = (JSON.parse(sessionStorage.getItem('portal_roles') || '[]') || []).indexOf('Admin') >= 0;
        } catch { }
        $('#nav-admin-li').toggleClass('d-none', !admin);
    }

    refreshNav();

    $(document).on('click', '#btn-logout', function (e) {
        e.preventDefault();
        PortalApi.clearAuth();
        try { sessionStorage.removeItem('portal_cart'); } catch { }
        refreshNav();
        window.location.href = '/';
    });
});
