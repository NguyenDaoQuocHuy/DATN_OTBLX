

    //  STATE - trạng thái toàn trang

    var state = {
        danhSachCau: [],
    chiTietCau: { },
    currentIndex: 0,
    ketQuaLamBai: { }
    };


    //  HELPER
    function escapeHtml(str) {
        if (str === null || str === undefined) return "";
    return String(str)
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;");
    }


//  KHỞI ĐỘNG

document.addEventListener("DOMContentLoaded", function () {
    loadDanhSachCauHoi();
});

function loadDanhSachCauHoi() {
    fetch("/User/ThiThu/LayDanhSachCauHoi")
        .then(function (res) { return res.json(); })
        .then(function (resp) {
            if (!resp.success) {
                showError(resp.message || "Không tải được danh sách câu hỏi");
                return;
            }
            state.danhSachCau = resp.data;
            if (state.danhSachCau.length === 0) {
                showError("Hạng này chưa có câu hỏi nào");
                return;
            }
            renderGrid();
            showCauHoi(0);
        })
        .catch(function () {
            showError("Lỗi kết nối server");
        });
}

function showError(msg) {
    document.getElementById("cauHoiContainer").innerHTML =
        '<div style="text-align:center; padding:40px; color:#cf1322;">' +
        escapeHtml(msg) + '</div>';
}


//  RENDER LƯỚI 250 Ô

function renderGrid() {
    var html = "";
    state.danhSachCau.forEach(function (cau, index) {
        var isCurrent = index === state.currentIndex;
        var isDiemLiet = cau.LaCauDiemLiet === true;
        var ketQua = state.ketQuaLamBai[index];

        var bg = "white", color = "#8e8e93", border = "1px solid #e0e0e0", weight = "normal", shadow = "";

        if (isDiemLiet) { bg = "#fff7e6"; color = "#d97706"; border = "1.5px solid #d97706"; weight = "600"; }
        if (ketQua === "dung") { bg = "#f6ffed"; color = "#16a34a"; border = "1px solid #52c41a"; weight = "500"; }
        if (ketQua === "sai") { bg = "#fef2f2"; color = "#cf1322"; border = "1px solid #cf1322"; weight = "500"; }

        if (isCurrent) {
            bg = "#1677ff"; color = "white"; border = "none"; weight = "600";
            shadow = "box-shadow:0 0 0 2px white, 0 0 0 4px #1677ff;";
        }

        html += '<span onclick="showCauHoi(' + index + ')" '
            + 'style="aspect-ratio:1; background:' + bg + '; color:' + color
            + '; border:' + border + '; border-radius:4px; '
            + 'display:flex; align-items:center; justify-content:center; '
            + 'font-size:10px; font-weight:' + weight + '; cursor:pointer; ' + shadow + '">'
            + (index + 1) + '</span>';
    });
    document.getElementById("gridCauHoi").innerHTML = html;
}


//  HIỂN THỊ CÂU HỐI (theo index)

function showCauHoi(index) {
    if (index < 0 || index >= state.danhSachCau.length) return;
    state.currentIndex = index;
    var cau = state.danhSachCau[index];

    document.getElementById("btnPrev").disabled = (index === 0);
    document.getElementById("btnNext").disabled = (index === state.danhSachCau.length - 1);
    document.getElementById("btnPrev").style.opacity = (index === 0) ? "0.5" : "1";
    document.getElementById("btnNext").style.opacity = (index === state.danhSachCau.length - 1) ? "0.5" : "1";

    var soDaLam = Object.keys(state.ketQuaLamBai).filter(function (k) { return !k.endsWith("_id"); }).length;
    var progress = Math.round((soDaLam / state.danhSachCau.length) * 100);
    document.getElementById("metaInfo").innerText = "Câu " + (index + 1) + "/" + state.danhSachCau.length + " · Đã làm: " + soDaLam;
    document.getElementById("progressBar").style.width = progress + "%";
    document.getElementById("progressText").innerText = progress + "%";

    document.getElementById("cauHoiContainer").innerHTML =
        '<div style="text-align:center; padding:40px; color:#8e8e93;">Đang tải...</div>';

    if (state.chiTietCau[cau.MaCauHoi]) {
        renderCauHoi(state.chiTietCau[cau.MaCauHoi]);
        renderGrid();
        return;
    }

    fetch("/User/ThiThu/LayChiTietCauHoi?maCauHoi=" + cau.MaCauHoi)
        .then(function (res) { return res.json(); })
        .then(function (resp) {
            if (!resp.success) { showError(resp.message || "Lỗi"); return; }
            state.chiTietCau[cau.MaCauHoi] = resp;
            renderCauHoi(resp);
            renderGrid();
        })
        .catch(function () { showError("Lỗi kết nối"); });
}


