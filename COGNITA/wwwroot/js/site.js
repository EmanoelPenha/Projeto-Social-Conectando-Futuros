// MENU MOBILE
const menuToggle = document.getElementById("menu-toggle");
const mobileMenu = document.getElementById("mobile-menu");

menuToggle?.addEventListener("change", () => {
    if (menuToggle.checked) {
        mobileMenu.classList.remove("hidden");
    } else {
        mobileMenu.classList.add("hidden");
    }
});

// ABRIR / FECHAR INPUT DE BUSCA
const searchBtn = document.getElementById("search-btn");
const searchInput = document.getElementById("search-input");

searchBtn?.addEventListener("click", () => {
    searchInput.classList.toggle("hidden");
    searchInput.focus();
});

// ANIMAÇÃO DO ÍCONE DO MENU
menuToggle?.addEventListener("change", () => {
    document.getElementById("line1").classList.toggle("rotate-45");
    document.getElementById("line2").classList.toggle("hidden");
    document.getElementById("line3").classList.toggle("-rotate-45");
});
