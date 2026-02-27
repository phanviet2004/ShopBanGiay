document.addEventListener("DOMContentLoaded", function () {
    const header = document.getElementById("chat-header");
    const box = document.getElementById("chat-box");

    header.onclick = function () {
        if (box.style.display === "none" || box.style.display === "") {
            box.style.display = "flex";
        } else {
            box.style.display = "none";
        }
    };
});
