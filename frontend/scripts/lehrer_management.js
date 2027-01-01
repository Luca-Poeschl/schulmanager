// Klasse für das Lehrer-Management der Noten für Schüler
import { loadHeader, getUser, dateOptions, getSystemClock, renderDashboardInfos } from "./utils.js";
import {
  loadTeacherTestClasses, loadTeacherExamEntries, loadStudentsPerClass,
  loadRoomnumbers, changeTeacherExamEntry, loadGradesPerExamPerClass, changeGradePerStudent, loadSemesters, loadSchoolyearDetails
} from "./api-utils.js";
import { fillClassList } from "./classList.js";
import { getStartOfSchoolyearFromDate, getDateTimeString, getSchoolyear } from "./datetime-utils.js";

// Wartet bis die Seite vollständig gerendert ist und führt dann alles in Klammern aus
document.addEventListener("DOMContentLoaded", async (event) => {
  const examList = document.getElementById("exam-list");
  const classList = document.getElementById("classes");
  const examDate = document.getElementById("test-date");
  const examRoomNumber = document.getElementById("test-roomnumber");
  const examStartTime = document.getElementById("test-start-time");
  const examEndTime = document.getElementById("test-end-time");
  const examChangeLayout = document.getElementById("exam-change-layout");
  const examGradeList = document.getElementById("exam-grade-list");
  const saveChangesBtn = document.getElementById("update-test-info");
  const changeExamAlert = document.getElementById("changeExamAlert");
  const changeGradeAlert = document.getElementById("changeGradeAlert");
  const schoolyearTitle = document.getElementById("schoolyearTitle");
  const gradingDeadlineSemester1 = document.getElementById("gradingDeadlineSemester1");
  const gradingDeadlineSemester2 = document.getElementById("gradingDeadlineSemester2");
  let gradingDeadlineSemester1Date;
  let gradingDeadlineSemester2Date;
  let currentExamId = null;
  let currentExamSemester = null;
  let semesters = [];
  let dateFrom = null;
  let dateTo = null;

  const user = await getUser();
  await loadHeader();
  renderDashboardInfos(user);

  function setExamAlertInvisible() {
    changeExamAlert.style.visibility = "hidden";
  }

  function setGradeAlertInvisible() {
    changeGradeAlert.style.visibility = "hidden";
  }

  function setAlertsInvisible() {
    setExamAlertInvisible();
    setGradeAlertInvisible();
  }

  function fillExamTable(data) {
    const dictionary = { 0: "SA", 1: "KA" };
    examList.innerHTML = "";
    data.forEach((exam) => {
      const li = document.createElement("li");
      li.id = exam.examId;
      let date = new Date(exam.date);

      li.textContent = exam.subjectName + " - " + dictionary[exam.type] + " - " + exam.className + (exam.date ? " - " + date.toLocaleDateString("de-DE", dateOptions) : "") + " - " + exam.semester;
      li.onclick = async () => {
        examList.querySelectorAll("li").forEach((l) => { l.style.backgroundColor = "white"; });
        li.style.backgroundColor = "#2563EB";
        if (currentExamId != exam.examId) {
          currentExamId = exam.examId;
          setAlertsInvisible();
          await fillExamChangeLayout(exam);
        }

        if (exam.date === null) {
          enableSaveExamChangesLayout();
          disableStudentButtons();
        }
        else {
          const testStartDateTime = new Date(`${exam.date.substring(0, 10)}T${exam.from ?? "23:59:59"}`);
          if (testStartDateTime > getSystemClock()) {
            enableSaveExamChangesLayout();
          } else {
            disableSaveExamChangesLayout();
          }

          const testEndDateTime = new Date(`${exam.date.substring(0, 10)}T${exam.to ?? "23:59:59"}`);
          if (testEndDateTime < getSystemClock()) {
            enableStudentButtons();
          } else {
            disableStudentButtons();
          }
        }
      };
      examList.appendChild(li);
    });
  }

  function fillRoomnumbers(data) {
    data.forEach((number) => {
      const opt = document.createElement("option");
      opt.value = number;
      opt.innerHTML = number;
      examRoomNumber.appendChild(opt);
    })
  }

  async function fillExamChangeLayout(data) {
    examDate.value = data.date ? data.date.substring(0, 10) : null;
    if (data.roomNumber !== null) {
      examRoomNumber.value = data.roomNumber;
    } else {
      examRoomNumber.value = examRoomNumber.options[0].value;
    }
    examStartTime.value = data.from;
    examEndTime.value = data.to;

    if (classList.value == "Allgemein") {
      const students = await loadStudentsPerClass(data.className);
      fillExamGradeList(students);
    }

    await fillStudentGrades(data.examId, data.className);
  }

  async function fillStudentGrades(examId, className) {
    const grades = await loadGradesPerExamPerClass(examId, className);

    examGradeList.querySelectorAll("li").forEach(li => {
      const input = li.querySelector("input");
      if (input) input.value = "";
      const select = li.querySelector("select");
      if (select) select.value = currentExamSemester;
    });

    grades.forEach((g) => {
      const li = document.getElementById(g.studentId);
      const input = li.querySelector("input");
      input.value = g.grade;
      const select = li.querySelector("select");
      select.value = g.semester;
    });
  }

  function fillExamGradeList(data) {
    examGradeList.innerHTML = "";
    data.forEach(studentExamGrade => {
      const li = document.createElement("li");
      li.id = studentExamGrade.studentId;

      const button = document.createElement("button");
      button.disabled = true;

      const gradeChangeArea = document.createElement("div");
      gradeChangeArea.id = `change-${studentExamGrade.studentId}`;
      gradeChangeArea.style.display = "none";

      const gradeInput = document.createElement("input");
      gradeInput.id = `grade-${studentExamGrade.studentId}`;
      gradeInput.type = "number";
      gradeInput.min = 1;
      gradeInput.max = 6;
      gradeInput.placeholder = "?";

      const halfyearSelection = document.createElement("select");
      halfyearSelection.id = `halfyear-${studentExamGrade.studentId}`;
      semesters.forEach(semester => {
        const option = document.createElement("option");
        option.value = semester;
        option.textContent = semester;
        halfyearSelection.appendChild(option);
      });
      halfyearSelection.value = currentExamSemester;
      halfyearSelection.disabled = true;

      const saveButton = document.createElement("button");
      saveButton.innerText = "Speichern";
      saveButton.onclick = async () => {
        await changeGradePerStudent(currentExamId, studentExamGrade.studentId, gradeInput.value, currentExamSemester);
      }

      button.textContent = studentExamGrade.name + " - " + studentExamGrade.surname;
      button.onclick = () => {
        setGradeAlertInvisible();
        showGradeDetails(studentExamGrade.studentId);
        if (gradeInput.value === "") saveButton.disabled = true;
      }

      // Prüfung der Noteneingabe -> Nur Zahlen 1-6
      gradeInput.addEventListener("input", (e) => {
        setGradeAlertInvisible();

        if (e.target.value.length > 1) {
          e.target.value = e.target.value.slice(0, 1);
        }
        e.target.value = e.target.value
          .replace(/[^1-6]/g, "")
          .toUpperCase();

        if (e.target.value === "") {
          saveButton.disabled = true;

        } else {
          saveButton.disabled = false;
        }
      });

      halfyearSelection.addEventListener("change", (e) => {
        setGradeAlertInvisible();
      });

      const gradeLabel = document.createElement("label");
      gradeLabel.htmlFor = `grade-${studentExamGrade.studentId}`;
      gradeLabel.innerText = "Note"

      const halfyearLabel = document.createElement("label");
      halfyearLabel.htmlFor = `halfyear-${studentExamGrade.studentId}`;
      halfyearLabel.innerText = "Gültigkeits-Halbjahr"

      li.appendChild(button);

      gradeChangeArea.appendChild(gradeLabel);
      gradeChangeArea.appendChild(gradeInput);
      gradeChangeArea.appendChild(halfyearLabel);
      gradeChangeArea.appendChild(halfyearSelection);
      gradeChangeArea.appendChild(saveButton);
      li.appendChild(gradeChangeArea);

      examGradeList.appendChild(li);
    });
  }

  function fillSchoolyearDetails(schoolyear, schoolyearDetail) {
    schoolyearTitle.innerText = `Notenschluss für ${schoolyear}`;
    gradingDeadlineSemester1Date = new Date(schoolyearDetail.gradingDeadlineSemester1);
    gradingDeadlineSemester2Date = new Date(schoolyearDetail.gradingDeadlineSemester2);
    gradingDeadlineSemester1.innerText = `Halbjahr 1: ${gradingDeadlineSemester1Date.toLocaleDateString("de-DE", dateOptions)}`;
    gradingDeadlineSemester2.innerText = `Halbjahr 2: ${gradingDeadlineSemester2Date.toLocaleDateString("de-DE", dateOptions)}`;
    currentExamSemester = getSystemClock() > gradingDeadlineSemester1Date ? semesters[1] : semesters[0]
  }

  function clearExamDetail() {
    examDate.value = null;
    examRoomNumber.value = examRoomNumber.options[0].value;
    examStartTime.value = null;
    examEndTime.value = null;
  }

  function clearStudentDetail() {
    const studentEntries = examGradeList.querySelectorAll("li");
    studentEntries.forEach((entry) => {
      entry.style.backgroundColor = "white";
      const changeArea = entry.querySelector(`div[id="change-${entry.id}"]`);
      changeArea.style.display = "none";
    })
  }

  function showGradeDetails(idStudent) {
    const studentElement = examGradeList.querySelector(`li[id="${idStudent}"]`);
    const changeArea = studentElement.querySelector(`div`);
    const isAlreadyVisible = changeArea.style.display;
    clearStudentDetail();
    if (isAlreadyVisible !== "block") {
      changeArea.style.display = "block";
      studentElement.style.backgroundColor = "#2563EB";
    }
  }

  function enableStudentButtons() {
    editStudentButtons(false);
  }

  function disableStudentButtons() {
    editStudentButtons(true);
  }

  function editStudentButtons(option) {
    const studentList = examGradeList.querySelectorAll("li");
    studentList.forEach((li) => {
      const button = li.querySelector("button");
      const examSelected = li.querySelector("select").value;
      // Nur von disabled ändern, wenn es im aktuellen Semester ist
      if (currentExamSemester == examSelected) {
        button.disabled = option;
      } else {
        button.disabled = true;
      }
    });
  }

  function editSaveExamChangesLayout(option) {
    saveChangesBtn.disabled = option;
    examDate.disabled = option;
    examRoomNumber.disabled = option;
    examStartTime.disabled = option;
    examEndTime.disabled = option;
  }

  function disableSaveExamChangesLayout() {
    editSaveExamChangesLayout(true);
  }

  function enableSaveExamChangesLayout() {
    editSaveExamChangesLayout(false);
  }

  async function saveChanges() {
    await changeTeacherExamEntry(currentExamId, examDate.value, examStartTime.value, examEndTime.value, examRoomNumber.value);

    await loadData(false);

    const currentExam = document.getElementById(currentExamId);
    currentExam.onclick();
  }

  async function loadInitialData() {
    const classes = [{ name: "Allgemein" }, ...(await loadTeacherTestClasses(user.abbreviation))];
    fillClassList(classes);

    const roomnumbers = await loadRoomnumbers();
    fillRoomnumbers(roomnumbers);

    semesters = await loadSemesters();

    const today = getSystemClock();
    const schoolyear = getSchoolyear(today);
    const schoolyearDetail = await loadSchoolyearDetails(schoolyear);
    const gradingDeadlineSemester1 = new Date(schoolyearDetail.gradingDeadlineSemester1);
    const gradingDeadlineSemester2 = new Date(schoolyearDetail.gradingDeadlineSemester2);

    fillSchoolyearDetails(schoolyear, schoolyearDetail);

    if (today > gradingDeadlineSemester1) {
      dateFrom = getDateTimeString(gradingDeadlineSemester1);
      dateTo = gradingDeadlineSemester2;
    }
    else {
      dateFrom = await getStartOfSchoolyearFromDate(today);
      dateTo = gradingDeadlineSemester1;
    }

    loadData();
  }

  async function loadData(refreshStudents = true) {
    const exams = await loadTeacherExamEntries(user.abbreviation, dateFrom,
      getDateTimeString(dateTo), classList.value);
    fillExamTable(exams);

    if (classList.value !== "Allgemein" && refreshStudents) {
      const students = await loadStudentsPerClass(classList.value);
      fillExamGradeList(students);
    } else if (currentExamId === null) {
      examGradeList.innerHTML = "";
    }
  }

  saveChangesBtn.addEventListener("click", saveChanges);
  classList.addEventListener("change", async () => { await loadData(); currentExamId = null; clearExamDetail(); clearStudentDetail(); disableStudentButtons(); setAlertsInvisible(), disableSaveExamChangesLayout() });
  examChangeLayout.addEventListener("change", setExamAlertInvisible);
  examChangeLayout.addEventListener("input", setExamAlertInvisible);
  setAlertsInvisible();
  disableSaveExamChangesLayout();
  loadInitialData();
});
