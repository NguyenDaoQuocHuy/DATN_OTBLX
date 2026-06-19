<script>
    function taoDeThi() {
    var hang = document.getElementById("selectHang").value;

    fetch("/Admin/DeThi/TaoDeThi?maHang=" + hang)
        .then(res => res.json())
        .then(data => {
            if (!data.success) {
        alert("Lỗi tạo đề: " + data.message);
    return;
            }

    renderDeThi(data.data);
        })
        .catch(() => {
        alert("Không gọi được API");
        });
}

    function renderDeThi(list) {
        let html = "";

    list.forEach((q, index) => {
        html += `
            <div style="border:1px solid #ddd; padding:10px; margin-bottom:10px;">
                <b>Câu ${index + 1}:</b> ${q.NoiDung}
                ${q.LaCauDiemLiet ? '<span style="color:red;"> (Điểm liệt)</span>' : ''}
                <div id="options_${q.MaCauHoi}">Đang tải đáp án...</div>
            </div>
        `;

    fetch("/Admin/LuaChon/GetByCauHoi?maCauHoi=" + q.MaCauHoi)
            .then(res => res.json())
            .then(options => {
        let optHtml = "";

                options.forEach(o => {
        optHtml += `
                        <div>
                            - ${o.NoiDung} ${o.LaDapAnDung ? '(Đúng)' : ''}
                        </div>
                    `;
                });

    document.getElementById("options_" + q.MaCauHoi).innerHTML = optHtml;
            });
    });

    document.getElementById("deThiContainer").innerHTML = html;
}
</script>