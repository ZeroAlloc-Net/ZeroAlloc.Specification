using System;
using Microsoft.CodeAnalysis;

namespace ZeroAlloc.Specification.Generator;

internal sealed class SpecificationInfo
{
    public string TypeName { get; }
    // The generated file's name, unique within the compilation; see HintNames.ForSpecification.
    public string HintName { get; }
    public string? Namespace { get; }
    public string CandidateType { get; }
    public bool IsReadOnly { get; }
    public bool IsPartial { get; }
    public bool HasInterface { get; }
    public Location Location { get; }
    public string Accessibility { get; }
    // The struct's display name, for diagnostics.
    public string FullName { get; }
    // How the struct is written in generated code: its escaped name and type parameters.
    public string TypeReference { get; }
    // Partial declarations of the containing types, outermost first; empty at namespace level.
    public EquatableArray<string> ContainingTypeHeaders { get; }
    // The outermost containing type that is not partial, or null when there is none (ZA005).
    public string? NonPartialContainingType { get; }

    public SpecificationInfo(
        string typeName,
        string hintName,
        string? @namespace,
        string candidateType,
        bool isReadOnly,
        bool isPartial,
        bool hasInterface,
        Location location,
        string accessibility,
        string fullName,
        string typeReference,
        EquatableArray<string> containingTypeHeaders,
        string? nonPartialContainingType)
    {
        TypeName = typeName;
        HintName = hintName;
        Namespace = @namespace;
        CandidateType = candidateType;
        IsReadOnly = isReadOnly;
        IsPartial = isPartial;
        HasInterface = hasInterface;
        Location = location;
        Accessibility = accessibility;
        FullName = fullName;
        TypeReference = typeReference;
        ContainingTypeHeaders = containingTypeHeaders;
        NonPartialContainingType = nonPartialContainingType;
    }

    // NOTE: Location is intentionally excluded from equality — it does not implement value equality
    // and including it would break incremental generator caching (causing re-runs on every keystroke).
    // Location is available on the instance for diagnostic reporting only.
    public override bool Equals(object? obj) =>
        obj is SpecificationInfo other &&
        string.Equals(TypeName, other.TypeName, StringComparison.Ordinal) &&
        string.Equals(HintName, other.HintName, StringComparison.Ordinal) &&
        string.Equals(Namespace, other.Namespace, StringComparison.Ordinal) &&
        string.Equals(CandidateType, other.CandidateType, StringComparison.Ordinal) &&
        IsReadOnly == other.IsReadOnly &&
        IsPartial == other.IsPartial &&
        HasInterface == other.HasInterface &&
        string.Equals(Accessibility, other.Accessibility, StringComparison.Ordinal) &&
        string.Equals(FullName, other.FullName, StringComparison.Ordinal) &&
        string.Equals(TypeReference, other.TypeReference, StringComparison.Ordinal) &&
        ContainingTypeHeaders.Equals(other.ContainingTypeHeaders) &&
        string.Equals(NonPartialContainingType, other.NonPartialContainingType, StringComparison.Ordinal);

    public override int GetHashCode()
    {
        unchecked
        {
            var hash = TypeName is null ? 0 : StringComparer.Ordinal.GetHashCode(TypeName);
            hash = (hash * 397) ^ (HintName is null ? 0 : StringComparer.Ordinal.GetHashCode(HintName));
            hash = (hash * 397) ^ (Namespace is null ? 0 : StringComparer.Ordinal.GetHashCode(Namespace));
            hash = (hash * 397) ^ (CandidateType is null ? 0 : StringComparer.Ordinal.GetHashCode(CandidateType));
            hash = (hash * 397) ^ IsReadOnly.GetHashCode();
            hash = (hash * 397) ^ IsPartial.GetHashCode();
            hash = (hash * 397) ^ HasInterface.GetHashCode();
            hash = (hash * 397) ^ (Accessibility is null ? 0 : StringComparer.Ordinal.GetHashCode(Accessibility));
            hash = (hash * 397) ^ (FullName is null ? 0 : StringComparer.Ordinal.GetHashCode(FullName));
            hash = (hash * 397) ^ (TypeReference is null ? 0 : StringComparer.Ordinal.GetHashCode(TypeReference));
            hash = (hash * 397) ^ ContainingTypeHeaders.GetHashCode();
            hash = (hash * 397) ^ (NonPartialContainingType is null ? 0 : StringComparer.Ordinal.GetHashCode(NonPartialContainingType));
            return hash;
        }
    }
}
