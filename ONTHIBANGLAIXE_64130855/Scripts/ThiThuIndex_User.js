
    //  CARD 3 - THI THEO CHỦ ĐỀ (USER)
    var hangChuDeHienTai = "A";

    var DANH_SACH_CHU_DE = [
    {maChuDe: 1, ten: "Biển báo giao thông", icon: "🚸", bg: "#dbeafe", borderHover: "#91d5ff" },
    {maChuDe: 2, ten: "Văn hóa giao thông", icon: "❤️", bg: "#fce7f3", borderHover: "#fbcfe8" },
    {maChuDe: 3, ten: "Kỹ thuật lái xe", icon: "🎯", bg: "#dcfce7", borderHover: "#bbf7d0" },
    {maChuDe: 4, ten: "Cấu tạo và sửa chữa", icon: "🔧", bg: "#f3e8ff", borderHover: "#e9d5ff" },
    {maChuDe: 5, ten: "Báo hiệu đường bộ", icon: "🚥", bg: "#fed7aa", borderHover: "#fdba74" },
    {maChuDe: 6, ten: "Sa hình & Tình huống", icon: "🗺️", bg: "#fef3c7", borderHover: "#fde68a" }
    ];

    function escapeHtmlChuDe(str) {
        if (str === null || str === undefined) return "";
    return String(str)
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;");
    }

document.addEventListener("DOMContentLoaded", function () {
    loadChuDe(hangChuDeHienTai);
});

function chuyenTabChuDe(hang) {
    if (hang === hangChuDeHienTai) return;
    hangChuDeHienTai = hang;

    var tabA = document.getElementById("tabA");
    var tabB = document.getElementById("tabB");

    if (hang === "A") {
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

    loadChuDe(hang);
}

function loadChuDe(hang) {
    document.getElementById("gridChuDe").innerHTML =
        '<div style="grid-column:1 / -1; text-align:center; padding:30px; color:#8e8e93; font-size:13px;">'
        + 'Đang tải...</div>';

    //  URL có /User/ prefix
    fetch("/User/OnTapChuDe/LayDemCauTheoChuDe?hang=" + hang)
        .then(function (res) { return res.json(); })
        .then(function (resp) {
            if (!resp.success) {
                showErrorChuDe("Không lấy được dữ liệu");
                return;
            }

            var demMap = {};
            (resp.data || []).forEach(function (item) {
                demMap[item.MaChuDe] = item.SoCau;
            });

            renderGridChuDe(demMap, hang);
        })
        .catch(function () { showErrorChuDe("Lỗi kết nối"); });
}

function showErrorChuDe(msg) {
    document.getElementById("gridChuDe").innerHTML =
        '<div style="grid-column:1 / -1; text-align:center; padding:30px; color:#cf1322; font-size:13px;">'
        + escapeHtmlChuDe(msg) + '</div>';
}

function renderGridChuDe(demMap, hang) {
    var html = "";

    DANH_SACH_CHU_DE.forEach(function (chuDe) {
        var soCau = demMap[chuDe.maChuDe] || 0;
        //  URL có /User/ prefix
        var url = "/User/OnTapChuDe/LamBai?maChuDe=" + chuDe.maChuDe + "&hang=" + hang;

        var clickable = (soCau > 0);
        var opacity = clickable ? "1" : "0.5";
        var cursor = clickable ? "pointer" : "not-allowed";
        var href = clickable ? url : "javascript:void(0)";

        html += '<a href="' + href + '" '
            + 'style="background:white; border:1px solid #f0f0f0; border-radius:12px; '
            + 'padding:18px 14px; text-decoration:none; color:inherit; '
            + 'display:flex; flex-direction:column; align-items:center; text-align:center; '
            + 'transition:all 0.2s; cursor:' + cursor + '; opacity:' + opacity + ';" '
            + (clickable
                ? 'onmouseover="this.style.transform=\'translateY(-2px)\'; this.style.boxShadow=\'0 4px 12px rgba(0,0,0,0.08)\'; this.style.borderColor=\'' + chuDe.borderHover + '\'" '
                + 'onmouseout="this.style.transform=\'translateY(0)\'; this.style.boxShadow=\'none\'; this.style.borderColor=\'#f0f0f0\'"'
                : '')
            + '>'
            + '<div style="width:48px; height:48px; border-radius:12px; background:' + chuDe.bg + '; '
            + 'display:flex; align-items:center; justify-content:center; font-size:24px; '
            + 'margin-bottom:10px;">' + chuDe.icon + '</div>'
            + '<p style="font-size:13.5px; font-weight:600; margin:0 0 4px; color:#1c1c1e;">'
            + escapeHtmlChuDe(chuDe.ten) + '</p>'
            + '<p style="font-size:11.5px; color:#8e8e93; margin:0;">'
            + 'Chương ' + chuDe.maChuDe + ' · ' + soCau + ' câu</p>'
            + '</a>';
    });

    document.getElementById("gridChuDe").innerHTML = html;
}