//  RENDER NỘI DUNG CÂU HỐI

function renderCauHoi(data) {
    var cau = data.cauHoi;
    var luaChon = data.luaChon || [];
    var soThuTu = state.currentIndex + 1;
    var ketQua = state.ketQuaLamBai[state.currentIndex];
    var daLam = !!ketQua;
    var maLuaChonDaChon = daLam ? state.ketQuaLamBai[state.currentIndex + "_id"] : null;

    var html = "";

    // Header: số câu + badges
    html += '<div style="display:flex; gap:10px; align-items:center; margin-bottom:14px; '
        + 'padding-bottom:14px; border-bottom:1px solid #f0f0f0; flex-wrap:wrap;">'
        + '<span style="background:#1677ff; color:white; width:36px; height:36px; '
        + 'border-radius:50%; display:flex; align-items:center; justify-content:center; '
        + 'font-size:14px; font-weight:700;">' + soThuTu + '</span>';

    if (cau.LaCauDiemLiet) {
        html += '<span style="background:#fff1f0; color:#cf1322; padding:4px 12px; '
            + 'border-radius:6px; font-size:12px; font-weight:500;">⚠️ Câu điểm liệt</span>';
    }

    if (ketQua === "dung") {
        html += '<span style="background:#f6ffed; color:#16a34a; padding:4px 12px; '
            + 'border-radius:6px; font-size:12px; font-weight:500;">✓ Đúng rồi!</span>';
    } else if (ketQua === "sai") {
        var msg = cau.LaCauDiemLiet ? "✗ Sai rồi - Cẩn thận câu điểm liệt!" : "✗ Sai rồi";
        html += '<span style="background:#fef2f2; color:#cf1322; padding:4px 12px; '
            + 'border-radius:6px; font-size:12px; font-weight:500;">' + msg + '</span>';
    }

    html += '</div>';

    // Nội dung câu hỏi
    html += '<p style="font-size:16px; font-weight:500; margin:0 0 16px; '
        + 'line-height:1.6; color:#1c1c1e;">' + escapeHtml(cau.NoiDung) + '</p>';

    // Hình ảnh
    if (cau.HinhAnh) {
        html += '<div style="background:#fafafa; border:1px dashed #e0e0e0; '
            + 'border-radius:10px; padding:16px; margin-bottom:18px; text-align:center;">'
            + '<img src="' + escapeHtml(cau.HinhAnh) + '" '
            + 'style="max-width:100%; max-height:240px; border-radius:6px;" />'
            + '</div>';
    }

    // Lựa chọn
    if (luaChon.length === 0) {
        html += '<div style="color:#cf1322; font-style:italic;">Câu này chưa có lựa chọn</div>';
    } else {
        html += '<div style="margin-bottom:16px;">';
        luaChon.forEach(function (o, i) {
            var label = String.fromCharCode(65 + i);
            var isDung = o.LaDapAnDung === true;
            var isUserChon = (maLuaChonDaChon === o.MaLuaChon);

            var bg, border, circleBg, circleColor, textColor, opacity, badge;

            if (!daLam) {
                bg = "white"; border = "1px solid #e0e0e0";
                circleBg = "#f5f5f5"; circleColor = "#1c1c1e";
                textColor = "#1c1c1e"; opacity = "1"; badge = "";
            } else if (isDung) {
                bg = "#f6ffed"; border = "1.5px solid #52c41a";
                circleBg = "#52c41a"; circleColor = "white";
                textColor = "#1c1c1e"; opacity = "1";
                badge = '<span style="color:#16a34a; font-size:12px; font-weight:500; flex-shrink:0;">✓ Đáp án đúng</span>';
            } else if (isUserChon) {
                bg = "#fef2f2"; border = "1.5px solid #cf1322";
                circleBg = "#cf1322"; circleColor = "white";
                textColor = "#1c1c1e"; opacity = "1";
                badge = '<span style="color:#cf1322; font-size:12px; font-weight:500; flex-shrink:0;">✗ Bạn chọn</span>';
            } else {
                bg = "white"; border = "1px solid #f0f0f0";
                circleBg = "#f5f5f5"; circleColor = "#8e8e93";
                textColor = "#8e8e93"; opacity = "0.55"; badge = "";
            }

            var clickable = !daLam ? 'onclick="chonDapAn(' + o.MaLuaChon + ')"' : "";
            var cursor = !daLam ? "cursor:pointer;" : "";

            html += '<div ' + clickable + ' style="background:' + bg + '; border:' + border + '; '
                + 'border-radius:10px; padding:12px 14px; margin-bottom:8px; '
                + 'display:flex; align-items:center; gap:12px; ' + cursor
                + ' opacity:' + opacity + '; transition:all 0.2s;">'
                + '<span style="width:26px; height:26px; border-radius:50%; '
                + 'background:' + circleBg + '; color:' + circleColor + '; display:flex; '
                + 'align-items:center; justify-content:center; font-size:13px; '
                + 'font-weight:600; flex-shrink:0;">' + label + '</span>'
                + '<span style="font-size:14px; color:' + textColor + '; flex:1;">'
                + escapeHtml(o.NoiDung) + '</span>' + badge + '</div>';
        });
        html += '</div>';
    }

    // Thông báo "click để chọn"
    if (!daLam) {
        html += '<p style="font-size:12px; color:#8e8e93; margin:8px 0 0; '
            + 'font-style:italic; text-align:center;">Click vào đáp án để chọn</p>';
    }

    // Mẹo nhớ / Giải thích (chỉ hiện sau khi đã chọn)
    if (daLam && cau.GiaiThich) {
        html += '<div style="background:#fff7e6; border-left:3px solid #d97706; '
            + 'padding:12px 16px; border-radius:6px; margin-top:12px;">'
            + '<p style="font-size:12px; color:#92400e; margin:0 0 4px; font-weight:600;">'
            + '💡 Mẹo nhớ &amp; Giải thích</p>'
            + '<p style="font-size:13px; color:#78350f; margin:0; line-height:1.55;">'
            + escapeHtml(cau.GiaiThich) + '</p></div>';
    }

    // Nút Làm lại
    if (daLam) {
        html += '<button onclick="lamLaiCauHoi()" '
            + 'style="background:white; color:#1c1c1e; border:1px solid #e0e0e0; '
            + 'padding:7px 14px; border-radius:8px; font-size:12px; cursor:pointer; '
            + 'margin-top:12px;">↻ Làm lại câu này</button>';
    }

    document.getElementById("cauHoiContainer").innerHTML = html;
}


