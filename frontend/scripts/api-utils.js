// Klasse für alle API-Aufrufe

import { fetchJSON, fetchWrapper } from "./utils.js";

async function loadHours() {
    return await fetchJSON(`api/getHours`);
}

async function loadRoomnumbers() {
    return await fetchJSON(`api/getRoomnumbers`);
}

//#region Student
async function loadClasses() {
    return await fetchJSON(`api/getClasses`);
}

async function loadLessonsPerWeek(className, calendarWeek, year) {
    return await fetchJSON(
        `api/getLessonsPerWeek?className=${className}&calendarWeek=${calendarWeek}&year=${year}`);
}

async function loadLessonsPerDay(className, calendarWeek, year, day) {
    return await fetchJSON(
        `api/getLessonsPerDay?className=${className}&calendarWeek=${calendarWeek}&year=${year}&day=${day}`);
}

async function loadReplacementsPerWeek(className, calendarWeek, year) {
    return await fetchJSON(
        `api/getReplacementsPerWeek?className=${className}&calendarWeek=${calendarWeek}&year=${year}`);
}

async function loadExams(className, date, limit) {
    return await fetchJSON(
        `api/getExams?className=${className}&date=${date}&limit=${limit}`);
}

async function loadAppointments(className, date, limit) {
    return await fetchJSON(
        `api/getAppointments?className=${className}&date=${date}&limit=${limit}`);
}

async function loadStudentClasses(studentLogin) {
    return await fetchJSON(
        `api/getStudentClasses?studentLogin=${studentLogin}`
    );
}

async function loadSubjectsPerClassAbbreviation(className, classAbbreviation) {
    return await fetchJSON(
        `api/getSubjectsPerClassAbbreviation?className=${className}&classAbbreviation=${classAbbreviation}`,
    )
}

async function loadSubjects() {
    return await fetchJSON(`api/getSubjects`);
}

async function loadGrades(studentLogin, className, classAbbreviation) {
    return await fetchJSON(
        `api/getGrades?studentLogin=${studentLogin}&className=${className}&classAbbreviation=${classAbbreviation}`,
    )
}
//#endregion

//#region Teacher

// Eventuell Anzeige verbessern -> Lehrern anzeigen, welche Stunden für sie vertreten werden oder ganz aus dem Stundenplan streichen

async function loadTeacherClasses(teacherAbbreviation) {
    return await fetchJSON(`api/getTeacherClasses?teacherAbbreviation=${teacherAbbreviation}`);
}

async function loadTeacherReplacementsPerClassPerWeek(teacherAbbreviation, className, calendarWeek, year) {
    return await fetchJSON(
        `api/getTeacherReplacementsPerClassPerWeek?teacherAbbreviation=${teacherAbbreviation}&className=${className}&calendarWeek=${calendarWeek}&year=${year}`,
    )
}

async function loadTeacherReplacementsPerClassPerDay(teacherAbbreviation, className, calendarWeek, year, day) {
    return await fetchJSON(
        `api/getTeacherReplacementsPerClassPerDay?teacherAbbreviation=${teacherAbbreviation}&className=${className}&calendarWeek=${calendarWeek}&year=${year}&day=${day}`,
    )
}

async function loadTeacherReplacementsPerWeek(teacherAbbreviation, calendarWeek, year) {
    return await fetchJSON(
        `api/getTeacherReplacementsPerWeek?teacherAbbreviation=${teacherAbbreviation}&calendarWeek=${calendarWeek}&year=${year}`,
    )
}

async function loadTeacherReplacementsPerDay(teacherAbbreviation, day, year) {
    return await fetchJSON(
        `api/getTeacherReplacementsPerDay?teacherAbbreviation=${teacherAbbreviation}&day=${day}&year=${year}`,
    )
}

async function loadTeacherLessonsPerClassPerDay(teacherAbbreviation, className, calendarWeek, year, day) {
    return await fetchJSON(
        `api/getTeacherLessonsPerClassPerDay?teacherAbbreviation=${teacherAbbreviation}&className=${className}&calendarWeek=${calendarWeek}&year=${year}&day=${day}`,
    )
}

async function loadTeacherLessonsPerClassPerWeek(teacherAbbreviation, className, calendarWeek, year) {
    return await fetchJSON(
        `api/getTeacherLessonsPerClassPerWeek?teacherAbbreviation=${teacherAbbreviation}&className=${className}&calendarWeek=${calendarWeek}&year=${year}`,
    )
}

