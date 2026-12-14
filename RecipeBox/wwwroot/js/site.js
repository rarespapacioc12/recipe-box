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

let formToSubmit = null;

document.addEventListener("submit", function (e) {
    const message = e.target.dataset.confirm;
    if (!message) return;

    e.preventDefault();
    formToSubmit = e.target;
    document.getElementById("confirmText").textContent = message;
    bootstrap.Modal.getOrCreateInstance(document.getElementById("confirmModal")).show();
});

document.getElementById("confirmOk")?.addEventListener("click", function () {
    formToSubmit?.submit();
});