
    var state = {
        data: null,
    currentIndex: 0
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
    var raw = sessionStorage.getItem("ketQuaThiThu");
    if (!raw) {
        document.getElementById("ketQuaContainer").innerHTML =
            '<div style="text-align:center; padding:60px;">' +
            '<p style="color:#cf1322; font-size:16px; margin:0 0 16px;">Không tìm thấy kết quả</p>' +
            '<a href="/ThiThu" style="background:#1c1c1e; color:white; padding:10px 20px; ' +
            'border-radius:8px; text-decoration:none; font-size:14px;">← Về trang Thi Thử</a></div>';
        return;
    }
    state.data = JSON.parse(raw);
    renderTrang();
});

function renderTrang() {
    var d = state.data;
    var dau = d.dau;
    var hang = d.hang;
    var lyDoRot = d.lyDoRot;
    var soCauDung = d.soCauDung;
    var soCauSai = d.soCauSai;
    var soCauChuaLam = d.soCauChuaLam;
    var diemDat = d.diemDat;
    var saiDiemLiet = d.saiCauDiemLiet;

    var html = "";

    // LAYOUT 2 CỘT
    html += '<div style="display:grid; grid-template-columns:1fr 260px; gap:16px; align-items:start;">';

    // ===== CỘT TRÁI =====
    html += '<div style="background:white; border:1px solid #f0f0f0; border-radius:12px; padding:28px;">';

    // Banner ĐẬU/RỚT + điểm số
    var badgeBg, badgeColor, badgeText, soMau;
    if (dau) {
        badgeBg = "#E1F5EE"; badgeColor = "#04342C"; badgeText = "Đạt"; soMau = "#1D9E75";
    } else {
        badgeBg = "#FCEBEB"; badgeColor = "#501313"; badgeText = "Không đạt"; soMau = "#1c1c1e";
    }

    html += '<div style="text-align:center; margin-bottom:24px; padding-bottom:20px; border-bottom:1px solid #f0f0f0;">' +
        '<span style="display:inline-block; padding:4px 12px; background:' + badgeBg + '; color:' + badgeColor + '; font-size:12px; font-weight:600; border-radius:8px; margin-bottom:14px;">' + badgeText + '</span>' +
        '<div style="font-size:64px; font-weight:700; line-height:1; color:' + soMau + '; font-family:monospace;">' + soCauDung + '<span style="font-size:28px; color:#8e8e93;">/25</span></div>' +
        '<p style="font-size:13px; color:#8e8e93; margin:10px 0 0;">Hạng ' + escapeHtml(hang) + ' — cần đạt ' + diemDat + '/25</p>' +
        '</div>';

    // 3 box thống kê
    html += '<div style="display:grid; grid-template-columns:repeat(3, 1fr); gap:10px; margin-bottom:18px;">' +
        '<div style="background:#f6ffed; border-radius:8px; padding:12px; text-align:center;">' +
        '<p style="font-size:12px; color:#16a34a; margin:0 0 4px;">Đúng</p>' +
        '<p style="font-size:22px; font-weight:700; margin:0; color:#16a34a;">' + soCauDung + '</p>' +
        '</div>' +
        '<div style="background:#fef2f2; border-radius:8px; padding:12px; text-align:center;">' +
        '<p style="font-size:12px; color:#cf1322; margin:0 0 4px;">Sai</p>' +
        '<p style="font-size:22px; font-weight:700; margin:0; color:#cf1322;">' + soCauSai + '</p>' +
        '</div>' +
        '<div style="background:#fafafa; border-radius:8px; padding:12px; text-align:center;">' +
        '<p style="font-size:12px; color:#8e8e93; margin:0 0 4px;">Bỏ qua</p>' +
        '<p style="font-size:22px; font-weight:700; margin:0; color:#8e8e93;">' + soCauChuaLam + '</p>' +
        '</div>' +
        '</div>';

    // Banner cảnh báo
    if (saiDiemLiet) {
        html += '<div style="background:#FCEBEB; border-left:3px solid #A32D2D; border-radius:0 8px 8px 0; padding:11px 14px; margin-bottom:18px;">' +
            '<p style="font-size:12.5px; color:#501313; margin:0;">⚠️ Đã trả lời sai câu điểm liệt — rớt tự động</p></div>';
    } else if (!dau) {
        html += '<div style="background:#FCEBEB; border-left:3px solid #A32D2D; border-radius:0 8px 8px 0; padding:11px 14px; margin-bottom:18px;">' +
            '<p style="font-size:12.5px; color:#501313; margin:0;">⚠️ ' + escapeHtml(lyDoRot) + '</p></div>';
    }

    // CHI TIẾT CÂU
    html += '<div id="chiTietCauContainer"></div>';

    // Nút thao tác
    html += '<div style="display:flex; gap:10px; margin-top:18px;">' +
        '<a href="/ThiThu" style="flex:1; padding:10px; border:1px solid #e0e0e0; border-radius:8px; background:white; color:#1c1c1e; font-size:13px; text-decoration:none; text-align:center; font-weight:500;">Về trang chính</a>' +
        '<a href="/ThiThu/BatDau?hang=' + encodeURIComponent(hang) + '" style="flex:1; padding:10px; border:none; border-radius:8px; background:#1c1c1e; color:white; font-size:13px; text-decoration:none; text-align:center; font-weight:500;">🔄 Thi lại</a>' +
        '</div>';

    html += '</div>'; // hết cột trái

    // ===== CỘT PHẢI: LƯỚI 25 Ô =====
    html += '<div style="background:white; border:1px solid #f0f0f0; border-radius:12px; padding:16px; position:sticky; top:20px;">' +
        '<p style="font-size:12.5px; font-weight:600; margin:0 0 10px;">25 câu trong đề</p>';

    // Legend
    html += '<div style="display:flex; flex-direction:column; gap:4px; margin-bottom:12px;">' +
        '<span style="display:inline-flex; align-items:center; gap:6px; font-size:10.5px; color:#8e8e93;">' +
        '<span style="width:10px; height:10px; border-radius:2px; background:#1D9E75;"></span> Đúng</span>' +
        '<span style="display:inline-flex; align-items:center; gap:6px; font-size:10.5px; color:#8e8e93;">' +
        '<span style="width:10px; height:10px; border-radius:2px; background:#E24B4A;"></span> Sai</span>' +
        '<span style="display:inline-flex; align-items:center; gap:6px; font-size:10.5px; color:#8e8e93;">' +
        '<span style="width:10px; height:10px; border-radius:2px; background:#F1EFE8; border:0.5px solid #B4B2A9;"></span> Bỏ qua</span>' +
        '<span style="display:inline-flex; align-items:center; gap:6px; font-size:10.5px; color:#8e8e93;">' +
        '<span style="width:10px; height:10px; border-radius:2px; background:#FAC775;"></span> Điểm liệt sai</span>' +
        '</div>';

    html += '<div id="gridCau" style="display:grid; grid-template-columns:repeat(5, 1fr); gap:5px;"></div>';
    html += '</div>'; // hết cột phải

    html += '</div>'; // hết grid

    document.getElementById("ketQuaContainer").innerHTML = html;

    renderGrid();
    showCau(0);
}

