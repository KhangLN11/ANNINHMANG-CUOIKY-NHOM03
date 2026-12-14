(() => {
    "use strict";
    const motion = document.querySelector("#motion");
    const preference = matchMedia("(prefers-reduced-motion: reduce)");
    function updateMotion(reduced) {
        document.body.classList.toggle("reduced", reduced);
        motion.setAttribute("aria-pressed", String(reduced));
        motion.textContent = reduced ? "Bật hiệu ứng" : "Giảm chuyển động";
    }
    function syncMotion() {
        motion.hidden = preference.matches;
        let reduced = false;
        try { reduced = localStorage.getItem("olympus-reduced") === "1"; } catch {}
        updateMotion(preference.matches || reduced);
    }
    syncMotion();
    preference.addEventListener("change", syncMotion);
    motion.addEventListener("click", () => {
        const reduced = !document.body.classList.contains("reduced");
        updateMotion(reduced);
        try { localStorage.setItem("olympus-reduced", reduced ? "1" : "0"); } catch {}
    });

    // One real input keeps the label, model binding, paste and mobile autofill.
    const code = document.querySelector("input.aegis-otp");
    if (code) {
        const row = document.createElement("div");
        row.className = "code-boxes";
        code.before(row);
        row.append(code);
        const cells = Array.from({length:6}, () => {
            const cell = document.createElement("span");
            cell.setAttribute("aria-hidden","true");
            row.append(cell);
            return cell;
        });
        function renderDigits() {
            const start = code.selectionStart ?? code.value.length;
            const end = code.selectionEnd ?? start;
            cells.forEach((cell, i) => {
                cell.textContent = code.value[i] || "–";
                cell.classList.toggle("current", i === Math.min(start,5) || (i >= start && i < end));
            });
        }
        code.addEventListener("click", e => {
            if (code.selectionStart !== code.selectionEnd || !e.detail) return;
            const index = Math.floor(e.offsetX * 6 / code.clientWidth);
            code.setSelectionRange(index, index + 1);
            renderDigits();
        });
        for (const event of ["input","focus","keyup","select","change"]) {
            code.addEventListener(event, renderDigits);
        }
        window.addEventListener("pageshow",renderDigits);
        renderDigits();

        // Display only. The server determines whether the submitted code is valid.
        const cycle = document.querySelector(".cycle");
        cycle.hidden = false;
        const tick = () => {
            const seconds = 30 - Math.floor(Date.now() / 1000) % 30;
            cycle.querySelector(".seconds").textContent = seconds + " giây";
            cycle.querySelector("i").style.transform = "scaleX(" + seconds / 30 + ")";
        };
        tick();
        setInterval(tick, 1000);
    }

    const gallery = document.querySelector("#gallery");
    if (!gallery) return;
    const info = document.querySelector("#info");
    const switcher = document.querySelector("#switch-view");
    const links = document.querySelectorAll(".collection nav a");
    function showPanel() {
        const details = location.hash === "#info";
        gallery.hidden = details;
        info.hidden = !details;
        switcher.href = details ? "#gallery" : "#info";
        switcher.textContent = details ? "Xem bộ sưu tập" : "Xem thông tin";
        for (const link of links) {
            if (link.hash === (details ? "#info" : "#gallery")) link.setAttribute("aria-current", "page");
            else link.removeAttribute("aria-current");
        }
    }
    for (const link of [switcher,...links]) {
        link.addEventListener("click", e => {
            if (e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;
            e.preventDefault();
            if (location.hash !== link.hash) history.pushState(null, "", link.hash);
            showPanel();
            if (link === switcher) document.querySelector(".collection").scrollIntoView({block:"nearest"});
        });
    }
    showPanel();
    window.addEventListener("hashchange", showPanel);
    window.addEventListener("popstate", showPanel);
    const modal = document.querySelector("dialog");
    if (modal.showModal) {
        for (const link of gallery.querySelectorAll("a")) {
            link.addEventListener("click", e => {
                if (e.ctrlKey || e.metaKey || e.shiftKey) return;
                e.preventDefault();
                const image = modal.querySelector("img");
                image.src = link.href;
                image.alt = link.querySelector("img").alt;
                modal.showModal();
            });
        }
        modal.addEventListener("click", e => { if (e.target === modal) modal.close(); });
    }
})();
