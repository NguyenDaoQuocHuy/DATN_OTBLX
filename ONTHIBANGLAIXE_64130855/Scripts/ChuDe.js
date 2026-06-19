document.addEventListener("DOMContentLoaded", function () {
    const rowsPerPage = 10;
    const table = document.getElementById("chuDeTable");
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
});