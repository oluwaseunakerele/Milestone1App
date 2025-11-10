function bindFormSubmission() {

    $(document).on('submit', 'form', function (e) {
        e.preventDefault();

        alert("Form submit is being handled by AJAX instead of the default form submission");
        var form = $(this);
        $.ajax({
            url: '/Home/UpdateProductFromModal',
            type: 'POST',
            data: form.serialize(),
            success: function (res) {
                alert(res);
                var productId = form.find('input[name="Id"]').val();

                $(`div[data-id="${productId}"] .card`).html(res);

                var modal = bootstrap.Modal.getInstance(document.getElementById('editProductModal'));
                modal.hide();
            },
            error: function (xhr) {
                console.error('Update failed:', xhr.status, xhr.responseText);
            }
        })
    })
}