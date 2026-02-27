let currentIndex = 0;
let autoSlide;
const visibleItems = 4;

window.addEventListener('load', () => {
    const slider = document.getElementById('productSlider');
    const items = slider.querySelectorAll('.carousel-item');
    const container = document.getElementById('carouselContainer');
    const totalItems = items.length;

    function updateSlider() {
        const itemWidth = items[0].offsetWidth;
        slider.style.transform = `translateX(-${itemWidth * currentIndex}px)`;
    }

    function slideRight() {
        if (totalItems <= visibleItems) return;
        currentIndex = (currentIndex + 1) % (totalItems - visibleItems + 1);
        updateSlider();
    }

    function slideLeft() {
        if (totalItems <= visibleItems) return;
        currentIndex = (currentIndex - 1 + (totalItems - visibleItems + 1)) % (totalItems - visibleItems + 1);
        updateSlider();
    }

    function startAutoSlide() {
        autoSlide = setInterval(slideRight, 4000);
    }

    function stopAutoSlide() {
        clearInterval(autoSlide);
    }

    document.querySelector('.carousel-btn-left').addEventListener('click', () => {
        stopAutoSlide();
        slideLeft();
        startAutoSlide();
    });

    document.querySelector('.carousel-btn-right').addEventListener('click', () => {
        stopAutoSlide();
        slideRight();
        startAutoSlide();
    });

    container.addEventListener('mouseenter', stopAutoSlide);
    container.addEventListener('mouseleave', startAutoSlide);

    updateSlider();
    startAutoSlide();
});




