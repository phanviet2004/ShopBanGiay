const listImage = document.querySelector('.list-images');
const imgs = document.querySelectorAll('.list-images img');
const btnLeft = document.querySelector('.btn-left');
const btnRight = document.querySelector('.btn-right');
const length = imgs.length;

let current = 0;
let allowTransition = true;

// Clone ảnh đầu và gắn vào cuối để tạo hiệu ứng trượt vô tận
const firstClone = imgs[0].cloneNode();
listImage.appendChild(firstClone);

const updateSlide = () => {
    const width = imgs[0].offsetWidth;
    listImage.style.transition = '0.5s';
    listImage.style.transform = `translateX(${-width * (current + 1)}px)`; // +1 vì có clone đầu ở vị trí cuối
};

// Ban đầu: set width container đúng số ảnh + clone
listImage.style.width = `${(length + 1) * 100}%`; // +1 vì clone

// Khởi tạo slide
updateSlide();

const handleChangeSlide = () => {
    const width = imgs[0].offsetWidth;
    if (!allowTransition) return;

    current++;
    updateSlide();

    // Khi đến ảnh clone (sau ảnh cuối), reset mượt về ảnh đầu
    if (current === length) {
        allowTransition = false;
        setTimeout(() => {
            listImage.style.transition = 'none';
            listImage.style.transform = `translateX(${-width}px)`; // vị trí ảnh 1 thật
            current = 0;
            allowTransition = true;
        }, 500); // bằng transition time
    }
};

let handleEventChangeSlide = setInterval(handleChangeSlide, 4000);
