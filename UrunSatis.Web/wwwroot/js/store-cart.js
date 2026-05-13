(function () {
    function cart() {
        try { return JSON.parse(sessionStorage.getItem('portal_cart') || '[]'); } catch { return []; }
    }
    function saveCart(items) {
        sessionStorage.setItem('portal_cart', JSON.stringify(items));
    }

    function render() {
        var items = cart();
        var $b = $('#cart-body').empty();
        var total = 0;
        if (!items.length) {
            $b.append('<tr><td colspan="5">Sepet boş.</td></tr>');
            $('#cart-total').text('0');
            return;
        }
        $.each(items, function (i, line) {
            var sub = line.price * line.qty;
            total += sub;
            var tr = $('<tr/>');
            tr.append('<td>' + $('<div/>').text(line.name).html() + '</td>');
            tr.append('<td>' + line.price + ' ₺</td>');
            tr.append('<td><input type="number" min="1" class="form-control form-control-sm qty" style="max-width:5rem" data-i="' + i + '" value="' + line.qty + '"/></td>');
            tr.append('<td>' + sub.toFixed(2) + ' ₺</td>');
            tr.append('<td><button type="button" class="btn btn-sm btn-outline-danger btn-remove" data-i="' + i + '">Sil</button></td>');
            $b.append(tr);
        });
        $('#cart-total').text(total.toFixed(2));
    }

    $(document).on('change', '.qty', function () {
        var items = cart();
        var i = parseInt($(this).data('i'), 10);
        var q = parseInt($(this).val(), 10) || 1;
        items[i].qty = q;
        saveCart(items);
        render();
    });

    $(document).on('click', '.btn-remove', function () {
        var items = cart();
        items.splice(parseInt($(this).data('i'), 10), 1);
        saveCart(items);
        render();
    });

    $('#btn-checkout').on('click', function () {
        var $al = $('#alert-cart').removeClass('d-none alert-danger alert-success');
        if (!sessionStorage.getItem('portal_token')) {
            $al.addClass('alert-warning').text('Önce giriş yapın.');
            window.location.href = '/Account/Login?returnUrl=' + encodeURIComponent('/Home/Cart');
            return;
        }
        var items = cart();
        if (!items.length) {
            $al.addClass('alert-danger').text('Sepet boş.');
            return;
        }
        var lines = items.map(function (x) {
            return { productId: x.productId, quantity: x.qty };
        });
        PortalApi.postJson('/api/orders', { lines: lines }).done(function () {
            sessionStorage.removeItem('portal_cart');
            $al.addClass('alert-success').text('Sipariş oluşturuldu.');
            render();
            setTimeout(function () { window.location.href = '/Home/MyOrders'; }, 900);
        }).fail(function (xhr) {
            var msg = 'Sipariş tamamlanamadı.';
            if (xhr.responseJSON && xhr.responseJSON.message) msg = xhr.responseJSON.message;
            $al.addClass('alert-danger').text(msg);
        });
    });

    $(function () { render(); });
})();
