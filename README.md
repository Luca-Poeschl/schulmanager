# Schulmanager Dokumentation 

## Was ist der Schulmanager?
Der **Schulmanager** ist eine zentrale Plattform zur digitalen Organisation des Schulalltags. 

Er stellt folgende Funktionalitäten bereit:
* **Login**: Simpler Anmeldevorgang als Schüler/Lehrer/Administrator.
* **Dashboard**: Übersichtliche Darstellung des heutigen Stundenplanes und bevorstehender Prüfungen und Termine.
* **Stundenplan**: Einsicht in Unterrichtszeiten und Räume, sowie anstehender Prüfungen und Termine.
* **Schüler - Notenübersicht**: Transparente Übersicht über den aktuellen Leistungsstand mit Funktion zur Simulation von Wunschnoten.
* **Lehrer - Prüfungsmanagement**: Verwalten von Prüfungen und Eintragen der Noten der Schüler.
* **Administrator - Management**: Definieren der Notenschlüsse und anlegen von Prüfungen für Lehrer.

---

## Anleitung zum Betrieb

### Klonen des Ordners
1. Kopieren der SSH-URL aus GitLab
2. CMD in entsprechendem Ordner öffnen
3. `git clone {ssh-url}` ausführen

### JetBrains Rider
1. Öffnen des Backend-Ordners
2. In `Backend/Schulmanager/Schulmanager.WS/.env.example`:
   * `DEINUSER` mit Datenbank-Benutzernamen ersetzen
   * `DEINPASSWORT` mit Datenbank-Passwort ersetzen
   * `LDAP_DOMAIN`mit LDAP Domain ersetzen
   * `LDAP_PORT`mit LDAP Port ersetzen
   * `LDAP_LOGIN` mit LDAP Login ersetzen
   * `LDAP_PASSWORD` mit LDAP Passwort ersetzen
3. `.env.example`-Datei in `.env` umbenennen
4. Starten des Webservers in `Program.cs`

<img src="./doku/bilder/webserver_starten.png" width="300" alt="Webserver starten">

### Visual Studio Code
1. Öffnen des Frontend-Ordners
2. Installieren der Live Server-Extension

<img src="./doku/bilder/live_server_extension.png" width="300" alt="Live Server Extension">

3. Starten des Live-Servers

<img src="./doku/bilder/live_server_starten.png" width="300" alt="Live Server starten">

### Stack
* [Verwendeter Stack](./doku/stack.md)

---

## Anleitung zur Bedienung

### Login

* Simple Anmeldung mit Benutzername & Passwort

<img src="./doku/bilder/login.png" width="200" alt="Login-Feld">

---

### Dashboard

* Übersicht über den heutigen Tag

<img src="./doku/bilder/dashboard_ausgefuellt.png" width="500" alt="Dashboard ausgefüllt">

---

### Stundenplan

* Stundenplan wählen

<img src="./doku/bilder/header_stundenplan.png" width="200" alt="Header Stundenplan">

* Klasse auswählen

<img src="./doku/bilder/klasse_waehlen.png" width="200" alt="Klasse wählen">

* Stundenplan, anstehende Prüfungen und anstehende Termine werden geladen

<img src="./doku/bilder/stundenplan_ausgefuellt.png" width="500" alt="Stundenplan ausgefüllt">

* Pfeil-Buttons klicken, um Daten für vergangene/zukünftige Wochen zu sehen

<img src="./doku/bilder/pfeilbutton_showcase.png" width="500" alt="Pfeil-Buttons">

* Klick auf Termine, um Details anzuzeigen

<img src="./doku/bilder/termine_details.png" width="200" alt="Termin Details">


#### Als Lehrer:

* Wechsel zwischen Lehrer- und Schüleransicht

<img src="./doku/bilder/stundenplan_uebersichten_wechseln.png" width="200" alt="Übersichten wechseln">

---

### Schüler - Notenübersicht

* Noten wählen

<img src="./doku/bilder/header_noten.png" width="200" alt="Header Noten">

* Klasse auswählen

<img src="./doku/bilder/schuelerklasse_waehlen.png" width="200" alt="Schüler/Klasse wählen">

* Notenverwaltung wird geladen

<img src="./doku/bilder/notenmanager_ausgefuellt.png" width="500" alt="Notenverwaltung ausgefüllt">

* Neben feststehenden Noten können eigene "Visualisierungs-Noten" hinzugefügt werden

<img src="./doku/bilder/visualisierungsnote_hinzufuegen.png" width="300" alt="Visualisierungsnote hinzufügen">

* Diese simulieren den voraussichtlichen/gewünschten Notenstand

<img src="./doku/bilder/visualisierungsnote_ausgefuellt.png" width="500" alt="Visualisierungsnote ausgefüllt">

* Aktivieren/Deaktivieren des Bearbeitungsmodus

<img src="./doku/bilder/bearbeitungsmodus_switch.png" width="200" alt="Bearbeitungsmodus aktivieren/deaktivieren">

---

### Lehrer - Prüfungsmanagement

* Klasse/Allgemein wählen

<img src="./doku/bilder/lehrer_management_klasse_waehlen.png" width="200" alt="Klasse/Allgemein wählen">

* Prüfung wählen

<img src="./doku/bilder/lehrer_management_pruefung_waehlen.png" width="200" alt="Prüfung wählen">

* Prüfung konkretisieren

<img src="./doku/bilder/lehrer_management_pruefung_konkretisieren.png" width="500" alt="Prüfung konkretisieren">

* Noten der Schüler eintragen

<img src="./doku/bilder/lehrer_management_noten_eintragen.png" width="500" alt="Noten der Schüler eintragen">

---

### Administrator - Management

* Notenschlüsse des nächsten Schuljahrs definieren

<img src="./doku/bilder/admin_management_notenschluesse_definieren.png" width="200" alt="Notenschlüsse definieren">

* Prüfungen für Lehrer anlegen

<img src="./doku/bilder/admin_management_pruefungen_anlegen.png" width="200" alt="Prüfungen anlegen">