(function () {
    function alertShow(msg, ok) {
        $('#usr-alert').removeClass('d-none alert-danger alert-success').addClass(ok ? 'alert-success' : 'alert-danger').text(msg);
    }

    function load() {
        PortalApi.get('/api/admin/users').done(render).fail(function () { alertShow('Liste yüklenemedi.', false); });
    }

    function render(rows) {
        var $tb = $('#usr-rows').empty();
        $.each(rows || [], function (_, u) {
            var roles = (u.roles || []).join(', ');
            var tr = $('<tr/>');
            tr.append('<td>' + $('<div/>').text(u.email || '').html() + '</td>');
            tr.append('<td>' + $('<div/>').text(u.fullName || '').html() + '</td>');
            tr.append('<td>' + $('<div/>').text(roles).html() + '</td>');
            var td = $('<td/>');
            td.append($('<button type="button" class="btn btn-sm btn-outline-success me-1 btn-role-add">Admin ver</button>').data('uid', u.id));
            td.append($('<button type="button" class="btn btn-sm btn-outline-warning btn-role-rem">Admin kaldır</button>').data('uid', u.id));
            tr.append(td);
            $tb.append(tr);
        });
    }

    $(document).on('click', '.btn-role-add', function () {
        var userId = $(this).data('uid');
        PortalApi.postJson('/api/admin/roles/assign', { userId: userId, roleName: 'Admin' }).done(function () {
            alertShow('Rol atandı.', true);
            load();
        }).fail(function (xhr) {
            var m = 'İşlem başarısız.';
            if (xhr.responseJSON && xhr.responseJSON.message) m = xhr.responseJSON.message;
            alertShow(m, false);
        });
    });

    $(document).on('click', '.btn-role-rem', function () {
        var userId = $(this).data('uid');
        PortalApi.postJson('/api/admin/roles/remove', { userId: userId, roleName: 'Admin' }).done(function () {
            alertShow('Rol kaldırıldı.', true);
            load();
        }).fail(function (xhr) {
            var m = 'İşlem başarısız.';
            if (xhr.responseJSON && xhr.responseJSON.message) m = xhr.responseJSON.message;
            alertShow(m, false);
        });
    });

    $(function () { load(); });
})();
