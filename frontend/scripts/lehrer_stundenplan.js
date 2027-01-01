// Klasse für die Lehrer-Stundenplan-Seite
import {
  loadTeacherClasses,
  loadTeacherLessonsPerClassPerWeek,
  loadTeacherLessonsPerWeek,
  loadTeacherExams,
  loadTeacherAppointments,
  loadTeacherReplacementsPerClassPerWeek,
  loadTeacherReplacementsPerWeek
} from "./api-utils.js";

const loadData = async (user, selectedClass, selectedWeek, year, queryDate) => {
  const [lessons, replacements, exams, appointments] = await Promise.all([
    selectedClass === "Allgemein"
      ? loadTeacherLessonsPerWeek(user.abbreviation, selectedWeek, year)
      : loadTeacherLessonsPerClassPerWeek(user.abbreviation, selectedClass, selectedWeek, year),
    selectedClass === "Allgemein"
      ? loadTeacherReplacementsPerWeek(user.abbreviation, selectedWeek, year)
      : loadTeacherReplacementsPerClassPerWeek(user.abbreviation, selectedClass, selectedWeek, year),
    loadTeacherExams(user.abbreviation, selectedClass, queryDate, 5),
    loadTeacherAppointments(user.abbreviation, selectedClass, queryDate, 5),
  ]);

  return { lessons, replacements, exams, appointments };
};

const loadClasses = async (user) => {
  let classes = [{name: "Allgemein"}];
  classes.push(...await loadTeacherClasses(user.abbreviation));
  return classes;
}

export { loadClasses, loadData };