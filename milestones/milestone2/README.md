# Milestone 2: Playable Game – Minesweeper Web Application

**Group Members:** Dorion Boesch, Ian McConihay, Oluwaseun Akerele, Seline Bowens  
**College of Science, Engineering and Technology, Grand Canyon University**  
**Programming in C# III**  
**Instructor:** Bradley Mauger  
**Date:** October 26, 2025  

---

## Introduction

Milestone 2 transforms the Minesweeper web application from a basic authentication system into a fully functional, interactive game. Building upon the login, registration, and session management features from Milestone 1, this milestone adds the complete gameplay layer including dynamic board generation, randomized mine placement, recursive cell reveals, scoring, and win/loss detection. The project leverages ASP.NET Core MVC principles to tightly integrate the back-end logic with front-end presentation, using services to manage game state and Razor views to render responsive UI elements.  

A custom **`game.css`** file was added to implement sprite-based visuals for the board, bringing the game to life with distinct tile states for numbers, mines, empty spaces, and hidden cells. This styling ensures compliance with the assignment’s requirement to apply external assets and visual scaling standards.

---

## Screencast

**Watch the Playable Minesweeper Demo:**  
[**Loom Screencast – Milestone 2 Part 1**](https://www.loom.com/share/a4cd9dd1f3f448f4910f6c5738cb2699) 

[**Loom Screencast – Milestone 2 Part 2**](https://www.loom.com/share/63668cf574364f85934116babd1c8586)

### What the Screencast Demonstrates
- Logging in and navigating to the **Start Game** page  
- Selecting custom board size and difficulty  
- Rendering of the Minesweeper grid using sprite-based tiles  
- Left-click reveals and recursive expansion of zero-value cells  
- Automatic win/loss detection with score calculation  
- Display of final score and restart options  

---

## Summary of Changes

| Feature / Component | Description | Status |
|---------------------|-------------|---------|
| `GameController` | Handles game creation, board rendering, click logic, and routing to win/loss pages. | Completed |
| `GameService` | Core business logic for generating the board, placing mines, computing neighbors, and recursive reveal behavior. | Completed |
| `GameState` / `Cell` Models | Represent complete game state, including cell metadata (mine, revealed, neighbor count). | Completed |
| Razor Views (`Board`, `Win`, `Loss`) | Dynamically render the grid with buttons and display visual feedback for win/loss. | Completed |
| Session Integration | Ensures that only authenticated users can access their own games. | Completed |
| Scoring System | Computes final score based on time, board size, and difficulty level. | Completed |
| **`game.css` and Sprite Assets** | Implements tile images for numbers, mines, and hidden states using a sprite sheet (`/img/minesweeper.png`). Meets the aesthetic and layout requirements in the milestone instructions. | Completed |

---

## Screenshots

### Figure 1: Start Game
![Start_Game](./media/Start_Game.PNG)  
- Start Game page where the user selects board size and difficulty before beginning a session.

### Figure 2: Board Setup
![Board_Size](./media/Board_Size.PNG)  
- Generated Minesweeper board after game initialization (5x5 example).

### Figure 3: Reveal Action
![Reveal](./media/Reveal.PNG)  
- Showing the recursive reveal of non-mine cells and visible neighboring counts.

### Figure 4: Win Screen
![You_Win](./media/You_Win.PNG)  
- Win page displaying the calculated score and a replay option.

### Figure 5: Game Over
![Game_Over](./media/Game_Over.PNG)  
- Loss screen triggered when a mine is revealed.


---

## Functional Requirements Covered

| ID | Requirement |
|----|-------------|
| FR01 | Integrate full Minesweeper game logic within the MVC architecture. |
| FR02 | Dynamically render a 2D grid of cells using Razor. |
| FR03 | Process cell interactions via POST events from the UI. |
| FR04 | Provide separate Win and Loss pages with proper navigation. |
| FR05 | Restrict access to the game board using session-based authorization. |
| FR06 | Compute a performance score using time, board size, and difficulty. |
| FR07 | Apply CSS and sprite-based images for visual scaling and feedback. |

---

## Known Issues / Limitations

| ID | Issue | Description |
|----|--------|-------------|
| KI01 | In-Memory Persistence | Game data resets when the application restarts; persistence will be added in Milestone 4. |
| KI02 | No Right-Click Flags | Flagging will be implemented in Milestone 3 using AJAX and JavaScript right-click events. |
| KI03 | Limited Visual Feedback | Current CSS is functional; future versions will add transitions and additional animations. |

---

## Lessons Learned

- **Sprite-based styling integration:** Implementing a CSS-driven sprite sheet improved understanding of relative positioning and asset scaling.  
- **Layered architecture:** Separating logic across controller, service, and model layers simplified debugging and maintenance.  
- **Recursive algorithms:** Building the flood-fill reveal logic reinforced algorithmic thinking and control flow design.  
- **Session control:** Managing access and ownership through session variables ensured proper player restriction.  
- **Incremental testing:** Isolating and verifying each step (mine placement, neighbor counting, click response) produced a stable final build.  

---

## Conclusion

Milestone 2 successfully elevates the Minesweeper web app into a fully interactive experience, blending server-side logic with a visually dynamic front end. The inclusion of `game.css` and sprite-based tile assets fulfills the project’s aesthetic and functional goals, while maintaining clean MVC separation and session-based access control. This milestone demonstrates a cohesive blend of C# back-end programming, front-end design, and game logic establishing a strong foundation for the AJAX updates and persistent storage features to come in Milestones 3 and 4.

---
