namespace ProductsApp.Models
{
    public interface IProductMapper
    {
        ProductDTO ToDTO(ProductModel m);
        ProductDTO ToDTO(ProductViewModel vm);
        ProductModel ToModel(ProductDTO dto);
        ProductViewModel ToViewModel(ProductDTO dto);
    }
}
