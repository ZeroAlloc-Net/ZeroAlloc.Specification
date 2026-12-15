using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Linq;
using System.Text;

namespace ZeroAlloc.Specification.Generator;

[Generator]
public sealed class SpecificationGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // ZA001: Catch non-struct types decorated with [Specification]
        var nonStructs = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                "ZeroAlloc.Specification.SpecificationAttribute",
                predicate: static (node, _) => node is not StructDeclarationSyntax,
                transform: static (ctx, _) => (
                    Name: (ctx.TargetSymbol as INamedTypeSymbol)?.Name ?? "unknown",
                    Location: ctx.TargetNode.GetLocation()))
            .Where(static x => x.Name != null);

        context.RegisterSourceOutput(nonStructs, static (ctx, data) =>
            ctx.ReportDiagnostic(Diagnostic.Create(Diagnostics.NotAStruct, data.Location, data.Name)));

        var specs = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                "ZeroAlloc.Specification.SpecificationAttribute",
                predicate: static (node, _) => node is StructDeclarationSyntax,
                transform: static (ctx, _) => GetSpecificationData(ctx))
            .Where(static info => info is not null)
            .Select(static (info, _) => info!);

        context.RegisterSourceOutput(specs, static (ctx, info) =>
        {
            if (!info.HasInterface)
            {
                ctx.ReportDiagnostic(Diagnostic.Create(Diagnostics.MissingInterface, info.Location, info.TypeName));
                return;
            }

            if (!info.IsPartial)
            {
                ctx.ReportDiagnostic(Diagnostic.Create(Diagnostics.NotPartial, info.Location, info.TypeName));
                return;
            }

            if (info.NonPartialContainingType is not null)
            {
                ctx.ReportDiagnostic(Diagnostic.Create(
                    Diagnostics.ContainingTypeNotPartial, info.Location, info.FullName, info.NonPartialContainingType));
                return;
            }

            if (!info.IsReadOnly)
                ctx.ReportDiagnostic(Diagnostic.Create(Diagnostics.NotReadonly, info.Location, info.TypeName));

            var source = GenerateSource(info);
            ctx.AddSource(info.HintName, SourceText.From(source, Encoding.UTF8));
        });
    }

    private static SpecificationInfo? GetSpecificationData(GeneratorAttributeSyntaxContext ctx)
    {
        var location = ctx.TargetNode.GetLocation();

        if (ctx.TargetSymbol is not INamedTypeSymbol structSymbol)
            return null;

        var specInterface = structSymbol.AllInterfaces
            .FirstOrDefault(i =>
                string.Equals(i.Name, "ISpecification", StringComparison.Ordinal) &&
                i.TypeArguments.Length == 1 &&
                string.Equals(i.ContainingNamespace.ToDisplayString(), "ZeroAlloc.Specification", StringComparison.Ordinal));

        var hasInterface = specInterface is not null;
        var candidateType = hasInterface
            ? specInterface!.TypeArguments[0].ToDisplayString()
            : "object";

        var accessibility = structSymbol.DeclaredAccessibility switch
        {
            Accessibility.Internal => "internal",
            Accessibility.Private => "private",
            Accessibility.Protected => "protected",
            Accessibility.ProtectedOrInternal => "protected internal",
            Accessibility.ProtectedAndInternal => "private protected",
            _ => "public"
        };

        return new SpecificationInfo(
            structSymbol.Name,
            HintNames.ForSpecification(structSymbol),
            structSymbol.ContainingNamespace.IsGlobalNamespace
                ? null
                : structSymbol.ContainingNamespace.ToDisplayString(),
            candidateType,
            structSymbol.IsReadOnly,
            structSymbol.IsPartialDefinition(),
            hasInterface,
            location,
            accessibility,
            structSymbol.ToDisplayString(),
            TypeDeclarations.Reference(structSymbol),
            TypeDeclarations.ContainingTypeHeaders(structSymbol),
            TypeDeclarations.FirstNonPartialContainingType(structSymbol)?.ToDisplayString());
    }

    // The spec is emitted inside its namespace, when it has one, and inside a partial declaration
    // of every containing type, outermost first, so the members land on the real type (#79).
    // Output for a spec at the top of a namespace is the same as before these were supported,
    // except that lines now always end in LF; the raw string used to take the source file's.
    private static string GenerateSource(SpecificationInfo info)
    {
        var type = info.TypeReference;
        var t = info.CandidateType;

        var sb = new StringBuilder();
        sb.Append("// <auto-generated/>\n");
        sb.Append("#nullable enable\n");
        sb.Append('\n');

        // Nesting depth: one level for the namespace and one per containing type, four spaces each.
        var depth = 0;
        if (info.Namespace is not null)
        {
            sb.Append("namespace ").Append(info.Namespace).Append('\n');
            sb.Append("{\n");
            depth++;
        }

        foreach (var header in info.ContainingTypeHeaders)
        {
            sb.Append(' ', depth * 4).Append(header).Append('\n');
            sb.Append(' ', depth * 4).Append("{\n");
            depth++;
        }

        var body = $$"""
            {{info.Accessibility}} partial struct {{type}}
            {
                public global::ZeroAlloc.Specification.AndSpecification<{{type}}, TOther, {{t}}> And<TOther>(TOther other)
                    where TOther : struct, global::ZeroAlloc.Specification.ISpecification<{{t}}> => new(this, other);

                public global::ZeroAlloc.Specification.OrSpecification<{{type}}, TOther, {{t}}> Or<TOther>(TOther other)
                    where TOther : struct, global::ZeroAlloc.Specification.ISpecification<{{t}}> => new(this, other);

                public global::ZeroAlloc.Specification.NotSpecification<{{type}}, {{t}}> Not() => new(this);

                public static implicit operator global::System.Linq.Expressions.Expression<global::System.Func<{{t}}, bool>>({{type}} spec)
                    => spec.ToExpression();
            }
            """;
        foreach (var line in body.Replace("\r\n", "\n").Split('\n'))
        {
            if (line.Length > 0) sb.Append(' ', depth * 4).Append(line);
            sb.Append('\n');
        }

        while (depth > 0)
        {
            depth--;
            sb.Append(' ', depth * 4).Append("}\n");
        }

        // The file has always ended at the last brace, without a newline.
        sb.Length--;
        return sb.ToString();
    }
}
