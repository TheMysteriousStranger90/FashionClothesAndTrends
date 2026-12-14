using System.Linq.Expressions;

namespace FashionClothesAndTrends.Domain.Specifications.Interfaces;

public interface ISpecification<T>
{
    Expression<Func<T, bool>>? Criteria { get; }
    List<Expression<Func<T, object>>> Includes { get; }
    Expression<Func<T, object>>? OrderBy { get; }
    Expression<Func<T, object>>? OrderByDescending { get; }
    int Take { get; }
    int Skip { get; }
    bool IsPagingEnabled { get; }

    /// <summary>Results are only read, so EF Core can skip change tracking.</summary>
    bool IsReadOnly { get; }
}
