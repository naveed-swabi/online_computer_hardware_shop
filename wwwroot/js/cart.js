// Cart functionality

$(document).ready(function () {
    // Add to cart
    $('.add-to-cart').click(function () {
        var productId = $(this).data('product-id');
        var quantity = $(this).data('quantity') || 1;

        $.ajax({
            url: '/Cart/Add',
            type: 'POST',
            data: { productId: productId, quantity: quantity },
            success: function (response) {
                if (response.success) {
                    $('#cartCount').text(response.cartCount);
                    toastr.success('Product added to cart!');
                } else {
                    toastr.error('Failed to add product to cart');
                }
            },
            //error: function () {
            //    toastr.error('An error occurred');
            //}
        });
    });

    // Update cart item
    $('.update-cart').change(function () {
        var productId = $(this).data('product-id');
        var quantity = $(this).val();

        $.ajax({
            url: '/Cart/Update',
            type: 'POST',
            data: { productId: productId, quantity: quantity },
            success: function (response) {
                if (response.success) {
                    location.reload();
                }
            }
        });
    });

    // Remove from cart
    $('.remove-from-cart').click(function () {
        var productId = $(this).data('product-id');

        $.ajax({
            url: '/Cart/Remove',
            type: 'POST',
            data: { productId: productId },
            success: function (response) {
                if (response.success) {
                    $('#cartCount').text(response.cartCount);
                    toastr.success('Product removed from cart');

                    if (response.cartCount === 0) {
                        location.reload();
                    } else {
                        $(`tr[data-product-id="${productId}"]`).remove();
                    }
                }
            }
        });
    });
});