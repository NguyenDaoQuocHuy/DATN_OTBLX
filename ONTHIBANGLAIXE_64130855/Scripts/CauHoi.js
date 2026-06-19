let currentPage = 1;
let totalPages = 1;
let rows = [];

document.addEventListener("DOMContentLoaded", function () {
    const rowsPerPage = 10;
    const table = document.getElementById("cauHoiTable");
    if (!table) return;
    rows = table.getElementsByTagName("tr");
    totalPages = Math.ceil(rows.length / rowsPerPage);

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

    // Enter để đến trang
    const goToInput = document.getElementById("goToPage");
    if (goToInput) {
        goToInput.addEventListener("keyup", function (e) {
            if (e.key === "Enter") goToPageFn();
        });
    }

    showPage(1);
});

function goToPageFn() {
    const input = document.getElementById("goToPage");
    const page = parseInt(input.value);
    if (!isNaN(page) && page >= 1 && page <= totalPages) {
        showPage(page);
        input.value = "";
    } else {
        alert("Trang không hợp lệ! (1 - " + totalPages + ")");
        input.value = "";
    }
}

function showPage(page) {
    const rowsPerPage = 10;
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


