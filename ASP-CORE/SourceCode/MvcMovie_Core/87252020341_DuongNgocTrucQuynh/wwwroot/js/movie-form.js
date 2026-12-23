document.addEventListener("DOMContentLoaded", function () {

    const display = document.getElementById("releaseDateDisplay");
    const hidden = document.getElementById("releaseDateValue");
    const picker = document.getElementById("releaseDatePicker");

    if (!display || !hidden || !picker) {
        return;
    }

    const form = display.closest("form");

    function validateDate() {

        const match = display.value.trim()
            .match(/^(\d{2})\/(\d{2})\/(\d{4})$/);

        hidden.value = "";

        if (!match) {
            display.setCustomValidity(
                "Vui lòng nhập ngày theo định dạng dd/mm/yyyy."
            );

            return false;
        }

        const day = Number(match[1]);
        const month = Number(match[2]);
        const year = Number(match[3]);

        const date = new Date(year, month - 1, day);

        if (date.getFullYear() !== year ||
            date.getMonth() !== month - 1 ||
            date.getDate() !== day) {

            display.setCustomValidity(
                "Ngày khởi chiếu không hợp lệ."
            );

            return false;
        }

        const iso = `${match[3]}-${match[2]}-${match[1]}`;

        if (iso < picker.min) {

            display.setCustomValidity(
                "Ngày khởi chiếu phải là ngày trong tương lai."
            );

            return false;
        }

        display.setCustomValidity("");

        hidden.value = iso;
        picker.value = iso;

        return true;
    }

    display.addEventListener("input", validateDate);

    picker.addEventListener("change", function () {

        if (!picker.value) {
            return;
        }

        const parts = picker.value.split("-");

        display.value =
            `${parts[2]}/${parts[1]}/${parts[0]}`;

        validateDate();
    });

    form.addEventListener("submit", function (event) {

        if (!validateDate()) {

            event.preventDefault();
            display.reportValidity();
            display.focus();
        }
    });

    if (display.value) {
        validateDate();
    } else {
        hidden.value = "";
    }
});

/* CINEVERSE - Đánh giá phim, giá bán và poster */

document.addEventListener("DOMContentLoaded", function () {

    const fields = document.querySelector(".cine-movie-fields");

    if (!fields) return;

    const form = fields.closest("form");
    const separator = fields.dataset.separator || ".";
    const ratingInput = document.getElementById("Rated");
    const priceInput = document.getElementById("Price");
    const stars = fields.querySelectorAll(".cine-star-button");

    const fileInput = document.getElementById("PictureUpload");
    const fileName = document.getElementById("movieFileName");
    const fileError = document.getElementById("movieFileError");

    function parseNumber(value) {

        const text = String(value).trim();

        if (!/^\d+(?:[.,]\d+)?$/.test(text)) {
            return NaN;
        }

        return Number(text.replace(",", "."));
    }

    function normalizeNumber(input) {

        const value = input.value.trim();

        if (Number.isFinite(parseNumber(value))) {
            input.value = value.replace(/[.,]/g, separator);
        }
    }

    function updateStars() {

        let rating = parseNumber(ratingInput.value);

        if (!Number.isFinite(rating)) {
            rating = 0;
        }

        stars.forEach(function (button) {

            const star = Number(button.dataset.star);

            const fill = Math.max(
                0,
                Math.min(1, rating - star + 1)
            ) * 100;

            button.style.setProperty("--star-fill", fill + "%");

        });
    }

    stars.forEach(function (button) {

        button.addEventListener("click", function (event) {

            const star = Number(button.dataset.star);
            const rect = button.getBoundingClientRect();

            let rating = star;

            // Nửa trái của ngôi sao tương ứng nửa điểm
            if (event.detail !== 0 &&
                event.clientX - rect.left < rect.width / 2) {

                rating = Math.max(1, star - 0.5);
            }

            ratingInput.value =
                String(rating).replace(".", separator);

            updateStars();

            if (window.jQuery && jQuery.validator) {
                jQuery(ratingInput).valid();
            }

        });

    });

    ratingInput.addEventListener("input", updateStars);

    ratingInput.addEventListener("blur", function () {
        normalizeNumber(ratingInput);
        updateStars();
    });

    priceInput.addEventListener("blur", function () {
        normalizeNumber(priceInput);
    });

    // Không hiển thị số 0 mặc định khi thêm phim mới
    if (fields.dataset.edit === "false") {

        if (parseNumber(ratingInput.value) === 0 &&
            !ratingInput.classList.contains("input-validation-error")) {

            ratingInput.value = "";
        }

        if (parseNumber(priceInput.value) === 0 &&
            !priceInput.classList.contains("input-validation-error")) {

            priceInput.value = "";
        }
    }

    // Việt hóa và kiểm tra dữ liệu số trên biểu mẫu
    if (window.jQuery && jQuery.validator) {

        jQuery(function () {

            jQuery(form).validate();

            jQuery.validator.addMethod(
                "cineMovieNumber",
                function (value, element, limits) {

                    if (this.optional(element)) {
                        return true;
                    }

                    const number = parseNumber(value);

                    return Number.isFinite(number) &&
                        number >= limits[0] &&
                        number <= limits[1];
                }
            );

            jQuery(ratingInput).rules("remove", "number range");

            jQuery(ratingInput).rules("add", {
                required: true,
                cineMovieNumber: [1, 5],
                messages: {
                    required: "Vui lòng chọn mức đánh giá phim.",
                    cineMovieNumber: "Đánh giá phim phải từ 1 đến 5 sao."
                }
            });

            jQuery(priceInput).rules("remove", "number range");

            jQuery(priceInput).rules("add", {
                required: true,
                cineMovieNumber: [5000, Number.MAX_VALUE],
                messages: {
                    required: "Vui lòng nhập giá bán.",
                    cineMovieNumber: "Giá bán phải từ 5.000 VNĐ trở lên."
                }
            });

        });
    }

    function validatePoster() {

        const file = fileInput.files[0];
        const check = document.getElementById("movieFileCheck");

        fileError.textContent = "";
        fileName.classList.remove("text-success");
        check.hidden = true;

        if (!file) {

            const hasSavedPoster =
                fileName.dataset.saved === "true";

            fileName.textContent = hasSavedPoster
                ? "Đã lưu poster"
                : "Chưa chọn ảnh";

            check.hidden = !hasSavedPoster;

            return true;
        }

        fileName.textContent = file.name;

        const allowed = /\.(jpg|jpeg|png|gif|webp)$/i;

        if (!allowed.test(file.name) || file.size === 0) {

            fileError.textContent =
                "Vui lòng chọn ảnh JPG, JPEG, PNG, GIF hoặc WEBP hợp lệ.";

            return false;
        }

        check.hidden = false;

        return true;
    }

    fileInput.addEventListener("change", validatePoster);

    form.addEventListener("submit", function (event) {

        normalizeNumber(ratingInput);
        normalizeNumber(priceInput);

        if (!validatePoster()) {
            event.preventDefault();
        }

    }, true);

    updateStars();
    validatePoster();

});
/* =========================================
   CINEVERSE - THEM NHANH THE LOAI
   ========================================= */

