import { auth } from "./api-utils.js";
import { getUser } from "./utils.js";

document.addEventListener("DOMContentLoaded", async (event) => {
    const user = await getUser();
    if (user !== null)
        window.location.replace("stundenplan.html");


    const username = document.getElementById("username");
    const password = document.getElementById("password");
    const loginAlert = document.getElementById("loginAlert");
    const form = document.getElementById("loginForm");

    form.addEventListener("submit", async (event) => {
        event.preventDefault();

        try {
            const result = await auth(username.value, password.value);

            if (!result) {
                loginAlert.innerText = "Ungültige Anmeldedaten";
                loginAlert.classList.add("alert-error");
                loginAlert.style.display = "block";
            } else {
                window.location.replace("../stundenplan.html")
            }

        } catch (error) {
            if (error.status === 401) {
                document.getElementById("login-error").textContent =
                    "Benutzername oder Passwort ist falsch.";
                return;
            }
        }
    });

    const togglePassword = document.getElementById("togglePassword");

    togglePassword.addEventListener("mousedown", (event) => {
        event.preventDefault();
});

    togglePassword.addEventListener("click", () => {
    const passwordIsHidden = password.type === "password";

    password.type = passwordIsHidden ? "text" : "password";
    togglePassword.textContent = passwordIsHidden ? "⌣" : "👁";
    togglePassword.setAttribute(
        "aria-label",
        passwordIsHidden ? "Passwort verbergen" : "Passwort anzeigen"
    );

    password.focus();
});

    form.addEventListener("change", () => { loginAlert.style.display = "none" });
});