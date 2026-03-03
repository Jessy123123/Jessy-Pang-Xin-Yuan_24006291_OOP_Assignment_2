# 🎮 C# Deep Sea Adventure – OOP Assignment 2

## 📚 Course Information
Course: TEB1043 Object Oriented Programming  
Semester: January 2026  
Student Name: Jessy Pang Xin Yuan  
Student ID: 24006291  

---

## 📌 Project Overview

C# Deep Sea Adventure is a console-based educational game designed to help beginner programmers improve their understanding of C# syntax and programming logic.

The application simulates a 2D obstacle-based learning environment where players answer C# quiz questions within a time limit. The system integrates object-oriented programming concepts such as encapsulation, inheritance, abstraction, and composition.

This project focuses on implementing the UML class design using proper C# OOP practices.

---

## 🎯 Objectives

- Apply encapsulation principles using private fields and public properties
- Implement class relationships based on UML design
- Demonstrate object interaction in a structured system
- Simulate level-based gameplay with timer control

---

## 🧱 System Structure

The system consists of the following main classes:

### 1️⃣ GameManager
Controls overall game flow, manages player, levels, and timer.

### 2️⃣ Player
Represents the user-controlled character.  
Handles movement and player state.

### 3️⃣ GameLevel (Abstract Class)
Defines common properties for all levels.

### 4️⃣ BeginnerLevel
Inherits from GameLevel and represents the beginner stage.

### 5️⃣ AdvancedLevel
Inherits from GameLevel and represents the advanced stage.

### 6️⃣ Quiz
Manages quiz questions, answer checking, and hints.

### 7️⃣ Timer
Controls the countdown timer for each level.

---

## 🛠 Technologies Used

- C#
- .NET Console Application
- Object-Oriented Programming Concepts

---

## 🚀 How to Run

1. Open the solution in Visual Studio
2. Build the project
3. Run the program
4. Follow the console instructions

---

## 📖 OOP Concepts Demonstrated

- Encapsulation (private fields + public properties)
- Inheritance (BeginnerLevel & AdvancedLevel inherit GameLevel)
- Abstraction (GameLevel as abstract class)
- Composition (GameManager contains Player, Timer, GameLevel)