document.addEventListener("DOMContentLoaded", function () {

    const modal = document.getElementById("quickGenreModal");
    const input = document.getElementById("quickGenreName");
    const saveButton = document.getElementById("quickGenreSave");
    const message = document.getElementById("quickGenreMessage");
    const genreSelect = document.getElementById("Genre");

    if (!modal || !input || !saveButton ||
        !message || !genreSelect) {
        return;
    }

    const form = genreSelect.closest("form");

    let isSaving = false;

    function showError(text) {

        message.textContent = text;

        message.classList.remove("text-success");
        message.classList.add("text-danger");
    }

    function clearMessage() {

        message.textContent = "";

        message.classList.remove(
            "text-success",
            "text-danger"
        );
    }

    modal.addEventListener("shown.bs.modal", function () {

        input.value = "";

        clearMessage();

        input.focus();
    });

    modal.addEventListener("hide.bs.modal", function (event) {

        if (isSaving) {
            event.preventDefault();
        }
    });

    input.addEventListener("input", clearMessage);

    async function addGenre() {

        if (isSaving) return;

        const name = input.value.trim();

        clearMessage();

        if (!name) {

            showError("Vui lòng nhập tên thể loại.");

            input.focus();

            return;
        }

        const token = form.querySelector(
            'input[name="__RequestVerificationToken"]'
        );

        if (!token) {

            showError(
                "Không thể xác thực yêu cầu. Vui lòng tải lại trang."
            );

            return;
        }

        isSaving = true;

        saveButton.disabled = true;
        saveButton.textContent = "Đang lưu...";

        try {

            const response = await fetch(modal.dataset.url, {

                method: "POST",

                headers: {
                    "Content-Type":
                        "application/x-www-form-urlencoded"
                },

                body: new URLSearchParams({

                    name: name,

                    __RequestVerificationToken: token.value

                })

            });

            const data = await response.json();

            if (!response.ok) {

                showError(
                    data.message || "Không thể thêm thể loại."
                );

                return;
            }

            const option = new Option(
                data.name,
                data.id,
                true,
                true
            );

            genreSelect.add(option);

            genreSelect.value = String(data.id);

            genreSelect.dispatchEvent(
                new Event("change", { bubbles: true })
            );

            if (window.jQuery && jQuery.validator) {
                jQuery(genreSelect).valid();
            }

            isSaving = false;

            bootstrap.Modal.getOrCreateInstance(modal).hide();

        } catch (error) {

            showError(
                "Không thể kết nối hoặc xác nhận kết quả. Vui lòng kiểm tra danh sách thể loại trước khi thử lại."
            );

        } finally {

            isSaving = false;

            saveButton.disabled = false;
            saveButton.textContent = "Thêm thể loại";

        }
    }

    saveButton.addEventListener("click", addGenre);

    input.addEventListener("keydown", function (event) {

        if (event.key === "Enter") {

            event.preventDefault();

            addGenre();
        }

    });

});