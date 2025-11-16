function bindEditProductEvent(taxRate) {

    $(document).on('click', '.edit-product', function (e) {
        e.preventDefault();

        var productId = $(this).data('id');
        alert(`You clicked the edit button for product id: ${productId}.`);
        $.ajax({

            url: '/Home/ShowUpdateModal',
            data: { id: productId },
            success: function (result) {

                $('#editProductModal .modal-content').html(result);

                var currentImage = $(`div[data-id="${productId}"] img`).attr('src');
                currentImage = currentImage.replace("/imgs/", "").trim();
                $('#ImageURL').val(currentImage);

                var modal = new bootstrap.Modal(document.getElementById('editProductModal'));
                modal.show();

                initializeForm(taxRate);
            },
            error: function () {
                console.error('An error occured while loading form.');
            }
        });
    });
}