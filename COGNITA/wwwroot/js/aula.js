document.addEventListener("DOMContentLoaded", () => {
    const slug = (window.aulaSlug || "").toLowerCase();
    const aula = window.aulaPageData?.[slug];

    if (!aula) {
        console.error("Aula não encontrada:", slug);
        return;
    }

    /* ================= VIDEO ================= */
    const videoContainer = document.getElementById("aula-video");
    videoContainer.innerHTML = `
        <iframe
            src="${aula.videoUrl}"
            class="w-full h-full"
            frameborder="0"
            allowfullscreen>
        </iframe>
    `;

    /* ================= TÍTULO ================= */
    document.querySelector("h1").innerText = aula.title;

    /* ================= PROFESSORES ================= */
    const instructorSection = document.querySelector("section.flex.items-center");
    instructorSection.innerHTML = aula.instructors.map(i => `
        <div class="flex items-center gap-4">
            <div class="h-32 w-32 rounded-full overflow-hidden border-2 border-primary-blue/70">
                <img src="${i.photo}" class="w-full h-full object-cover rounded-full">
            </div>
            <p class="text-lg font-semibold text-text-light">
                Ministrado por:
                <span class="text-primary-blue font-bold">${i.name}</span>
            </p>
        </div>
    `).join("");
});
