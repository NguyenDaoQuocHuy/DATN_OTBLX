// ============================================================
//  Guest_DiemLiet_B.js
//  Logic cho trang Câu điểm liệt hạng B (/ThiThu_B/DiemLiet)
// ============================================================

var hangFromUrl = (function () {
    var params = new URLSearchParams(window.location.search);
    return params.get("hang") || "B";
})();

var state = {
    hang: hangFromUrl,
    danhSachCau: [],
    chiTietCau: {},
    currentIndex: 0,
    daTraLoi: {}
};

function escapeHtml(str) {
    if (str === null || str === undefined) return "";
    return String(str)
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;");
}

document.addEventListener("DOMContentLoaded", function () {
    loadDanhSachCau();
});

// ============================================================
//  LẤY DANH SÁCH CÂU ĐIỂM LIỆT
// ============================================================
function loadDanhSachCau() {
    fetch("/ThiThu_B/LayCauDiemLiet?hang=" + state.hang)
        .then(function (res) { return res.json(); })
        .then(function (resp) {
            if (!resp.success || !resp.data || resp.data.length === 0) {
                showError("Không lấy được danh sách câu điểm liệt");
                return;
            }
            state.danhSachCau = resp.data;
            document.getElementById("metaInfo").innerText = "Tổng " + resp.total + " câu điểm liệt";
            document.getElementById("tieuDeSidebar").innerText = resp.total + " câu điểm liệt";

            // Set max input
            var inp = document.getElementById("inputJump");
            if (inp) inp.setAttribute("max", resp.total);

            renderGrid();
            showCauHoi(0);
        })
        .catch(function () { showError("Lỗi kết nối"); });
}

function showError(msg) {
    document.getElementById("cauHoiContainer").innerHTML =
        '<div style="text-align:center; padding:40px; color:#cf1322;">' +
        escapeHtml(msg) + '</div>';
}

// ============================================================
//  LƯỚI CÂU
// ============================================================
function renderGrid() {
    var html = "";
    state.danhSachCau.forEach(function (cau, index) {
        var isCurrent = (index === state.currentIndex);
        var trangThai = state.daTraLoi[index];

        // Default: chưa làm = vàng (câu điểm liệt)
        var bg = "#fffbeb", color = "#92400e", border = "1.5px solid #facc15", weight = "normal", shadow = "";

        if (trangThai) {
            if (trangThai.dung) {
                bg = "#f6ffed"; color = "#52c41a"; border = "1px solid #52c41a";
            } else {
                bg = "#fef2f2"; color = "#cf1322"; border = "1px solid #cf1322";
            }
            weight = "600";
        }

        if (isCurrent) {
            bg = "#1677ff"; color = "white"; border = "none"; weight = "700";
            shadow = "box-shadow:0 0 0 1.5px white, 0 0 0 3px #1677ff;";
        }

        html += '<span onclick="showCauHoi(' + index + ')" '
            + 'style="aspect-ratio:1; background:' + bg + '; color:' + color
            + '; border:' + border + '; border-radius:4px; '
            + 'display:flex; align-items:center; justify-content:center; '
            + 'font-size:10px; font-weight:' + weight + '; cursor:pointer; ' + shadow + '">'
            + (index + 1) + '</span>';
    });
    document.getElementById("gridCauHoi").innerHTML = html;

    // Progress
    var soDaLam = Object.keys(state.daTraLoi).length;
    var phanTram = Math.round((soDaLam / state.danhSachCau.length) * 100);
    document.getElementById("progressBar").style.width = phanTram + "%";
    document.getElementById("progressText").innerText = phanTram + "%";
}

// ============================================================
//  HIỂN THỊ CÂU HỎI
// ============================================================
function showCauHoi(index) {
    if (index < 0 || index >= state.danhSachCau.length) return;
    state.currentIndex = index;

    var cau = state.danhSachCau[index];

    document.getElementById("btnPrev").disabled = (index === 0);
    document.getElementById("btnNext").disabled = (index === state.danhSachCau.length - 1);
    document.getElementById("btnPrev").style.opacity = (index === 0) ? "0.5" : "1";
    document.getElementById("btnNext").style.opacity = (index === state.danhSachCau.length - 1) ? "0.5" : "1";

    document.getElementById("cauHoiContainer").innerHTML =
        '<div style="text-align:center; padding:40px; color:#8e8e93;">Đang tải...</div>';

    if (state.chiTietCau[cau.MaCauHoi]) {
        renderCauHoi(state.chiTietCau[cau.MaCauHoi]);
        renderGrid();
        return;
    }

    fetch("/ThiThu_B/LayChiTietCauHoi?maCauHoi=" + cau.MaCauHoi)
        .then(function (res) { return res.json(); })
        .then(function (resp) {
            if (!resp.success) { showError(resp.message || "Lỗi"); return; }
            state.chiTietCau[cau.MaCauHoi] = resp;
            renderCauHoi(resp);
            renderGrid();
        })
        .catch(function () { showError("Lỗi kết nối"); });
}