async function loadTeacherLessonsPerDay(teacherAbbreviation, calendarWeek, year, day) {
    return await fetchJSON(
        `api/getTeacherLessonsPerDay?teacherAbbreviation=${teacherAbbreviation}&calendarWeek=${calendarWeek}&year=${year}&day=${day}`,
    )
}

async function loadTeacherLessonsPerWeek(teacherAbbreviation, calendarWeek, year) {
    return await fetchJSON(
        `api/getTeacherLessonsPerWeek?teacherAbbreviation=${teacherAbbreviation}&calendarWeek=${calendarWeek}&year=${year}`,
    )
}

async function loadTeacherExams(teacherAbbreviation, className, date, limit) {
    let url = `api/getTeacherExams?teacherAbbreviation=${teacherAbbreviation}&date=${date}&limit=${limit}`;
    if (className !== "Allgemein") url += `&className=${className}`;
    return await fetchJSON(url);
}

async function loadTeacherAppointments(teacherAbbreviation, className, date, limit) {
    let url = `api/getTeacherAppointments?teacherAbbreviation=${teacherAbbreviation}&date=${date}&limit=${limit}`;
    if (className !== "Allgemein") url += `&className=${className}`;
    return await fetchJSON(url);
}

async function loadTeacherExamEntries(teacherAbbreviation, dateFrom, dateTo, className, subjectAbbreviation, limit) {
    let url = `api/getTeacherExamEntries?teacherAbbreviation=${teacherAbbreviation}`;
    if (dateFrom !== undefined) url += `&dateFrom=${dateFrom}`;
    if (dateTo !== undefined) url += `&dateTo=${dateTo}`;
    if (className !== "Allgemein") url += `&className=${className}`;
    if (subjectAbbreviation !== undefined) url += `&subjectAbbreviation=${subjectAbbreviation}`;
    if (limit !== undefined) url += `&limit=${limit}`;
    return await fetchJSON(url);
}

async function loadTeacherTestClasses(teacherAbbreviation, dateFrom) {
    let url = `api/getTeacherTestClasses?teacherAbbreviation=${teacherAbbreviation}`;
    if (dateFrom !== undefined) url += `&dateFrom=${dateFrom}`;
    return await fetchJSON(url);
}

async function loadStudentsPerClass(className) {
    return await fetchJSON(`api/getStudentsPerClass?className=${className}`);
}

async function loadGradesPerExamPerClass(examId, className) {
    return await fetchJSON(`api/getGradesPerExamPerClass?examId=${examId}&className=${className}`);
}

async function loadSemesters() {
    return await fetchJSON(`api/getSemesters`);
}

async function loadSchoolyearDetails(schoolyear) {
    return await fetchJSON(`api/getSchoolyearDetails?schoolyear=${schoolyear}`);
}

async function changeTeacherExamEntry(examId, date, from, to, roomNumber) {
    const response = await fetchWrapper(`api/changeTeacherExamEntry`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            "ExamId": examId,
            "Date": date === "" ? null : date,
            "From": from === "" ? null : from,
            "To": to === "" ? null : to,
            "RoomNumber": roomNumber === "" ? null : parseInt(roomNumber)
        }),
        credentials: "include"
    });

    const alertBox = document.getElementById("changeExamAlert");

    if (!response.ok) {
        alertBox.innerText = (await response.text()).replace(/^"|"$/g, ''); // Entfernt die Anführungszeichen
        alertBox.classList.remove("alert-success");
        alertBox.classList.add("alert-error");
    }
    else {
        alertBox.innerText = "Erfolgreich gespeichert!";
        alertBox.classList.remove("alert-error");
        alertBox.classList.add("alert-success");
    }

    // erst so spät, damit es durch das await response.text() nicht flackert
    alertBox.style.visibility = "visible";
}

async function changeGradePerStudent(examId, studentId, grade, semester) {
    const response = await fetchWrapper(`api/changeGradePerStudent`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            "ExamId": examId,
            "StudentId": studentId,
            "Grade": grade,
            "Semester": semester === "" ? null : semester
        }),
        credentials: "include"
    });

    const alertBox = document.getElementById("changeGradeAlert");

    if (!response.ok) {
        alertBox.innerText = (await response.text()).replace(/^"|"$/g, '');  // Entfernt die Anführungszeichen
        alertBox.classList.remove("alert-success");
        alertBox.classList.add("alert-error");
    }
    else {
        alertBox.innerText = "Erfolgreich gespeichert!";
        alertBox.classList.remove("alert-error");
        alertBox.classList.add("alert-success");
    }

    // erst so spät, damit es durch das await response.text() nicht flackert
    alertBox.style.visibility = "visible";
}
//#endregion

