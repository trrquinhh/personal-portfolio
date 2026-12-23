/* =========================================
   CINEVERSE - ACCOUNT UI
   ========================================= */

document.addEventListener("DOMContentLoaded", function () {

    const body = document.body;

    if (!body.classList.contains("cine-identity")) {
        return;
    }

    const main = document.querySelector("main");
    const page = body.dataset.cinePage || "";

    if (!main) return;

    /* 1. Bieu tuong hien/an mat khau */

    const eyeOpen = `
        <svg xmlns="http://www.w3.org/2000/svg"
             viewBox="0 0 24 24"
             fill="none"
             stroke="currentColor"
             stroke-width="1.8"
             stroke-linecap="round"
             stroke-linejoin="round"
             aria-hidden="true">
            <path d="M2 12s3.5-7 10-7 10 7 10 7
                     -3.5 7-10 7-10-7-10-7Z"/>
            <circle cx="12" cy="12" r="3"/>
        </svg>`;

    const eyeClosed = `
        <svg xmlns="http://www.w3.org/2000/svg"
             viewBox="0 0 24 24"
             fill="none"
             stroke="currentColor"
             stroke-width="1.8"
             stroke-linecap="round"
             stroke-linejoin="round"
             aria-hidden="true">
            <path d="M2 2l20 20"/>
            <path d="M6.5 6.5C3.5 8.5 2 12 2 12
                     s3.5 7 10 7c2 0 3.7-.6 5.1-1.4"/>
            <path d="M10 5.2c.7-.1 1.3-.2 2-.2
                     6.5 0 10 7 10 7
                     s-.7 1.4-2.1 2.9"/>
        </svg>`;

    /* 2. Them nut mat vao cac o mat khau */

    main.querySelectorAll('input[type="password"]')
        .forEach(function (input) {

            let wrapper = input.closest(".form-floating");

            if (!wrapper) {

                wrapper = document.createElement("div");

                input.before(wrapper);

                wrapper.appendChild(input);
            }

            if (wrapper.querySelector(
                ".cine-password-toggle, " +
                ".password-toggle, " +
                "[data-password-toggle]"
            )) {
                return;
            }

            wrapper.classList.add("cine-password-field");

            input.classList.add("cine-password-input");

            const button = document.createElement("button");

            button.type = "button";
            button.className = "cine-password-toggle";
            button.innerHTML = eyeOpen;

            button.setAttribute(
                "aria-label",
                "Hiện mật khẩu"
            );

            button.setAttribute(
                "aria-pressed",
                "false"
            );

            if (input.id) {
                button.setAttribute(
                    "aria-controls",
                    input.id
                );
            }

            button.addEventListener("click", function () {

                const show = input.type === "password";

                input.type = show ? "text" : "password";

                button.innerHTML =
                    show ? eyeClosed : eyeOpen;

                button.setAttribute(
                    "aria-label",
                    show ? "Ẩn mật khẩu" : "Hiện mật khẩu"
                );

                button.setAttribute(
                    "aria-pressed",
                    String(show)
                );
            });

            wrapper.appendChild(button);
        });

    /* 3. Cac trang tao mat khau moi */

    const passwordPages = [
        "/Account/Register",
        "/Account/ResetPassword",
        "/Account/Manage/ChangePassword",
        "/Account/Manage/SetPassword"
    ];

    if (!passwordPages.includes(page)) {
        return;
    }

    const password = main.querySelector(
        'input[name="Input.NewPassword"], ' +
        'input[name="Input.Password"]'
    );

    if (!password) return;

    const confirmation = main.querySelector(
        'input[name="Input.ConfirmPassword"]'
    );

    const options = body.dataset;

    /* 4. Doc dieu kien tu Identity */

    const minLength = Math.max(
        Number(options.passwordLength) || 1,
        Number(password.dataset.valLengthMin) || 0
    );

    const maxLength =
        Number(password.dataset.valLengthMax) || 0;

    const uniqueChars =
        Number(options.passwordUnique) || 1;

    const rules = [];

    rules.push({
        text: `Có ít nhất ${minLength} ký tự.`,
        check: value => value.length >= minLength
    });

    if (maxLength > 0) {
        rules.push({
            text: `Không vượt quá ${maxLength} ký tự.`,
            check: value => value.length <= maxLength
        });
    }

    if (options.passwordUppercase === "true") {
        rules.push({
            text: "Có ít nhất một chữ hoa (A–Z).",
            check: value => /[A-Z]/.test(value)
        });
    }

    if (options.passwordLowercase === "true") {
        rules.push({
            text: "Có ít nhất một chữ thường (a–z).",
            check: value => /[a-z]/.test(value)
        });
    }

    if (options.passwordDigit === "true") {
        rules.push({
            text: "Có ít nhất một chữ số (0–9).",
            check: value => /[0-9]/.test(value)
        });
    }

    if (options.passwordSpecial === "true") {
        rules.push({
            text: "Có ít nhất một ký tự đặc biệt.",
            check: value => /[^a-zA-Z0-9]/.test(value)
        });
    }

    if (uniqueChars > 1) {
        rules.push({
            text: `Có ít nhất ${uniqueChars} ký tự khác nhau.`,
            check: value =>
                new Set(value.split("")).size >= uniqueChars
        });
    }

    /* 5. Tao khung yeu cau mat khau */

    const ruleBox = document.createElement("div");

    ruleBox.className = "cine-password-rules";

    const title = document.createElement("div");

    title.className = "cine-password-rules-title";

    title.textContent = "Yêu cầu mật khẩu";

    ruleBox.appendChild(title);

    rules.forEach(function (rule) {

        const row = document.createElement("div");

        row.className = "cine-password-rule";

        const icon = document.createElement("span");

        icon.className = "cine-password-rule-icon";

        icon.textContent = "○";

        const text = document.createElement("span");

        text.textContent = rule.text;

        row.append(icon, text);

        ruleBox.appendChild(row);

        rule.element = row;
        rule.icon = icon;
    });

    const passwordWrapper =
        password.closest(".form-floating") ||
        password.closest(".cine-password-field") ||
        password;

    passwordWrapper.after(ruleBox);

    /* 6. Hien dau tick khi dat yeu cau */

    function checkPassword() {

        const value = password.value;

        rules.forEach(function (rule) {

            const passed =
                value.length > 0 &&
                rule.check(value);

            rule.element.classList.toggle(
                "passed",
                passed
            );

            rule.icon.textContent =
                passed ? "✓" : "○";
        });
    }

    /* 7. Kiem tra mat khau xac nhan */

    if (confirmation) {

        const match = document.createElement("span");

        match.className = "cine-password-match";

        match.setAttribute("aria-live", "polite");

        const confirmWrapper =
            confirmation.closest(".form-floating") ||
            confirmation.closest(".cine-password-field") ||
            confirmation;

        confirmWrapper.after(match);

        function checkConfirmation() {

            const same =
                confirmation.value.length > 0 &&
                password.value === confirmation.value;

            match.textContent = same
                ? "✓ Mật khẩu trùng khớp."
                : "";

            match.classList.toggle("passed", same);

            /*
             * Su dung validation co san cua ASP.NET Core
             * de hien thi duy nhat mot thong bao loi.
             */

            const form = confirmation.closest("form");

            if (form && window.jQuery) {

                const validator =
                    window.jQuery(form).data("validator");

                if (validator) {
                    validator.element(confirmation);
                }
            }
        }

        confirmation.addEventListener(
            "input",
            checkConfirmation
        );

        password.addEventListener("input", function () {

            if (confirmation.value.length > 0) {
                checkConfirmation();
            }
        });
    }
    password.addEventListener(
        "input",
        checkPassword
    );

    checkPassword();

});