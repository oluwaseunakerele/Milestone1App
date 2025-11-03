using ProductsApp.Models;
using System.ComponentModel;

namespace ProductsApp.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductDAO _dao;
        private readonly IProductMapper _map;

        public ProductService(IProductDAO dao, IProductMapper map)
        {
            _dao = dao;
            this._map = map;
        }

        public async Task<int> AddProduct(ProductViewModel product)
        {
            var productDTO = _map.ToDTO(product);
            var productModel = _map.ToModel(productDTO);
            return await _dao.AddProduct(productModel);
        }

        public async Task DeleteProduct(string Id)
        {
            int productId = int.Parse(Id);
            var productModel = await _dao.GetProductById(productId);
            if (productModel != null)
            {
                await _dao.DeleteProduct(productModel);
            }
        }

        public async Task<IEnumerable<ProductViewModel>> GetAllProducts()
        {
            IEnumerable<ProductModel> productModels = await _dao.GetAllProducts();

            List<ProductViewModel> productViewModels = [];

            foreach (ProductModel m in productModels)
            {
                ProductDTO dto = _map.ToDTO(m);

                ProductViewModel vm = _map.ToViewModel(dto);
                productViewModels.Add(vm);
            }

            return productViewModels;
        }

        public async Task<ProductViewModel> GetProductById(int id)
        {
            ProductModel m = await _dao.GetProductById(id);
            ProductDTO dto = _map.ToDTO(m); 
            return _map.ToViewModel(dto);
        }

        public async Task<IEnumerable<ProductViewModel>> SearchForProducts(SearchFor searchFor)
        {
            IEnumerable<ProductModel> productModels = [];
            List<ProductViewModel> productViewModels = [];

            if (searchFor.InTitle)
            {
                productModels = await _dao.SearchForProductsByName(searchFor.SearchTerm);
            }
            
            if (searchFor.InDescription)
            {
                productModels = await _dao.SearchForProductsByDescription(searchFor.SearchTerm);
            }

            foreach (ProductModel m in productModels)
            {
                ProductDTO dto = _map.ToDTO(m);

                ProductViewModel vm = _map.ToViewModel(dto);
                productViewModels.Add(vm);
            }

            return productViewModels;
        }

        public async Task UpdateProduct(ProductViewModel product)
        {
            var productDTO = _map.ToDTO(product);
            var productModel = _map.ToModel(productDTO);
            await _dao.UpdateProduct(productModel);
        }
    }
}
