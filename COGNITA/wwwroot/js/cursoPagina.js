document.addEventListener("DOMContentLoaded", () => {
    const slug = (window.courseSlug || "").toLowerCase();
    const course = window.coursePageData?.[slug];

    if (!course) {
        console.error("Curso não encontrado:", slug);
        return;
    }

    /* ================= HERO ================= */
    const hero = document.getElementById("course-hero");
    hero.style.backgroundImage = `url('${course.heroImage}')`;

    hero.innerHTML = `
        <div class="max-w-7xl mx-auto relative z-20 h-full flex flex-col justify-center">
            <div class="lg:w-3/4">
                <h1 class="text-4xl lg:text-5xl font-extrabold mb-6">
                    ${course.title}
                </h1>

                <p class="text-text-light text-lg font-light leading-relaxed max-w-2xl">
                    ${course.description}
                </p>
            </div>

            <div class="flex gap-6 mt-8">
                ${course.instructors.map(i => `
                    <div class="flex flex-col items-center text-center">
                        <img src="${i.photo}"
                             class="w-28 h-28 rounded-full object-cover border-4 border-white mb-2">
                        <p class="text-sm text-text-light">Ministrado por:</p>
                        <p class="font-semibold">${i.name}</p>
                    </div>
                `).join("")}
            </div>
        </div>
    `;

    /* ================= LEARNINGS ================= */
    document.getElementById("course-learnings").innerHTML =
        course.learnings.map(item => `
            <div class="flex items-start">
                <span class="text-primary-blue text-2xl mr-3">-</span>
                <p class="text-text-light">${item}</p>
            </div>
        `).join("");

    /* ================= AULAS ================= */
    const cta = document.getElementById("course-cta");

    cta.innerHTML = `
       

        <div class="w-full md:w-2/3 p-6 lg:p-10">
            <h3 class="text-xl lg:text-2xl font-bold mb-6">
                Aulas disponíveis
            </h3>

            <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
                ${course.aulas.map(aula => `
                    <a href="${aula.link}"
                       class="flex items-center gap-4 bg-navy-dark p-4 rounded-xl
                              hover:bg-gray-800 transition">
                        <img src="${aula.thumbnail}"
                             class="w-24 h-16 object-cover rounded-lg">
                        <span class="font-semibold">${aula.title}</span>
                    </a>
                `).join("")}
            </div>
        </div>
    `;
});
