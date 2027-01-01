import {
  loadLessonsPerDay,
  loadReplacementsPerWeek,
  loadExams,
  loadAppointments,
} from "./api-utils.js";
  
const loadData = async (user, selectedClass, selectedWeek, year, queryDate) => {
  const [currentYear, currentMonth, currentDayOfMonth] = queryDate.split("-").map(Number);
  const currentDay = new Date(currentYear, currentMonth - 1, currentDayOfMonth).getDay();

  const [lessons, replacements, exams, appointments] = await Promise.all([
    loadLessonsPerDay(selectedClass, selectedWeek, year, currentDay),
    loadReplacementsPerWeek(selectedClass, selectedWeek, year),
    loadExams(selectedClass, queryDate, 5),
    loadAppointments(selectedClass, queryDate, 5),
  ]);

  return { lessons, replacements, exams, appointments };
};

export { loadData };
