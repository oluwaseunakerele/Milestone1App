# CST-350

- Dorion Boesch
- 5 Oct 2025

## Activity 1

- This activity set up a working ASP.NET Core MVC app in Visual Studio, walked through the default project structure, and had me create and modify views and controller actions to practice routing, ViewData, and simple navigation.

### Tools Installation and Default App

- I installed Visual Studio 2022 Community with Web Developer Tools and SQL Server Data Tools, created a new ASP.NET Core Web Application using the MVC template, selected .NET 8 LTS for stability, and verified the default app by running it with HTTPS enabled.

![Privacy Page](./media/part1/htmlParaChange.PNG)

- I edited the Privacy.cshtml view to customize the page text and confirmed the changes render after rebuilding and running the site.

![ViewData Message](./media/part1/viewDataVarChange.PNG)

- I added a string to ViewData in HomeController.Privacy and displayed it in the Privacy view with @ViewData["Message"], demonstrating controller to view data flow.

![AboutMe Page](./media/part1/aboutMeViewAdded.PNG)

- I scaffolded a new Razor View named AboutMe and created a matching controller action (About) that returns View("AboutMe"), then navigated directly via /home/about to verify it loads.

![AboutMe Added to Nav](./media/part1/aboutMeAddedToNav.PNG)

- I updated \_Layout.cshtml to add a navbar link that targets asp-controller="Home" and asp-action="About" so the new page is reachable from the site header.

![ContactMe Page](./media/part1/contactMeAdded.PNG)

- I repeated the flow to add another simple page (ContactMe) to practice creating a view, adding a controller action, and wiring a navbar link.

### Controllers and Views

- I created a ProductsController and generated an Index Razor View to practice MVC routing and the default /products and /products/index URL patterns, then explored how Visual Studio scaffolding speeds up view creation.

![Products View](./media/part2/productsController&View.PNG)

- The Products Index view renders static HTML content, confirming controller to view mapping and default routing.

![Products Message Endpoint](./media/part2/productsMessage.PNG)

- I added a Message action that returns Content to send a raw HTML string directly to the browser, showing that controllers can return more than full views.

![Products Message View](./media/part2/productsMessageView.PNG)

- I switched the Message action back to return View and created Message.cshtml to render styled HTML using Razor.

![Products Details](./media/part2/productsDetails.PNG)

- I created a Details action that accepts URL parameters (Name, Personality) and passed them to the view using ViewBag, demonstrating model binding from the query string and dynamic rendering.

![Products Data](./media/part2/productsData.PNG)

- I added a Data action that returns JsonResult built from URL parameters to show how controllers can produce JSON responses without a view.

## Conclusion

- This activity established the MVC workflow in ASP.NET Core by setting up the environment in Visual Studio, running the default app, and then iterating on controllers and views to practice routing, ViewData and ViewBag, Razor syntax, and simple scaffolding. I learned how the URL maps to controllers and actions, how to pass data from controllers to views, how to add new pages and navigation via \_Layout.cshtml, and how to return different response types including raw strings and JSON. Choosing .NET 8 LTS provided a stable base, while Visual Studio’s scaffolding and debugging made it faster to build and verify each feature.
