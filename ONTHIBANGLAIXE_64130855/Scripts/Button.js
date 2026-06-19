function toggleMenu(maCauHoi, btn) {
    var menu = document.getElementById("menu_" + maCauHoi);
    var isOpen = menu.style.display === "block";

    // Đóng tất cả menu khác
    document.querySelectorAll("[id^='menu_']").forEach(function (m) {
        m.style.display = "none";
    });

    menu.style.display = isOpen ? "none" : "block";
}

// Bấm ngoài để đóng menu
document.addEventListener("click", function (e) {
    if (!e.target.closest("[id^='menu_']") && !e.target.closest("button[onclick*='toggleMenu']")) {
        document.querySelectorAll("[id^='menu_']").forEach(function (m) {
            m.style.display = "none";
        });
    }
});