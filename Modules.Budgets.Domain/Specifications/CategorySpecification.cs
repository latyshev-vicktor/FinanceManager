using Modules.Budgets.Domain.Entities;
using Modules.Budgets.Domain.ValueObjects;
using NSpecifications;

namespace Modules.Budgets.Domain.Specifications
{
    public static class CategorySpecification
    {
        public static Spec<CategoryEntity> ById(Guid id)
            => new(x => x.Id == id);

        public static Spec<CategoryEntity> ByUserId(Guid userId)
            => new(x => x.OwnerUserId == userId);

        public static Spec<CategoryEntity> ByName(string name)
        {
            var categoryName = CategoryName.Create(name).Value;
            return new(x => x.Name == categoryName);
        }
    }
}
