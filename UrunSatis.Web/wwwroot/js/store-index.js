(function () {
    function showAlert(msg, ok) {
        var $a = $('#alert-shop').removeClass('d-none alert-danger alert-success');
        $a.addClass(ok ? 'alert-success' : 'alert-danger').text(msg);
    }

    function loadCategories() {
        PortalApi.get('/api/categories').done(function (rows) {
            var $s = $('#filter-category').empty().append('<option value="">Tümü</option>');
            $.each(rows, function (_, c) {
                $s.append($('<option/>').val(c.id).text(c.name));
            });
        }).fail(function () { showAlert('Kategoriler yüklenemedi (API çalışıyor mu?).', false); });
    }

    function loadProducts() {
        var cid = $('#filter-category').val();
        var q = $.param({ onlyActive: true });
        if (cid) q += '&categoryId=' + encodeURIComponent(cid);
        PortalApi.get('/api/products?' + q).done(renderProducts).fail(function () {
            showAlert('Ürünler yüklenemedi.', false);
        });
    }

    function renderProducts(rows) {
        var $w = $('#product-list').empty();
        if (!rows || !rows.length) {
            $w.append('<p class="text-muted">Ürün bulunamadı.</p>');
            return;
        }
        $.each(rows, function (_, p) {
            var col = $('<div class="col-md-6 col-lg-4"/>');
            var card = $('<div class="card h-100 portal-product-card"/>');
            var body = $('<div class="card-body"/>');
            body.append('<h5 class="card-title">' + $('<div/>').text(p.name).html() + '</h5>');
            body.append('<p class="card-text small text-muted">' + $('<div/>').text(p.description || '').html() + '</p>');
            body.append('<p class="fw-bold">' + p.price + ' ₺ <span class="text-secondary small">Stok: ' + p.stock + '</span></p>');
            var btn = $('<button type="button" class="btn btn-outline-primary btn-sm btn-add">Sepete ekle</button>');
            btn.data('product', { id: p.id, name: p.name, price: p.price });
            body.append(btn);
            card.append(body);
            col.append(card);
            $w.append(col);
        });
    }

    function cartAdd(p) {
        var cart = [];
        try { cart = JSON.parse(sessionStorage.getItem('portal_cart') || '[]'); } catch { }
        var line = cart.find(function (x) { return x.productId === p.id; });
        if (line) line.qty += 1;
        else cart.push({ productId: p.id, name: p.name, price: p.price, qty: 1 });
        sessionStorage.setItem('portal_cart', JSON.stringify(cart));
        showAlert('Ürün sepete eklendi.', true);
    }

    $(document).on('click', '.btn-add', function () {
        var p = $(this).data('product');
        if (!p) return;
        cartAdd({ id: p.id, name: p.name, price: p.price });
    });

    $(function () {
        loadCategories();
        loadProducts();
        $('#filter-category').on('change', loadProducts);
    });
})();
