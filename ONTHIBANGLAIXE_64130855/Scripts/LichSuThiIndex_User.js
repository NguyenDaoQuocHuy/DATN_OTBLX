
    var DATA = [];          // toàn bộ dữ liệu gốc từ API
    var FILTERED = [];      // sau khi lọc

    //  HÀM TIỆN ÍCH
    function escapeHtml(str) {
        if (str === null || str === undefined) return "";
    return String(str)
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;");
    }

// Format ngày: từ "2026-05-13T10:24:00" → "13/05/2026 10:24"
function formatDate(isoString) {
    if (!isoString) return "--";
    // Trường hợp Json trả về kiểu /Date(123456789)/
    if (typeof isoString === "string" && isoString.indexOf("/Date(") === 0) {
        var ms = parseInt(isoString.substr(6));
        var d = new Date(ms);
        return formatDateObj(d);
    }
    var d = new Date(isoString);
    if (isNaN(d.getTime())) return "--";
    return formatDateObj(d);
}

function formatDateObj(d) {
    var dd = String(d.getDate()).padStart(2, "0");
    var mm = String(d.getMonth() + 1).padStart(2, "0");
    var yy = d.getFullYear();
    var hh = String(d.getHours()).padStart(2, "0");
    var mi = String(d.getMinutes()).padStart(2, "0");
    return dd + "/" + mm + "/" + yy + " " + hh + ":" + mi;
}

// Format thời lượng: từ giây → "12:35"
function formatDuration(seconds) {
    if (!seconds || seconds <= 0) return "--";
    var m = Math.floor(seconds / 60);
    var s = seconds % 60;
    return String(m).padStart(2, "0") + ":" + String(s).padStart(2, "0");
}

//  LOAD DỮ LIỆU
document.addEventListener("DOMContentLoaded", function () {
    loadLichSu();
});

function loadLichSu() {
    fetch("/User/LichSuThi/LayLichSu")
        .then(function (res) { return res.json(); })
        .then(function (resp) {
            if (!resp.success) {
                showError(resp.message || "Không lấy được dữ liệu");
                return;
            }

            // Cập nhật 4 ô thống kê
            document.getElementById("statTongBai").innerText = resp.tongBai;
            document.getElementById("statDau").innerText = resp.soBaiDau;
            document.getElementById("statTyLe").innerText = resp.tyLeDau + "%";
            document.getElementById("statHang").innerText = resp.hangThuongThi || "--";

            DATA = resp.data || [];
            FILTERED = DATA.slice();
            renderBang();
        })
        .catch(function () { showError("Lỗi kết nối"); });
}

function showError(msg) {
    document.getElementById("bangLichSu").innerHTML =
        '<tr><td colspan="7" style="padding:40px; text-align:center; color:#b91c1c;">'
        + escapeHtml(msg) + '</td></tr>';
}

//  LỌC
function applyFilter() {
    var hang = document.getElementById("filterHang").value;
    var kq = document.getElementById("filterKetQua").value;

    FILTERED = DATA.filter(function (b) {
        if (hang && b.TenHang !== hang) return false;
        if (kq === "dau" && b.KetQua !== true) return false;
        if (kq === "rot" && b.KetQua === true) return false;
        return true;
    });

    renderBang();
}

//  RENDER BẢNG
function renderBang() {
    var info = document.getElementById("filterInfo");
    info.innerText = "Hiển thị " + FILTERED.length + " / " + DATA.length + " bài";

    var tbody = document.getElementById("bangLichSu");

    if (FILTERED.length === 0) {
        tbody.innerHTML =
            '<tr><td colspan="7" style="padding:40px; text-align:center; color:#a3a3a3;">'
            + 'Chưa có bài thi nào</td></tr>';
        return;
    }

    var html = "";
    FILTERED.forEach(function (b) {
        // Kết quả: đậu / rớt / rớt-liệt
        var kqHtml = "";
        if (b.KetQua === true) {
            kqHtml = '<span style="color:#15803d; font-weight:500;">● Đậu</span>';
        } else if (b.SaiCauDiemLiet === true) {
            kqHtml = '<span style="color:#b91c1c; font-weight:500;">● Rớt</span>'
                + '<span style="color:#737373; font-size:11.5px;"> (sai câu liệt)</span>';
        } else {
            kqHtml = '<span style="color:#b91c1c; font-weight:500;">● Rớt</span>';
        }

        // Điểm: 28/30 - màu xanh nếu đậu, đỏ nếu rớt
        var diemColor = (b.KetQua === true) ? "#15803d" : "#b91c1c";
        var diem = (b.SoCauDung || 0) + "/" + (b.TongSoCau || 0);

        html += '<tr style="border-bottom:1px solid #f0f0f0;">'
            + '<td style="padding:12px 14px; color:#525252;">' + b.MaBaiThi + '</td>'
            + '<td style="padding:12px 14px;">' + formatDate(b.ThoiDiemBatDau) + '</td>'
            + '<td style="padding:12px 14px;">' + escapeHtml(b.TenHang || "--") + '</td>'
            + '<td style="padding:12px 14px; font-weight:600; color:' + diemColor + ';">' + diem + '</td>'
            + '<td style="padding:12px 14px; color:#525252;">' + formatDuration(b.ThoiLuongLamBai) + '</td>'
            + '<td style="padding:12px 14px;">' + kqHtml + '</td>'
            + '<td style="padding:12px 14px; text-align:right;">'
            + '<a href="/User/LichSu/ChiTiet/' + b.MaBaiThi + '" '
            + 'style="color:#1677ff; font-size:12.5px; text-decoration:none;">Xem chi tiết</a>'
            + '</td>'
            + '</tr>';
    });

    tbody.innerHTML = html;
