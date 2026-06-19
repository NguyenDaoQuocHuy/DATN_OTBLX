let currentMaCauHoi = null;

document.addEventListener("DOMContentLoaded", function () {
    var modal = document.getElementById("optionModal");
    if (modal) {
        modal.addEventListener("click", function (e) {
            if (e.target === this) closeModal();
        });
    }
});

// ============================================================
//  HÀM HỖ TRỢ
// ============================================================

function escapeHtml(str) {
    if (str === null || str === undefined) return "";
    return String(str)
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;")
        .replace(/'/g, "&#039;");
}

// ============================================================
//  MỞ / ĐÓNG MODAL
// ============================================================

function toggleOptions(maCauHoi, noiDungCauHoi) {
    currentMaCauHoi = maCauHoi;
    document.getElementById("optionModal").style.display = "flex";

    var titleEl = document.getElementById("optionModalQuestionTitle");
    if (titleEl) {
        titleEl.innerText = noiDungCauHoi
            ? "Câu " + maCauHoi + ": " + noiDungCauHoi
            : "Câu " + maCauHoi;
    }

    cancelForm();
    loadOptions();
}

function closeModal() {
    document.getElementById("optionModal").style.display = "none";
    currentMaCauHoi = null;
    cancelForm();
}

// ============================================================
//  LOAD DANH SÁCH
// ============================================================

function loadOptions() {
    document.getElementById("optionContent").innerHTML =
        '<div style="text-align:center; color:#8e8e93; padding:20px;">Đang tải...</div>';

    fetch("/Admin/LuaChon/GetByCauHoi?maCauHoi=" + currentMaCauHoi)
        .then(function (res) {
            if (!res.ok) throw new Error("Server error");
            return res.json();
        })
        .then(function (list) {
            list = list || [];

            var hintEl = document.getElementById("optionHint");
            if (hintEl) {
                hintEl.innerText = list.length > 0
                    ? list.length + " lựa chọn · Nhấn ✏️ để sửa, 🗑️ để xoá"
                    : "Chưa có lựa chọn nào · Nhấn '+' để thêm";
            }

            var html = "";

            if (list.length === 0) {
                html = '<div style="text-align:center; color:#8e8e93; padding:20px; border:1px dashed #e0e0e0; border-radius:10px;">Chưa có lựa chọn nào</div>';
            } else {
                list.forEach(function (item, index) {
                    var isDung = item.LaDapAnDung === true;
                    var label = String.fromCharCode(65 + index);

                    html += ''
                        + '<div style="display:flex; align-items:center; gap:10px; padding:10px; margin-bottom:8px; border-radius:10px; border:' + (isDung ? '1px solid #b7eb8f' : '1px solid #f0f0f0') + '; background:' + (isDung ? '#f6ffed' : 'white') + ';">'

                        + '<span style="width:24px; height:24px; border-radius:50%; display:flex; align-items:center; justify-content:center; background:' + (isDung ? '#52c41a' : 'white') + '; border:' + (isDung ? '2px solid #52c41a' : '1.5px solid #d9d9d9') + ';">'
                        + (isDung ? '<span style="color:white;font-weight:bold;">✓</span>' : '')
                        + '</span>'

                        + '<span style="min-width:20px; font-weight:500;">' + label + '.</span>'

                        + '<span style="flex:1; overflow:hidden; text-overflow:ellipsis;">'
                        + escapeHtml(item.NoiDung)
                        + '</span>'

                        + '<span onclick="showEditForm(' + item.MaLuaChon + ')" style="cursor:pointer; color:#1677ff;">✏️</span>'

                        + '<span onclick="deleteOption(' + item.MaLuaChon + ')" style="cursor:pointer; color:#cf1322;">🗑️</span>'

                        + '</div>';
                });
            }

            document.getElementById("optionContent").innerHTML = html;
        })
        .catch(function () {
            document.getElementById("optionContent").innerHTML =
                '<div style="text-align:center; color:red;">Lỗi load dữ liệu</div>';
        });
}

// ============================================================
//  FORM
// ============================================================

function showAddForm() {
    document.getElementById("optionFormTitle").innerText = "Thêm lựa chọn";
    document.getElementById("editMaLuaChon").value = "";
    document.getElementById("inputNoiDung").value = "";
    document.getElementById("inputLaDapAnDung").checked = false;
    document.getElementById("optionForm").style.display = "block";
}

function showEditForm(maLuaChon) {
    document.getElementById("optionForm").style.display = "block";

    fetch("/Admin/LuaChon/GetById?maLuaChon=" + maLuaChon)
        .then(res => res.json())
        .then(data => {
            if (!data.success) {
                alert(data.message);
                return;
            }

            let item = data.data;
            document.getElementById("optionFormTitle").innerText = "Sửa lựa chọn";
            document.getElementById("editMaLuaChon").value = item.MaLuaChon;
            document.getElementById("inputNoiDung").value = item.NoiDung;
            document.getElementById("inputLaDapAnDung").checked = item.LaDapAnDung;
        });
}

function cancelForm() {
    document.getElementById("optionForm").style.display = "none";
}

// ============================================================
//  SAVE
// ============================================================

function saveOption() {
    var maLuaChon = document.getElementById("editMaLuaChon").value.trim();
    var noiDung = document.getElementById("inputNoiDung").value.trim();
    var laDung = document.getElementById("inputLaDapAnDung").checked;

    if (!noiDung) {
        alert("Không được để trống");
        return;
    }

    var isEdit = maLuaChon && parseInt(maLuaChon) > 0;

    var url = isEdit ? "/Admin/LuaChon/Edit" : "/Admin/LuaChon/Add";

    var body = isEdit
        ? "MaLuaChon=" + maLuaChon + "&NoiDung=" + encodeURIComponent(noiDung) + "&LaDapAnDung=" + laDung
        : "MaCauHoi=" + currentMaCauHoi + "&NoiDung=" + encodeURIComponent(noiDung) + "&LaDapAnDung=" + laDung;

    fetch(url, {
        method: "POST",
        headers: { "Content-Type": "application/x-www-form-urlencoded" },
        body: body
    })
        .then(res => res.json())
        .then(data => {
            if (!data.success) {
                alert(data.message);
                return;
            }

            // ✅ THÊM ALERT
            alert(isEdit ? "Cập nhật thành công" : "Thêm thành công");

            cancelForm();
            loadOptions();
        });
}

// ============================================================
//  DELETE
// ============================================================

function deleteOption(maLuaChon) {
    if (!confirm("Xoá lựa chọn này?")) return;

    fetch("/Admin/LuaChon/Delete", {
        method: "POST",
        headers: { "Content-Type": "application/x-www-form-urlencoded" },
        body: "MaLuaChon=" + maLuaChon
    })
        .then(res => res.json())
        .then(data => {
            if (!data.success) {
                alert(data.message);
                return;
            }

            alert("Xoá thành công");

            loadOptions();
        });
}