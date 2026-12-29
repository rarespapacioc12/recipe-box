async function toggleVote(recipeId, btn) {
    try {
        const response = await fetch(`/Recipes/ToggleVote?recipeId=${recipeId}`, {
            method: 'POST'
        });

        if (!response.ok) {
            return;
        }

        const data = await response.json();
        const icon = btn.querySelector('i');
        const countSpan = btn.querySelector('.vote-count');

        countSpan.textContent = data.votesCount;

        if (data.liked) {
            btn.classList.remove('btn-outline-danger');
            btn.classList.add('btn-danger');
            icon.classList.remove('bi-heart');
            icon.classList.add('bi-heart-fill');
        } else {
            btn.classList.remove('btn-danger');
            btn.classList.add('btn-outline-danger');
            icon.classList.remove('bi-heart-fill');
            icon.classList.add('bi-heart');
        }
    } catch (error) {
        console.error('Eroare la votare:', error);
    }
}

async function togglePublic(event, form) {
    event.preventDefault();

    const button = form.querySelector("button[type='submit']");
    const badge = document.getElementById("visibilityBadge");
    const formData = new FormData(form);
    button.disabled = true;

    try {
        const response = await fetch(form.action, {
            method: 'POST',
            body: formData
        });

        if (!response.ok) {
            alert("Nu s-a putut schimba vizibilitatea colecției.");
            return;
        }

        const data = await response.json();

        if (data.isPublic) {
            badge.className = "badge bg-success-subtle text-success border border-success-subtle text-nowrap";
            badge.innerHTML = '<i class="bi bi-globe2 me-1"></i>Publică';

            button.className = "btn btn-sm btn-outline-secondary";
            button.innerHTML = '<i class="bi bi-lock me-1"></i>Fă privată';
        } else {
            badge.className = "badge bg-secondary-subtle text-secondary border border-secondary-subtle text-nowrap";
            badge.innerHTML = '<i class="bi bi-lock me-1"></i>Privată';

            button.className = "btn btn-sm btn-outline-success";
            button.innerHTML = '<i class="bi bi-globe2 me-1"></i>Fă publică';
        }
    } catch (error) {
        console.error('Eroare la schimbarea vizibilității:', error);
        alert("A apărut o eroare. Încearcă din nou.");
    } finally {
        button.disabled = false;
    }
}

document.addEventListener("submit", function (e) {
    if (!e.target.hasAttribute?.("data-toggle-public")) return;
    togglePublic(e, e.target);
});

let formToSubmit = null;

document.addEventListener("submit", function (e) {
    const message = e.target.dataset.confirm;
    if (!message) return;

    e.preventDefault();
    formToSubmit = e.target;

    const titleEl = document.getElementById("confirmTitle");
    const textEl = document.getElementById("confirmText");
    const okBtn = document.getElementById("confirmOk");

    if (titleEl) {
        titleEl.textContent = e.target.dataset.confirmTitle || "Ștergi rețeta?";
    }
    if (textEl) {
        textEl.textContent = message;
    }
    if (okBtn) {
        okBtn.textContent = e.target.dataset.confirmBtn || "Șterge";
    }

    bootstrap.Modal.getOrCreateInstance(document.getElementById("confirmModal")).show();
});

document.getElementById("confirmOk")?.addEventListener("click", function () {
    formToSubmit?.submit();
});