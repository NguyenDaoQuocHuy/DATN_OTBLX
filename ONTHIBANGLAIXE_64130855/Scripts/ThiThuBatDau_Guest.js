
    var state = {
        hang: "@hang",
    danhSachCau: [],
    chiTietCau: { },
    currentIndex: 0,
    traLoi: { },                   // {index: maLuaChonDaChon }
    thoiGianConLai: 19 * 60,      // 19 phút = 1140 giây
    timerInterval: null,
    daNop: false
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
    loadDeThi();
});

// ============================================================
//  LẤY ĐỀ THI
// ============================================================
function loadDeThi() {
    fetch("/ThiThu/LayDeThi")
        .then(function (res) { return res.json(); })
        .then(function (resp) {
            if (!resp.success || !resp.data || resp.data.length === 0) {
                showError("Không lấy được đề thi");
                return;
            }
            state.danhSachCau = resp.data;
            renderGrid();
            showCauHoi(0);
            khoiDongTimer();
        })
        .catch(function () { showError("Lỗi kết nối"); });
}

function showError(msg) {
    document.getElementById("cauHoiContainer").innerHTML =
        '<div style="text-align:center; padding:40px; color:#cf1322;">' +
        escapeHtml(msg) + '</div>';
}

// ============================================================
//  TIMER 19 PHÚT
// ============================================================
function khoiDongTimer() {
    capNhatTimer();
    state.timerInterval = setInterval(function () {
        state.thoiGianConLai--;
        capNhatTimer();
        if (state.thoiGianConLai <= 0) {
            clearInterval(state.timerInterval);
            alert("Hết giờ! Tự động nộp bài.");
            nopBai();
        }
    }, 1000);
}

function capNhatTimer() {
    var phut = Math.floor(state.thoiGianConLai / 60);
    var giay = state.thoiGianConLai % 60;
    var display = (phut < 10 ? "0" : "") + phut + ":" + (giay < 10 ? "0" : "") + giay;
    document.getElementById("timerDisplay").innerText = display;

    var box = document.getElementById("timerBox");
    if (state.thoiGianConLai <= 60) {
        box.style.background = "#fef2f2";
        box.style.borderColor = "#cf1322";
        document.getElementById("timerDisplay").style.color = "#cf1322";
    } else if (state.thoiGianConLai <= 300) {
        box.style.background = "#fff7ed";
        box.style.borderColor = "#ea580c";
        document.getElementById("timerDisplay").style.color = "#c2410c";
    }
}

// ============================================================
//  LƯỚI 25 Ô
// ============================================================
function renderGrid() {
    var html = "";
    state.danhSachCau.forEach(function (cau, index) {
        var isCurrent = index === state.currentIndex;
        var daTraLoi = state.traLoi.hasOwnProperty(index);

        var bg = "white", color = "#8e8e93", border = "1px solid #e0e0e0", weight = "normal", shadow = "";

        if (daTraLoi) { bg = "#e6f4ff"; color = "#1677ff"; border = "1px solid #1677ff"; weight = "500"; }

        if (isCurrent) {
            bg = "#1677ff"; color = "white"; border = "none"; weight = "700";
            shadow = "box-shadow:0 0 0 1.5px white, 0 0 0 3px #1677ff;";
        }

        html += '<span onclick="showCauHoi(' + index + ')" '
            + 'style="aspect-ratio:1; background:' + bg + '; color:' + color
            + '; border:' + border + '; border-radius:4px; '
            + 'display:flex; align-items:center; justify-content:center; '
            + 'font-size:11px; font-weight:' + weight + '; cursor:pointer; ' + shadow + '">'
            + (index + 1) + '</span>';
    });
    document.getElementById("gridCauHoi").innerHTML = html;

    var soDaLam = Object.keys(state.traLoi).length;
    document.getElementById("soDaLam").innerText = soDaLam;
    document.getElementById("metaInfo").innerText = "Đã làm: " + soDaLam + "/25";
}

