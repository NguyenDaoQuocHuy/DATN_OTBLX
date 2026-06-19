
    var hangHienTai = "@hang";

    var DANH_SACH_CHU_DE = [
    {maChuDe: 1, ten: "Quy tắc giao thông",  icon: "🚦", bg: "#dbeafe", borderHover: "#91d5ff" },
    {maChuDe: 2, ten: "Văn hoá, đạo đức",    icon: "❤️", bg: "#fce7f3", borderHover: "#fbcfe8" },
    {maChuDe: 3, ten: "Kỹ thuật lái xe",     icon: "🎯", bg: "#dcfce7", borderHover: "#bbf7d0" },
    {maChuDe: 4, ten: "Cấu tạo & sửa chữa",  icon: "🔧", bg: "#f3e8ff", borderHover: "#e9d5ff" },
    {maChuDe: 5, ten: "Biển báo đường bộ",   icon: "🚸", bg: "#fed7aa", borderHover: "#fdba74" },
    {maChuDe: 6, ten: "Sa hình",             icon: "🗺️", bg: "#fef3c7", borderHover: "#fde68a" }
    ];

    function escapeHtml(str) {
        if (str === null || str === undefined) return "";
    return String(str)
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;");
    }

document.addEventListener("DOMContentLoaded", function () {
    capNhatTab();
    loadChuDe(hangHienTai);
});

//  CHUYỂN TAB (không reload trang, chỉ load lại nội dung)
function chuyenTab(hang) {
    if (hang === hangHienTai) return;
    hangHienTai = hang;
    capNhatTab();
    loadChuDe(hang);
}

function capNhatTab() {
    var tabA = document.getElementById("tabA");
    var tabB = document.getElementById("tabB");

    if (hangHienTai === "A") {
        tabA.style.background = "white";
        tabA.style.color = "#1677ff";
        tabA.style.fontWeight = "600";
        tabA.style.boxShadow = "0 1px 3px rgba(0,0,0,0.06)";

        tabB.style.background = "transparent";
        tabB.style.color = "#8e8e93";
        tabB.style.fontWeight = "500";
        tabB.style.boxShadow = "none";
    } else {
        tabB.style.background = "white";
        tabB.style.color = "#1677ff";
        tabB.style.fontWeight = "600";
        tabB.style.boxShadow = "0 1px 3px rgba(0,0,0,0.06)";

        tabA.style.background = "transparent";
        tabA.style.color = "#8e8e93";
        tabA.style.fontWeight = "500";
        tabA.style.boxShadow = "none";
    }
}

//  LOAD SỐ CÂU CỦA TỪNG CHƯƠNG
function loadChuDe(hang) {
    document.getElementById("gridChuDe").innerHTML =
        '<div style="grid-column:1 / -1; text-align:center; padding:40px; color:#8e8e93;">'
        + 'Đang tải...</div>';

    fetch("/OnTapChuDe/LayDemCauTheoChuDe?hang=" + hang)
        .then(function (res) { return res.json(); })
        .then(function (resp) {
            if (!resp.success) {
                showError("Không lấy được dữ liệu");
                return;
            }

            var demMap = {};
            (resp.data || []).forEach(function (item) {
                demMap[item.MaChuDe] = item.SoCau;
            });

            renderGrid(demMap, hang);
        })
        .catch(function () { showError("Lỗi kết nối"); });
}

function showError(msg) {
    document.getElementById("gridChuDe").innerHTML =
        '<div style="grid-column:1 / -1; text-align:center; padding:40px; color:#cf1322;">'
        + escapeHtml(msg) + '</div>';
}

//  RENDER 6 THẺ CHƯƠNG
function renderGrid(demMap, hang) {
    var html = "";

    DANH_SACH_CHU_DE.forEach(function (chuDe, index) {
        var soCau = demMap[chuDe.maChuDe] || 0;
        var url = "/OnTapChuDe/LamBai?maChuDe=" + chuDe.maChuDe + "&hang=" + hang;

        var clickable = (soCau > 0);
        var opacity = clickable ? "1" : "0.5";
        var cursor = clickable ? "pointer" : "not-allowed";
        var href = clickable ? url : "javascript:void(0)";

        html += '<a href="' + href + '" '
            + 'style="background:white; border:1px solid #f0f0f0; border-radius:14px; '
            + 'padding:22px 16px; text-decoration:none; color:inherit; '
            + 'display:flex; flex-direction:column; align-items:center; text-align:center; '
            + 'box-shadow:0 1px 3px rgba(0,0,0,0.03); transition:all 0.2s; '
            + 'cursor:' + cursor + '; opacity:' + opacity + ';" '
            + (clickable
                ? 'onmouseover="this.style.transform=\'translateY(-2px)\'; this.style.boxShadow=\'0 4px 12px rgba(0,0,0,0.08)\'; this.style.borderColor=\'' + chuDe.borderHover + '\'" '
                + 'onmouseout="this.style.transform=\'translateY(0)\'; this.style.boxShadow=\'0 1px 3px rgba(0,0,0,0.03)\'; this.style.borderColor=\'#f0f0f0\'"'
                : '')
            + '>'
            + '<div style="width:56px; height:56px; border-radius:14px; background:' + chuDe.bg + '; '
            + 'display:flex; align-items:center; justify-content:center; font-size:28px; '
            + 'margin-bottom:14px;">' + chuDe.icon + '</div>'
            + '<p style="font-size:14.5px; font-weight:600; margin:0 0 6px; color:#1c1c1e;">'
            + escapeHtml(chuDe.ten) + '</p>'
            + '<p style="font-size:12px; color:#8e8e93; margin:0;">'
            + 'Chương ' + chuDe.maChuDe + ' · ' + soCau + ' câu</p>'
            + '</a>';
    });

    document.getElementById("gridChuDe").innerHTML = html;
}

