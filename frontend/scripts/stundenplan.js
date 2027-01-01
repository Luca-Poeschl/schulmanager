// Klasse für die Stundenplan-Vorlage für Schüler und Lehrer
import { createLessonElement, loadHeader, loadExamLayout, loadAppointmentsLayout, loadTimetableLayout, fillAppointmentList, fillExamList, getSystemClock, getUser, renderDashboardInfos } from "./utils.js";
import {
  getTimeAfterMinutes,
  getWeekRange,
  getQueryDateAndWeek,
  getDateObjFromGermanDate
} from "./datetime-utils.js";
import { loadHours } from "./api-utils.js";
import { fillClassList } from "./classList.js";

// Wartet bis die Seite vollständig gerendert ist und führt dann alles in Klammern aus
document.addEventListener("DOMContentLoaded", async (event) => {
  await Promise.all([
    loadHeader(),
    loadTimetableLayout(),
  ]);
  await Promise.all([
    loadExamLayout(),
    loadAppointmentsLayout()
  ]);

  const user = await getUser();

  let apiMethods;

  const classList = document.getElementById("classes");
  const planTable = document.getElementById("plan");
  const groupHeaders = document.getElementById("group-headers");
  const previousWeek = document.getElementById("previousWeek");
  const subsequentWeek = document.getElementById("subsequentWeek");
  const todayButton = document.getElementById("todayButton");
  const calendarWeek = document.getElementById("calendarWeek");
  const dateFrom = document.getElementById("dateFrom");
  const dateTo = document.getElementById("dateTo");
  const viewSwitch = document.getElementById("view-switch");
  const viewSwitchContainer = document.getElementById("view-switch-container");

  if (user.role === "teacher") {
    viewSwitchContainer.style.display = "flex";
  }

  renderDashboardInfos(user);

  async function updateApiMethods() {
    if (user.role === "teacher" && !viewSwitch.checked) {
      apiMethods = await import("./schueler_stundenplan.js");
    } else if (user.role === "teacher") {
      apiMethods = await import("./lehrer_stundenplan.js");
    } else {
      apiMethods = await import("./schueler_stundenplan.js");
    }
  }

  await updateApiMethods();

  

  // Erstellt dynamisch den Stundenplan
  const createPlan = (hours) => {
    const groups = ["Alle", "Gruppe 1", "Gruppe 2"];
    // Header für Zeit wird hinzugefügt
    const timeHeader = document.createElement("th");
    timeHeader.innerText = "Zeit";
    groupHeaders.appendChild(timeHeader);

    // Für jede Schulstunde wird für jeden Schultag und für jede Gruppe eine Zelle angelegt
    hours.forEach((hour) => {
      const element = document.createElement("tr");
      const time = document.createElement("td");
      time.innerText = `${hour.start} - ${getTimeAfterMinutes(hour.start, hour.length)}`;
      element.appendChild(time);
      for (let day = 1; day <= 5; day++) {
        for (let group = 0; group <= 2; group++) {
          const cell = document.createElement("td");
          cell.id = `${day}-${hour.hourId}-${group}`;
          cell.style.background = getColorFromDay(day);
          element.appendChild(cell);
        }
        planTable.appendChild(element);
      }
    });

    // Header für Gruppen werden hinzugefügt
    for (let day = 1; day <= 5; day++) {
      groups.forEach((text) => {
        const header = document.createElement("th");
        header.textContent = text;
        groupHeaders.appendChild(header);
      });
    }

    // Wocheninfos (Von, Bis, KW) werden fürs aktuelle Datum geladen
    fillWeekInfos(getSystemClock());
  };

  // Eingetragene Stunden werden wieder gelöscht und der Hintergrund zurückgesetzt
  function clearPlanLessons() {
    const rows = planTable.querySelectorAll("tr");

    rows.forEach((row) => {
      const cells = row.querySelectorAll("td");

      cells.forEach((cell) => {
        // Nur Zellen mit einer Id werden gelöscht => Zeit nicht
        if (cell.id) {
          cell.innerHTML = "";
          cell.classList.remove("lesson-cell");
          cell.style.background = getColorFromDay(
            Number(cell.id.substring(0, 1)),
          );
        }
      });
    });
  }

  // Gibt die Hintergrundfarbe für den übergebenen Tag zurück
  function getColorFromDay(day) {
    switch (day) {
      case 1: return "#c5dffcff";
      case 2: return "#bfdbfe";
      case 3: return "#ADD4FE";
      case 4: return "#bfdbfe";
      case 5: return "#c5dffcff";
    }
  }

  // Fügt übergebene Schulstunden in den Stundenplan ein
  function fillPlan(data) {
    clearPlanLessons();

    const dictionary = { Alle: 0, Gruppe1: 1, Gruppe2: 2 };
    const isTeacher = user.role === "teacher" && viewSwitch.checked;

    data.forEach((entry) => {
      const cellID = `${entry.day}-${entry.hour}-${dictionary[entry.group]}`;
      const cell = document.getElementById(cellID);

      if (!cell) return;

      // Hier nochmal clearen, damit die reguläre Stunde bei Vertretungsstunden gelöscht wird
      cell.innerHTML = "";
      cell.classList.add("lesson-cell");

      const subject = createLessonElement(entry, isTeacher);
      cell.appendChild(subject);
      cell.style.background = `#${entry.color}`;
    });
  }

  // Fügt übergebene Klassen in die Klassenauswahl ein
  function fillClasses(data) {
    fillClassList(data);

    const option = classList.querySelector(`option[value="${user.classname}"]`);
    if (option) classList.value = user.classname;
    else
      classList.value = classList.querySelector("option").value;
  }

  // Fügt übergebene Wocheninfos in die Wocheninfo-Leiste ein
  function fillWeekInfos(date) {
    const week = getWeekRange(date);
    dateFrom.textContent = "Von: " + week.start;
    dateTo.textContent = "Bis: " + week.end;
    calendarWeek.textContent = "KW " + week.kw;
  }

  // Lädt Klassen für die Klassenauswahl, Stunden und Unterrichtsstunden + Vertretungsstunden + Prüfungen + Termine
  async function loadInitialData() {
    const classes = await apiMethods.loadClasses(user);
    fillClasses(classes);

    const hours = await loadHours();
    createPlan(hours);

    loadData();
  }

  // Lädt Unterrichtsstunden + Vertretungsstunden + Prüfungen + Termine der ausgewählten Klasse
  const loadData = async () => {
    const { queryDate, selectedWeek } = getQueryDateAndWeek(
      calendarWeek.textContent,
      dateFrom.textContent,
      dateTo.textContent
    );

    const { lessons, replacements, exams, appointments } =
      await apiMethods.loadData(user, classList.value, selectedWeek, queryDate.substring(0, 4), queryDate);

    replacements.forEach((element) => {
      element.subject += " (V)";
      element.color = "ff3131";
    });

    const plan = [...lessons, ...replacements];

    fillPlan(plan);
    fillExamList(exams);
    fillAppointmentList(appointments);
  };

  // Berechnet und lädt neue Wocheninfos
  function loadNewWeek(daysToAdd) {
    const dateString = dateTo.textContent.split(" ")[1];
    const currentToDate = getDateObjFromGermanDate(dateString);
    currentToDate.setDate(currentToDate.getDate() + daysToAdd);
    fillWeekInfos(currentToDate);
    loadData();
  }

  function loadCurrentWeek() {
    fillWeekInfos(getSystemClock());
    loadData();
  }

  previousWeek.onclick = () => {
    loadNewWeek(-7);
  };
  subsequentWeek.onclick = () => {
    loadNewWeek(7);
  };
  todayButton.onclick = loadCurrentWeek;
  classList.addEventListener("change", loadData);
  viewSwitch.addEventListener("change", async () => {
    const labelSpan = viewSwitchContainer.querySelector("span");
    labelSpan.textContent = viewSwitch.checked ? "Lehreransicht" : "Schüleransicht";

    await updateApiMethods();
    const classes = await apiMethods.loadClasses(user);
    fillClasses(classes);
    await loadData();
  });

  loadInitialData();
});
