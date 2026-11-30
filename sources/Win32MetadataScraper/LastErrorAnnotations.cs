using System;
using System.Collections.Generic;
using System.Linq;
using ClangSharp;
using ClangSharp.Interop;

namespace Win32MetadataScraper
{
    internal sealed class LastErrorAnnotations
    {
        private readonly DeclarationPrefixTokens declarationPrefixes;

        public LastErrorAnnotations(DeclarationPrefixTokens declarationPrefixes) =>
            this.declarationPrefixes = declarationPrefixes;

        private const string Owner = "Win32Metadata.";
        public HashSet<string> FunctionNames { get; } = new(StringComparer.Ordinal);

        public void Visit(Decl declaration)
        {
            uint? declarationStart = null;
            foreach (var attribute in declaration.Attrs)
            {
                if (attribute.Kind != CX_AttrKind.CX_AttrKind_Annotate ||
                    !attribute.Spelling.StartsWith(Owner, StringComparison.Ordinal))
                    continue;

                string payload = attribute.Spelling;
                if (payload != Owner + "SetLastError")
                    throw Error(attribute, $"Unknown or malformed owned annotation '{payload}'; this reader supports only valueless Win32Metadata.SetLastError.");
                if (attribute.CursorChildren.Any())
                    throw Error(attribute, "Win32Metadata.SetLastError accepts no arguments.");
                if (declaration is not FunctionDecl function || declaration is CXXMethodDecl || function.HasBody)
                    throw Error(attribute, "Win32Metadata.SetLastError requires an imported function declaration.");

                attribute.Extent.Start.GetExpansionLocation(out var attributeFile, out _, out _, out uint attributeOffset);
                declaration.Extent.Start.GetExpansionLocation(out var declarationFile, out _, out _, out _);
                declaration.Extent.End.GetExpansionLocation(out _, out _, out _, out uint declarationEnd);
                declarationStart ??= this.declarationPrefixes.GetDeclarationStart(function, attribute);
                // Clang propagates an annotation to other redeclarations, including earlier ones.
                if (attributeFile.Equals(declarationFile) &&
                    attributeOffset > declarationStart.Value && attributeOffset < declarationEnd)
                    throw Error(attribute, "Win32Metadata.SetLastError must precede the complete function declaration.");

                this.FunctionNames.Add(function.Name);
            }

            if (declaration is FunctionDecl containingFunction)
                foreach (var parameter in containingFunction.Parameters)
                    this.Visit(parameter);
        }


        private static FormatException Error(Attr attribute, string message)
        {
            attribute.Extent.Start.GetExpansionLocation(out var file, out uint line, out uint column, out _);
            return new FormatException($"{file.Name}:{line}:{column}: {message}");
        }
    }
}
