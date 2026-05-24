# 3-Tier Contacts Management System 📱

A modular Contacts Management System built using the Three-Tier Architecture pattern. This project was developed as a practical application during the Programming Advices (Abu-Hadhoud) roadmap to master scalable software design and separation of concerns.

The core power of this architecture is Code Reusability: one shared backend (Data & Business layers) is capable of serving two completely different user interfaces (Console & Windows Forms).

---

## 🏗️ Architecture & Component Layers

The application is strictly divided into three decoupled layers:

1. Data Access Layer (DAL): Handles all direct communication with the data source, performing raw CRUD operations.
2. Business Logic Layer (BLL): Acts as an intermediary; mediates data validation, business rules, and bridges the DAL with the UI.
3. Presentation Layer (PL): Completely decoupled from the data logic, featuring two distinct UI implementations in this repository:
   * 🖥️ ContactsConsoleView: A lightweight CLI application for terminal interfaces.
   * 🎨 ContactsFormsView: An interactive desktop GUI built with Windows Forms.

---

## 🛠️ Key Concepts Applied
* Separation of Concerns (SoC): Modifying the presentation layer requires zero changes to the underlying business or data logic.
* Code Reusability: The exact same business logic drives both the terminal and the desktop applications.
* Object-Oriented Programming (OOP): Robust utilization of classes, methods, and encapsulation.

---

## 🚀 Technologies Used
* Language: C#
* UI Frameworks: Windows Forms & Console App
* Architecture: 3-Tier Architecture
* Roadmap: Programming Advices (Dr. Mohammed Abu-Hadhoud)

---

## 📄 License
This project is for educational and practice purposes.
