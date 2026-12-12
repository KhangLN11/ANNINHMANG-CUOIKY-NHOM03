const pendingSubmissions = new Map();
const wheelHistoryKey = "3egis-athena-wheel";
const reduceMotion = matchMedia("(prefers-reduced-motion: reduce)");
let activeTurn;

function rememberSector() {
    try {
        sessionStorage.setItem(wheelHistoryKey, JSON.stringify({
            path: location.pathname,
            sector: Number(document.body.dataset.sector)
        }));
    } catch {
        // The server-rendered sector also works when browser storage is unavailable.
    }
}

function stopTurn() {
    if (!activeTurn) {
        return;
    }

    clearTimeout(activeTurn.timer);
    activeTurn.rotation?.cancel();
    activeTurn = undefined;
    document.body.classList.remove("is-turning");
}

window.addEventListener("submit", (event) => {
    const form = event.target;
    if (event.defaultPrevented || !form.closest(".aegis-content")) {
        return;
    }

    if (pendingSubmissions.has(form)) {
        event.preventDefault();
        return;
    }

    const button = event.submitter ?? form.querySelector('button[type="submit"]');
    if (!(button instanceof HTMLButtonElement) || button.disabled) {
        return;
    }

    const submission = { button, label: button.textContent };
    pendingSubmissions.set(form, submission);
    // Let the browser collect the original submitter and the form data first.
    submission.timer = setTimeout(() => {
        button.disabled = true;
        button.setAttribute("aria-busy", "true");
        button.textContent = "Đang gửi…";
    }, 0);
});

window.addEventListener("pageshow", (event) => {
    if (event.persisted) {
        stopTurn();
    }
    for (const { button, label, timer } of pendingSubmissions.values()) {
        clearTimeout(timer);
        button.disabled = false;
        button.removeAttribute("aria-busy");
        button.textContent = label;
    }
    pendingSubmissions.clear();
});

window.addEventListener("pageswap", rememberSector);
window.addEventListener("pagehide", rememberSector);

window.addEventListener("pagereveal", (event) => {
    if (!event.viewTransition) {
        return;
    }

    // The browser identifies the related documents. The live decorative layers supply the animation.
    event.viewTransition.skipTransition();
    const activation = window.navigation?.activation;
    const source = activation?.from?.url;
    if (!source || ["traverse", "reload"].includes(activation.navigationType)
        || document.body.dataset.animate === "false" || reduceMotion.matches) {
        return;
    }

    const previousUrl = new URL(source);
    if (previousUrl.origin !== location.origin || previousUrl.pathname === location.pathname) {
        return;
    }

    let previous;
    try {
        previous = JSON.parse(sessionStorage.getItem(wheelHistoryKey));
    } catch {
        return;
    }

    if (previous?.path !== previousUrl.pathname || ![1, 2, 3, 4].includes(previous.sector)) {
        return;
    }

    const destination = Number(document.body.dataset.sector);
    const duration = Number.parseFloat(getComputedStyle(document.documentElement).getPropertyValue("--turn-duration"));
    const turns = (destination - previous.sector + 4) % 4;
    const shortest = turns > 2 ? turns - 4 : turns;
    const angle = (previous.sector - 1) * -90;
    const rotor = document.querySelector(".wheel-rotor");
    if (!rotor || !Number.isFinite(duration)) {
        return;
    }

    document.body.classList.add("has-turned", "is-turning");
    const rotation = shortest === 0 ? null : rotor.animate(
        [{ transform: `rotate(${angle}deg)` }, { transform: `rotate(${angle - shortest * 90}deg)` }],
        { duration, easing: "cubic-bezier(.45,.05,.22,1)" }
    );
    activeTurn = { rotation, timer: setTimeout(stopTurn, duration) };
});

document.addEventListener("focusin", (event) => {
    if (event.target.closest(".aegis-content")) {
        stopTurn();
    }
});

reduceMotion.addEventListener("change", (event) => {
    if (event.matches) {
        stopTurn();
    }
});
