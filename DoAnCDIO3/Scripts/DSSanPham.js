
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