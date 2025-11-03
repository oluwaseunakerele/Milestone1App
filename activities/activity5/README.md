# CST-350

- Dorion Boesch
- 2 Nov 2025

## Activity 5

- This activity focused on building a complete product management application using ASP.NET MVC with an n-layer architecture. The goal was to demonstrate how CRUD operations (Create, Read, Update, Delete) can be structured across Data Access, Business Logic, and Presentation layers for better maintainability and scalability. The project introduced DTOs for data transfer, ViewModels for presentation and validation, and asynchronous methods to improve performance. The final application supports creating, editing, deleting, and searching for products, as well as uploading and displaying product images. All configuration values, such as the connection string and tax rate, were externalized through appsettings.json.

### Screenshots

![Database](./media/productsDB.PNG)

- This shows the Products Database created in SQL Server Object Explorer. The table structure matches the ProductModel fields with columns for Id, Name, Price, Description, CreatedAt, and ImageURL.

![Show Create Product Form](./media/createProductForm.PNG)

- The Create Product form demonstrates use of the ProductViewModel with data-annotation validation. It allows users to enter product details and choose or upload an image.

![Successful Product Creation](./media/createProduct.PNG)

- After submitting the form, the product is saved asynchronously to the database through the DAO. This screenshot confirms a successful create operation and automatic redirect handled by the controller.

![Show All](./media/dupeListAll.PNG)

- The Show All Products view lists all stored products using Razor. This table demonstrates proper data retrieval and model-to-view conversion through the service and mapper.

![Formatted Show All](./media/listAll.PNG)

- Here, formatted fields for price, tax, and date appear, showing how the DTO and ViewModel formatting separate presentation logic from data logic.

![Dynamic Create Product](./media/dynamicField.PNG)

- JavaScript and jQuery dynamically calculate and update the Estimated Tax field on the form whenever a user modifies the price, without reloading the page.

![Add Image Field](./media/addSelectImage.PNG)

- The image field was updated to a drop-down menu populated from filenames found in the wwwroot/images directory, demonstrating use of IWebHostEnvironment and the ViewBag for dynamic form population.

![Choose File](./media/createProductWithFile.PNG)

- This screenshot shows the file upload feature, allowing users to upload new product images. Uploaded files are saved to the images directory and automatically assigned unique names.

![Unique File Names](./media/uniqueFileName.PNG)

- Each uploaded image is renamed with a unique identifier before saving. This prevents file collisions and ensures consistent referencing inside the database.

![Product Grid](./media/showProductsGrid.PNG)

- The Grid View replaces the table with responsive Bootstrap cards, visually displaying each product’s image, name, description, and price in a modern layout.

![Delete Confirmation](./media/deleteProduct.PNG)

- When deleting a product, the application shows a confirmation dialog to prevent accidental deletions. The operation removes the record asynchronously from SQL Server.

![Edit Product](./media/updateProductForm.PNG)

- The Edit Product form pre-populates the existing data and reuses the same layout and validation rules as the create form. Updates are processed with the service’s UpdateProduct method.

![Search For](./media/searchFor.PNG)

- This form allows users to search by name or description using a simple query object (SearchFor). Results are retrieved via the service’s combined search logic.

![Details Page](./media/detailView.PNG)

- The Product Details page displays all product information, confirming correct data flow from controller to view and proper use of model binding.

![Config File Used](./media/withConfigFile.PNG)

- The appsettings.json configuration file stores the SQL connection string and ProductMapper settings (currency format, date format, and tax rate). This centralization improves flexibility and maintainability.

## Conclusion

- This activity demonstrated how an ASP.NET MVC project can implement a fully functional CRUD system while adhering to the n-layer architecture principle. Each layer—Data Access, Business Logic, and Presentation—has clear boundaries, allowing independent maintenance and future scalability. The use of DTOs and ViewModels simplified data handling and kept the interface consistent, while asynchronous programming enhanced responsiveness.
