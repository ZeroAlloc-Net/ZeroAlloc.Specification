using System;
using System.Linq.Expressions;
using ZeroAlloc.Specification;
using ZeroAlloc.TestHelpers;

namespace ZeroAlloc.Specification.AotSmoke;

public static class Program
{
    public static int Main()
    {
        var failure = CheckCombinators() ?? CheckExpressionComposition();
        if (failure is not null) return Fail(failure);
        Console.WriteLine("AOT expression composition: PASS");

        CheckAllocationGate();
        Console.WriteLine("AOT allocation gate: PASS");
        Console.WriteLine("AOT smoke: PASS");
        return 0;
    }

    // The core predicate and the generator-emitted And / Or / Not combinators.
    private static string? CheckCombinators()
    {
        var positive = default(IsPositiveSpec);
        var even = default(IsEvenSpec);

        if (!positive.IsSatisfiedBy(3)) return "IsPositive(3) should be true";
        if (positive.IsSatisfiedBy(-1)) return "IsPositive(-1) should be false";

        var posAndEven = positive.And(even);
        if (!posAndEven.IsSatisfiedBy(4)) return "Positive AND Even should accept 4";
        if (posAndEven.IsSatisfiedBy(3)) return "Positive AND Even should reject 3 (odd)";
        if (posAndEven.IsSatisfiedBy(-2)) return "Positive AND Even should reject -2 (not positive)";

        var posOrEven = positive.Or(even);
        if (!posOrEven.IsSatisfiedBy(-2)) return "Positive OR Even should accept -2 (even)";
        if (!posOrEven.IsSatisfiedBy(3)) return "Positive OR Even should accept 3 (positive)";
        if (posOrEven.IsSatisfiedBy(-1)) return "Positive OR Even should reject -1 (neither)";

        var notPositive = positive.Not();
        if (notPositive.IsSatisfiedBy(5)) return "NOT Positive should reject 5";
        if (!notPositive.IsSatisfiedBy(-5)) return "NOT Positive should accept -5";

        return null;
    }

    // Expression composition under NativeAOT: ToExpression on composed specs runs
    // ParameterRebinder and AndAlso / OrElse / Not, and Compile falls back to the
    // expression interpreter because there is no dynamic code. Each compiled delegate
    // must agree with IsSatisfiedBy.
    private static string? CheckExpressionComposition()
    {
        var positive = default(IsPositiveSpec);
        var even = default(IsEvenSpec);
        var posAndEven = positive.And(even);
        var posOrEven = positive.Or(even);
        var notPositive = positive.Not();
        var nested = Spec.Or<AndSpecification<IsPositiveSpec, IsEvenSpec, int>, NotSpecification<IsEvenSpec, int>, int>(
            posAndEven, even.Not());
        int[] candidates = [-3, -2, -1, 0, 1, 2, 3, 4];
        if (!AgreesWithExpression(posAndEven, posAndEven.ToExpression(), candidates, out var failure)) return "AND " + failure;
        if (!AgreesWithExpression(posOrEven, posOrEven.ToExpression(), candidates, out failure)) return "OR " + failure;
        if (!AgreesWithExpression(notPositive, notPositive.ToExpression(), candidates, out failure)) return "NOT " + failure;
        if (!AgreesWithExpression(nested, nested.ToExpression(), candidates, out failure)) return "(AND) OR (NOT) " + failure;

        // The composed expression must be one lambda over one parameter: the rebinder replaced
        // the right-hand parameter instead of leaving a dangling one.
        var nestedExpr = nested.ToExpression();
        if (nestedExpr.Parameters.Count != 1) return "composed expression should have one parameter";
        if (nestedExpr.Body.NodeType != ExpressionType.OrElse) return "(AND) OR (NOT) body should be OrElse";

        return null;
    }

    // Allocation gate: composing and evaluating structs over structs is 0 B under AOT too.
    private static void CheckAllocationGate()
    {
        var sink = false;
        AllocationGate.AssertBudget(0, 1000, () =>
        {
            var spec = Spec.Or<AndSpecification<IsPositiveSpec, IsEvenSpec, int>, NotSpecification<IsEvenSpec, int>, int>(
                default(IsPositiveSpec).And(default(IsEvenSpec)), default(IsEvenSpec).Not());
            sink ^= spec.IsSatisfiedBy(4) ^ spec.IsSatisfiedBy(3);
        }, "(And) Or (Not).IsSatisfiedBy");
        GC.KeepAlive(sink);
    }

    private static bool AgreesWithExpression<TSpec>(
        TSpec spec, Expression<Func<int, bool>> expression, int[] candidates, out string failure)
        where TSpec : ISpecification<int>
    {
        var compiled = expression.Compile();
        foreach (var candidate in candidates)
        {
            if (compiled(candidate) != spec.IsSatisfiedBy(candidate))
            {
                failure = $"compiled ToExpression disagrees with IsSatisfiedBy for {candidate}";
                return false;
            }
        }

        failure = "";
        return true;
    }

    private static int Fail(string message)
    {
        Console.Error.WriteLine($"AOT smoke: FAIL — {message}");
        return 1;
    }
}
