# 🚀 Elevator Control System

## Overview

A .NET 8-based elevator control system that simulates multi-elevator operations in a building. The system handles elevator requests, assigns optimal elevators, and simulates real-time movement. Supports both Web API and Console App interfaces.

## ✨ Features

🏢 **Multi-Elevator Management** – Supports configurable number of elevators (default: 4)

🏬 **Configurable Building** – Customizable floors (default: 10 floors)

🔄 **Smart Request Handling** – Processes internal and external elevator requests

🎯 **State Pattern Implementation** – Elegant state management (Idle, MovingUp, MovingDown)

⚙️ **Real-time Movement Simulation** – Async movement with configurable timing

📊 **Dual Interface** – Choose between Web API or Console App

🔍 **Comprehensive Monitoring** – Real-time elevator status and queue tracking

✅ **Unit Tested** – Core logic verified with xUnit

## 🧰 Tech Stack

- **Backend**: .NET 8, C#
- **Architecture**: Clean Architecture, State Pattern
- **Testing**: xUnit
- **Dependency Injection**: .NET Generic Host
- **Logging**: Microsoft.Extensions.Logging

## 🏗️ System Architecture
+-------------------+ +-------------------+
| Console App | | Web API |
| (Interactive) | | (REST Endpoints)|
+-------------------+ +-------------------+
| |
+-----------+ +-----------+
| |
+-------------------+
| Elevator |
| Service Layer |
+-------------------+
|
+-----------+-----------+
| |
+-------------------+ +-------------------+
| State Pattern | | Elevator |
| (Idle/Up/Down) | | Core Logic |
+-------------------+ +-------------------+
| |
+-------------------+ +-------------------+
| Background | | Building & |
| Service | | Elevator Models |
| (Movement) | +-------------------+
+-------------------+


📝 Project Structure


ElevatorControlSystem/
├── Core/
│   ├── Models/          # Elevator, Building, Enums
│   ├── States/          # State pattern implementations
│   ├── Services/        # Core business logic
│   └── Dtos/           # Data transfer objects
├── WebApi/             # REST API interface
├── ConsoleApp/         # Console interface
└── Tests/              # Unit tests

🔄 Request Flow

Request Received → API/Console input

Validation → Floor and direction validation

Elevator Selection → Smart algorithm picks optimal elevator

Queue Management → Request added to appropriate queue

Movement Processing → Background service handles execution

State Updates → Real-time status reflects changes
