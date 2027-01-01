// Klasse für allgemein eingesetzte Variablen/Methoden
import { editHeader } from "./header.js";

const hostAdress = `${window.location.hostname}:5139`;

const getCookie = (name) => {
    const cookieString = document.cookie;
    const cookies = cookieString.split(';');
    for (let i = 0; i < cookies.length; i++) {
        const cookie = cookies[i].trim();
        if (cookie.startsWith(name + '=')) {
            return cookie.substring(name.length + 1);
        }
    }
    return null;
}

const getUser = async () => {
    let userCookie = getCookie("user_info");
    const roles = ["unknown", "student", "teacher", "admin"];

    if (userCookie == null) {
        const response = await fetchWrapper("api/fetchUser", {
            credentials: "include"
        });

        if (!response.ok) {
            if (window.location.pathname !== "/login.html")
                window.location.replace("login.html");
            return null;
        }

        userCookie = getCookie("user_info");
    }

    try {
        const json = JSON.parse(decodeURIComponent(userCookie));
        const user = {};

        for (let key in json) {
            user[key.toLowerCase()] = json[key];
        }

        user.role = roles[user.role];

        return user;
    } catch {
        return null;
    }

    // return {
    //     name: "mmusterman",
    //     abbreviation: "he",
    //     role: "student",
    //     class: "bfs2025fi"
    // }
}
const dateOptions = {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
};


function getSystemClockText() {
    return getSystemClock().toLocaleDateString("de-DE", dateOptions);
}

function renderDashboardInfos(user, targetElement = null) {
    document.getElementById("dashboard-info-layout")?.remove();

    if (!user) return;

    const target = targetElement ?? document.querySelector(".page-layout");
    const header = document.getElementById("header");
    if (!target && !header) return;

    const infoLayout = document.createElement("section");
    const userInfo = document.createElement("div");
    const userElement = document.createElement("span");
    const dateElement = document.createElement("span");

    infoLayout.id = "dashboard-info-layout";
    infoLayout.className = "dashboard-overview";
    userInfo.className = "dashboard-user-info";
    userElement.className = "dashboard-info-text";
    dateElement.className = "dashboard-info-date";

    userElement.textContent = `Angemeldet: ${user.name ?? "Unbekannt"}`;
    dateElement.textContent = `Heute: ${getSystemClockText()}`;

    userInfo.appendChild(userElement);

    if (user.role === "student" && user.classname) {
        const classElement = document.createElement("span");
        classElement.className = "dashboard-info-text";
        classElement.textContent = `Klasse: ${user.classname}`;
        userInfo.appendChild(classElement);
    }

    infoLayout.appendChild(userInfo);
    infoLayout.appendChild(dateElement);

    if (target) {
        target.prepend(infoLayout);
    } else {
        header.insertAdjacentElement("afterend", infoLayout);
    }
}

function createLessonElement(entry, isTeacher) {
    const lesson = document.createElement("div");
    lesson.className = "lesson";

    addSpanToObject(lesson, "subject", entry.subject);
    addSpanToObject(lesson, "room", entry.room);

    if (isTeacher) {
        addSpanToObject(lesson, "class-name", entry.className);
    }
    else
    {
        addSpanToObject(lesson, "teacher", entry.teacher);
    }

    return lesson;
}

function addSpanToObject(object, className, text) {
    if (text === null || text === undefined) return;

    const span = document.createElement("span");
    span.className = className;
    span.textContent = text;
    object.appendChild(span);
}

function fillExamList(data, examList = document.getElementById("exam-list")) {
    if (!examList) return;

    examList.innerHTML = "";

    data.forEach((exam) => {
        const element = document.createElement("li");
        const button = document.createElement("button");
        const date = new Date(exam.date);

        button.textContent = `${exam.subject} ${exam.type} - ${date.toLocaleDateString("de-DE", dateOptions)}`;
        element.appendChild(button);
        examList.appendChild(element);
    });
}

function fillAppointmentList(data, appointmentList = document.getElementById("appointment-list")) {
    if (!appointmentList) return;

    appointmentList.innerHTML = "";

    data.forEach((appointment, index) => {
        const element = document.createElement("li");
        const button = document.createElement("button");
        const detailElement = document.createElement("div");
        const date = new Date(appointment.date);

        element.id = `appointment-${index}`;

        if (appointment.everyone)
            element.classList.add("everyone");

        button.textContent = `${appointment.name} - ${date.toLocaleDateString("de-DE", dateOptions)}`;
        detailElement.id = `appointment-detail-${index}`;
        detailElement.textContent = `${appointment.description ?? ""} Von: ${appointment.from} Bis: ${appointment.to}`;
        detailElement.style.display = "none";

        button.onclick = () => toggleAppointmentDetail(index);

        element.appendChild(button);
        element.appendChild(detailElement);
        appointmentList.appendChild(element);
    });
}

