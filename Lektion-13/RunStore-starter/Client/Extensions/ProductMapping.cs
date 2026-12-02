using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class ProductMapping
{
    public static ProductsListDto MapTo(this Product product)
    {
        return new ProductsListDto
        {
            Id = product.Id,
            ItemNumber = product.ItemNumber,
            Name = product.Name,
            Price = product.Price,
            Supplier = product.Supplier is null ? "Saknas" : product.Supplier.Name
        };
    }
}
