document.addEventListener("DOMContentLoaded", function () {
    // Phân trang
    const rowsPerPage = 10;
    const table = document.getElementById("userTable");
    if (!table) return;
    const rows = table.getElementsByTagName("tr");
    let currentPage = 1;
    const totalPages = Math.ceil(rows.length / rowsPerPage);

    function showPage(page) {
        currentPage = page;
        for (let i = 0; i < rows.length; i++) {
            rows[i].style.display = "none";
        }
        let start = (page - 1) * rowsPerPage;
        let end = start + rowsPerPage;
        for (let i = start; i < end && i < rows.length; i++) {
            rows[i].style.display = "";
        }
        document.getElementById("pageInfo").innerText =
            "Trang " + currentPage + " / " + totalPages;
    }

    document.getElementById("prevBtn").addEventListener("click", function () {
        if (currentPage > 1) showPage(currentPage - 1);
    });

    document.getElementById("nextBtn").addEventListener("click", function () {
        if (currentPage < totalPages) showPage(currentPage + 1);
    });

    showPage(1);

    // Search
    const searchInput = document.getElementById("searchInput");
    if (searchInput) {
        searchInput.addEventListener("keyup", function (e) {
            if (e.key === "Enter") searchUser();
        });
    }
});

function searchUser() {
    const keyword = document.getElementById("searchInput").value.toLowerCase().trim();
    const rows = document.querySelectorAll("#userTable tr");
    let found = 0;

    rows.forEach(row => {
        const hoTen = row.cells[1]?.innerText.toLowerCase() || "";
        if (hoTen.includes(keyword)) {
            row.style.display = "";
            found++;
        } else {
            row.style.display = "none";
        }
    });

    document.getElementById("noResult").style.display = found === 0 ? "block" : "none";
}

function clearSearch() {
    document.getElementById("searchInput").value = "";
    const rows = document.querySelectorAll("#userTable tr");
    rows.forEach(row => row.style.display = "");
    document.getElementById("noResult").style.display = "none";
}