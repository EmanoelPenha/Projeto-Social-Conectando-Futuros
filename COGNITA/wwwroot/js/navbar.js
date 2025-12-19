document.addEventListener('DOMContentLoaded', () => {

    /* =======================
       MENU MOBILE
    ======================= */
    const menuToggle = document.getElementById('menu-toggle');
    const mobileMenu = document.getElementById('mobile-menu');

    if (menuToggle && mobileMenu) {
        menuToggle.addEventListener('change', () => {
            mobileMenu.classList.toggle('hidden', !menuToggle.checked);
            mobileMenu.classList.toggle('flex', menuToggle.checked);
            mobileMenu.classList.toggle('flex-col', menuToggle.checked);
        });

        mobileMenu.querySelectorAll('a').forEach(link => {
            link.addEventListener('click', () => {
                if (window.innerWidth < 1024) {
                    menuToggle.checked = false;
                    mobileMenu.classList.add('hidden');
                    mobileMenu.classList.remove('flex', 'flex-col');
                }
            });
        });
    }

    /* =======================
       SEARCH NAVBAR
    ======================= */
    const searchBtn = document.getElementById('search-toggle');
    const searchInput = document.getElementById('search-input');
    const navLinks = document.querySelectorAll('#navbar-menu a');
    const resultBox = document.getElementById('search-results');

    if (!searchBtn || !searchInput || !resultBox || !window.coursesData) return;

    let searchOpen = false;

    searchBtn.addEventListener('click', () => {
        searchOpen = !searchOpen;

        navLinks.forEach(link =>
            link.classList.toggle('hidden', searchOpen)
        );

        searchInput.classList.toggle('hidden', !searchOpen);

        if (searchOpen) {
            searchInput.focus();
        } else {
            searchInput.value = '';
            resultBox.classList.add('hidden');
        }
    });

    searchInput.addEventListener('input', () => {
        const query = searchInput.value.toLowerCase().trim();

        if (!query) {
            resultBox.classList.add('hidden');
            return;
        }

        const results = window.coursesData.filter(c =>
            c.title.toLowerCase().includes(query) ||
            c.keywords.toLowerCase().includes(query)
        );

        resultBox.innerHTML = results.length
            ? results.map(c => `
                <div class="p-3 hover:bg-gray-800 cursor-pointer flex gap-3 items-center"
                     onclick="window.location.href='${c.link}'">
                    <img src="${c.image}" class="w-12 h-12 object-cover rounded">
                    <div>
                        <p class="font-semibold">${c.title}</p>
                        <p class="text-sm text-gray-400">${c.keywords}</p>
                    </div>
                </div>
            `).join('')
            : `<p class="p-3 text-gray-400">Nenhum resultado encontrado.</p>`;

        resultBox.classList.remove('hidden');
    });

    document.addEventListener('click', (e) => {
        if (!searchInput.contains(e.target) &&
            !searchBtn.contains(e.target)) {
            resultBox.classList.add('hidden');
        }
    });
});
