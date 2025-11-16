using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using ProductsApp.Models;
using ProductsApp.Services;

namespace ProductsApp.Controllers
{
    [ApiController]
    [Route("api/v1/products")]
    public class ProductsRestController : ControllerBase
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductService _ps;
        private readonly IWebHostEnvironment _wenv;
        private readonly IConfiguration _config;
        private readonly decimal taxRate;

        public ProductsRestController(ILogger<HomeController> logger, IProductService ps, IWebHostEnvironment wenv, IConfiguration config)
        {
            _logger = logger;
            _ps = ps;
            _wenv = wenv;
            _config = config;
            taxRate = decimal.Parse(_config["ProductMapper:TaxRate"]);
        }

        //public IActionResult Index()
        //{
        //    return View();
        //}

        //public IActionResult Privacy()
        //{
        //    return View();
        //}

        //// Create
        //public IActionResult ShowCreateProductForm()
        //{
        //    ViewBag.Images = GetImageNames();

        //    ViewBag.TaxRate = taxRate;

        //    var productViewModel = new ProductViewModel();
        //    productViewModel.CreatedAt = DateTime.Now;
        //    return View(productViewModel);
        //}

        [HttpPost]
        public async Task<IActionResult> CreateProduct(
            [FromQuery] string name,
            [FromQuery] decimal price,
            [FromQuery] string formattedPrice,
            [FromQuery] string description,
            [FromQuery] string formattedDateTime,
            [FromQuery] string imageURL,
            [FromQuery] decimal estimatedTax,
            [FromQuery] string formattedEstimatedTax
            )
        {
            ProductViewModel productViewModel = new()
            {
                Name = name,
                Price = price,
                FormattedPrice = formattedPrice,
                Description = description,
                CreatedAt = DateTime.Now,
                FormattedDateTime = formattedDateTime,
                ImageURL = imageURL,
                ImageFile = null,
                EstimatedTax = estimatedTax,
                FormattedEstimatedTax = formattedEstimatedTax
            };

            if (ModelState.IsValid)
            {
                if (productViewModel.ImageFile != null)
                {
                    productViewModel.ImageURL = await PerformFileUpload(productViewModel);
                }

                await _ps.AddProduct(productViewModel);
                return Created("Product added successfully", productViewModel);
            }
            else
            {
                return BadRequest("Failed to create a new product.");
            }
        }

        // Read
        [HttpGet]
        public async Task<IActionResult> ShowAllProducts()
        {
            IEnumerable<ProductViewModel> products = await _ps.GetAllProducts();
            return Ok(products);
        }

        //public async Task<IActionResult> ShowAllProductsGrid()
        //{
        //    ViewBag.Images = GetImageNames();
        //    ViewBag.TaxRate = taxRate;
        //    IEnumerable<ProductViewModel> products = await _ps.GetAllProducts();
        //    return View(products);
        //}

        [HttpGet("{id}")]
        public async Task<IActionResult> ShowProduct(int id)
        {
            var product = await _ps.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        //// Update
        //public async Task<IActionResult> ShowUpdateProductForm(int id)
        //{
        //    ViewBag.Images = GetImageNames();
        //    ViewBag.TaxRate = taxRate;
        //    ProductViewModel product = await _ps.GetProductById(id);
        //    return View(product);
        //}

        //[HttpGet]
        //public async Task<IActionResult> ShowUpdateModal(int id)
        //{
        //    var product = await _ps.GetProductById(id);

        //    ViewBag.Images = GetImageNames();
        //    ViewBag.TaxRate = decimal.Parse(_config["ProductMapper:TaxRate"]);

        //    return PartialView("_EditProductPartial", product);
        //}

        //[HttpPost]
        //public async Task<IActionResult> UpdateProductFromModal(ProductViewModel m)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        if (m.ImageFile != null)
        //        {
        //            m.ImageURL = await PerformFileUpload(m);
        //        }

        //        await _ps.UpdateProduct(m);

        //        ProductViewModel product = await _ps.GetProductById(int.Parse(m.Id));
        //        return PartialView("_ProductCard", product);
        //    }
        //    else
        //    {
        //        ViewBag.Images = GetImageNames();
        //        ViewBag.TaxRate = taxRate;
        //        return PartialView("ShowUpdateProductForm", m);
        //    }
        //}


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(
            string id,
            [FromQuery] string name,
            [FromQuery] decimal price,
            [FromQuery] string formattedPrice,
            [FromQuery] string description,
            [FromQuery] string formattedDateTime,
            [FromQuery] string imageURL,
            [FromQuery] decimal estimatedTax,
            [FromQuery] string formattedEstimatedTax
            )
        {
            ProductViewModel product = new()
            {
                Id = id,
                Name = name,
                Price = price,
                FormattedPrice = formattedPrice,
                Description = description,
                CreatedAt = DateTime.Now,
                FormattedDateTime = formattedDateTime,
                ImageURL = imageURL,
                ImageFile = null,
                EstimatedTax = estimatedTax,
                FormattedEstimatedTax = formattedEstimatedTax
            };

            if (ModelState.IsValid)
            {
                if (product.ImageFile != null)
                {
                    product.ImageURL = await PerformFileUpload(product);
                }

                await _ps.UpdateProduct(product);
                return NoContent();
            }
            else
            {
                return BadRequest("Failed to update product.");
            }
        }

        //// Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            await _ps.DeleteProduct(id);
            return NoContent();
        }

        //// Search
        //public IActionResult ShowSearchForm()
        //{
        //    return View();
        //}

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ProductViewModel>>> SearchForProducts(
            [FromQuery] string searchTerm,
            [FromQuery] bool inTitle,
            [FromQuery] bool inDescription
            )
        {
            SearchFor searchFor = new SearchFor
            {
                SearchTerm = searchTerm,
                InTitle = inTitle,
                InDescription = inDescription
            };

            var res = await _ps.SearchForProducts(searchFor);

            if (res == null || !res.Any())
            {
                return NotFound("No products found matching the search criteria.");
            }

            return Ok(res);
        }

        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}

        // Helper Functions
        private List<string> GetImageNames()
        {
            string imgsFolderpath = Path.Combine(_wenv.WebRootPath, "imgs");

            if (!Directory.Exists(imgsFolderpath))
            {
                Directory.CreateDirectory(imgsFolderpath);
            }
            return [.. Directory.EnumerateFiles(imgsFolderpath).Select(fileName => Path.GetFileName(fileName))];
        }

        private async Task<string> PerformFileUpload(ProductViewModel productViewModel)
        {
            string uniqueFileName = "";
            if (productViewModel.ImageFile != null && productViewModel.ImageFile.Length > 0)
            {
                string uploadFolder = Path.Combine(_wenv.WebRootPath, "imgs");
                uniqueFileName = Guid.NewGuid().ToString() + "_" + productViewModel.ImageFile.FileName;
                string filePath = Path.Combine(uploadFolder, uniqueFileName);

                using var filestream = new FileStream(filePath, FileMode.Create);
                await productViewModel.ImageFile.CopyToAsync(filestream);
            }

            return uniqueFileName;
        }
    }
}