function toggleAppointmentDetail(index) {
    const detailElement = document.getElementById(`appointment-detail-${index}`);
    if (!detailElement) return;

    const isAlreadyVisible = detailElement.style.display === "block";

    document
        .querySelectorAll("#appointment-list li div")
        .forEach((detail) => detail.style.display = "none");

    if (!isAlreadyVisible) detailElement.style.display = "block";
}

function getSystemClock() {
    return new Date();
    // return new Date(2024, 7, 1); // Beachten! Monat beginnt in JS mit 0!!
}

// Lädt den Header ins Layout
const loadHeader = async () => {
    try {
        const response = await fetch("components/component-header.html");
        const data = await response.text();
        document.getElementById("header").innerHTML = data;
        editHeader(await getUser());
    } catch (e) {
        console.error("Fehler beim Laden des Headers:", e);
    } finally {
        document.body.style.visibility = "visible";
        document.body.style.opacity = "1";
    }
};

const loadExamLayout = async () => {
    try {
        const response = await fetch("components/component-pruefungliste.html");
        const data = await response.text();
        document.getElementById("exam-layout").innerHTML = data;
    } catch (e) {
        console.error("Fehler beim Laden der Prüfungsliste:", e);
    } finally {
        document.body.style.visibility = "visible";
        document.body.style.opacity = "1";
    }
};

const loadAppointmentsLayout = async () => {
    try {
        const response = await fetch("components/component-terminliste.html");
        const data = await response.text();
        document.getElementById("appointment-layout").innerHTML = data;
    } catch (e) {
        console.error("Fehler beim Laden der Terminliste:", e);
    } finally {
        document.body.style.visibility = "visible";
        document.body.style.opacity = "1";
    }
};

const loadTimetableLayout = async () => {
    try {
        const response = await fetch("components/component-stundenplan.html");
        const data = await response.text();
        document.getElementById("timetable-layout").innerHTML = data;
    } catch (e) {
        console.error("Fehler beim Laden des Stundenplans:", e);
    } finally {
        document.body.style.visibility = "visible";
        document.body.style.opacity = "1";
    }
}

// Führt einen API-Aufruf der übergebenen URL durch und gibt die Response zurück
const fetchWrapper = async (url, options) => {
    try {
        const response = await fetch(`http://${hostAdress}/${url}`, options);
        return response;
    } catch (e) {
        if (!document.getElementById('error-container')) {
            showErrorCard(500);
        }
        throw e;
    }
};

// Führt einen API-Aufruf der übergebenen URL durch und gibt das Ergebnis zurück
const fetchJSON = async (url, options = {}, showError = true) => {
    try {
        const response = await fetch(`http://${hostAdress}/${url}`, {
            ...options,
            credentials: "include",
        });

        if (!response.ok) {
            if (showError) {
                showErrorCard(response.status);
            }

            throw new Error(`API Fehler: ${response.status}`);
        }

        return await response.json();
    } catch (e) {
        if (!document.getElementById('error-container')) {
            showErrorCard(500);
        }
        throw e;
    }
};

// Blendet Seiteninhalte aus und lädt die ErrorCard ins Layout
async function showErrorCard(statusCode) {
    const layouts = document.querySelectorAll('#dashboard-info-layout, #class-layout, .table-wrapper, .page-layout, .login-layout, .dashboard-layout');
    layouts.forEach(el => el.style.display = 'none')

    let errorText = "";
    switch (Number(statusCode)) {
        case 500: errorText = "500 - Server ist nicht verfügbar"; break;
        case 400: errorText = "400 - Die übergebenen Parameter sind ungültig"; break;
        case 401: errorText = "401 - Du bist nicht berechtigt, diese Seite anzuzeigen"; break;
        case 404: errorText = "404 - Inhalt nicht gefunden"; break;
        default: errorText = `${statusCode || 404} - Unbekannter Fehler`; break;
    }

    const errorContainer = document.createElement("div");
    errorContainer.id = "error-container";
    document.body.appendChild(errorContainer);


    try {
        const response = await fetch("components/component-error.html");
        const data = await response.text();
        document.getElementById("error-container").innerHTML = data;
        document.getElementById("message").innerText = errorText;
    } catch (e) {
        console.error("Fehler beim Laden der ErrorCard:", e);
    }
}

export { getSystemClock, renderDashboardInfos, createLessonElement, showErrorCard, loadHeader, loadExamLayout, loadAppointmentsLayout, fillExamList, fillAppointmentList, loadTimetableLayout, fetchJSON, dateOptions, hostAdress, getUser, fetchWrapper };