//  CHỌN ĐÁP ÁN

function chonDapAn(maLuaChon) {
    var index = state.currentIndex;
    if (state.ketQuaLamBai[index]) return;

    var cau = state.danhSachCau[index];
    var data = state.chiTietCau[cau.MaCauHoi];
    if (!data) return;

    var luaChonChon = data.luaChon.find(function (o) { return o.MaLuaChon === maLuaChon; });
    if (!luaChonChon) return;

    state.ketQuaLamBai[index] = luaChonChon.LaDapAnDung ? "dung" : "sai";
    state.ketQuaLamBai[index + "_id"] = maLuaChon;

    renderCauHoi(data);
    renderGrid();

    var soDaLam = Object.keys(state.ketQuaLamBai).filter(function (k) { return !k.endsWith("_id"); }).length;
    var progress = Math.round((soDaLam / state.danhSachCau.length) * 100);
    document.getElementById("metaInfo").innerText = "Câu " + (index + 1) + "/" + state.danhSachCau.length + " · Đã làm: " + soDaLam;
    document.getElementById("progressBar").style.width = progress + "%";
    document.getElementById("progressText").innerText = progress + "%";
}


//  LÀM LẠI CÂU HỐI

function lamLaiCauHoi() {
    var index = state.currentIndex;
    delete state.ketQuaLamBai[index];
    delete state.ketQuaLamBai[index + "_id"];

    var cau = state.danhSachCau[index];
    var data = state.chiTietCau[cau.MaCauHoi];
    renderCauHoi(data);
    renderGrid();
}


//  ĐIỀU HƯỚNG

function goPrev() {
    if (state.currentIndex > 0) showCauHoi(state.currentIndex - 1);
}

function goNext() {
    if (state.currentIndex < state.danhSachCau.length - 1) showCauHoi(state.currentIndex + 1);
}

function goJump() {
    var num = parseInt(document.getElementById("inputJump").value);
    if (isNaN(num) || num < 1 || num > state.danhSachCau.length) {
        alert("Số câu phải từ 1 đến " + state.danhSachCau.length);
        return;
    }
    showCauHoi(num - 1);
    document.getElementById("inputJump").value = "";
}

document.addEventListener("keydown", function (e) {
    if (e.target.tagName === "INPUT") return;
    if (e.key === "ArrowLeft") goPrev();
    if (e.key === "ArrowRight") goNext();
});
