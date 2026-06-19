// ============================================================
//  KetQua_GUEST_B.js
//  Hiển thị kết quả thi thử hạng B (đọc từ sessionStorage)
// ============================================================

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
        showNoData();
        return;
    }

    try {
        var data = JSON.parse(raw);
        renderKetQua(data);
    } catch (e) {
        showNoData();
    }
});

function showNoData() {
    document.getElementById("ketQuaContainer").innerHTML =
        '<div style="background:white; border:1px solid #f0f0f0; border-radius:12px; '
        + 'padding:40px; text-align:center;">'
        + '<p style="font-size:16px; color:#8e8e93; margin:0 0 16px;">Không có dữ liệu kết quả</p>'
        + '<a href="/ThiThu" style="background:#1677ff; color:white; padding:10px 20px; '
        + 'border-radius:8px; text-decoration:none; font-size:13px; font-weight:500;">'
        + 'Quay lại trang thi thử</a></div>';
}

// ============================================================
//  RENDER KẾT QUẢ
// ============================================================
function renderKetQua(data) {
    var html = "";

    // BANNER KẾT QUẢ (đậu / rớt)
    var bgGradient, iconBg, iconColor, icon, ketQuaText, ketQuaSub;
    if (data.dau) {
        bgGradient = "linear-gradient(135deg, #d4f4dd 0%, #f6ffed 100%)";
        iconBg = "#52c41a"; iconColor = "white"; icon = "✓";
        ketQuaText = "ĐẬU"; ketQuaSub = "Chúc mừng! Bạn đã vượt qua bài thi thử";
    } else {
        bgGradient = "linear-gradient(135deg, #fee2e2 0%, #fef2f2 100%)";
        iconBg = "#cf1322"; iconColor = "white"; icon = "✕";
        ketQuaText = "RỚT"; ketQuaSub = data.lyDoRot || "Hãy ôn lại và thử lại nhé";
    }

    html += '<div style="background:' + bgGradient + '; border-radius:16px; '
        + 'padding:36px 28px; margin-bottom:14px; text-align:center;">'
        + '<div style="width:72px; height:72px; border-radius:50%; background:' + iconBg + '; '
        + 'color:' + iconColor + '; display:inline-flex; align-items:center; justify-content:center; '
        + 'font-size:36px; font-weight:700; margin-bottom:14px;">' + icon + '</div>'
        + '<h2 style="font-size:32px; font-weight:700; margin:0 0 6px; color:#1c1c1e;">'
        + ketQuaText + '</h2>'
        + '<p style="font-size:14px; color:#525252; margin:0;">' + escapeHtml(ketQuaSub) + '</p>'
        + '</div>';

    // THỐNG KÊ
    html += '<div style="display:grid; grid-template-columns:repeat(4, 1fr); gap:10px; margin-bottom:14px;">';

    html += '<div style="background:white; border:1px solid #f0f0f0; border-radius:12px; '
        + 'padding:18px; text-align:center;">'
        + '<p style="font-size:28px; font-weight:700; margin:0; color:#52c41a; line-height:1;">'
        + data.soCauDung + '</p>'
        + '<p style="font-size:11.5px; color:#8e8e93; margin:6px 0 0;">Câu đúng</p></div>';

    html += '<div style="background:white; border:1px solid #f0f0f0; border-radius:12px; '
        + 'padding:18px; text-align:center;">'
        + '<p style="font-size:28px; font-weight:700; margin:0; color:#cf1322; line-height:1;">'
        + data.soCauSai + '</p>'
        + '<p style="font-size:11.5px; color:#8e8e93; margin:6px 0 0;">Câu sai</p></div>';

    html += '<div style="background:white; border:1px solid #f0f0f0; border-radius:12px; '
        + 'padding:18px; text-align:center;">'
        + '<p style="font-size:28px; font-weight:700; margin:0; color:#8e8e93; line-height:1;">'
        + data.soCauChuaLam + '</p>'
        + '<p style="font-size:11.5px; color:#8e8e93; margin:6px 0 0;">Chưa làm</p></div>';

    var liet = data.saiCauDiemLiet ? "❌" : "✓";
    var lietColor = data.saiCauDiemLiet ? "#cf1322" : "#52c41a";
    html += '<div style="background:white; border:1px solid #f0f0f0; border-radius:12px; '
        + 'padding:18px; text-align:center;">'
        + '<p style="font-size:28px; font-weight:700; margin:0; color:' + lietColor + '; line-height:1;">'
        + liet + '</p>'
        + '<p style="font-size:11.5px; color:#8e8e93; margin:6px 0 0;">Câu điểm liệt</p></div>';

    html += '</div>';

    // NÚT
    html += '<div style="display:flex; gap:10px; margin-bottom:14px;">'
        + '<a href="/ThiThu_B/BatDau?hang=' + data.hang + '" '
        + 'style="flex:1; background:#1677ff; color:white; border-radius:10px; '
        + 'padding:12px; font-size:13.5px; font-weight:500; text-align:center; '
        + 'text-decoration:none;">🔄 Thi lại</a>'
        + '<a href="/ThiThu" '
        + 'style="flex:1; background:white; color:#1c1c1e; border:1px solid #e0e0e0; '
        + 'border-radius:10px; padding:12px; font-size:13.5px; font-weight:500; text-align:center; '
        + 'text-decoration:none;">🏠 Về trang chính</a>'
        + '</div>';

    // CHI TIẾT TỪNG CÂU
    if (data.chiTiet && data.chiTiet.length > 0) {
        html += '<div style="background:white; border:1px solid #f0f0f0; border-radius:12px; '
            + 'padding:20px;">'
            + '<h3 style="font-size:16px; font-weight:600; margin:0 0 14px; color:#1c1c1e;">'
            + '📋 Chi tiết bài làm</h3>';

        data.chiTiet.forEach(function (ct, i) {
            var bgBorder = ct.Dung ? "#52c41a" : "#cf1322";
            var bgSection = ct.Dung ? "#f6ffed" : "#fef2f2";
            var iconCt = ct.Dung ? "✓" : "✕";

            html += '<div style="border:1px solid #f0f0f0; border-left:3px solid ' + bgBorder + '; '
                + 'border-radius:8px; padding:14px; margin-bottom:10px;">';

            // Header
            html += '<div style="display:flex; gap:10px; align-items:center; margin-bottom:8px;">'
                + '<span style="background:' + bgBorder + '; color:white; width:24px; height:24px; '
                + 'border-radius:50%; display:flex; align-items:center; justify-content:center; '
                + 'font-size:13px; font-weight:700;">' + iconCt + '</span>'
                + '<span style="font-size:12.5px; color:#8e8e93;">Câu ' + (i + 1) + '</span>';
            if (ct.LaCauDiemLiet) {
                html += '<span style="background:#fef3c7; color:#92400e; padding:2px 8px; '
                    + 'border-radius:4px; font-size:10.5px; font-weight:600;">⚠️ Điểm liệt</span>';
            }
            html += '</div>';

            // Nội dung
            html += '<p style="font-size:13.5px; margin:0 0 8px; color:#1c1c1e; line-height:1.5;">'
                + escapeHtml(ct.NoiDung) + '</p>';

            // Hình ảnh
            if (ct.HinhAnh) {
                html += '<div style="margin-bottom:8px;"><img src="' + escapeHtml(ct.HinhAnh) + '" '
                    + 'style="max-width:280px; max-height:160px; border-radius:6px;" /></div>';
            }

            // Lựa chọn
            if (ct.LuaChon && ct.LuaChon.length > 0) {
                html += '<div style="margin-top:8px;">';
                ct.LuaChon.forEach(function (o, idx) {
                    var label = String.fromCharCode(65 + idx);
                    var bg = "white", border = "1px solid #e0e0e0", note = "";

                    if (o.LaDapAnDung) {
                        bg = "#f6ffed"; border = "1px solid #52c41a";
                        note = ' <span style="color:#52c41a; font-weight:600;">✓ Đáp án đúng</span>';
                    }
                    if (ct.MaLuaChonDaChon === o.MaLuaChon && !o.LaDapAnDung) {
                        bg = "#fef2f2"; border = "1px solid #cf1322";
                        note = ' <span style="color:#cf1322; font-weight:600;">← Bạn chọn (Sai)</span>';
                    } else if (ct.MaLuaChonDaChon === o.MaLuaChon && o.LaDapAnDung) {
                        note = ' <span style="color:#52c41a; font-weight:600;">← Bạn chọn</span>';
                    }

                    html += '<div style="background:' + bg + '; border:' + border + '; '
                        + 'border-radius:6px; padding:7px 12px; margin-bottom:4px; font-size:12.5px;">'
                        + '<strong>' + label + '.</strong> ' + escapeHtml(o.NoiDung) + note + '</div>';
                });
                html += '</div>';
            }

            // Giải thích
            if (ct.GiaiThich) {
                html += '<div style="background:#f0f9ff; border-radius:6px; padding:10px 12px; '
                    + 'margin-top:8px;">'
                    + '<p style="font-size:11.5px; font-weight:600; color:#0369a1; margin:0 0 3px;">'
                    + '💡 Giải thích:</p>'
                    + '<p style="font-size:12.5px; color:#1c1c1e; margin:0; line-height:1.5;">'
                    + escapeHtml(ct.GiaiThich) + '</p></div>';
            }

            html += '</div>';
        });

        html += '</div>';
    }

    document.getElementById("ketQuaContainer").innerHTML = html;
}