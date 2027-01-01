// Klasse fuer die Dashboard-Seite

import { loadHours } from "./api-utils.js";
import { createLessonElement, fillAppointmentList, fillExamList, getSystemClock, getUser, loadAppointmentsLayout, loadExamLayout, loadHeader, renderDashboardInfos } from "./utils.js";
import { getCalendarWeek, getNextMondayIfWeekend, getQueryDate, getTimeAfterMinutes } from "./datetime-utils.js";

document.addEventListener("DOMContentLoaded", async () => {
  await Promise.all([
    loadHeader(),
    loadAppointmentsLayout(),
    loadExamLayout(),
  ]);

  const user = await getUser();
  if (!user) return;
  renderDashboardInfos(user);

  const apiMethods = user.role === "teacher"
    ? await import("./lehrer_dashboard.js")
    : await import("./schueler_dashboard.js");

  const date = getNextMondayIfWeekend(getSystemClock());
  const queryDate = getQueryDate(
    date.getFullYear(),
    String(date.getMonth() + 1).padStart(2, "0"),
    String(date.getDate()).padStart(2, "0"),
  );
  const selectedWeek = getCalendarWeek(date);
  const selectedClass = user.classname ?? "Allgemein";

  const [hours, dashboardData] = await Promise.all([
    loadHours(),
    apiMethods.loadData(
      user,
      selectedClass,
      selectedWeek,
      queryDate.substring(0, 4),
      queryDate,
    ),
  ]);

  const replacements = dashboardData.replacements.map((replacement) => ({
    ...replacement,
    subject: `${replacement.subject} (V)`,
    color: "ff3131",
  }));

  createPlan(hours);
  fillPlan([...dashboardData.lessons, ...replacements], user.role === "teacher");
  fillExamList(dashboardData.exams);
  fillAppointmentList(dashboardData.appointments);
});

function createPlan(hours) {
  const planTable = document.getElementById("dashboard-plan");
  planTable.innerHTML = "";

  hours.forEach((hour) => {
    const row = document.createElement("tr");
    const timeCell = document.createElement("td");
    timeCell.className = "dashboard-time-cell";
    timeCell.textContent = `${hour.start} - ${getTimeAfterMinutes(hour.start, hour.length)}`;
    row.appendChild(timeCell);

    for (let group = 0; group <= 2; group++) {
      const cell = document.createElement("td");
      cell.id = `dashboard-${hour.hourId}-${group}`;
      row.appendChild(cell);
    }

    planTable.appendChild(row);
  });
}

function fillPlan(data, isTeacher) {
  const groups = { Alle: 0, Gruppe1: 1, Gruppe2: 2 };

  data.forEach((entry) => {
    const group = groups[entry.group] ?? 0;
    const cell = document.getElementById(`dashboard-${entry.hour}-${group}`);

    if (!cell) return;

    cell.innerHTML = "";
    cell.classList.add("lesson-cell", "dashboard-lesson-cell");

    const lesson = createLessonElement(entry, isTeacher);

    cell.appendChild(lesson);
    if (entry.color) cell.style.background = `#${entry.color}`;
  });
}
