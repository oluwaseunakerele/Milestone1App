# CST-350

- Dorion
- 12 Oct 2025

## Activity 2

- I built a simple login and registration flow in ASP.NET Core MVC, wired models, views, and a user manager, and verified success and failure paths. I also configured and used session variables to keep a user logged in and to restrict access to a members only page.

### Login and Registration

- Created UserModel, LoginViewModel, and a UserCollection that implements IUserManager. Built Login and Register views with Razor tag helpers, handled POSTs in the controller, hashed passwords, and routed to success or failure pages. Added navbar links for quick navigation.

#### Screenshots

---

![Login Form](./media/part1/loginTest.PNG)

- Login screen using a Razor form with asp-for bindings for username and password, posting to the controller action that validates credentials.

![Login & Register Added to Navbar](./media/part1/loginRegisterAddedToNav.PNG)

- Layout updated to include Login, Register, and Members Only links so the app can navigate between auth pages easily.

![Login Success](./media/part1/successfulLogin.PNG)

- Successful login view confirming valid credentials and showing user details returned from the controller.

![Failed Login](./media/part1/failedLogin.PNG)

- Failure view displayed when the username or password does not match, demonstrating server side validation and flow control.

### Session Variables

- Configured sessions in Program.cs, saved the logged in user into session as JSON, and created a filter to guard a restricted page. The Members Only view checks the session value and only renders for authenticated users.

#### Screenshots

---

![Private Club](./media/part2/privateClub.PNG)

- Members Only page rendered after a valid login, showing the session backed status message.

![Registration Success](./media/part2/registerSuccess.PNG)

- Successful login after successful registration

## Conclusion

- The app now supports register, login, and restricted access backed by sessions. I used Razor tag helpers for forms, validated input on the server, hashed passwords, and managed users through a simple in memory manager. Sessions keep state across requests so the site remembers who is logged in, and the filter ensures only authenticated users reach the protected page.
