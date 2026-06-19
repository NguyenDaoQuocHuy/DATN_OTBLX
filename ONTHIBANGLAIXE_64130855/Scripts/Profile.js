

    function switchTab(tab, element) {
        ['profile', 'password', 'stats'].forEach(t => {
            const el = document.getElementById('tab-' + t);
            if (el) el.style.display = 'none';
        });
        const target = document.getElementById('tab-' + tab);
        if (target) target.style.display = 'block';
        document.querySelectorAll('.tk-tab').forEach(t => t.classList.remove('active'));
        element.classList.add('active');
    }

    function switchSubTab(subTab, element) {
        ['all', 'a1', 'a', 'b'].forEach(t => {
            const el = document.getElementById('sub-' + t);
            if (el) el.style.display = 'none';
        });
        const target = document.getElementById('sub-' + subTab);
        if (target) target.style.display = 'block';
        document.querySelectorAll('.sub-tab').forEach(t => t.classList.remove('active'));
        element.classList.add('active');
    }

    function togglePwd(id, icon) {
        var input = document.getElementById(id);
        if (input.type === 'password') {
            input.type = 'text';
            icon.classList.remove('fa-eye');
            icon.classList.add('fa-eye-slash');
        } else {
            input.type = 'password';
            icon.classList.remove('fa-eye-slash');
            icon.classList.add('fa-eye');
        }
    }

    function checkStrength(pwd) {
        var fill = document.getElementById('strengthFill');
        var text = document.getElementById('strengthText');
        if (pwd.length === 0) {
            fill.style.width = '0%';
            text.textContent = 'Chưa nhập mật khẩu';
            text.style.color = '#94a3b8';
            return;
        }
        var score = 0;
        if (pwd.length >= 6) score++;
        if (pwd.length >= 10) score++;
        if (/[A-Z]/.test(pwd)) score++;
        if (/[0-9]/.test(pwd)) score++;
        if (/[^A-Za-z0-9]/.test(pwd)) score++;

        if (score <= 2) {
            fill.style.width = '33%';
            fill.style.background = '#ef4444';
            text.textContent = 'Độ mạnh: Yếu';
            text.style.color = '#ef4444';
        } else if (score <= 3) {
            fill.style.width = '66%';
            fill.style.background = '#f59e0b';
            text.textContent = 'Độ mạnh: Trung bình';
            text.style.color = '#f59e0b';
        } else {
            fill.style.width = '100%';
            fill.style.background = '#10b981';
            text.textContent = 'Độ mạnh: Mạnh';
            text.style.color = '#10b981';
        }
    }

    function checkMatch() {
        var pwd = document.getElementById('NewPassword').value;
        var confirm = document.getElementById('ConfirmPassword').value;
        var msg = document.getElementById('matchText');
        if (confirm.length === 0) {
            msg.textContent = '';
            return;
        }
        if (pwd === confirm) {
            msg.textContent = '✓ Mật khẩu khớp';
            msg.style.color = '#10b981';
        } else {
            msg.textContent = '✗ Mật khẩu không khớp';
            msg.style.color = '#ef4444';
        }
    }

    // Tự động mở tab password nếu URL có #password
    window.addEventListener('DOMContentLoaded', function () {
        if (window.location.hash === '#password') {
            var pwdTab = document.querySelector('.tk-tab[onclick*="password"]');
            if (pwdTab) pwdTab.click();
        }
    });
