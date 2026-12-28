using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace OpenSDLC.ArchitectureTests.Support.Rules;

/// <summary>Finds types declared inside another type. No adopted analyzer reports them.</summary>
internal static class NestedTypes
{
    public static IReadOnlyList<string> In(string source) =>
    [
        .. CSharpSyntaxTree.ParseText(source).GetRoot().DescendantNodes()
            .Where(node => node.Parent is TypeDeclarationSyntax)
            .Select(NameOfType)
            .OfType<string>(),
    ];

    private static string? NameOfType(Microsoft.CodeAnalysis.SyntaxNode node) => node switch
    {
        ExtensionBlockDeclarationSyntax => null,
        BaseTypeDeclarationSyntax type => type.Identifier.Text,
        DelegateDeclarationSyntax type => type.Identifier.Text,
        _ => null,
    };
}