function renderCauHoi(data) {
    var cau = data.cauHoi;
    var luaChon = data.luaChon || [];
    var soThuTu = state.currentIndex + 1;
    var trangThai = state.daTraLoi[state.currentIndex];
    var daTraLoi = !!trangThai;

    var html = "";

    // Header
    html += '<div style="display:flex; gap:10px; align-items:center; margin-bottom:12px; '
        + 'padding-bottom:12px; border-bottom:1px solid #f0f0f0;">'
        + '<span style="background:#facc15; color:#1c1c1e; width:32px; height:32px; '
        + 'border-radius:50%; display:flex; align-items:center; justify-content:center; '
        + 'font-size:13px; font-weight:700;">' + soThuTu + '</span>'
        + '<span style="font-size:12.5px; color:#8e8e93;">Câu điểm liệt ' + soThuTu + '/' + state.danhSachCau.length + '</span>'
        + '<span style="background:#fef3c7; color:#92400e; padding:3px 10px; '
        + 'border-radius:6px; font-size:11px; font-weight:600;">⚠️ Sai = rớt cả bài</span>'
        + '</div>';

    // Nội dung
    html += '<p style="font-size:15px; font-weight:500; margin:0 0 14px; '
        + 'line-height:1.55; color:#1c1c1e;">' + escapeHtml(cau.NoiDung) + '</p>';

    // Hình ảnh
    if (cau.HinhAnh) {
        html += '<div style="background:#fafafa; border:1px dashed #e0e0e0; '
            + 'border-radius:10px; padding:14px; margin-bottom:14px; text-align:center;">'
            + '<img src="' + escapeHtml(cau.HinhAnh) + '" '
            + 'style="max-width:100%; max-height:220px; border-radius:6px;" />'
            + '</div>';
    }

    // Lựa chọn
    if (luaChon.length === 0) {
        html += '<div style="color:#cf1322; font-style:italic;">Câu này chưa có lựa chọn</div>';
    } else {
        html += '<div>';
        luaChon.forEach(function (o, i) {
            var label = String.fromCharCode(65 + i);
            var bg = "white", border = "1px solid #e0e0e0", circleBg = "#f5f5f5", circleColor = "#1c1c1e";
            var icon = "";

            if (daTraLoi) {
                if (o.LaDapAnDung) {
                    bg = "#f6ffed"; border = "1.5px solid #52c41a";
                    circleBg = "#52c41a"; circleColor = "white";
                    icon = ' ✓';
                } else if (trangThai.maLuaChonDaChon === o.MaLuaChon) {
                    bg = "#fef2f2"; border = "1.5px solid #cf1322";
                    circleBg = "#cf1322"; circleColor = "white";
                    icon = ' ✕';
                }
            }

            html += '<div onclick="chonDapAn(' + o.MaLuaChon + ', ' + (o.LaDapAnDung ? 'true' : 'false') + ')" '
                + 'style="background:' + bg + '; border:' + border + '; '
                + 'border-radius:10px; padding:10px 14px; margin-bottom:6px; '
                + 'display:flex; align-items:center; gap:10px; cursor:' + (daTraLoi ? 'default' : 'pointer') + '; '
                + 'transition:all 0.2s;">'
                + '<span style="width:24px; height:24px; border-radius:50%; '
                + 'background:' + circleBg + '; color:' + circleColor + '; display:flex; '
                + 'align-items:center; justify-content:center; font-size:12px; '
                + 'font-weight:600; flex-shrink:0;">' + label + '</span>'
                + '<span style="font-size:13.5px; color:#1c1c1e; flex:1;">'
                + escapeHtml(o.NoiDung) + '</span>'
                + (icon ? '<span style="font-weight:700;">' + icon + '</span>' : '')
                + '</div>';
        });
        html += '</div>';
    }

    // Giải thích
    if (daTraLoi && cau.GiaiThich) {
        html += '<div style="background:#f0f9ff; border:1px solid #bae6fd; border-radius:10px; '
            + 'padding:12px 14px; margin-top:14px;">'
            + '<p style="font-size:12px; font-weight:600; color:#0369a1; margin:0 0 4px;">💡 Giải thích:</p>'
            + '<p style="font-size:13px; color:#1c1c1e; margin:0; line-height:1.5;">'
            + escapeHtml(cau.GiaiThich) + '</p></div>';
    }

    document.getElementById("cauHoiContainer").innerHTML = html;
}

// ============================================================
//  CHỌN ĐÁP ÁN
// ============================================================
function chonDapAn(maLuaChon, laDapAnDung) {
    if (state.daTraLoi[state.currentIndex]) return;

    state.daTraLoi[state.currentIndex] = {
        maLuaChonDaChon: maLuaChon,
        dung: laDapAnDung
    };

    var cau = state.danhSachCau[state.currentIndex];
    renderCauHoi(state.chiTietCau[cau.MaCauHoi]);
    renderGrid();
}

// ============================================================
//  ĐIỀU HƯỚNG
// ============================================================
function goPrev() { if (state.currentIndex > 0) showCauHoi(state.currentIndex - 1); }
function goNext() { if (state.currentIndex < state.danhSachCau.length - 1) showCauHoi(state.currentIndex + 1); }

function goJump() {
    var n = parseInt(document.getElementById("inputJump").value);
    if (!isNaN(n) && n >= 1 && n <= state.danhSachCau.length) {
        showCauHoi(n - 1);
        document.getElementById("inputJump").value = "";
    }
}

document.addEventListener("keydown", function (e) {
    if (e.target.tagName === "INPUT") return;
    if (e.key === "ArrowLeft") goPrev();
    if (e.key === "ArrowRight") goNext();
});