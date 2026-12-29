(() => {
    const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;

    // Count-up numbers on Home
    document.querySelectorAll('.panel .fs-1').forEach(el => {
        const end = parseInt(el.textContent, 10);
        if (calm || !end) return;
        const start = performance.now();
        const tick = now => {
            const p = Math.min((now - start) / 800, 1);
            el.textContent = Math.round(end * (1 - Math.pow(1 - p, 3)));
            if (p < 1) requestAnimationFrame(tick);
        };
        requestAnimationFrame(tick);
    });

    // Live search in tables
    const search = document.querySelector('input[name="q"]');
    const table = document.querySelector('.panel table');
    if (search && table) {
        const rows = [...table.rows].slice(1);
        const info = document.createElement('div');
        info.className = 'table-info';
        table.parentElement.after(info);
        const filter = () => {
            const q = search.value.trim().toLowerCase();
            let shown = 0;
            rows.forEach(r => {
                r.hidden = !r.textContent.toLowerCase().includes(q);
                if (!r.hidden) shown++;
            });
            info.textContent = shown ? `បង្ហាញ ${shown} ជួរ` : 'រកមិនឃើញទិន្នន័យ';
        };
        search.addEventListener('input', filter);
        filter();
    }

    // Show / hide password
    document.querySelectorAll('input[type="password"]').forEach(input => {
        const label = document.createElement('label');
        label.className = 'show-pass';
        label.innerHTML = '<input type="checkbox"> បង្ហាញ Password';
        label.firstChild.addEventListener('change', e => input.type = e.target.checked ? 'text' : 'password');
        input.after(label);
    });

    // Preview photo before upload
    document.querySelectorAll('input[type="file"][name="photo"]').forEach(input => {
        const img = document.createElement('img');
        img.className = 'preview';
        img.alt = 'Preview';
        img.hidden = true;
        input.after(img);
        input.addEventListener('change', () => {
            const file = input.files[0];
            img.hidden = !file;
            if (file) img.src = URL.createObjectURL(file);
        });
    });

    // Spinner while saving (only if validation passed)
    document.addEventListener('submit', e => {
        const btn = e.target.querySelector('button.btn-primary, button.btn-danger');
        setTimeout(() => {
            if (e.defaultPrevented || !btn) return;
            btn.disabled = true;
            btn.insertAdjacentHTML('afterbegin', '<span class="spinner-border spinner-border-sm me-2"></span>');
        });
    });

    // Alerts fade away
    document.querySelectorAll('.alert').forEach(a => setTimeout(() => {
        a.classList.add('gone');
        setTimeout(() => a.remove(), 400);
    }, 4000));
})();
