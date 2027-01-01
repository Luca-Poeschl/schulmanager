// Klasse für die Schüler-Stundenplan-Seite
import {
  loadClasses,
  loadLessonsPerWeek,
  loadReplacementsPerWeek,
  loadExams,
  loadAppointments,
} from "./api-utils.js";

const loadData = async (user, selectedClass, selectedWeek, year, queryDate) => {
  const [lessons, replacements, exams, appointments] = await Promise.all([
    loadLessonsPerWeek(selectedClass, selectedWeek, year),
    loadReplacementsPerWeek(selectedClass, selectedWeek, year),
    loadExams(selectedClass, queryDate, 5),
    loadAppointments(selectedClass, queryDate, 5),
  ]);

  return { lessons, replacements, exams, appointments };
};

export { loadClasses, loadData };