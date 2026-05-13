(function () {
    var modal;

    function alertShow(msg, ok) {
        $('#cat-alert').removeClass('d-none alert-danger alert-success').addClass(ok ? 'alert-success' : 'alert-danger').text(msg);
    }

    function load() {
        PortalApi.get('/api/categories').done(render).fail(function () { alertShow('Liste yüklenemedi.', false); });
    }

    function render(rows) {
        var $tb = $('#cat-rows').empty();
        $.each(rows || [], function (_, c) {
            var tr = $('<tr/>');
            tr.append('<td>' + c.id + '</td>');
            tr.append('<td>' + $('<div/>').text(c.name).html() + '</td>');
            tr.append('<td>' + $('<div/>').text(c.description || '').html() + '</td>');
            var td = $('<td/>');
            var b1 = $('<button type="button" class="btn btn-sm btn-outline-primary me-1 btn-cat-edit">Düzenle</button>');
            b1.data('row', c);
            var b2 = $('<button type="button" class="btn btn-sm btn-outline-danger btn-cat-del">Sil</button>');
            b2.data('id', c.id);
            td.append(b1, b2);
            tr.append(td);
            $tb.append(tr);
        });
    }

    $(document).on('click', '.btn-cat-edit', function () {
        var c = $(this).data('row');
        if (!c) return;
        $('#cat-id').val(c.id);
        $('#cat-name').val(c.name);
        $('#cat-desc').val(c.description || '');
        modal.show();
    });

    $(document).on('click', '.btn-cat-del', function () {
        var id = $(this).data('id');
        if (!confirm('Silinsin mi?')) return;
        PortalApi.delete('/api/categories/' + id).done(function () {
            alertShow('Silindi.', true);
            load();
        }).fail(function (xhr) {
            var m = 'Silinemedi.';
            if (xhr.responseJSON && xhr.responseJSON.message) m = xhr.responseJSON.message;
            alertShow(m, false);
        });
    });

    $('#btn-cat-new').on('click', function () {
        $('#cat-id').val('');
        $('#cat-name').val('');
        $('#cat-desc').val('');
        modal.show();
    });

    $('#btn-cat-save').on('click', function () {
        var id = $('#cat-id').val();
        var body = { name: $('#cat-name').val(), description: $('#cat-desc').val() || null };
        if (!body.name) return;
        if (id) {
            PortalApi.putJson('/api/categories/' + id, body).done(function () {
                modal.hide();
                alertShow('Güncellendi.', true);
                load();
            }).fail(function () { alertShow('Kayıt başarısız.', false); });
        } else {
            PortalApi.postJson('/api/categories', body).done(function () {
                modal.hide();
                alertShow('Eklendi.', true);
                load();
            }).fail(function () { alertShow('Kayıt başarısız.', false); });
        }
    });

    $(function () {
        modal = new bootstrap.Modal(document.getElementById('modal-cat'));
        load();
    });
})();
