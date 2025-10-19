# CST-350

- Dorion
- 19 Oct 2025

## Activity 3

- This activity focused on building and connecting a user database within an ASP.NET Core MVC application using SQL Server. The lesson introduced database setup and user management through ADO.NET, including creating tables, inserting data, and performing CRUD operations. It also covered key differences between SQL and T-SQL and the importance of password hashing and salting for security.

  [Modified Code](../activity2/LoginRegistrationApp/LoginRegistrationApp/)

### Setting Up a User Database

- In this section, I created a user table to store usernames, hashed passwords, salts, and group roles. I learned how to use ADO.NET to connect the application to SQL Server, execute queries, and manage user records through the UsersDAO class. The database integration allowed for login and registration features that validate user credentials directly against stored data.

#### Screenshots

---

![Select Query](./media/part1/selectQuery.PNG)

- Demonstrates the execution of a SELECT query showing all user records from the database.

![Successful Insert](./media/part1/successfulInsert.PNG)

- Shows successful insertion of a new user record into the Users table using an SQL INSERT statement.

![Successful Login](./media/part1/succesfulLogin.PNG)

- Displays a successful login message confirming that the entered credentials matched a database record.

![Successful Register](./media/part1/successfulRegister.PNG)

- Shows that a new user successfully registered and was saved in the database.

### User Group Access

- This section introduced group-based access control using custom filters. I implemented a session-based system that restricts access to specific pages depending on a user’s group membership. Admin users can view the AdminOnly page, while regular members can access the MembersOnly page. This step reinforced secure session handling and role management in web applications.

#### Screenshots

---

![Admin Club Page](./media/part2/adminPage.PNG)

- Demonstrates restricted access where only admin users can view the Admin Club page, confirming the filter works correctly.

## Conclusion

- This activity tied together SQL database management, user authentication, and access control within an ASP.NET Core application. I gained experience using ADO.NET for database operations, applying password hashing and salting, managing sessions, and enforcing user roles. I also learned how Docker and Azure SQL Edge allow SQL Server to run on macOS, making development more flexible across platforms.
