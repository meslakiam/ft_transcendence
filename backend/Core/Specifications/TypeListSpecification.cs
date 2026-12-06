using Core.Entities;

namespace Core.Specifications;

public class TypeListSpecification
    : BaseSpecification<Product, string>
{
    public TypeListSpecification() : base(product => product.Owner == null || !product.Owner.IsDeleted)
    {
        AddSelect(x => x.Type);
        ApplyDistinct();
    }
}
