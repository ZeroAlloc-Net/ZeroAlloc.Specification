using System;
using System.Linq.Expressions;
using ZeroAlloc.Specification;

namespace ZeroAlloc.Specification.AotSmoke;

[Specification]
public readonly partial struct IsPositiveSpec : ISpecification<int>
{
    public bool IsSatisfiedBy(int x) => x > 0;
    public Expression<Func<int, bool>> ToExpression() => x => x > 0;
}