function renderGrid() {
    var chiTiet = state.data.chiTiet || [];
    var html = "";

    for (var i = 0; i < 25; i++) {
        var cau = chiTiet[i];
        var isCurrent = (i === state.currentIndex);

        var bg, color, border, shadow = "";

        if (!cau || cau.MaLuaChonDaChon == null || cau.MaLuaChonDaChon === 0) {
            bg = "#F1EFE8"; color = "#5F5E5A"; border = "0.5px solid #B4B2A9";
        } else if (cau.Dung) {
            bg = "#1D9E75"; color = "white"; border = "none";
        } else if (cau.LaCauDiemLiet) {
            bg = "#FAC775"; color = "#412402"; border = "1.5px solid #BA7517";
        } else {
            bg = "#E24B4A"; color = "white"; border = "none";
        }

        if (isCurrent) {
            shadow = "box-shadow:0 0 0 1.5px white, 0 0 0 3px #1c1c1e;";
        }

        html += '<span onclick="showCau(' + i + ')" ' +
            'style="aspect-ratio:1; background:' + bg + '; color:' + color +
            '; border:' + border + '; border-radius:4px; display:flex; align-items:center; justify-content:center; font-size:11px; font-weight:600; cursor:pointer; ' + shadow + '">' +
            (i + 1) + '</span>';
    }

    document.getElementById("gridCau").innerHTML = html;
}

