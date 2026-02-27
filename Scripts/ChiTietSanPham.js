<script>
    function selectSize(btn, size) {
        // bỏ active ở tất cả button
        btn.parentElement.querySelectorAll(".size-btn").forEach(b => b.classList.remove("active"));
    // set active cho button được chọn
    btn.classList.add("active");
    // lưu vào hidden field
    let hidden = btn.parentElement.parentElement.querySelector("input[type='hidden']");
    if (hidden) hidden.value = size;
}
</script>
