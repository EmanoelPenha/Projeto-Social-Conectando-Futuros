document.addEventListener("DOMContentLoaded", () => {
    const grid = document.getElementById("courses-grid");
    if (!grid || !window.coursesData) return;

    grid.innerHTML = "";

    window.coursesData.forEach(course => {
        const card = document.createElement("div");
        card.className =
            "course-card bg-navy-dark rounded-lg overflow-hidden shadow-xl";

        card.innerHTML = `
            <div class="card-image-wrapper">
                <img src="${course.image}" alt="${course.title}">
            </div>
            <div class="p-4">
                <h3 class="text-lg font-semibold mb-3">${course.title}</h3>
                <a href="${course.link}"
                   class="inline-block w-full py-2 text-center font-medium rounded-md
                          text-white bg-primary-blue hover:bg-blue-600">
                    Assistir
                </a>
            </div>
        `;

        grid.appendChild(card);
    });
});
