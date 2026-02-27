
    function increaseQty(btn) {
    const input = btn.previousElementSibling;
    let value = parseInt(input.value) || 1;
    input.value = value + 1;
}

function decreaseQty(btn) {
    const input = btn.nextElementSibling;
    let value = parseInt(input.value) || 1;
    if (value > 1) input.value = value - 1;
}


    function selectSize(btn, size) {
        // Xóa active các nút khác
        btn.parentElement.querySelectorAll(".size-btn").forEach(b => b.classList.remove("active"));
    // Active nút được chọn
    btn.classList.add("active");
    // Lưu vào hidden field
    let hidden = btn.closest(".product-size").querySelector("input[type='hidden']");
    if (hidden) hidden.value = size;
}
        