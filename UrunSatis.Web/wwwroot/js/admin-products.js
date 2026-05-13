(function () {
    var modal;
    var categories = [];

    function alertShow(msg, ok) {
        $('#pr-alert').removeClass('d-none alert-danger alert-success').addClass(ok ? 'alert-success' : 'alert-danger').text(msg);
    }

    function loadCategories(cb) {
        PortalApi.get('/api/categories').done(function (rows) {
            categories = rows || [];
            var $s = $('#pr-category').empty();
            $.each(categories, function (_, c) {
                $s.append($('<option/>').val(c.id).text(c.name));
            });
            if (cb) cb();
        });
    }

    function loadProducts() {
        PortalApi.get('/api/products?onlyActive=false').done(render).fail(function () { alertShow('Ürün listesi yüklenemedi.', false); });
    }

    function render(rows) {
        var $tb = $('#pr-rows').empty();
        $.each(rows || [], function (_, p) {
            var tr = $('<tr/>');
            tr.append('<td>' + p.id + '</td>');
            tr.append('<td>' + $('<div/>').text(p.name).html() + '</td>');
            tr.append('<td>' + p.price + '</td>');
            tr.append('<td>' + p.stock + '</td>');
            tr.append('<td>' + $('<div/>').text(p.categoryName || '').html() + '</td>');
            tr.append('<td>' + (p.isActive ? 'Evet' : 'Hayır') + '</td>');
            var td = $('<td/>');
            td.append($('<button type="button" class="btn btn-sm btn-outline-primary me-1 btn-pr-edit">Düzenle</button>').data('id', p.id));
            td.append($('<button type="button" class="btn btn-sm btn-outline-danger btn-pr-del">Sil</button>').data('id', p.id));
            tr.append(td);
            $tb.append(tr);
        });
    }

    function openModal(product) {
        $('#pr-id').val(product ? product.id : '');
        $('#pr-name').val(product ? product.name : '');
        $('#pr-desc').val(product ? (product.description || '') : '');
        $('#pr-price').val(product ? product.price : '');
        $('#pr-stock').val(product ? product.stock : '');
        if (product) $('#pr-category').val(String(product.categoryId));
        else $('#pr-category').val($('#pr-category option:first').val());
        $('#pr-active').prop('checked', product ? product.isActive : true);
        modal.show();
    }

    $(document).on('click', '.btn-pr-edit', function () {
        var id = $(this).data('id');
        PortalApi.get('/api/products/' + id).done(function (p) { openModal(p); }).fail(function () { alertShow('Ürün okunamadı.', false); });
    });

    $(document).on('click', '.btn-pr-del', function () {
        var id = $(this).data('id');
        if (!confirm('Silinsin mi?')) return;
        PortalApi.delete('/api/products/' + id).done(function () {
            alertShow('Silindi.', true);
            loadProducts();
        }).fail(function () { alertShow('Silinemedi.', false); });
    });

    $('#btn-pr-new').on('click', function () {
        loadCategories(function () { openModal(null); });
    });

    $('#btn-pr-save').on('click', function () {
        var id = $('#pr-id').val();
        var body = {
            name: $('#pr-name').val(),
            description: $('#pr-desc').val() || null,
            price: parseFloat($('#pr-price').val()),
            stock: parseInt($('#pr-stock').val(), 10),
            isActive: $('#pr-active').is(':checked'),
            categoryId: parseInt($('#pr-category').val(), 10)
        };
        if (!body.name || isNaN(body.price) || isNaN(body.stock) || isNaN(body.categoryId)) {
            alertShow('Alanları kontrol edin.', false);
            return;
        }
        if (id) {
            PortalApi.putJson('/api/products/' + id, body).done(function () {
                modal.hide();
                alertShow('Güncellendi.', true);
                loadProducts();
            }).fail(function () { alertShow('Kayıt başarısız.', false); });
        } else {
            PortalApi.postJson('/api/products', body).done(function () {
                modal.hide();
                alertShow('Eklendi.', true);
                loadProducts();
            }).fail(function () { alertShow('Kayıt başarısız.', false); });
        }
    });

    $(function () {
        modal = new bootstrap.Modal(document.getElementById('modal-pr'));
        loadCategories(loadProducts);
    });
})();
