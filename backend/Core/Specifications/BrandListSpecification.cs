using Core.Entities;

namespace Core.Specifications;

public class BrandListSpecification
    : BaseSpecification<Product, string>
{
    public BrandListSpecification() : base(product => product.Owner == null || !product.Owner.IsDeleted)
    {
        AddSelect(x => x.Brand);
        ApplyDistinct();
    }
}
