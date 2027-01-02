(() => {
    const card = document.getElementById('aiAnalysisCard');
    const btn = document.getElementById('analyzeRecipeBtn');
    if (!card || !(btn instanceof HTMLButtonElement)) return;

    btn.addEventListener('click', async () => {
        if (btn.disabled) return;

        const btnLabel = document.getElementById('analyzeBtnLabel');
        const loadingEl = document.getElementById('aiAnalysisLoading');
        const errorEl = document.getElementById('aiAnalysisError');
        const resultEl = document.getElementById('aiAnalysisResult');
        const caloriesEl = document.getElementById('aiCalories');
        const difficultyEl = document.getElementById('aiDifficulty');
        const timeBoxEl = document.getElementById('aiTimeBox');
        const timeEl = document.getElementById('aiEstimatedTime');
        const dietarySection = document.getElementById('aiDietarySection');
        const dietaryEl = document.getElementById('aiDietaryTags');
        const allergensEl = document.getElementById('aiAllergens');
        const subsSection = document.getElementById('aiSubstitutionsSection');
        const subsEl = document.getElementById('aiSubstitutions');
        const tipsSection = document.getElementById('aiTipsSection');
        const tipsEl = document.getElementById('aiTips');

        if (!btnLabel || !loadingEl || !errorEl || !resultEl ||
            !caloriesEl || !difficultyEl || !timeBoxEl || !timeEl ||
            !dietarySection || !dietaryEl || !allergensEl ||
            !subsSection || !subsEl || !tipsSection || !tipsEl) {
            return;
        }

        const url = card.dataset.analyzeUrl;
        if (!url) return;

        const tokenInput = card.querySelector('input[name="__RequestVerificationToken"]');
        const token = tokenInput instanceof HTMLInputElement ? tokenInput.value : '';

        btn.disabled = true;
        btnLabel.textContent = 'Se analizează...';
        errorEl.classList.add('d-none');
        resultEl.classList.add('d-none');
        loadingEl.classList.remove('d-none');

        try {
            const response = await fetch(url, {
                method: 'POST',
                credentials: 'same-origin',
                headers: {
                    'RequestVerificationToken': token
                }
            });

            const contentType = response.headers.get('content-type') || '';
            if (!contentType.includes('application/json')) {
                throw new Error(
                    response.status === 401 || response.status === 403 || response.redirected
                        ? 'Sesiunea a expirat. Reîncarcă pagina și autentifică-te din nou.'
                        : 'Răspuns neașteptat de la server. Reîncarcă pagina și încearcă din nou.'
                );
            }

            const data = await response.json();
            if (!response.ok || !data.success) {
                throw new Error(data.errorMessage || 'Nu am putut analiza rețeta momentan.');
            }

            if (typeof data.caloriesPerServing === 'number') {
                caloriesEl.textContent = `~${data.caloriesPerServing} kcal`;
                caloriesEl.className = 'fw-semibold';
            } else {
                caloriesEl.textContent = 'Indisponibil';
                caloriesEl.className = 'text-muted small';
            }

            const difficulty = data.difficulty || 'Medie';
            difficultyEl.textContent = difficulty;
            if (difficulty === 'Ușoară') {
                difficultyEl.className = 'badge bg-success-subtle text-success border border-success-subtle';
            } else if (difficulty === 'Dificilă') {
                difficultyEl.className = 'badge bg-danger-subtle text-danger border border-danger-subtle';
            } else {
                difficultyEl.className = 'badge bg-warning-subtle text-dark border border-warning-subtle';
            }

            if (data.estimatedTime) {
                timeEl.textContent = data.estimatedTime;
                timeBoxEl.classList.remove('d-none');
            } else {
                timeBoxEl.classList.add('d-none');
            }

            dietaryEl.replaceChildren();
            const dietaryTags = Array.isArray(data.dietaryTags) ? data.dietaryTags : [];
            if (dietaryTags.length > 0) {
                for (const tag of dietaryTags) {
                    const span = document.createElement('span');
                    span.className = 'badge bg-success-subtle text-success border border-success-subtle';
                    span.textContent = String(tag);
                    dietaryEl.appendChild(span);
                }
                dietarySection.classList.remove('d-none');
            } else {
                dietarySection.classList.add('d-none');
            }

            allergensEl.replaceChildren();
            const allergens = Array.isArray(data.allergens) ? data.allergens : [];
            if (allergens.length > 0) {
                for (const allergen of allergens) {
                    const span = document.createElement('span');
                    span.className = 'badge bg-warning-subtle text-dark border border-warning-subtle';
                    span.textContent = String(allergen);
                    allergensEl.appendChild(span);
                }
            } else {
                const note = document.createElement('span');
                note.className = 'small text-muted';
                note.textContent = 'Nu au fost detectați alergeni comuni.';
                allergensEl.appendChild(note);
            }

            subsEl.replaceChildren();
            const substitutions = Array.isArray(data.substitutions) ? data.substitutions : [];
            if (substitutions.length > 0) {
                for (const item of substitutions) {
                    const li = document.createElement('li');
                    const strong = document.createElement('strong');
                    strong.textContent = String(item.ingredient || '');
                    li.appendChild(strong);
                    li.appendChild(document.createTextNode(` → ${item.replacement || ''}`));
                    subsEl.appendChild(li);
                }
                subsSection.classList.remove('d-none');
            } else {
                subsSection.classList.add('d-none');
            }

            tipsEl.replaceChildren();
            const tips = Array.isArray(data.tips) ? data.tips : [];
            if (tips.length > 0) {
                for (const tip of tips) {
                    const li = document.createElement('li');
                    li.textContent = String(tip);
                    tipsEl.appendChild(li);
                }
                tipsSection.classList.remove('d-none');
            } else {
                tipsSection.classList.add('d-none');
            }

            resultEl.classList.remove('d-none');
            btnLabel.textContent = 'Reanalizează';
        } catch (err) {
            errorEl.textContent = err instanceof Error && err.message
                ? err.message
                : 'A apărut o eroare de conexiune. Încearcă din nou.';
            errorEl.classList.remove('d-none');
            btnLabel.textContent = 'Reîncearcă';
        } finally {
            loadingEl.classList.add('d-none');
            btn.disabled = false;
        }
    });
})();