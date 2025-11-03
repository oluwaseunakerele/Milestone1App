function updateComputedFields(taxRate) {
    var price = parseFloat($("#Price").val());

    if (!isNaN(price)) {
        var tax = price * taxRate;
        var formattedTax = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(tax);
        $("#FormattedEstimatedTax").val(formattedTax);
    }
}

// only allow one of the image input fields to be filled in
function toggleImageInput() {
    var imageFile = $("#ImageFile");
    var imageURL = $("#ImageURL");

    if (imageFile.val()) {
        imageURL.prop('disabled', true);
        imageURL.val("");
    } else {
        imageURL.prop('disabled', false);
    }

    if (imageURL.val()) {
        imageFile.prop('disabled', true);
        imageFile.val("");
    } else {
        imageFile.prop('disabled', false);
    }
}

// Bind events for dynamically loaded content
function bindDynamicEvents(taxRate) {
    $("#Price").on("input change", function () {
        updateComputedFields(taxRate);
    });

    $("#ImageFile, #ImageURL").on("input change", toggleImageInput);
}

// Initialize form fields and events
function initializeForm(taxRate) {
    updateComputedFields(taxRate);
    toggleImageInput();
    bindDynamicEvents(taxRate);
}