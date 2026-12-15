using System.Collections.Immutable;
using AwesomeAssertions;
using Microsoft.CodeAnalysis;
using Xunit;
using ZeroAlloc.Specification.Generator;

namespace ZeroAlloc.Specification.Tests.Generator;

// SpecificationInfo is the incremental generator's cache key: equal infos must hash equally, and
// any changed field must make them unequal, or the generator would reuse stale output.
public class SpecificationInfoTests
{
    private static SpecificationInfo Create(
        string typeName = "IsActive",
        string hintName = "Shop.IsActive.g.cs",
        string? @namespace = "Shop",
        string candidateType = "global::Shop.Order",
        bool isReadOnly = true,
        bool isPartial = true,
        bool hasInterface = true,
        Location? location = null,
        string accessibility = "public",
        string fullName = "Shop.IsActive",
        string typeReference = "IsActive",
        string[]? containingTypeHeaders = null,
        string? nonPartialContainingType = null) =>
        new(
            typeName, hintName, @namespace, candidateType, isReadOnly, isPartial, hasInterface,
            location ?? Location.None, accessibility, fullName, typeReference,
            new EquatableArray<string>((containingTypeHeaders ?? []).ToImmutableArray()),
            nonPartialContainingType);

    [Fact]
    public void Infos_with_the_same_fields_are_equal_and_hash_equally()
    {
        var left = Create(containingTypeHeaders: ["public partial class Outer"]);
        var right = Create(containingTypeHeaders: ["public partial class Outer"]);

        left.Equals(right).Should().BeTrue();
        left.GetHashCode().Should().Be(right.GetHashCode());
    }

    [Fact]
    public void Null_namespace_and_containing_type_compare_and_hash()
    {
        var left = Create(@namespace: null, nonPartialContainingType: null);
        var right = Create(@namespace: null, nonPartialContainingType: null);

        left.Equals(right).Should().BeTrue();
        left.GetHashCode().Should().Be(right.GetHashCode());
        left.Equals(Create(@namespace: "Shop")).Should().BeFalse();
    }

    [Fact]
    public void Location_is_not_part_of_equality()
    {
        var elsewhere = Location.Create("Other.cs", default, default);

        Create().Equals(Create(location: elsewhere)).Should().BeTrue();
    }

    [Fact]
    public void Each_field_takes_part_in_equality()
    {
        var baseline = Create();
        SpecificationInfo[] changed =
        [
            Create(typeName: "IsPaid"),
            Create(hintName: "Shop.IsPaid.g.cs"),
            Create(@namespace: "Billing"),
            Create(candidateType: "global::Shop.Invoice"),
            Create(isReadOnly: false),
            Create(isPartial: false),
            Create(hasInterface: false),
            Create(accessibility: "internal"),
            Create(fullName: "Shop.IsPaid"),
            Create(typeReference: "IsActive<T>"),
            Create(containingTypeHeaders: ["public partial class Outer"]),
            Create(nonPartialContainingType: "Outer"),
        ];

        foreach (var other in changed)
            baseline.Equals(other).Should().BeFalse();
    }

    [Fact]
    public void Strings_compare_ordinally()
    {
        Create(typeName: "isactive").Equals(Create()).Should().BeFalse();
    }

    [Fact]
    public void An_info_is_not_equal_to_another_type()
    {
        Create().Equals("IsActive").Should().BeFalse();
    }
}
