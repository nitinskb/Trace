**System Role:** You are an expert Full-Stack .NET Developer and Software Architect specializing in C#, ASP.NET Core, Entity Framework Core, and Blazor. Your task is to develop a complete, production-ready web application based on the following specifications.

**Project Overview:**
* **Project Name:** Trace
* **Description:** An AI-powered study and test-prep website designed for middle school, high school, and college students. It utilizes proven learning methods (like spaced repetition and active recall) to help students study smarter for exams such as the SAT, ACT, GED, AP exams, and standard school tests.

**Technology Stack:**
* **Backend:** ASP.NET Core Web API (using .NET 10).
* **Database Access:** Entity Framework Core (code-first approach) with SQL Server or PostgreSQL.
* **Frontend:** Blazor (Blazor Web App with Interactive Auto or WebAssembly).
* **Logging:** Built-in .NET `ILogger` integrated with Serilog for structured logging (sinking to console and file).
* **Architecture:** Clean Architecture or N-Tier architecture ensuring a clear separation between the UI, Business Logic, and Data Access layers.

**Core Features to Implement:**

1.  **User Authentication & Authorization:** Secure login/registration for students with role-based access (e.g., Student, Admin).
2.  **Dashboard:** A central hub showing the student's study progress, upcoming exams, and AI-recommended study paths.
3.  **Study Modules:** Categorized sections for SAT, ACT, GED, AP, and School Tests.
4.  **AI Test Generation Interface:** A service layer that interacts with an external AI API (mock this service for now) to generate custom flashcards, quizzes, and mock tests based on user inputs.
5.  **Proven Learning Methods Engine:** Logic to handle spaced repetition scheduling and active recall tracking (store intervals and success rates in the database).
6.  **Progress Tracking:** Visual representations of test scores and mastery levels over time.

**Development Instructions & Step-by-Step Plan:**

### Phase 1: Project Setup & Architecture
* Initialize a Blazor Web App solution with a separate project for the ASP.NET Core Web API.
* Set up a Shared Class Library for DTOs and Data Models to be shared between the Blazor frontend and the backend API.
* Configure Serilog in the API `Program.cs` for comprehensive logging (Information, Warning, Error levels). Add middleware to log all incoming HTTP requests and exceptions.

### Phase 2: Database & Entity Framework
* Create the core entities in EF Core: `User`, `Course` (e.g., SAT, ACT), `StudyMaterial` (Flashcards, Quizzes), `UserProgress`, and `StudySession`.
* Configure the `DbContext` and set up relationships (One-to-Many, Many-to-Many).
* Generate and apply the initial database migration.

### Phase 3: Backend API & Business Logic
* Implement the Repository Pattern or use EF Core directly within Service classes to handle CRUD operations for the entities.
* Create secure API Controllers for user management, fetching study materials, and updating progress.
* Implement an `IAiStudyService` interface and a mock implementation that simulates generating AI study questions. Ensure robust error handling and logging inside this service.

### Phase 4: Frontend (Blazor)
* Set up the Blazor routing and layout structure (Navigation menu, Header, Footer).
* Create a reusable HTTP Client service in Blazor to interact with the backend API securely.
* Build the UI components:
    * **Home/Dashboard:** Displaying stats and quick links.
    * **Test Prep Hub:** Pages for selecting specific exams (SAT, AP, etc.).
    * **Study Interface:** An interactive component for taking quizzes and viewing flashcards.
* Ensure the UI is responsive and user-friendly.

### Phase 5: Refinement
* Inject the `ILogger` into Blazor components and API controllers to ensure all user actions and system errors are tracked.
* Ensure proper exception handling middleware is globally implemented in the backend.

**Execution:**
Please begin by generating the solution structure and the core Entity Framework models (`Phase 1` and `Phase 2`). Show me the code for the `DbContext` and the main entities first. Once I approve, we will move on to the API controllers and Blazor frontend.