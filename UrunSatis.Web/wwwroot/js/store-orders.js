(function () {
    function esc(s) { return $('<div/>').text(s || '').html(); }

    $(function () {
        var $w = $('#orders-wrap');
        var $al = $('#alert-orders');
        if (!sessionStorage.getItem('portal_token')) {
            $al.removeClass('d-none').addClass('alert-warning').text('Siparişleri görmek için giriş yapın.');
            return;
        }
        PortalApi.get('/api/orders/my').done(function (rows) {
            if (!rows || !rows.length) {
                $w.html('<p class="text-muted">Henüz sipariş yok.</p>');
                return;
            }
            var html = '<div class="accordion" id="acc-orders">';
            $.each(rows, function (i, o) {
                var id = 'ord-' + o.id;
                html += '<div class="accordion-item"><h2 class="accordion-header">'
                    + '<button class="accordion-button' + (i ? ' collapsed' : '') + '" type="button" data-bs-toggle="collapse" data-bs-target="#' + id + '">'
                    + '#' + o.id + ' — ' + new Date(o.createdAt).toLocaleString('tr-TR') + ' — ' + o.totalAmount + ' ₺ — Durum: ' + o.status
                    + '</button></h2><div id="' + id + '" class="accordion-collapse collapse' + (i ? '' : ' show') + '" data-bs-parent="#acc-orders">'
                    + '<div class="accordion-body"><table class="table table-sm"><thead><tr><th>Ürün</th><th>Adet</th><th>Birim</th><th>Ara</th></tr></thead><tbody>';
                $.each(o.lines || [], function (_, l) {
                    html += '<tr><td>' + esc(l.productName) + '</td><td>' + l.quantity + '</td><td>' + l.unitPrice + '</td><td>' + l.lineTotal + '</td></tr>';
                });
                html += '</tbody></table></div></div></div>';
            });
            html += '</div>';
            $w.html(html);
        }).fail(function () {
            $al.removeClass('d-none').addClass('alert-danger').text('Siparişler yüklenemedi.');
        });
    });
})();
