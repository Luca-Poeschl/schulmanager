// Klasse für die Admin-Management-Seite
import { loadHeader, getSystemClock, getUser, renderDashboardInfos } from "./utils.js";
import { loadClassesOfNextYear, loadNextYearSubjectsPerClass, loadTeachers, changeSchoolyearDetails, loadSchoolyearDetails, changeTeacherExams, loadCreatedExams } from "./api-utils.js"
import { getSchoolyear } from "./datetime-utils.js"

// Wartet bis die Seite vollständig gerendert ist und führt dann alles in Klammern aus
document.addEventListener("DOMContentLoaded", async (event) => {
  const user = await getUser();
  if (!user) return;

  await loadHeader();
  renderDashboardInfos(user);

  const schoolyearConfiguration = document.getElementById("schoolyearConfiguration");
  const schoolyearHeader = document.getElementById("schoolyear");
  const gradingDeadlineSemester1 = document.getElementById("gradingDeadlineSemester1");
  const gradingDeadlineSemester2 = document.getElementById("gradingDeadlineSemester2");
  const changeSchoolyearAlert = document.getElementById("changeSchoolyearAlert");
  const saveSchoolyearBtn = document.getElementById("update-schoolyear");

  const testCreation = document.getElementById("testCreation");
  const classSelect = document.getElementById("test-class");
  const subjectSelect = document.getElementById("test-subject");
  const teacherSelect = document.getElementById("test-teacher");
  const changeExamAlert = document.getElementById("changeExamAlert");
  const saveTestsBtn = document.getElementById("update-tests");

  const filterSelection = document.getElementById("filterSelection");
  const countMajorSem1 = document.getElementById("countMajorSemester1");
  const countMajorSem2 = document.getElementById("countMajorSemester2");
  const countMinorSem1 = document.getElementById("countMinorSemester1");
  const countMinorSem2 = document.getElementById("countMinorSemester2");

  let nextSchoolyear = null;

  function setSchoolyearAlertInvisible() {
    changeSchoolyearAlert.style.visibility = "hidden";
  }

  function setExamAlertInvisible() {
    changeExamAlert.style.visibility = "hidden";
  }

  function fillSchoolyear(data) {
    gradingDeadlineSemester1.value = data.gradingDeadlineSemester1.slice(0, 10);
    gradingDeadlineSemester2.value = data.gradingDeadlineSemester2.slice(0, 10);
  }

  function fillClasses(data) {
    classSelect.innerHTML = "";
    data.forEach(class_ => {
      const element = document.createElement("option");
      element.value = `${class_.name}`;
      element.innerText = `${class_.name}`;
      classSelect.appendChild(element);
    });
  }

  function fillSubjects(data) {
    subjectSelect.innerHTML = "";
    data.forEach(subject => {
      const element = document.createElement("option");
      element.value = `${subject.abbreviation}`;
      element.innerText = `${subject.abbreviation} - ${subject.subject}`;
      subjectSelect.appendChild(element);
    });
  }

  function fillTeachers(data) {
    teacherSelect.innerHTML = "";
    data.forEach(teacher => {
      const element = document.createElement("option");
      element.value = `${teacher.abbreviation}`;
      element.innerText = `${teacher.abbreviation} - ${teacher.firstName} ${teacher.lastName}`;
      teacherSelect.appendChild(element);
    });
  }

  function fillExamCounts(data) {
    countMajorSem1.value = data.countMajorSem1;
    countMajorSem2.value = data.countMajorSem2;
    countMinorSem1.value = data.countMinorSem1;
    countMinorSem2.value = data.countMinorSem2;
  }

  function checkInputIsPositiveNumber(e) {
    e.target.value = e.target.value
      .replace(/\D/g, "")
      .replace(/^0+(?!$)/, "")
      // ^0+ mehrere Nullen am Anfang; (?!$) bedeutet es werden alle Nullen gelöscht, wenn sie nicht direkt am Ende sind
      // => es darf nicht mit 0 beginnen (0123) außer 0 selbst
      .toUpperCase();
  }

  async function saveSchoolyear() {
    await changeSchoolyearDetails(
      gradingDeadlineSemester1.value,
      gradingDeadlineSemester2.value,
    );

    await loadSchoolyear();
  }

  async function saveTests() {
    await changeTeacherExams(
      classSelect.value,
      subjectSelect.value,
      teacherSelect.value,
      countMinorSem1.value,
      countMinorSem2.value,
      countMajorSem1.value,
      countMajorSem2.value,
    );
    await loadExamCounts();
  }

  async function loadSchoolyear() {
    var schoolyear = await loadSchoolyearDetails(nextSchoolyear);
    fillSchoolyear(schoolyear);
  }

  async function loadNextYearClasses(){
    var subjects = await loadNextYearSubjectsPerClass(classSelect.value);
    fillSubjects(subjects);
  }

  async function loadInitialData() {
    const currentSchoolyear = getSchoolyear(getSystemClock());

    const startYear = parseInt(currentSchoolyear.split("/")[0]);

    nextSchoolyear = (startYear + 1) + "/" + (startYear + 2).toString().substring(2);

    schoolyearHeader.innerText = "Schuljahr - " + nextSchoolyear;
    var classes = await loadClassesOfNextYear();
    var teachers = await loadTeachers();

    await loadSchoolyear();
    fillClasses(classes);
    fillTeachers(teachers);
    await loadNextYearClasses();
    await loadExamCounts();
  }

  async function loadExamCounts() {
    const examCounts = await loadCreatedExams(classSelect.value, subjectSelect.value, teacherSelect.value);
    fillExamCounts(examCounts);
  }

  schoolyearConfiguration.addEventListener("change", () => {
    setSchoolyearAlertInvisible();
  });
  testCreation.addEventListener("change", () => {
    setExamAlertInvisible();
  });

  saveSchoolyearBtn.addEventListener("click", saveSchoolyear);
  saveTestsBtn.addEventListener("click", saveTests);

  filterSelection.addEventListener("change", async () => {
    await loadExamCounts();
  });

  classSelect.addEventListener("change", async () => {
    await loadNextYearClasses();
  });

  countMajorSem1.addEventListener("input", (e) => {
    checkInputIsPositiveNumber(e);
  });
  countMajorSem2.addEventListener("input", (e) => {
    checkInputIsPositiveNumber(e);
  });
  countMinorSem1.addEventListener("input", (e) => {
    checkInputIsPositiveNumber(e);
  });
  countMinorSem2.addEventListener("input", (e) => {
    checkInputIsPositiveNumber(e);
  });

  await loadInitialData();
});
