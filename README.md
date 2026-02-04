# Academic Project Team Management System (C#)

## 📌 Overview
This project is a simple C# console application that demonstrates **Object-Oriented Programming (OOP)** principles, including:

- Inheritance
- Aggregation
- Polymorphism

The system models an academic project team that consists of teachers and students.

---

## 🧩 Class Structure

### 🔹 Person (Base Class)
Represents a generic person.

**Properties:**
- `Name` (string)
- `Age` (int)

**Methods:**
- `GetDetails()` – Returns basic person details.

---

### 🔹 Teacher (Derived from Person)
Represents a teacher.

**Properties:**
- `Subject` (string)

**Methods:**
- Overrides `GetDetails()` to include subject information.

---

### 🔹 Student (Derived from Person)
Represents a student.

**Properties:**
- `Grade` (int)

**Methods:**
- Overrides `GetDetails()` to include grade information.

---

### 🔹 ProjectTeam
Represents a project team.

**Properties:**
- `TeamName` (string)
- `Teachers` (List of Teacher)
- `Students` (List of Student)

**Methods:**
- `AssignTeacher(Teacher teacher)`
- `AssignStudent(Student student)`
- `GetTeamDetails()` – Displays full team details.

---

## ▶️ Program Execution

The `Main` method demonstrates:
- Creating teachers and students
- Assigning them to a project team
- Displaying project team details

---

## 📤 Sample Output

```Project Team: Alpha Team
Teachers:

John Doe, Age: 45, Subject: Mathematics

Jane Smith, Age: 38, Subject: Physics
Students:

Alice Johnson, Age: 20, Grade: 90

Bob Brown, Age: 22, Grade: 85


```

## 🛠 Technologies Used
- C#
- .NET 8
- Console Application

---

## 🎯 Learning Objectives
- Apply inheritance in C#
- Understand aggregation relationships
- Practice polymorphism with overridden methods
- Build clean and structured OOP code

---

## 👩‍💻 Author
**Khlood Diaa**

---

## 📄 License
This project is for educational purposes.
