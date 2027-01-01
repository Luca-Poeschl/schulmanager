// Klasse für den Betrieb der Seite mit Testdaten

function loadClasses() {
    return [{ name: "10A" }, { name: "10B" }, { name: "12-Q2" }];
}

function loadHours() {
    return [
        { hourId: 1, start: "08:00", length: 45 },
        { hourId: 2, start: "09:00", length: 45 },
        { hourId: 3, start: "10:00", length: 45 },
        { hourId: 4, start: "11:00", length: 45 },
    ];
}

function loadLessons(className, calendarWeek) {
    return [
        {
            day: 1,
            hour: 1,
            group: "Alle",
            subject: "Mathe",
            room: "R101",
            teacher: "Hr. Müller",
            color: "bae1ff",
        },
        {
            day: 2,
            hour: 1,
            group: "Gruppe1",
            subject: "Deutsch",
            room: "R102",
            teacher: "Fr. Meier",
            color: "baffc9",
        },
        {
            day: 3,
            hour: 3,
            group: "Alle",
            subject: "English",
            room: "R102",
            teacher: "Mr. Smith",
            color: "ffdfba",
        },
        {
            day: 4,
            hour: 4,
            group: "Gruppe2",
            subject: "Deutsch",
            room: "R101",
            teacher: "Fr. Meier",
            color: "bae1ff",
        },
        {
            day: 5,
            hour: 1,
            group: "Gruppe2",
            subject: "Mathe",
            room: "R101",
            teacher: "Hr. Kerscher",
            color: "bae1ff",
        },
    ];
}

function loadReplacements(className, calendarWeek) {
    return [
        {
            day: 5,
            hour: 1,
            group: "Gruppe2",
            subject: "Mathe",
            room: "R101",
            teacher: "Hr. Fichtl",
            color: "bae1ff",
        },
    ];
}

function loadExams(className, date) {
    return [
        { subject: "Mathe", type: "Klausur", date: "2026-05-12T08:00:00Z" },
        {
            subject: "English",
            type: "Klausur",
            date: "2026-05-12T10:00:00Z",
        },
        {
            subject: "Vamroun",
            type: "Klausur",
            date: "2026-05-12T13:00:00Z",
        },
    ];
}

function loadAppointments(className, date) {
    return [
        {
            name: "Elternsprechtag",
            date: "2026-05-19",
            description: "Gespräche zur Notenentwicklung in Raum 204.",
            from: "16:00",
            to: "19:00",
        },
        {
            name: "Wandertag",
            date: "2026-05-21",
            description:
                "Ausflug in den Kletterwald. Bitte Einverständniserklärung mitbringen.",
            from: "08:00",
            to: "14:00",
        },
    ];
}

function loadStudentClasses(studentLogin) {
    return [
        { name: "bfs2025ik", abbreviation: "10A" },
        { name: "bfs2025fi", abbreviation: "10B" },
        { name: "bfs2024fi", abbreviation: "11B" },
        ];
}

function loadSubjects(className, classDesignation) {
    return [
        {
            subject: "Mathematik",
            abbreviation: "Ma",
            group: "Wirtschaft",
        },
        {
            subject: "Sicherheit",
            abbreviation: "Sec",
            group: "Systemintegration",
        },
        {
            subject: "Politik und Gesellschaft",
            abbreviation: "PuG",
            group: "Wirtschaft",
        },
        {
            subject: "BWL Wahlfach",
            abbreviation: "BwlW",
            group: "Allgemeinbildung",
        },
        {
            subject: "Trainingsfirma Sekretariat AE",
            abbreviation: "TrSeAe",
            group: "Anwendungsentwicklung",
        },
        {
            subject: "TrFi AE Systemintegration",
            abbreviation: "TrSiAe",
            group: "Anwendungsentwicklung",
        },
        {
            subject: "Datenbanksysteme",
            abbreviation: "DB",
            group: "Anwendungsentwicklung",
        },
        {
            subject: "Sport",
            abbreviation: "Sp",
            group: "Sport & Gesundheit",
        },
        ];
}

function loadGrades(studentLogin, className, classDesignation) {
    return [
        {
            abbreviation: "Ma",
            type: "KA",
            semester: "Halbjahr2",
            grade: 2,
        },
        {
            abbreviation: "Ma",
            type: "SA",
            semester: "Halbjahr2",
            grade: 3,
        },
        {
            abbreviation: "Sec",
            type: "KA",
            semester: "Halbjahr2",
            grade: 3,
        },
        {
            abbreviation: "PuG",
            type: "SA",
            semester: "Halbjahr2",
            grade: 1,
        },
        {
            abbreviation: "BwlW",
            type: "KA",
            semester: "Halbjahr2",
            grade: 4,
        },
        {
            abbreviation: "TrSeAe",
            type: "SA",
            semester: "Halbjahr2",
            grade: 2,
        },
        {
            abbreviation: "TrSiAe",
            type: "KA",
            semester: "Halbjahr2",
            grade: 3,
        },
        {
            abbreviation: "DB",
            type: "SA",
            semester: "Halbjahr2",
            grade: 1,
        },
        ];
}

export { loadClasses, loadHours, loadLessons, loadReplacements, loadExams, loadAppointments, loadStudentClasses, loadSubjects, loadGrades };