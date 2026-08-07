# HoodQuest

<a id="overview"></a>

## Overview

**HoodQuest** is a command-line based adventure game where the player controls "Little Red Riding Hood" and must navigate through a dangerous forest to reach Grandma's house (Node **V**) while avoiding the cunning Wolf.  

### Game Objective

- Guide Red Riding Hood from her starting position to Grandmother's house (Node V)
- Avoid being caught by the Wolf
- Earn the highest score by following optimal paths
- Compete with other players through the leaderboard system

---

## Table of Contents

- [Overview](#overview)
- [Project Structure](#project-structure)
- [Key Features](#key-features)
- [Game Map](#game-map)
- [Leaderboard](#leaderboard)
- [Game Guide](#game-guide)
- [How It Works](#how-it-work)
- [Technical Details](#technical-details)
- [Installation & Setup](#installation-setup)



<a id="project-structure"></a>

## Project Structure

This project follows the **Model-View-Controller (MVC)** architectural pattern to ensure a clean separation of concerns, maintainability, and scalability.

```
HoodQuest/
│
├──HoodQuest/
│   │ 
│   ├──Core/
│   │    ├──Algorithms/  
│   │    │   ├──AStar.cs  
│   │    │   ├──BFS.cs
│   │    │   └──Dijkstra.cs
│   │    │
│   │    ├──DataStructures/
│   │    │   ├──BST.cs  
│   │    │   ├──HashTable.cs
│   │    │   ├──MyStack.cs
│   │    │   └──MaxHeap.cs
│   │    │
│   │    └──Graph/
│   │        ├──Edge.cs
│   │        └──Graph.cs
│   │   
│   ├──Data/
│   │    ├──DataBase/  
│   │    │   └──DatabaseManager.cs
│   │    │
│   │    ├──Models/
│   │    │   ├──User.cs  
│   │    │   └──GameState.cs
│   │    │
│   │    └──Repositories/
│   │       └──UserRepository.cs
│   │ 
│   ├──Game/
│   │    ├──Dice.cs  
│   │    ├──GameManager.cs
│   │    ├──Player.cs
│   │    ├──UndoManager.cs
│   │    └──Wolf.cs
│   │  
│   ├──Helpers/
│   │    ├──Constants.cs
│   │    └──Hashing.cs
│   │
│   ├──UI/
│   │    ├──GameDisplay.cs
│   │    └──MenuManager.cs
│   │ 
│   ├──screenshots
│   │   ├── GameMap.png
│   │   └── LeaderBoard.png
│
├──.gitignore
│
├──.gitattributes
│  
├──HoodQuest.slnx
│  
└──README.md

```

<a id="key-features"></a>

## Key Features

### User Management

- **Secure Authentication**: Create accounts with hashed passwords
- **Database Storage**: User data automatically save to database
- **Score Tracking**: Individual player scores maintained across sessions

---

### Advanced Algorithms

| Algorithm | Purpose | Application |
|-----------|---------|-------------|
| **Dijkstra** | Shortest path finding | Recommends optimal route to destination |
| **A*** | Heuristic-based pathfinding | Smarter route recommendation with estimated distances |
| **BFS** | Breadth-first search | Wolf movement towards player |

---

### Data Structures

| Structure | Usage |
|-----------|-------|
| **BST** | Fast user search and score updates |
| **MaxHeap** | Leaderboard (top player display) |
| **Password Hashing** | Secure password storage |
| **Stack** | Undo functionality (move history) |

---

### Game Mechanics

- **Turn-based Movement**: Player moves first, then Wolf
- **Dice-based Wolf Movement**: Wolf moves only on even dice rolls (50% chance)
- **Smart Scoring System**:
  - Follow recommended path: **+3 points**
  - Choose alternative path: **+1 point**
  - Reach Grandma's house: **+5 points**
  - Undo a move: **-2 points**
- **Interactive Map**: Color-coded display showing player and wolf positions

---

<a id="game-map"></a>

## Game Map

### In-Game Map Display

![Game Map](HoodQuest/ScreenShots/GameMap.png)

---

<a id="leaderboard"></a>

## Leaderboard Preview

![Leaderboard](HoodQuest/ScreenShots/LeaderBoard.png)

*The leaderboard displays the player with the highest score, fetched efficiently using the MaxHeap data structure.*

---

<a id="game-guide"></a>

## Game Guide

### Main Menu Options

| Option | Description |
|--------|-------------|
| **1** | Create New User Account |
| **2** | Login to Existing Account |
| **3** | View Leaderboard |
| **4** | Check User Score |
| **5** | Exit Game |

---  

<a id="how-it-work"></a>

## How It Works

### Pathfinding Visualization

When a player enters the game, the system compares the results of the A* algorithm and the Dijkstra algorithm, sees which one is shorter, and presents the result as a guided path.

---

<a id="technical-details"></a>

## Technical Details

### Dijkstra's Algorithm

Dijkstra's algorithm is a classic graph search algorithm that solves the single-source shortest path problem for a graph with non-negative edge weights. In HoodQuest, it is used to calculate the guaranteed shortest path from the player's current position to Grandma's house (Node V). It explores all reachable nodes, systematically assigning cumulative distances to each vertex until the destination is reached. This ensures that the recommended path provided to the player has the absolute minimum total weight (distance), regardless of the wolf's position, giving the player a safe and optimal route to follow.

### A* Algorithm

A* (A-Star) is a heuristic-based pathfinding algorithm that extends Dijkstra's approach by using an evaluation function to estimate the cost from a given node to the destination. In HoodQuest, it uses the Euclidean distance as a heuristic to prioritize nodes that are geographically closer to Grandma's house. By combining the actual traveled cost (gScore) with the estimated remaining cost (heuristic), A* often converges to the optimal solution much faster than Dijkstra. This makes it ideal for providing quick, intelligent route recommendations to the player while still guaranteeing the shortest path under the admissible heuristic.

### BFS Algorithm

Breadth-First Search (BFS) is a graph traversal algorithm that explores nodes level by level, guaranteeing the shortest path in terms of the number of edges (unweighted). In HoodQuest, BFS is specifically utilized for the enemy AI (Wolf movement). When activated (based on a dice roll), the wolf uses BFS to find the shortest edge-based path to the player's current position. It returns the immediate next node the wolf should move to, ensuring the wolf relentlessly chases the player step-by-step through the forest. This creates a challenging dynamic where the player must constantly outmaneuver the pursuing wolf.

---

<a id="installation-setup"></a>

## Installation & Setup

### Prerequisites

- [**Git**](https://git-scm.com/install/) -> to clone the codes
- [**.NET SDK**](https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/sdk-10.0.302-windows-x64-installer/) -> to run the project
- **Terminal/Command Prompt** with ANSI color support - for colored display

---

### Installation & Run

```bash
git clone [url]    // Clone the repository
cd HoodQuest
dotnet add package Microsoft.Data.Sqlite   // Download sqlite nuget package   
dotnet run         // Run the game
```
---
