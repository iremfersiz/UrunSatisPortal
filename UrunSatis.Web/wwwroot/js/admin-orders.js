(function () {
    var statusLabels = ['Beklemede', 'Onaylandı', 'Kargoda', 'Tamamlandı', 'İptal'];

    function alertShow(msg, ok) {
        $('#ord-alert').removeClass('d-none alert-danger alert-success').addClass(ok ? 'alert-success' : 'alert-danger').text(msg);
    }

    function load() {
        PortalApi.get('/api/orders').done(render).fail(function () { alertShow('Liste yüklenemedi.', false); });
    }

    function render(rows) {
        var $tb = $('#ord-rows').empty();
        $.each(rows || [], function (_, o) {
            var tr = $('<tr/>');
            tr.append('<td>' + o.id + '</td>');
            tr.append('<td>' + new Date(o.createdAt).toLocaleString('tr-TR') + '</td>');
            tr.append('<td>' + $('<div/>').text(o.userEmail || '').html() + '</td>');
            tr.append('<td>' + o.totalAmount + ' ₺</td>');
            var sel = $('<select class="form-select form-select-sm ord-status"/>').data('order-id', o.id);
            for (var i = 0; i <= 4; i++) {
                sel.append($('<option/>').val(i).text(statusLabels[i]));
            }
            sel.val(o.status);
            var td = $('<td/>').append(sel).append(' ')
                .append($('<button type="button" class="btn btn-sm btn-primary mt-1 btn-ord-save">Kaydet</button>').data('order-id', o.id));
            tr.append(td);
            $tb.append(tr);
        });
    }

    $(document).on('click', '.btn-ord-save', function () {
        var $td = $(this).closest('td');
        var id = $(this).data('order-id');
        var status = parseInt($td.find('select.ord-status').val(), 10);
        PortalApi.patchJson('/api/orders/' + id + '/status', { status: status }).done(function () {
            alertShow('Durum güncellendi.', true);
            load();
        }).fail(function () { alertShow('Güncellenemedi.', false); });
    });

    $(function () { load(); });
})();
