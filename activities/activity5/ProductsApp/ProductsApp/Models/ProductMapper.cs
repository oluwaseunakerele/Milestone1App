namespace ProductsApp.Models
{
    public class ProductMapper : IProductMapper
    {
        public string CurrencyFormat { get; set; } = "C";
        public string DateFormat { get; set;} = "D";
        public decimal TaxRate { get; set; } = 0.08m;

        public ProductMapper(string currency, string date, decimal tax)
        {
            CurrencyFormat = currency;
            DateFormat = date;
            TaxRate = tax;
        }

        public ProductDTO ToDTO(ProductModel m)
        {
            return new ProductDTO
            {
                Id = m.Id.ToString(),
                Name = m.Name,
                Price = m.Price,
                Description = m.Description,
                CreatedAt = m.CreatedAt,
                ImageURL = m.ImageURL,

            };
        }

        public ProductDTO ToDTO(ProductViewModel vm)
        {
            if (vm.Id == null)
            {
                return new ProductDTO
                {
                    Name = vm.Name,
                    Price = vm.Price,
                    Description = vm.Description,
                    CreatedAt = vm.CreatedAt,
                    ImageURL = vm.ImageURL
                };
            }

            return new ProductDTO
            {
                Id = vm.Id,
                Name = vm.Name,
                Price = vm.Price,
                Description = vm.Description,
                CreatedAt = vm.CreatedAt,
                ImageURL = vm.ImageURL,
            };
        }

        public ProductModel ToModel(ProductDTO dto)
        {
            if (dto.Id == null)
            {
                return new ProductModel
                {
                    Name = dto.Name,
                    Price = dto.Price,
                    Description = dto.Description,
                    CreatedAt = (DateTime)dto.CreatedAt,
                    ImageURL = dto.ImageURL ?? string.Empty,
                };
            }

            return new ProductModel
            {
                Id = int.Parse(dto.Id),
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description ?? string.Empty,
                CreatedAt = (DateTime)dto.CreatedAt,
                ImageURL = dto.ImageURL ?? string.Empty,
            };
        }

        public ProductViewModel ToViewModel(ProductDTO dto)
        {
            return new ProductViewModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                CreatedAt = (DateTime)dto.CreatedAt,
                ImageURL= dto.ImageURL ?? string.Empty,
                EstimatedTax = dto.Price * TaxRate,
                FormattedPrice = dto.Price.ToString(CurrencyFormat),
                FormattedDateTime = dto.CreatedAt.ToString(DateFormat)
            };
        }
    }
}
