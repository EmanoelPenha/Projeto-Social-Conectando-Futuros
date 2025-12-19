document.addEventListener("DOMContentLoaded", () => {
    const slug = (window.aulaSlug || "").toLowerCase();
    const aula = window.aulaPageData?.[slug];

    if (!aula) {
        console.error("Aula não encontrada:", slug);
        return;
    }

    /* ================= VIDEO ================= */
    const videoContainer = document.getElementById("aula-video");

    if (videoContainer) {
        videoContainer.innerHTML = `
            <iframe
                src="${aula.videoUrl}"
                class="w-full h-full"
                frameborder="0"
                allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
                allowfullscreen>
            </iframe>
        `;
    }

    /* ================= THUMBNAIL ================= */
    const thumbnailEl = document.getElementById("aula-thumbnail");
    if (thumbnailEl) {
        // Determina a URL da thumbnail:
        // 1) usa aula.thumbnail se fornecida
        // 2) tenta extrair id do YouTube e usar o thumbnail padrão
        // 3) usa um placeholder simples (cor de fundo) se nada disponível
        const getYoutubeId = (url) => {
            if (!url) return null;
            // tenta extrair id de URLs do tipo /embed/ID ou ?v=ID
            const m = url.match(/(?:youtube\.com\/embed\/|youtube\.com\/watch\?v=|youtu\.be\/)([^?&\/]+)/);
            return m ? m[1] : null;
        };

        let thumbUrl = null;
        if (aula.thumbnail) {
            thumbUrl = aula.thumbnail;
        } else {
            const ytId = getYoutubeId(aula.videoUrl);
            if (ytId) {
                thumbUrl = `https://img.youtube.com/vi/${ytId}/hqdefault.jpg`;
            }
        }

        if (thumbUrl) {
            thumbnailEl.innerHTML = `<img src="${thumbUrl}" alt="${aula.title} thumbnail" class="w-full h-full object-cover">`;
        } else {
            // fallback visual (cor / ícone)
            thumbnailEl.innerHTML = `<div class="w-full h-full bg-gray-800 flex items-center justify-center text-gray-400">Sem thumbnail</div>`;
        }
    }

    /* ================= TÍTULO ================= */
    const titleEl = document.getElementById("aula-title") || document.querySelector("h1");
    if (titleEl) {
        titleEl.innerText = aula.title;
    }

    /* ================= PROFESSORES ================= */
    const instructorSection = document.querySelector("#aula-instructors");

    if (instructorSection) {
        instructorSection.innerHTML = aula.instructors.map(i => `
            <div class="flex items-center gap-4">
                <div class="h-32 w-32 rounded-full overflow-hidden border-2 border-primary-blue/70">
                    <img src="${i.photo}"
                         class="w-full h-full object-cover rounded-full" alt="${i.name}">
                </div>
                <p class="text-lg font-semibold text-text-light">
                    Ministrado por:
                    <span class="text-primary-blue font-bold">${i.name}</span>
                </p>
            </div>
        `).join("");
    }

    /* ================= APRENDIZADO ================= */
    const learningsEl = document.getElementById("aula-learnings");

    if (learningsEl && aula.learnings) {
        learningsEl.innerHTML = aula.learnings.map(item => `
        <div class="flex items-start gap-3">
            <span class="text-primary-blue text-xl">•</span>
            <p>${item}</p>
        </div>
    `).join("");
    }

});
