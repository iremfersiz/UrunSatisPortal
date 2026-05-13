/**
 * Tüm istekler API tabanına jQuery AJAX ile gider (ödev: MVC tarafında DB yok).
 */
window.PortalApi = (function () {
    function base() {
        var el = document.getElementById('api-config');
        return el ? el.getAttribute('data-base').replace(/\/$/, '') : '';
    }

    function headers(jsonBody) {
        var h = { Accept: 'application/json' };
        if (jsonBody !== false) h['Content-Type'] = 'application/json';
        var t = sessionStorage.getItem('portal_token');
        if (t) h['Authorization'] = 'Bearer ' + t;
        return h;
    }

    function saveAuth(tokenResponse) {
        if (!tokenResponse || !tokenResponse.token) return;
        sessionStorage.setItem('portal_token', tokenResponse.token);
        sessionStorage.setItem('portal_email', tokenResponse.email || '');
        sessionStorage.setItem('portal_roles', JSON.stringify(tokenResponse.roles || []));
    }

    function clearAuth() {
        sessionStorage.removeItem('portal_token');
        sessionStorage.removeItem('portal_email');
        sessionStorage.removeItem('portal_roles');
    }

    function roles() {
        try {
            return JSON.parse(sessionStorage.getItem('portal_roles') || '[]');
        } catch {
            return [];
        }
    }

    function isAdmin() {
        return roles().indexOf('Admin') >= 0;
    }

    return {
        base: base,
        saveAuth: saveAuth,
        clearAuth: clearAuth,
        roles: roles,
        isAdmin: isAdmin,
        get: function (path) {
            return $.ajax({ url: base() + path, method: 'GET', headers: headers(false) });
        },
        postJson: function (path, body) {
            return $.ajax({
                url: base() + path,
                method: 'POST',
                headers: headers(true),
                data: JSON.stringify(body)
            });
        },
        putJson: function (path, body) {
            return $.ajax({
                url: base() + path,
                method: 'PUT',
                headers: headers(true),
                data: JSON.stringify(body)
            });
        },
        patchJson: function (path, body) {
            return $.ajax({
                url: base() + path,
                method: 'PATCH',
                headers: headers(true),
                data: JSON.stringify(body)
            });
        },
        delete: function (path) {
            return $.ajax({ url: base() + path, method: 'DELETE', headers: headers(false) });
        }
    };
})();