// ============================================================
//  HIỂN THỊ CÂU HỐI
// ============================================================
function showCauHoi(index) {
    if (index < 0 || index >= state.danhSachCau.length) return;
    if (state.daNop) return;

    state.currentIndex = index;
    var cau = state.danhSachCau[index];

    document.getElementById("btnPrev").disabled = (index === 0);
    document.getElementById("btnNext").disabled = (index === state.danhSachCau.length - 1);
    document.getElementById("btnPrev").style.opacity = (index === 0) ? "0.5" : "1";
    document.getElementById("btnNext").style.opacity = (index === state.danhSachCau.length - 1) ? "0.5" : "1";
    document.getElementById("positionInfo").innerText = "Câu " + (index + 1) + "/25";

    document.getElementById("cauHoiContainer").innerHTML =
        '<div style="text-align:center; padding:40px; color:#8e8e93;">Đang tải...</div>';

    if (state.chiTietCau[cau.MaCauHoi]) {
        renderCauHoi(state.chiTietCau[cau.MaCauHoi]);
        renderGrid();
        return;
    }

    // ✏️ Truyền cheDo=thithu để ẩn đáp án đúng
    fetch("/ThiThu/LayChiTietCauHoi?maCauHoi=" + cau.MaCauHoi + "&cheDo=thithu")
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
    var maLuaChonDaChon = state.traLoi[state.currentIndex];

    var html = "";

    // Header câu (KHÔNG hiển badge điểm liệt khi thi)
    html += '<div style="display:flex; gap:10px; align-items:center; margin-bottom:12px; '
        + 'padding-bottom:12px; border-bottom:1px solid #f0f0f0;">'
        + '<span style="background:#1677ff; color:white; width:32px; height:32px; '
        + 'border-radius:50%; display:flex; align-items:center; justify-content:center; '
        + 'font-size:13px; font-weight:700;">' + soThuTu + '</span>'
        + '<span style="font-size:12.5px; color:#8e8e93;">Câu ' + soThuTu + '/25</span>'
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

    // Lựa chọn (KHÔNG hiển đúng/sai khi thi)
    if (luaChon.length === 0) {
        html += '<div style="color:#cf1322; font-style:italic;">Câu này chưa có lựa chọn</div>';
    } else {
        html += '<div>';
        luaChon.forEach(function (o, i) {
            var label = String.fromCharCode(65 + i);
            var isUserChon = (maLuaChonDaChon === o.MaLuaChon);

            var bg, border, circleBg, circleColor;
            if (isUserChon) {
                bg = "#e6f4ff"; border = "1.5px solid #1677ff";
                circleBg = "#1677ff"; circleColor = "white";
            } else {
                bg = "white"; border = "1px solid #e0e0e0";
                circleBg = "#f5f5f5"; circleColor = "#1c1c1e";
            }

            html += '<div onclick="chonDapAn(' + o.MaLuaChon + ')" '
                + 'style="background:' + bg + '; border:' + border + '; '
                + 'border-radius:10px; padding:10px 14px; margin-bottom:6px; '
                + 'display:flex; align-items:center; gap:10px; cursor:pointer; transition:all 0.2s;">'
                + '<span style="width:24px; height:24px; border-radius:50%; '
                + 'background:' + circleBg + '; color:' + circleColor + '; display:flex; '
                + 'align-items:center; justify-content:center; font-size:12px; '
                + 'font-weight:600; flex-shrink:0;">' + label + '</span>'
                + '<span style="font-size:13.5px; color:#1c1c1e;">'
                + escapeHtml(o.NoiDung) + '</span></div>';
        });
        html += '</div>';
    }

    document.getElementById("cauHoiContainer").innerHTML = html;
}

// ============================================================
//  CHỌN ĐÁP ÁN
// ============================================================
function chonDapAn(maLuaChon) {
    if (state.daNop) return;
    state.traLoi[state.currentIndex] = maLuaChon;
    var cau = state.danhSachCau[state.currentIndex];
    renderCauHoi(state.chiTietCau[cau.MaCauHoi]);
    renderGrid();
}

// ============================================================
//  ĐIỀU HƯỚNG
// ============================================================
function goPrev() { if (state.currentIndex > 0) showCauHoi(state.currentIndex - 1); }
function goNext() { if (state.currentIndex < state.danhSachCau.length - 1) showCauHoi(state.currentIndex + 1); }

document.addEventListener("keydown", function (e) {
    if (e.target.tagName === "INPUT") return;
    if (e.key === "ArrowLeft") goPrev();
    if (e.key === "ArrowRight") goNext();
});

// ============================================================
//  NỘP BÀI
// ============================================================
function confirmNopBai() {
    if (state.daNop) return;

    var soDaLam = Object.keys(state.traLoi).length;
    var msg = "Bạn có chắc muốn nộp bài?";
    if (soDaLam < 25) {
        msg = "Bạn còn " + (25 - soDaLam) + " câu chưa làm. Vẫn nộp?";
    }

    if (confirm(msg)) {
        nopBai();
    }
}

function nopBai() {
    if (state.daNop) return;
    state.daNop = true;

    // Dừng timer
    if (state.timerInterval) clearInterval(state.timerInterval);

    // Chuẩn bị dữ liệu
    var baiLam = [];
    Object.keys(state.traLoi).forEach(function (index) {
        var cau = state.danhSachCau[parseInt(index)];
        baiLam.push({
            MaCauHoi: cau.MaCauHoi,
            MaLuaChonDaChon: state.traLoi[index]
        });
    });

    // POST lên ChamDiem
    fetch("/ThiThu/ChamDiem", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ hang: state.hang, baiLam: baiLam })
    })
        .then(function (res) { return res.json(); })
        .then(function (resp) {
            if (!resp.success) {
                alert("Lỗi: " + (resp.message || "Không chấm được điểm"));
                state.daNop = false;
                return;
            }
            // Lưu vào sessionStorage để trang Kết quả đọc
            sessionStorage.setItem("ketQuaThiThu", JSON.stringify(resp));
            window.location.href = "/ThiThu/KetQua";
        })
        .catch(function () {
            alert("Lỗi kết nối khi nộp bài");
            state.daNop = false;
        });
}