function showCau(index) {
    state.currentIndex = index;
    var chiTiet = state.data.chiTiet || [];
    var cau = chiTiet[index];

    var container = document.getElementById("chiTietCauContainer");
    if (!cau) {
        container.innerHTML =
            '<div style="background:#fafafa; border-radius:8px; padding:16px; text-align:center;">' +
            '<p style="font-size:13px; color:#8e8e93; margin:0;">Câu ' + (index + 1) + ' — Bỏ qua, không trả lời</p>' +
            '</div>';
        renderGrid();
        return;
    }

    var html = '<div style="background:#fafafa; border-radius:8px; padding:16px;">';

    // Header
    html += '<div style="display:flex; align-items:center; gap:8px; margin-bottom:10px; flex-wrap:wrap;">' +
        '<span style="background:#1c1c1e; color:white; width:24px; height:24px; border-radius:50%; display:flex; align-items:center; justify-content:center; font-size:11px; font-weight:600;">' + (index + 1) + '</span>';

    if (cau.LaCauDiemLiet) {
        html += '<span style="font-size:11px; padding:2px 8px; background:#FAEEDA; color:#412402; border-radius:6px; font-weight:600;">⚠️ Điểm liệt</span>';
    }

    var statusBg, statusColor, statusText;
    if (cau.Dung) {
        statusBg = "#E1F5EE"; statusColor = "#04342C"; statusText = "✓ Đúng";
    } else {
        statusBg = "#FCEBEB"; statusColor = "#501313"; statusText = "✗ Sai";
    }
    html += '<span style="font-size:11px; padding:2px 8px; background:' + statusBg + '; color:' + statusColor + '; border-radius:6px; font-weight:600; margin-left:auto;">' + statusText + '</span>' +
        '</div>';

    // Nội dung
    html += '<p style="font-size:13.5px; margin:0 0 12px; line-height:1.55; color:#1c1c1e;">' + escapeHtml(cau.NoiDung) + '</p>';

    // Hình ảnh
    if (cau.HinhAnh) {
        html += '<div style="text-align:center; margin-bottom:10px;">' +
            '<img src="' + escapeHtml(cau.HinhAnh) + '" style="max-width:100%; max-height:180px; border-radius:6px;" /></div>';
    }

    // Lựa chọn
    cau.LuaChon.forEach(function (o, i) {
        var label = String.fromCharCode(65 + i);
        var isDung = o.LaDapAnDung === true;
        var isUserChon = (cau.MaLuaChonDaChon === o.MaLuaChon);

        var optBg, optBorder, badge = "";
        if (isDung) {
            optBg = "#E1F5EE"; optBorder = "1px solid #5DCAA5";
            badge = '<span style="font-size:10.5px; color:#04342C; font-weight:600; white-space:nowrap;">Đáp án đúng</span>';
        } else if (isUserChon) {
            optBg = "#FCEBEB"; optBorder = "1px solid #F09595";
            badge = '<span style="font-size:10.5px; color:#501313; font-weight:600; white-space:nowrap;">Bạn chọn</span>';
        } else {
            optBg = "white"; optBorder = "0.5px solid #e0e0e0";
        }

        html += '<div style="background:' + optBg + '; border:' + optBorder + '; border-radius:8px; padding:8px 10px; margin-bottom:4px; display:flex; gap:8px; align-items:center;">' +
            '<span style="font-size:12px; font-weight:600; color:#1c1c1e;">' + label + '.</span>' +
            '<span style="font-size:12.5px; flex:1; color:#1c1c1e;">' + escapeHtml(o.NoiDung) + '</span>' +
            badge + '</div>';
    });

    // Giải thích
    if (cau.GiaiThich) {
        html += '<div style="background:#FAEEDA; border-left:2px solid #BA7517; border-radius:0 8px 8px 0; padding:8px 12px; margin-top:10px;">' +
            '<p style="font-size:11px; color:#412402; margin:0 0 2px; font-weight:600;">💡 Giải thích</p>' +
            '<p style="font-size:12px; color:#412402; margin:0; line-height:1.5;">' + escapeHtml(cau.GiaiThich) + '</p></div>';
    }

    html += '</div>';

    container.innerHTML = html;
    renderGrid();
}

document.addEventListener("keydown", function (e) {
    if (!state.data) return;
    if (e.target.tagName === "INPUT") return;
    if (e.key === "ArrowLeft" && state.currentIndex > 0) {
        showCau(state.currentIndex - 1);
    }
    if (e.key === "ArrowRight" && state.currentIndex < 24) {
        showCau(state.currentIndex + 1);
    }
});
