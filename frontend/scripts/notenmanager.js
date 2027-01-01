// Klasse für die Notenmanager-Seite

import { loadHeader, getUser, renderDashboardInfos } from "./utils.js";
import { loadGrades, loadStudentClasses, loadSubjectsPerClassAbbreviation } from "./api-utils.js";
//import { loadGrades, loadStudentClasses, loadSubjects } from "./test-api-utils.js";


// Wartet bis die Seite vollständig gerendert ist und führt dann alles in Klammern aus
document.addEventListener("DOMContentLoaded", async (event) => {
    const userInfo = await getUser();
    if (!userInfo) return;

    await loadHeader();
    renderDashboardInfos(userInfo);

    const user = userInfo.name;
    const gradeList = document.getElementById("grade-list");
    const classList = document.getElementById("classes");
    const editMode = document.getElementById("toggle-edit")
    let currentClass;

    // Fügt eine Notenliste zur übergebenen Reihe hinzu
    function addGradeListToRow(row, name, entry) {
        const joining = document.createElement("td");
        // z. B. "Sec-major1"
        joining.id = `${entry.abbreviation}-${name}`;
        const joiningList = document.createElement("ul");
        joiningList.className = "flex";
        joining.appendChild(joiningList);
        row.appendChild(joining);
    }

    // Fügt einen Eintrag (Fach, Zwischennote, Endnote) zur übergebenen Reihe hinzu
    function addEntryToRow(row, name, entry) {
        const joining = document.createElement("td");
        // z. B. "Sec-midterm"
        joining.id = `${entry.abbreviation}-${name}`;
        if (name === "subject") {
            const subjectName = document.createElement("span");
            subjectName.className = "subject-name";
            subjectName.textContent = entry.subject;

            const subjectAbbreviation = document.createElement("span");
            subjectAbbreviation.className = "subject-abbreviation";
            subjectAbbreviation.textContent = entry.abbreviation;

            joining.appendChild(subjectName);
            joining.appendChild(subjectAbbreviation);
        }

        row.appendChild(joining);
    }

    // Gibt die Note aus einem Listeneintrag zurück
    function getValueOfGradeListEntry(li) {
        // Prüft, ob der Listeneintrag ein input-Feld ist
        const input = li.querySelector("input");
        const grade = input
            ? parseFloat(input.value)
            : parseFloat(li.textContent);
        return isNaN(grade) ? null : grade;
    }

    // Gibt alle Noten der übergebenen Liste zurück
    function getGradesFromList(row, name) {
        const list = document.getElementById(`${row.id}-${name}`);

        const grades = [];
        list.querySelectorAll("li").forEach((li) => {
            if (li.style.display !== "none") {
                const grade = getValueOfGradeListEntry(li);

                if (grade !== null) grades.push(grade);
            }
        });
        return grades;
    }

    // Gibt die Gesamtnote für Zwischen- / Endzeugnis zurück
    function calculateHalfyearGrade(majorGrades, minorGrades) {
        let grades = 0;
        let count = 0;

        majorGrades.forEach((g) => {
            grades += 2 * g;
            count += 2;
        });

        minorGrades.forEach((g) => {
            grades += g;
            count++;
        });

        return count > 0 ? (grades / count).toFixed(2) : "";
    }

    // Fügt die Zwischen- / Endnote ins Layout ein
    function calculateGrades() {
        gradeList.querySelectorAll("tr[id]").forEach((row) => {
            const major1Grades = getGradesFromList(row, "major1");
            const minor1Grades = getGradesFromList(row, "minor1");
            const major2Grades = getGradesFromList(row, "major2");
            const minor2Grades = getGradesFromList(row, "minor2");

            const midtermGrade = calculateHalfyearGrade(major1Grades, minor1Grades);
            const finalGrade = calculateHalfyearGrade(
                [...major1Grades, ...major2Grades],
                [...minor1Grades, ...minor2Grades],
            ); //[...] Entpackt die Listen und führt sie zusammen

            const midterm = document.getElementById(`${row.id}-midterm`);
            midterm.textContent = midtermGrade;

            const final = document.getElementById(`${row.id}-final`);
            final.textContent = finalGrade;
        });
    }

    // Fügt übergebene Klassen in die Klassenauswahl ein
    function fillClasses(data) {
        classList.innerHTML = "";
        data.forEach((class_) => {
            const element = document.createElement("option");
            element.value = `${class_.name};${class_.abbreviation}`;
            element.innerText = `${class_.name} (${class_.abbreviation})`;
            classList.appendChild(element);
        });
    }

    // Fügt übergebene Fächer ins Layout ein und erstellt zugehörige Listen/Einträge
    function fillSubjects(data) {
        gradeList.querySelectorAll("tr[id]").forEach((row) => row.remove());

        data.forEach((entry) => {
            const row = document.createElement("tr");
            row.id = entry.abbreviation;

            addEntryToRow(row, "subject", entry);

            addGradeListToRow(row, "major1", entry);
            addGradeListToRow(row, "minor1", entry);

            addEntryToRow(row, "midterm", entry);

            addGradeListToRow(row, "major2", entry);
            addGradeListToRow(row, "minor2", entry);

            addEntryToRow(row, "final", entry);

            gradeList.appendChild(row);
        });
    }

    // Fügt übergebene Noten in die richtigen Notenlisten ein und fügt Noten-Buttons hinzu
    function fillGrades(data, selectedClass, subjects) {
        const dictionary = { SA: "major", KA: "minor" };

        data.forEach((entry) => {
            const id = `${entry.abbreviation}-${dictionary[entry.type]}${entry.semester.slice(-1)}`;
            const list = document.getElementById(id).children[0];
            const grade = document.createElement("li");
            grade.textContent = entry.grade;
            list.appendChild(grade);
        });

        if (selectedClass[0] != currentClass.name || selectedClass[1] != currentClass.abbreviation) {
            return
        }

        addGradeButtons(subjects);
    }

    // Fügt den Button zum Hinzufügen und zum Löschen von Noten hinzu
    function hasEmptyGradeEntry(list) {
        return Array.from(list.querySelectorAll("li")).some((li) => getValueOfGradeListEntry(li) === null);
    }

    function updateAddButtonVisibility(list, addButton) {
        const maxGrades = Number(addButton.dataset.maxGrades ?? 0);
        const gradeCount = list.querySelectorAll("li").length;
        const canAddGrade = editMode.checked && gradeCount < maxGrades && !hasEmptyGradeEntry(list);

        addButton.style.display = canAddGrade ? "flex" : "none";
    }

    function addGradeButtons(subjects) {
        const col5 = Array.from(document.querySelectorAll("td:nth-child(5)"));
        const col6 = Array.from(document.querySelectorAll("td:nth-child(6)"));


        const hasContentInCol5Or6 = [...col5, ...col6].some(td =>
            td.textContent !== ""
        );

        const propertyTranslator = {
            major1: "countMajorSem1",
            major2: "countMajorSem2",
            minor1: "countMinorSem1",
            minor2: "countMinorSem2",
        };

        const subjectIndexing = {};

        for (let subject of subjects) {
            subjectIndexing[subject.abbreviation] = subject;
        }

        const selector = hasContentInCol5Or6 ? "td:nth-child(5) ul, td:nth-child(6) ul" : "ul";

        document.querySelectorAll(selector).forEach((list) => {
            const addButton = document.createElement("button");
            const subjectIndex = list.parentElement.id.split("-")[0];
            const semesterType = list.parentElement.id.split("-")[1];
            
            const maxGrades = Number(subjectIndexing[subjectIndex]?.[propertyTranslator[semesterType]] ?? 0);

            addButton.dataset.maxGrades = Number.isFinite(maxGrades) ? maxGrades.toString() : "0";
            addButton.classList.add("editable", "add-grade-button")
            addButton.textContent = "+";
            updateAddButtonVisibility(list, addButton);
            addButton.onclick = () => {
                let isEmpty = false;
                const allGrades = list.querySelectorAll("li");

                // Es dürfen nur so viele Einträge existieren, wie Prüfungen angelegt sind.
                const maxGrades = Number(addButton.dataset.maxGrades ?? 0);

                if (allGrades.length >= maxGrades) {
                    updateAddButtonVisibility(list, addButton);
                    return;
                }

                // Wenn ein Noteneintrag leer ist, darf kein neuer hinzugefügt werden
                allGrades.forEach((e) => {
                    if (getValueOfGradeListEntry(e) === null) {
                        e.style.backgroundColor = "#ffcccc";
                        e.focus();
                        isEmpty = true;
                    } else {
                        e.style.backgroundColor = "";
                    }
                });

                if (isEmpty) {
                    updateAddButtonVisibility(list, addButton);
                    return;
                }

                const newGrade = document.createElement("li");
                const inputEntry = document.createElement("input");
                const removeButton = document.createElement("button");
                newGrade.classList.add("editable");


                inputEntry.type = "number";
                inputEntry.min = "1";
                inputEntry.max = "6";
                inputEntry.value = "";
                inputEntry.placeholder = "?";

                // Prüfung der Noteneingabe -> Nur Zahlen 1-6
                inputEntry.addEventListener("input", (e) => {
                    newGrade.style.backgroundColor = "";
                    if (e.target.value.length > 1) {
                        e.target.value = e.target.value.slice(0, 1);
                    }
                    e.target.value = e.target.value
                        .replace(/[^1-6]/g, "")
                        .toUpperCase();
                    calculateGrades();
                    updateAddButtonVisibility(list, addButton);
                });

                removeButton.textContent = "-";
                removeButton.onclick = () => {
                    newGrade.remove();
                    updateAddButtonVisibility(list, addButton);
                    calculateGrades();
                };

                newGrade.appendChild(inputEntry);
                newGrade.appendChild(removeButton);
                list.insertBefore(newGrade, addButton);
                updateAddButtonVisibility(list, addButton);
                inputEntry.focus();
            };
            list.appendChild(addButton);
        });
    }

    function hideButton() {
        document.querySelectorAll(".editable").forEach(element => {
            if (element.classList.contains("add-grade-button")) return;

            element.style.display = editMode.checked ? "flex" : "none";
        });

        document.querySelectorAll(".add-grade-button").forEach(addButton => {
            if (addButton.parentElement) updateAddButtonVisibility(addButton.parentElement, addButton);
        });

        calculateGrades();
    }

    // Lädt Klassen für die Klassenauswahl und Fächer + Noten
    async function loadInitialData() {
        const classes = await loadStudentClasses(user);


        currentClass = classes[0];
        fillClasses(classes);
        await loadData();
    }

    // Lädt Fächer und Noten des Schülers im ausgewählten Schuljahr
    async function loadData() {
        const classParts = classList.value.split(";");

        const subjects = await loadSubjectsPerClassAbbreviation(classParts[0], classParts[1]);

        const grades = await loadGrades(user, classParts[0], classParts[1]);

        fillSubjects(subjects);
        fillGrades(grades, classParts, subjects);

        calculateGrades();
    }

    classList.addEventListener("change", loadData);
    editMode.addEventListener("change", hideButton);
    loadInitialData();
});
