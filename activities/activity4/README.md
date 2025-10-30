# CST-350

- Dorion Boesch
- 26 Oct 2025

## Activity 4: Dependency Injection, Data Validation, and Button Grid

- This activity introduced three important areas of modern ASP.NET Core MVC development:
  Dependency Injection (DI) for decoupling and flexibility, Data Validation for enforcing input integrity, and Dynamic Object Management through a Button Grid interface for interactive applications. Each part focused on applying core architectural and user-experience principles within the MVC pattern.

### Dependency Injection

- Dependency Injection was implemented in the Register and Login application to remove direct dependencies between the UserController and the user management classes. Instead of instantiating UserCollection or UserDAO directly, the controller now depends on an IUserManager interface that is injected at runtime.
- This approach makes the system more modular and testable, allowing different data sources to be swapped without altering controller code.

- The DI container was configured in Program.cs using AddSingleton<IUserManager, UserDAO>(), demonstrating how ASP.NET Core handles dependency management automatically. Testing included switching between UserDAO and UserManager to verify correct injection behavior.

#### Screenshots

![](./media/part1/successfulDependencyInjection.PNG)

- Dependency Injection registered in Program.cs.

![](./media/part1/switchToUserCollection.PNG)

- Application using injected SQL UserDAO source.

### Data Validation

- This section introduced model-based validation using ASP.NET MVC Data Annotations.
  An Appointment Scheduler project was built with an AppointmentModel class containing several property types (string, int, decimal, and DateTime). Attributes such as [Required], [StringLength], [Range], and [DisplayName] ensured data integrity and improved user feedback.

- A controller and Razor view were created to collect input through an appointment form. Validation rules prevented empty or incorrect submissions and displayed clear, inline messages to guide users.

#### Screenshots

![](./media/part2/invalidSubmit.PNG)

- Initial appointment scheduling form.

![](./media/part2/invalidSubmit-CustomNames.PNG)

- Custom display name validation messages shown when required fields are missing.

![](./media/part2/invalidSubmit-CustomValidation.PNG)

- Customized requirements per field

![](./media/part2/apptDetails.PNG)

- Appointment successfully submitted after all rules are met.

![](./media/part2/additionalFields.PNG)

- Now updated with additional required fields

### Button Grid

- The Button Grid demonstrated dynamic object management and user interaction in a web environment. A ButtonModel class and controller were used to generate a grid of interactive buttons, each with its own state and image. Clicking a button cycled through color states stored in a static list. Flexbox CSS was applied to align the grid neatly. A win condition was added as a challenge: when all buttons share the same color, a success message appears. This exercise reinforced how model data can control view behavior dynamically in MVC.

![](./media/part3/buttonList.PNG)

- List of buttons

![](./media/part3/buttonList-Img.PNG)

- List of buttons as images

![](./media/part3/clickableButtonGrid.PNG)

- List of buttons in a flex-container to look more like a grid

![](./media/part3/matchingButtons.PNG)

- Made it so buttons can be matched

## Conclusion

- Through this activity, several foundational web-development concepts were reinforced:

  - Dependency Injection simplified class relationships, improved testability, and allowed service swapping without rewriting code.

  - Data Validation provided both client- and server-side protection against bad input while improving the user experience with real-time feedback.

  - Dynamic Object Management demonstrated how backend logic and Razor views can cooperate to produce an interactive interface, setting up for more advanced features like game mechanics.

  - Each concept contributes to creating cleaner, more scalable, and more user-friendly ASP.NET Core MVC applications.
