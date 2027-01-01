import { fetchWrapper } from "./utils.js";

// Klasse zum dynamischen Anzeigen der Headerpunkte anhand der Userrolle
const editHeader = (user) => {
    if (user.role === "student") {
        document.querySelector('[href="notenmanager.html"]').hidden = false;
    } else if (user.role === "teacher") {
        document.querySelector('[href="lehrer_management.html"]').hidden = false;
    } else if (user.role === "admin") {
        if ( window.location.pathname === "/index.html")
            window.location.replace("stundenplan.html");

        document.querySelector('[href="admin_management.html"]').hidden = false;
    } else if (user.role === "unknown" && window.location.pathname !== "/stundenplan.html") {
        window.location.replace("stundenplan.html");
    }


    if (user) {
        document.querySelector('.signout-button').hidden = false;
        document.querySelector('.signout-button').onclick = async () => {
            await fetchWrapper("api/signOut", {
                credentials: "include"
            });

            window.location.replace("login.html");
        };
    }
}

export { editHeader }