//#region Admin

async function loadTeachers() {
    return await fetchJSON(`api/getTeachers`);
}

async function loadCreatedExams(className, subjectAbbreviation, teacherAbbreviation) {
    return await fetchJSON(`api/getCreatedExams?className=${className}&subjectAbbreviation=${subjectAbbreviation}&teacherAbbreviation=${teacherAbbreviation}`);
}

async function loadClassesOfNextYear() {
    return await fetchJSON(`api/getClassesOfNextYear`)
}

async function loadNextYearSubjectsPerClass(className) {
    return await fetchJSON(`api/getNextYearSubjectsPerClass?className=${className}`)
}

async function changeSchoolyearDetails(gradingDeadlineSemester1, gradingDeadlineSemester2) {
    const response = await fetchWrapper(`api/changeSchoolyearDetails`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            "GradingDeadlineSemester1": gradingDeadlineSemester1 === "" ? null : gradingDeadlineSemester1,
            "GradingDeadlineSemester2": gradingDeadlineSemester2 === "" ? null : gradingDeadlineSemester2,
        }),
        credentials: "include"
    });

    const alertBox = document.getElementById("changeSchoolyearAlert");

    if (!response.ok) {
        alertBox.innerText = (await response.text()).replace(/^"|"$/g, '');  // Entfernt die Anführungszeichen
        alertBox.classList.remove("alert-success");
        alertBox.classList.add("alert-error");
    }
    else {
        alertBox.innerText = "Erfolgreich gespeichert!";
        alertBox.classList.remove("alert-error");
        alertBox.classList.add("alert-success");
    }

    // erst so spät, damit es durch das await response.text() nicht flackert
    alertBox.style.visibility = "visible";
}

async function changeTeacherExams(className, subjectAbbreviation, teacherAbbreviation, amountMinorSemester1, amountMinorSemester2,
    amountMajorSemester1, amountMajorSemester2
) {
    const response = await fetchWrapper(`api/changeTeacherExams`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            "ClassName": className,
            "SubjectAbbreviation": subjectAbbreviation,
            "TeacherAbbreviation": teacherAbbreviation,
            "AmountMinorSemester1": amountMinorSemester1 === "" ? 0 : amountMinorSemester1,
            "AmountMinorSemester2": amountMinorSemester2 === "" ? 0 : amountMinorSemester2,
            "AmountMajorSemester1": amountMajorSemester1 === "" ? 0 : amountMajorSemester1,
            "AmountMajorSemester2": amountMajorSemester2 === "" ? 0 : amountMajorSemester2,
        }),
        credentials: "include"
    })

    const alertBox = document.getElementById("changeExamAlert");

    if (!response.ok) {
        alertBox.innerText = (await response.text()).replace(/^"|"$/g, '');  // Entfernt die Anführungszeichen
        alertBox.classList.remove("alert-success");
        alertBox.classList.add("alert-error");
    }
    else {
        alertBox.innerText = "Erfolgreich gespeichert!";
        alertBox.classList.remove("alert-error");
        alertBox.classList.add("alert-success");
    }

    // erst so spät, damit es durch das await response.text() nicht flackert
    alertBox.style.visibility = "visible";
}

//#endregion

async function auth(username, password) {
    return (await fetchWrapper("auth", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include",
        body: JSON.stringify({
            username: username,
            password: password
        })
    })).status === 200;
}
//#endregion

export {
    loadClasses, loadHours, loadRoomnumbers, loadLessonsPerWeek, loadLessonsPerDay, loadReplacementsPerWeek, loadExams, loadAppointments, loadStudentClasses, loadSubjects, loadGrades,
    loadTeacherLessonsPerClassPerDay, loadTeacherLessonsPerClassPerWeek, loadTeacherLessonsPerDay, loadTeacherLessonsPerWeek, loadTeacherExams,
    loadTeacherAppointments, loadTeacherClasses, loadTeacherReplacementsPerClassPerWeek, loadTeacherReplacementsPerClassPerDay, loadTeacherReplacementsPerDay, loadTeacherReplacementsPerWeek,
    loadTeacherExamEntries, loadStudentsPerClass, changeTeacherExamEntry, loadGradesPerExamPerClass, changeGradePerStudent, loadSemesters, auth, loadSchoolyearDetails,
    loadSubjectsPerClassAbbreviation, loadTeachers, changeSchoolyearDetails, changeTeacherExams, loadTeacherTestClasses, loadCreatedExams, loadClassesOfNextYear,
    loadNextYearSubjectsPerClass
};