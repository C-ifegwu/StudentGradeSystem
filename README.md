# Student Grade Management System

This project implements a Student Grade Management System using C# with both a console-based interface and a Windows Forms (WinForms) graphical user interface (GUI).

## Features

The application supports the following functionalities:

*   **Add/Update Student:** Add a new student with their name and grade, or update an existing student's grade.
*   **Display All Students:** View a list of all registered students along with their respective grades and grade categories.
*   **Search for a Student:** Search for a student by name and display their grade.
*   **Calculate Average Grade:** Compute and display the average grade of all students.
*   **Find Highest and Lowest Grades:** Identify and display the highest and lowest grades, along with the names of students who achieved them.
*   **Error Handling:** Robust error handling for invalid inputs and non-existent student searches.

## Technical Details

*   **Language:** C#
*   **Framework:** .NET 8.0
*   **Data Structure:** `Dictionary<string, int>` to store student names and grades.
*   **User Interface:**
    *   Console Application
    *   Windows Forms (WinForms) Application
*   **Concepts Applied:** Data structures, control flow, functions, exception handling, enums.

## How to Run the Application

### Prerequisites

*   .NET SDK 8.0 or higher installed.

### Running the Console Application

1.  Navigate to the `StudentGradeSystem.Console` directory:
    ```bash
    cd StudentGradeSystem/StudentGradeSystem.Console
    ```
2.  Run the application:
    ```bash
    dotnet run
    ```

### Running the Windows Forms (WinForms) Application

1.  Navigate to the `StudentGradeSystem.UI` directory:
    ```bash
    cd StudentGradeSystem/StudentGradeSystem.UI
    ```
2.  Run the application:
    ```bash
    dotnet run
    ```

## Project Structure

```
StudentGradeSystem/
├── StudentGradeSystem.sln
├── StudentGradeSystem.Console/
│   ├── StudentGradeSystem.Console.csproj
│   └── Program.cs
├── StudentGradeSystem.UI/
│   ├── StudentGradeSystem.UI.csproj
│   ├── Program.cs
│   ├── MainForm.cs
│   └── MainForm.Designer.cs
└── README.md
```

## Error Handling Examples

*   **Invalid Grade Input:** If a user enters non-numeric input or a grade outside the 0-100 range, the system will display an error message and prompt for valid input.
*   **Student Not Found:** When searching for a student who does not exist in the system, an appropriate "Student not found" message will be displayed.

## Grade Categories

Grades are categorized as follows:

| Grade Range | Category     |
| :---------- | :----------- |
| 90-100      | Excellent    |
| 80-89       | Good         |
| 70-79       | Satisfactory |
| 60-69       | Poor         |
| 0-59        | Fail         |
