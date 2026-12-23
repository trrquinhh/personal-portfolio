document.addEventListener("DOMContentLoaded", function () {

    const forms = document.querySelectorAll(".cine-cart-qty");

    if (!forms.length) return;

    const status = document.getElementById("cartUpdateStatus");

    const total = document.querySelector(
        ".cine-cart-total-value"
    );

    const headerSummary = document.querySelector(
        ".cinema-cart-summary .cinema-cart-info span"
    );

    let queue = Promise.resolve();
    let waiting = 0;

    forms.forEach(function (form) {

        const input = form.querySelector(
            ".cine-cart-qty-input"
        );

        const minus = form.querySelector(
            '[data-delta="-1"]'
        );

        const plus = form.querySelector(
            '[data-delta="1"]'
        );

        const lineTotal = form.closest("tr")
            .querySelector(".cine-cart-line-total");

        let confirmed = Number(input.value);
        let target = confirmed;
        let version = 0;

        function readQuantity() {

            const value = Number(input.value);

            if (input.value.trim() === "" ||
                !Number.isInteger(value)) {
                return target;
            }

            return Math.max(1, Math.min(99, value));
        }

        function syncButtons() {

            const quantity = readQuantity();

            minus.disabled = quantity <= 1;
            plus.disabled = quantity >= 99;
        }

        function updateQuantity(value) {

            const quantity = Math.max(
                1,
                Math.min(99, value)
            );

            input.value = quantity;

            syncButtons();

            if (quantity === target) return;

            target = quantity;

            const requestVersion = ++version;

            const data = new FormData(form);

            data.set("quantity", String(quantity));

            waiting++;

            status.classList.remove("text-danger");

            queue = queue.then(async function () {

                let failed = false;

                try {

                    const response = await fetch(form.action, {
                        method: "POST",
                        body: data,
                        headers: {
                            "X-Requested-With": "XMLHttpRequest"
                        }
                    });

                    const result = await response.json();

                    if (!response.ok) {
                        throw new Error(
                            result.message ||
                            "Không thể cập nhật giỏ hàng."
                        );
                    }

                    confirmed = result.quantity;

                    if (lineTotal) {
                        lineTotal.textContent = result.lineTotal;
                    }

                    if (total) {
                        total.textContent = result.total;
                    }

                    if (headerSummary) {
                        headerSummary.textContent =
                            `${result.totalQuantity} sản phẩm, ${result.total}`;
                    }

                } catch (error) {

                    failed = true;

                    if (requestVersion === version) {

                        target = confirmed;

                        if (input.value === String(quantity)) {
                            input.value = confirmed;
                        }

                        syncButtons();
                    }

                    status.classList.add("text-danger");

                    status.textContent =
                        "Không thể cập nhật giỏ hàng. " +
                        "Vui lòng tải lại trang và thử lại.";

                } finally {

                    waiting--;

                    if (waiting === 0 && !failed &&
                        !status.classList.contains("text-danger")) {
                        status.textContent = "";
                    }
                }
            });
        }

        minus.addEventListener("click", function () {
            updateQuantity(readQuantity() - 1);
        });

        plus.addEventListener("click", function () {
            updateQuantity(readQuantity() + 1);
        });

        input.addEventListener("input", syncButtons);

        input.addEventListener("change", function () {
            updateQuantity(readQuantity());
        });

        input.addEventListener("keydown", function (event) {

            if (event.key === "Enter") {

                event.preventDefault();

                updateQuantity(readQuantity());
            }
        });

        form.addEventListener("submit", function (event) {

            event.preventDefault();

            updateQuantity(readQuantity());
        });

        syncButtons();
    });

    document.addEventListener("click", function (event) {

        const link = event.target.closest(
            ".cine-cart-actions a, " +
            ".cine-cart-remove, " +
            ".cinema-cart-summary a"
        );

        if (link && waiting > 0) {

            event.preventDefault();

            status.textContent =
                "Vui lòng chờ giỏ hàng cập nhật xong.";
        }
    });
});