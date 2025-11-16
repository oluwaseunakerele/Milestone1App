# CST - 350

- Dorion Boesch
- 9 Nov 2025

## Activity 6

- In this activity, I learned how to use partial views and AJAX in ASP.NET Core to improve modularity, maintainability, and user experience. Partial views allow sections of a page to be reused across different views, reducing repetition and making updates easier. I also practiced integrating AJAX with modals to update only portions of a page asynchronously instead of reloading the whole view. These concepts were implemented in both the ProductApp and ButtonGrid projects, demonstrating how partial views and asynchronous updates can create smoother and more interactive web applications.

### Partial Views in the Product App

- In the ProductApp, I created a partial view called \_ProductCard.cshtml to render individual product cards. This made it possible to reuse the same structure in different parts of the application, like the product grid and modal updates. I then implemented a modal form that uses AJAX to update product information dynamically. When the “Edit” button is clicked, the modal form appears and allows edits to be submitted without reloading the entire page. After submitting the form, the product card updates instantly, proving that AJAX successfully refreshed only that section of the interface.

#### Screenshots

![Update Modal](./media/part1/updateModal.PNG)

- The modal form displays product information for editing, allowing changes without leaving the current page.

![Update Alert](./media/part1/updateAlert.PNG)

- The alert confirms that the JavaScript handler is successfully managing the edit action using AJAX.

![Update Submission](./media/part1/updateSubmission.PNG)

- After submitting the update, the corresponding product card is replaced dynamically with the new data, showing the asynchronous behavior of AJAX.

### Partial Views with Game Buttons

- In the ButtonGrid project, I refactored the main Index.cshtml view to use a \_Button.cshtml partial view. This made each button a separate reusable component. AJAX was then used to update only the clicked button when a player interacts with it. The rest of the page, including the timestamp, remains static, proving that the update was handled asynchronously. This approach mirrors the same principle used in the ProductApp by enabling partial updates for a more responsive interface.

#### Screenshots

![Button Alert](./media/part2/buttonAlert.PNG)

- The alert confirms that the JavaScript code is handling the button click and calling the partial view update.

![Button Updated](./media/part2/buttonUpdated.PNG)

- Only the clicked button updates dynamically while the rest of the page remains unchanged, showing the successful use of AJAX with a partial view.

## Conclusion

- This lesson demonstrated how partial views and AJAX work together to make ASP.NET Core applications modular and interactive. Partial views reduce redundancy and simplify maintenance by isolating sections of the UI, while AJAX allows those sections to update without refreshing the whole page. In the ProductApp, this resulted in a smoother editing experience through modals, and in the ButtonGrid project, it allowed single-button updates during gameplay. Together, these techniques build a foundation for responsive, modern web development that focuses on efficiency and user experience.
