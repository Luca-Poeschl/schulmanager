import {
  loadTeacherLessonsPerDay,
  loadTeacherReplacementsPerDay,
  loadTeacherExams,
  loadTeacherAppointments,
} from "./api-utils.js";

const loadData = async (user, selectedClass, selectedWeek, year, queryDate) => {
  const [currentYear, currentMonth, currentDayOfMonth] = queryDate.split("-").map(Number);
  const currentDay = new Date(currentYear, currentMonth - 1, currentDayOfMonth).getDay();
  const className = selectedClass ?? "Allgemein";

  const [lessons, replacements, exams, appointments] = await Promise.all([
    loadTeacherLessonsPerDay(user.abbreviation, selectedWeek, year, currentDay),
    loadTeacherReplacementsPerDay(user.abbreviation, selectedWeek, year, currentDay),
    loadTeacherExams(user.abbreviation, className, queryDate, 5),
    loadTeacherAppointments(user.abbreviation, className, queryDate, 5),
  ]);

  return { lessons, replacements, exams, appointments };
};

export { loadData };
