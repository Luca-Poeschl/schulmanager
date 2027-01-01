// Klasse für Hilfsmethoden im Bereich Zeit/Datum

import { dateOptions, getSystemClock } from "./utils.js";

// Rechnet zur übergebenen Zeit die übergebene Anzahl an Minuten dazu und gibt diese zurück
const getTimeAfterMinutes = (timeString, minutesToAdd) => {
    const date = new Date(`1970-01-01T${timeString}:00Z`);
    date.setUTCMinutes(date.getUTCMinutes() + minutesToAdd);

    const hours = String(date.getUTCHours()).padStart(2, '0');
    const minutes = String(date.getUTCMinutes()).padStart(2, '0');

    return `${hours}:${minutes}`;
};

// Gibt die Kalenderwoche des übergebenen Datums zurück
function getCalendarWeek(date) {
    const dateObj = new Date(date.valueOf());

    // Den Donnerstag der aktuellen Woche finden:
    // (getDay: 0=So, 1=Mo...)
    // Die Formel verschiebt das Datum immer auf den Donnerstag dieser Woche
    // Für den Switch zwischen Jahren ist das wichtig, da die Regel ist, dass der 1. Donnerstag im Jahr immer in der 1. KW ist
    // (dateObj.getDay() || 7): Nimmt den aktuellen Tag und macht falls es Sonntag ist: getDay() = 0 => 7 für die Berechnung
    dateObj.setDate(dateObj.getDate() + 4 - (dateObj.getDay() || 7));

    // Den 1. Januar des entsprechenden Jahres festlegen
    const yearStart = new Date(dateObj.getFullYear(), 0, 1);

    // Differenz berechnen:
    // (dateObj - yearStart) gibt die Differenz in Millisekunden an
    // 86400000 ist die Anzahl der Millisekunden pro Tag (24h * 60m * 60s * 1000ms)
    // Wir teilen durch 7, um auf die Wochenanzahl zu kommen
    // Math.ceil rundet auf die nächste volle Woche auf
    return Math.ceil(((dateObj - yearStart) / 86400000 + 1) / 7);
}

// Gibt bei Samstag oder Sonntag den naechsten Montag zurueck, sonst das uebergebene Datum.
function getNextMondayIfWeekend(date) {
    const dateToCheck = new Date(date);
    const dayOfWeek = dateToCheck.getDay();

    if (dayOfWeek === 6) {
        dateToCheck.setDate(dateToCheck.getDate() + 2);
    } else if (dayOfWeek === 0) {
        dateToCheck.setDate(dateToCheck.getDate() + 1);
    }

    return dateToCheck;
}

// Gibt das Start- und Enddatum sowie die KW des uebergebenen Datums zurueck.
function getWeekRange(date) {
    const current = getNextMondayIfWeekend(date);
    const dayOfWeek = current.getDay(); // 0 (So) bis 6 (Sa)

    // Differenz zum Montag berechnen:
    // Wenn heute Sonntag (0) ist, müssen wir 6 Tage zurück
    // Ansonsten ziehen wir vom aktuellen Tag den (Wochentag - 1) ab.
    const diffToMonday =
        current.getDate() - (dayOfWeek === 0 ? 6 : dayOfWeek - 1);

    const monday = new Date(current.setDate(diffToMonday));

    const friday = new Date(monday);
    friday.setDate(monday.getDate() + 4);

    return {
        start: monday.toLocaleDateString("de-DE", dateOptions),
        end: friday.toLocaleDateString("de-DE", dateOptions),
        kw: getCalendarWeek(monday),
    };
}

// Gibt ein Datums-Objekt vom übergebenen String (deutsches Datumsformat) zurück
function getDateObjFromGermanDate(dateString) {
    const temp = dateString.split(".");
    return new Date(temp[2], temp[1] - 1, temp[0]); // -1 weil 0=Januar - 11=Dezember
}

// Berechnet das Query-Datum und die ausgewählte Kalenderwoche
function getQueryDateAndWeek(calendarWeekText, dateFromText, dateToText) {
    let date = getNextMondayIfWeekend(getSystemClock());
    const monday = getDateObjFromGermanDate(dateFromText.split(" ")[1]);
    const friday = getDateObjFromGermanDate(dateToText.split(" ")[1]);
    monday.setHours(0, 0, 0, 0);
    friday.setHours(0, 0, 0, 0);

    const selectedWeek = parseInt(calendarWeekText.replace("KW", "").trim());

    // Daten werden für den aktuellen Tag oder, falls ausserhalb dieser Woche, für den Montag der Woche geladen
    if (date < monday || date > friday) {
        if (selectedWeek === 1) {
            date = friday;
        } else {
            date = monday;
        }
    }

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const queryDate = getQueryDate(year,month,day)

    return { queryDate, selectedWeek };
}

function getQueryDate(year, month, day) {
    return `${year}-${month}-${day}`
}

// Berechnet das aktuelle Schuljahr anhand eines Datums
function getStartOfSchoolyearFromDate(date) { // Erwartet ein Date-Objekt
    const dateToSearch = getDateTimeString(date).split('T')[0];
    const dateParts = dateToSearch.split('-');
    const schoolyearReturn = dateParts[1] < 8 ? dateParts[0] - 1 : dateParts[0]

    return `${schoolyearReturn}-08-01T00:00:00`;
}

// Wandelt ein DateTime-Objekt in einen Zeitzonen neutralen String um
// Benötigt, damit wegen Zeitverschiebung nicht ausversehen ein falscher Tag zurückgegeben wird
function getDateTimeString(date) {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  
  return `${year}-${month}-${day}T00:00:00`;
}

// Gibt das Schuljahr des Datums zurück
function getSchoolyear(date){
    // Monat beginnt bei 0!!
    return date.getMonth() >= 7 ? date.getFullYear() + "/" + (date.getFullYear() + 1).toString().slice(2) :
    date.getFullYear() - 1 + "/" + (date.getFullYear()).toString().slice(2);
}

export { getTimeAfterMinutes, getCalendarWeek, getWeekRange, getDateObjFromGermanDate, getQueryDateAndWeek, 
    getStartOfSchoolyearFromDate, getDateTimeString, getSchoolyear, getQueryDate, getNextMondayIfWeekend }
