// ===== THÔNG BÁO =====
function showMessage(message) {
    alert(message);
}

// ===== XÁC NHẬN XÓA SẢN PHẨM =====
function confirmDelete() {
    return confirm("Bạn có chắc chắn muốn xóa sản phẩm này không ?");
}

// ===== TĂNG GIẢM SỐ LƯỢNG =====
function changeQuantity(button, amount) {
    var parent = button.parentElement;
    var input = parent.querySelector("input");

    if (input == null) return;
    var quantity = parseInt(input.value) || 1;
    quantity = quantity + amount;
    if (quantity < 1) {
        quantity = 1;
    }
    input.value = quantity;

}

// ===== KIỂM TRA SỐ LƯỢNG =====
document.addEventListener("DOMContentLoaded", function () {
    var inputs = document.querySelectorAll(".quantity - input");

    inputs.forEach(function (input) {
        input.addEventListener("change", function () {
            var quantity = parseInt(input.value) || 1;
            if (quantity < 1) {
                quantity = 1;
            }
            input.value = quantity;
        });
    });

});