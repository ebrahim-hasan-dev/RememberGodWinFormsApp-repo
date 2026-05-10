# Tasbih Reminder App 📿
A lightweight, efficient Windows desktop utility built with **C# WinForms** and **.NET Framework**. This application is designed to remind users of "God" (Remembrance) at specific intervals while running discreetly in the background.

## 🌟 Key Features

*   **System Tray Operation:** The app stays hidden from the Taskbar and screen, operating purely through the System Tray (Notification Area).
*   **Customizable Intervals:** Users can select reminder frequencies using Radio Buttons:
    *   5, 10, 15, 20, 30, or 60 minutes.
*   **Dynamic Notifications:** Uses `NotifyIcon` to display different remembrance messages periodically.
*   **Persistent Performance:** Custom closing logic ensures the app remains active in the background unless the system is shutting down.
*   **One-Click Access:** Simply click the notification balloon to bring up the settings dashboard.
*   **Data Persistence:** A variable of type byte and scope user was created in `Properties.Settings` to store the last time the user selected and when the computer is restart. The program is saved with the last settings chosen by the user.  

## 🛠️ Built With

*   **IDE:** Visual Studio 2022
*   **Language:** C#
*   **Framework:** .NET Framework
*   **UI Library:** Windows Forms (WinForms)

## ⚙️ Technical Implementation

The project focuses on practical desktop application controls and events:

### 1. Notification & Background Logic
*   **`NotifyIcon`:** Managed the tray icon and the `BalloonTip` display.
*   **`BalloonTipClicked` Event:** Used to restore the hidden form when the user interacts with the notification.

### 2. Timer & Intervals
*   **`Timer.Tick` Event:** Periodically checks the time and triggers the reminder based on the user's selected `RadioButton` value.

### 3. Smart Form Management
*   **`FormClosing` Event:** The application intercepts the close command:
    *   If the reason is `WindowsShutDown`, the app closes normally.
    *   Otherwise, the event is canceled, and the form is hidden to keep the background process alive.

---

## 👤 About the Author

**Ebrahim Hasan**
A passionate Software Developer with a solid foundation in Computer Science. My journey started with learning the basics of the C++ language (Functional programming), then mastering **Algorithms, Object Oriented Programming and Data Structures** in C++, then learning C#, .NET and SQL Server Database, which paved the way for building complex systems using **C# and .NET**.

* **Expertise:** Desktop Applications (WinForms), SQL Server Database Design, and Logic Automation.
* **Key Projects:** Driver License Management System, Code Generator Tool.
* **Current Goal:** Transitioning into Web Full-stack Development (C#/.NET Backend).

---
📫 **Connect with me:**
* 📧 **Email:** [ebrahim.hasan.dev@gmail.com](mailto:ebrahim.hasan.dev@gmail.com)
* 💼 **LinkedIn:** [Your Profile Name](https://linkedin.com/in/ebrahim-hasan-dev)
