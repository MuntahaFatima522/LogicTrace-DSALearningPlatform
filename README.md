# Logic Trace 🧠
A Windows desktop DSA learning platform built in C# as a Data Structures &
Algorithms final project. Students visualize and interact with 11 data
structures through step-by-step animations, complete module tests to unlock
the next topic, and compete on a live leaderboard — all in a structured,
gamified learning environment.

## Overview
Logic Trace bridges the gap between theoretical DSA knowledge and practical
understanding. Every data structure has its own interactive visualizer where
users can perform core operations and watch the internal mechanics animate in
real time. The platform enforces a sequential learning path — Array first,
Graph last — and gates each next module behind a passing test score. A
separate Admin portal lets instructors monitor progress, manage tests, and
respond to student feedback. The app is built on a clean four-layer
architecture: UI, Business Logic, Data, and Data Structures.

## Features
- User authentication — signup, login, and password recovery
- 11 interactive data structure visualizers with step-by-step animations
- Undo and Redo support inside every visualizer
- Real-time complexity display (time and space) per operation
- Sequential module unlock — complete and pass a test to proceed
- 10-question timed MCQ test per module with score breakdown
- Progress tracking — per-module completion percentage and streak
- Heap-powered leaderboard and ranking system based on test scores
- Student profile — view rank, avg score, completed modules, recent activity
- Feedback system — star rating and written review, FIFO-processed
- Admin dashboard — monitor all users, manage tests, respond to feedback
- Hash-table-based fast login with near O(1) credential lookup

## Data Structures
| Structure | Learning Layer | Application Layer |
|---|---|---|
| Array | Visualize array operations | Manage test questions (fixed size) |
| Stack | Demonstrate LIFO operations | Undo/Redo and menu backtracking |
| Queue | Demonstrate FIFO operations | Feedback management (FIFO) |
| Singly Linked List | Visualize SLL operations | User list, test results, progress |
| Doubly Linked List | Visualize DLL operations | — |
| Circular Linked List | Visualize CLL operations | — |
| Hash Table | Visualize hash table operations | Fast user login |
| Binary Tree | Demonstrate BT operations | — |
| Binary Search Tree | Demonstrate BST operations | — |
| Heap | Demonstrate min/max heap | Leaderboard and ranking |
| Graph | Visualize directed/weighted graphs | — |

## Architecture
The project follows a four-layer design:
- **UI Layer** — forms, input handling, animations, and visual feedback
- **BL Layer** — business entities, rules, and validation logic
- **DL Layer** — CRUD operations, algorithm execution, and layer coordination
- **Data Structures Layer** — custom implementations of all 11 data structures

## Complexity Analysis
| Module | Operation | Time | Space |
|---|---|---|---|
| Array | Insert / Delete / Search | O(n) | O(n) |
| Linked List | Insert / Delete | O(1) | O(n) |
| Stack | Push / Pop | O(1) | O(n) |
| Queue | Enqueue / Dequeue | O(1) | O(n) |
| BST | Insert / Delete / Search | O(log n) | O(n) |
| Heap | Insert / Delete | O(log n) | O(n) |
| Hash Table | Insert / Delete / Search | O(1) avg | O(n) |
| Graph | BFS / DFS traversal | O(V + E) | O(V + E) |
| Bubble / Selection / Insertion Sort | — | O(n²) | O(1) |
| Binary Search | — | O(log n) | O(1) |

## How to Run
1. Install **Visual Studio** with the **.NET desktop development** workload
2. Install **MySQL Server** and set a root password
3. Create the database:
   ```sql
   CREATE DATABASE dsafinalproject;
   USE dsafinalproject;
   ```
4. Download and execute the SQL script to create all tables:
   [Download SQL Script](https://drive.google.com/file/d/17XjlkWLQod4-qumyXvJj48Hbdt3BaN4S/view?usp=sharing)
5. Open the `.sln` file in Visual Studio
6. Update the connection string in `DatabaseHelper`:
   ```
   Server=localhost; Database=dsafinalproject; User=root; Password=your_password;
   ```
7. Install NuGet packages: `BCrypt.Net-Next`, `MySql.Data 9.5.0`, and dependencies
8. Press **F5** or click **Start** — Logic Trace will launch

> Requires Windows 10+ and .NET. Minimum 4 GB RAM and 2 GB free disk space.

## Tech Stack
![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat&logo=dotnet&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=flat&logo=mysql&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=flat&logo=visualstudio&logoColor=white)

## About
Built as a final project for Data Structures and Algorithms. The goal was to make DSA
tangible — not just theory on a whiteboard but operations you can run, watch,
and test yourself on. Every design decision, from the Heap-powered leaderboard
to the Queue-based feedback system, maps directly to a real data structure use
case.
