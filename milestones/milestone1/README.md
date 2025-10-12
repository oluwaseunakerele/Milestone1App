# CST-350

**Group Members:** Dorion Boesch, Ian McConihay, Oluwaseun Akerele, Seline Bowens  
**Date:** 11 Oct 2025

## Milestone 1: Login and Registration

---

### Video

---

[![Milestone 1 Thumbnail](./media/milestone1VidThumbnail.PNG)](./media/milestone1Vid.mp4)

### Screenshots

---

![Register Form](./media/register.PNG)

- This screenshot shows the registration form where new users can enter their personal information, including first name, last name, sex, age, state, email address, username, and password. When submitted, the form sends the data to the controller using an HTTP POST request, validates the input on the server, and stores the information in a local SQL Server database.

![Login Form](./media/login.PNG)

- This screenshot displays the login form where returning users enter their username and password. The application verifies the credentials against the SQL Server database, and if the login is successful, the user’s session status is saved and they are redirected to the StartGame page.

![Restricted Access Form](./media/loggedIn.PNG)

- Here is shown the StartGame page, which is only accessible to logged-in users. If a user is not authenticated, they are redirected to the login page. The placeholder text on this page confirms that restricted access is working correctly and that session management is functioning as intended.

---

## Summary

In this milestone, we implemented the **Login and Registration modules** for the Minesweeper web application. The registration form collects required user details (first name, last name, sex, age, state, email, username, and password) and validates input on both the client and server. User passwords are securely **hashed and salted** using ASP.NET Core’s `IPasswordHasher` before being stored in SQL Server. The login form verifies credentials against the database, and a **session variable** is set upon successful authentication to track the logged-in user. Access to the `StartGame` page is restricted using a custom `SessionAuthorizeAttribute`, ensuring that only authenticated users may view it. Together, these features demonstrate core concepts in **form validation, secure password handling, database persistence, and session-based access control**, laying the foundation for the Minesweeper game in later milestones.
