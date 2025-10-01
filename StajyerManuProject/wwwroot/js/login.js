document.addEventListener("DOMContentLoaded", function () {
    const togglePasswordButton = document.querySelector(".toggle-password");
    const passwordInput = document.getElementById("password");
    const showText = document.querySelector(".show-text");
    const hideText = document.querySelector(".hide-text");

    togglePasswordButton.addEventListener("click", function () {
        if (passwordInput.type === "password") {
            passwordInput.type = "text";
            showText.style.display = "none";
            hideText.style.display = "inline";
        } else {
            passwordInput.type = "password";
            showText.style.display = "inline";
            hideText.style.display = "none";
        }
    });
});
