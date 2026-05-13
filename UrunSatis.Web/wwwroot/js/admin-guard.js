/** Yönetici sayfalarına yalnızca Admin rolü (JWT'den sessionStorage) ile erişim */
(function () {
    try {
        var roles = JSON.parse(sessionStorage.getItem('portal_roles') || '[]');
        if (!roles.length || roles.indexOf('Admin') < 0) {
            window.location.href = '/Account/Login?returnUrl=' + encodeURIComponent(window.location.pathname + window.location.search);
        }
    } catch {
        window.location.href = '/Account/Login';
    }
})();
