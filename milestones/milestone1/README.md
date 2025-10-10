# CST-350

**Group Members:** Dorion Boesch, Ian McConihay, Oluwaseun Akerele, Seline Bowens  
**Date:** ~

## Milestone 1

---

### Video

---

[![Thumbnail]()]()

### Screenshots

---

![img]()

- desc

![img]()

- desc

![img]()

- desc

---

# CST-350 – Milestone 1: Login and Registration

## Summary
In this milestone, we implemented the **Login and Registration modules** for the Minesweeper web application. The registration form collects required user details (first name, last name, sex, age, state, email, username, and password) and validates input on both the client and server. User passwords are securely **hashed and salted** using ASP.NET Core’s `IPasswordHasher` before being stored in SQL Server. The login form verifies credentials against the database, and a **session variable** is set upon successful authentication to track the logged-in user. Access to the `StartGame` page is restricted using a custom `SessionAuthorizeAttribute`, ensuring that only authenticated users may view it. Together, these features demonstrate core concepts in **form validation, secure password handling, database persistence, and session-based access control**, laying the foundation for the Minesweeper game in later milestones.
