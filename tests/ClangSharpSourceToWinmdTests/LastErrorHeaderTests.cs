using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using ClangSharpSourceToWinmd;
using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ClangSharpSourceToWinmdTests
{
    [TestClass]
    public class LastErrorHeaderTests
    {
        private const string Declaration = "int __stdcall Example(void* buffer, unsigned long count);";

        public TestContext TestContext { get; set; } = null!;

        [DataTestMethod]
        [DataRow("DbgHelp.h", "i686-pc-windows-msvc")]
        [DataRow("DbgHelp.h", "x86_64-pc-windows-msvc")]
        [DataRow("DbgHelp.h", "aarch64-pc-windows-msvc")]
        [DataRow("ImageHlp.h", "i686-pc-windows-msvc")]
        [DataRow("ImageHlp.h", "x86_64-pc-windows-msvc")]
        [DataRow("ImageHlp.h", "aarch64-pc-windows-msvc")]
        public void DebugCompleteOwners_PreserveLastErrorImportsWithoutTheSidecar(string owner, string target)
        {
            string root = RepositoryRoot();
            string include = Path.Combine(SdkPackagePath(), "c", "include", "10.0.28000.0");
            string header = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", owner));
            string winnt = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", "winnt.h"));
            string[] names = { "SymCleanup", "SymGetModuleBase64", "SymGetHomeDirectoryW" };
            var declarations = Regex.Matches(header,
                @"(?m)^(?:_Win32_SetLastError_\r?\n)?(?:BOOL|DWORD64|PWSTR)\r?\nIMAGEAPI\r?\n(?:SymCleanup|SymGetModuleBase64|SymGetHomeDirectoryW)\s*\([^;]*\);")
                .Cast<Match>().Select(match => match.Value).ToArray();
            Assert.AreEqual(names.Length, declarations.Length);
            string wrapper = "#include <windows.h>\n#include \"" + owner + "\"\n" + string.Join("\n", declarations);
            var compilerInclude = Run("pwsh", "-NoProfile", "-NonInteractive", "-Command",
                ". '" + Path.Combine(root, "scripts", "CommonUtils.ps1").Replace("'", "''") +
                "'; [IO.Path]::GetFullPath((Join-Path (Get-VcDirPath -Arch x64 -HostArch x64) '..\\..\\..\\include'))");
            Assert.AreEqual(0, compilerInclude.ExitCode, compilerInclude.Output);
            string settings = "--include-directory\n" + string.Join("\n",
                new[] { "um", "shared", "ucrt", "winrt" }.Select(folder => Path.Combine(include, folder))) +
                "\n" + compilerInclude.Output.Trim() +
                "\n--remap\nHANDLE__=void\n--additional\n-DWINVER=0x0A00\n-D_WIN32_WINNT=0x0A00\n-DNTDDI_VERSION=0x0A00000C";
            using var fixture = new Fixture();
            byte[]? expected = null;
            foreach (bool native in new[] { false, true })
            {
                string mode = owner + "-" + target + (native ? "-native" : "-legacy");
                var result = fixture.Scrape(native ? wrapper : wrapper.Replace("_Win32_SetLastError_", ""),
                    target, sal: true, libraryPath: "dbghelp.dll",
                    extraSettings: settings + (native ? "" : "\n--with-setlasterror\n" + string.Join("\n", names)),
                    headers: new Dictionary<string, string>
                    {
                        [owner] = native ? header : header.Replace("_Win32_SetLastError_", ""),
                        ["winnt.h"] = winnt,
                    });
                SaveDebugEvidence(Path.Combine(fixture.DirectoryPath, owner), mode);
                SaveDebugEvidence(Path.Combine(fixture.DirectoryPath, "winnt.h"), mode);
                SaveDebugEvidence(Path.Combine(fixture.DirectoryPath, "input.h"), mode);
                SaveDebugEvidence(Path.Combine(fixture.DirectoryPath, "settings.rsp"), mode);
                Assert.AreEqual(0, result.ExitCode, result.Output);
                SaveDebugEvidence(fixture.GeneratedSource, mode);
                string output = fixture.Emit();
                SaveDebugEvidence(output, mode);
                using var pe = new PEReader(File.OpenRead(output));
                var reader = pe.GetMetadataReader();
                var imports = ImportedMethods(reader);
                Assert.AreEqual(names.Length, imports.Length);
                foreach (string name in names)
                {
                    var method = imports.Single(method => reader.GetString(method.Name) == name);
                    var import = method.GetImport();
                    Assert.IsTrue(import.Attributes.HasFlag(MethodImportAttributes.SetLastError), name);
                    Assert.AreEqual("dbghelp.dll", reader.GetString(reader.GetModuleReference(import.Module).Name));
                    Assert.AreEqual(name, reader.GetString(import.Name));
                    Assert.AreEqual(name == "SymCleanup" ? 1 : name == "SymGetModuleBase64" ? 2 : 3,
                        method.GetParameters().Count(parameter => reader.GetParameter(parameter).SequenceNumber != 0));
                }
                byte[] bytes = File.ReadAllBytes(output);
                if (!native) expected = bytes;
                else CollectionAssert.AreEqual(expected!, bytes, "The entire legacy/native winmd must be identical.");
            }
        }

        private void SaveDebugEvidence(string path, string name)
        {
            string destination = Path.Combine(TestContext.ResultsDirectory!, name + "-" + Path.GetFileName(path));
            File.Copy(path, destination, overwrite: true);
            TestContext.AddResultFile(destination);
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void NativeMacroAliasAndErrorSetter_PreserveTheirActualImportIdentities(string target)
        {
            string headers = Path.Combine(RepositoryRoot(), "generation", "WinSDK", "RecompiledIdlHeaders", "um");
            string config = File.ReadAllText(Path.Combine(headers, "cfgmgr32.h"));
            string error = File.ReadAllText(Path.Combine(headers, "errhandlingapi.h"));
            string alias = Regex.Match(config,
                @"_Win32_SetLastError_\r?\nDWORD\r?\nWINAPI\r?\nCM_WaitNoPendingInstallEvents\([^;]+\);").Value;
            string setter = Regex.Match(error,
                @"_Win32_SetLastError_\r?\n(?:_Win32_SupportedOS_\w+_\r?\n)?WINBASEAPI\r?\nVOID\r?\nWINAPI\r?\nSetLastError\([^;]+\);").Value;
            Assert.AreNotEqual("", alias);
            Assert.AreNotEqual("", setter);
            string source = "#define WINBASEAPI\n#define WINAPI __stdcall\n#define VOID void\n" +
                "typedef unsigned long DWORD;\n" +
                "#define CM_WaitNoPendingInstallEvents CMP_WaitNoPendingInstallEvents\n" + alias + "\n" + setter;
            using var fixture = new Fixture();
            byte[]? expected = null;
            foreach (bool native in new[] { false, true })
            {
                var result = fixture.Scrape(native ? source : source.Replace("_Win32_SetLastError_", ""),
                    target, sal: true, extraSettings: native ? "" :
                        "--with-setlasterror\nCMP_WaitNoPendingInstallEvents\nSetLastError");
                Assert.AreEqual(0, result.ExitCode, result.Output);
                string output = fixture.Emit();
                using var pe = new PEReader(File.OpenRead(output));
                var reader = pe.GetMetadataReader();
                var methods = ImportedMethods(reader);
                Assert.AreEqual(2, methods.Length);
                foreach (var method in methods)
                {
                    string name = reader.GetString(method.Name);
                    Assert.IsTrue(name == "CMP_WaitNoPendingInstallEvents" || name == "SetLastError");
                    Assert.AreEqual(name, reader.GetString(method.GetImport().Name));
                    Assert.IsTrue(method.GetImport().Attributes.HasFlag(MethodImportAttributes.SetLastError));
                }
                if (!native) expected = File.ReadAllBytes(output);
                else CollectionAssert.AreEqual(expected!, File.ReadAllBytes(output));
            }
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void HeaderToWinmd_LegacyHeaderBothAndNeither(string target)
        {
            using var fixture = new Fixture();
            byte[]? legacyOutput = null;
            foreach (var mode in new[] { (Header: false, Legacy: true), (Header: true, Legacy: false),
                (Header: true, Legacy: true), (Header: false, Legacy: false) })
            {
                string header = (mode.Header ? "_Win32_SetLastError_\n" : "") + Declaration;
                var scrape = fixture.Scrape(header, target, mode.Legacy);
                Assert.AreEqual(0, scrape.ExitCode, scrape.Output);
                string winmd = fixture.Emit();
                using var pe = new PEReader(File.OpenRead(winmd));
                MetadataReader reader = pe.GetMetadataReader();
                MethodDefinition method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                    .Single(method => reader.GetString(method.Name) == "Example");
                MethodImport import = method.GetImport();
                Assert.AreEqual(mode.Header || mode.Legacy,
                    import.Attributes.HasFlag(MethodImportAttributes.SetLastError));
                Assert.AreEqual("test.dll", reader.GetString(reader.GetModuleReference(import.Module).Name));
                Assert.AreEqual("Example", reader.GetString(import.Name));
                Assert.IsTrue(import.Attributes.HasFlag(MethodImportAttributes.CallingConventionWinApi));
                Assert.AreEqual(2, method.GetParameters().Count);
                BlobReader signature = reader.GetBlobReader(method.Signature);
                signature.ReadSignatureHeader();
                Assert.AreEqual(2, signature.ReadCompressedInteger());
                Assert.AreEqual(SignatureTypeCode.Int32, signature.ReadSignatureTypeCode());
                Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
                Assert.AreEqual(SignatureTypeCode.Void, signature.ReadSignatureTypeCode());
                Assert.AreEqual(SignatureTypeCode.UInt32, signature.ReadSignatureTypeCode());
                Assert.AreEqual(0, signature.RemainingBytes);
                byte[] output = File.ReadAllBytes(winmd);
                if (legacyOutput == null) legacyOutput = output;
                if (mode.Header)
                    CollectionAssert.AreEqual(legacyOutput, output,
                        "Header relocation must preserve the complete winmd byte-for-byte.");
            }
        }

        [DataTestMethod]
        [DataRow("Win32Metadata.SetLastError()")]
        [DataRow("Win32Metadata.SetLastError(true)")]
        [DataRow("Win32Metadata.SetLastError=false")]
        [DataRow("Win32Metadata.SetLastError(")]
        [DataRow("Win32Metadata.Unknown")]
        public void OwnedPayloads_RejectMalformedValuedAndUnknown(string payload)
        {
            using var fixture = new Fixture();
            var result = fixture.Scrape($"__attribute__((annotate(\"{payload}\")))\n{Declaration}");
            Assert.AreNotEqual(0, result.ExitCode, result.Output);
            StringAssert.Contains(result.Output, "input.h:2:");
            StringAssert.Contains(result.Output, payload);
            Assert.IsFalse(File.Exists(fixture.GeneratedSource));
        }

        [DataTestMethod]
        [DataRow("__attribute__((annotate(\"Win32Metadata.SetLastError\", 1))) " + Declaration)]
        [DataRow("int __stdcall _Win32_SetLastError_ Example(void* buffer, unsigned long count);")]
        [DataRow(Declaration + "\n_Win32_SetLastError_ int field;")]
        [DataRow("int __stdcall Example(_Win32_SetLastError_ void* buffer, unsigned long count);")]
        [DataRow("struct Value { _Win32_SetLastError_ int field; };")]
        [DataRow("_Win32_SetLastError_ typedef int Alias;")]
        [DataRow("int __stdcall Example(void* buffer, unsigned long count) _Win32_SetLastError_;")]
        [DataRow("_Win32_SetLastError_ int Example() { return 0; }")]
        public void WrongTargetsArgumentsAndPlacement_AreSourceLocatedErrors(string header)
        {
            using var fixture = new Fixture();
            var result = fixture.Scrape(header);
            Assert.AreNotEqual(0, result.ExitCode, result.Output);
            StringAssert.Contains(result.Output, "input.h:");
            Assert.IsFalse(File.Exists(fixture.GeneratedSource));
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void RedeclarationsRepeatedIncludesAndRemaps_PreserveOneImport(bool remap)
        {
            using var fixture = new Fixture();
            var result = fixture.Scrape(Declaration + "\n_Win32_SetLastError_\n" + Declaration,
                remap: remap ? "Renamed" : null, repeatInclude: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var methods = ImportedMethods(reader);
            Assert.AreEqual(1, methods.Length);
            Assert.AreEqual(remap ? "Renamed" : "Example", reader.GetString(methods[0].Name));
            Assert.AreEqual("Example", reader.GetString(methods[0].GetImport().Name));
            Assert.IsTrue(methods[0].GetImport().Attributes.HasFlag(MethodImportAttributes.SetLastError));
        }

        [TestMethod]
        public void UnrelatedAnnotations_AreNotOwnedAndDoNotEnableLastError()
        {
            using var fixture = new Fixture();
            var result = fixture.Scrape("__attribute__((annotate(\"SetLastError\")))\n" +
                "__attribute__((annotate(\"ThirdParty.Unknown\", 1)))\n" + Declaration);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            Assert.IsFalse(ImportedMethods(reader).Single()
                .GetImport().Attributes.HasFlag(MethodImportAttributes.SetLastError));
        }

        [TestMethod]
        public void CHeader_UsesTheSameProductionTransport()
        {
            using var fixture = new Fixture();
            var legacy = fixture.Scrape(Declaration, legacy: true, language: "c");
            Assert.AreEqual(0, legacy.ExitCode, legacy.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit());
            var header = fixture.Scrape("_Win32_SetLastError_\n" + Declaration, language: "c");
            Assert.AreEqual(0, header.ExitCode, header.Output);
            byte[] actual = File.ReadAllBytes(fixture.Emit());
            CollectionAssert.AreEqual(expected, actual);
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void OrdinaryBuildHelpers_AreNoOps(string target)
        {
            using var fixture = new Fixture();
            var baseline = fixture.Scrape(Declaration, target, metadata: false);
            Assert.AreEqual(0, baseline.ExitCode, baseline.Output);
            byte[] baselineOutput = File.ReadAllBytes(fixture.Emit());
            var result = fixture.Scrape("_Win32_SetLastError_\n" + Declaration, target, metadata: false);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string winmd = fixture.Emit();
            using var pe = new PEReader(File.OpenRead(winmd));
            var reader = pe.GetMetadataReader();
            Assert.IsFalse(ImportedMethods(reader).Single()
                .GetImport().Attributes.HasFlag(MethodImportAttributes.SetLastError));
            CollectionAssert.AreEqual(baselineOutput, File.ReadAllBytes(winmd));
        }

        [TestMethod]
        public void WinHttpOwningPatch_ReplaysOnlyTheReviewedHeaderEdits()
        {
            string root = RepositoryRoot();
            const string legacyReference = "86ed37b2846440297afb087c4718acd1a1fb4ad8";
            var ancestry = Run("git", "-C", root, "merge-base", "--is-ancestor", legacyReference, "HEAD");
            Assert.AreEqual(0, ancestry.ExitCode, "The frozen legacy fixture must be reachable from the tested commit. " + ancestry.Output);
            string current = FullHeaderMigrationExperimentTests.ReadRecoveryText("RecompiledIdlHeaders/um/winhttp.h");
            var origin = Run("git", "-C", root, "show", $"{legacyReference}:generation/WinSDK/RecompiledIdlHeaders/um/winhttp.h");
            Assert.AreEqual(0, origin.ExitCode, origin.Output);
            string directory = Path.Combine(Path.GetTempPath(), "winhttp-patch-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(directory, "um"));
            try
            {
                string header = Path.Combine(directory, "um", "winhttp.h");
                File.WriteAllText(header, origin.Output, new UTF8Encoding(false));
                string patches = Path.Combine(directory, "patches");
                Directory.CreateDirectory(Path.Combine(patches, "post-midl"));
                File.WriteAllBytes(Path.Combine(patches, "post-midl", "winhttp.h.patch"),
                    FullHeaderMigrationExperimentTests.ReadRecoveryBytes("patches/post-midl/winhttp.h.patch"));
                var apply = Run("pwsh", "-NoProfile", "-NonInteractive", "-File",
                    Path.Combine(root, "scripts", "ApplySDKPatches.ps1"),
                    "-Phase", "post-midl", "-HeaderRoot", directory, "-SdkVersion", "10.0.28000.2705",
                    "-PatchRoot", patches,
                    "-MidlInputRoot", Path.Combine(SdkPackagePath(), "c", "include", "10.0.28000.0"),
                    "-SelectedPatches", "post-midl/winhttp.h.patch");
                Assert.AreEqual(0, apply.ExitCode, apply.Output);
                Assert.AreEqual(current.Replace("\r\n", "\n"), File.ReadAllText(header).Replace("\r\n", "\n"));
                Assert.AreEqual(3, current.Split("_Win32_SetLastError_").Length - 1);
                var legacy = Run("git", "-C", root, "show", $"{legacyReference}:generation/WinSDK/WithSetLastError.rsp");
                Assert.AreEqual(0, legacy.ExitCode, legacy.Output);
                var removed = new[] { "WinHttpReadData", "WinHttpReceiveResponse", "WinHttpSendRequest" };
                string expected = string.Join("\n", legacy.Output.Replace("\r\n", "\n").Split('\n')
                    .Where(line => !removed.Contains(line)));
                Assert.AreEqual(expected, FullHeaderMigrationExperimentTests.ReadRecoveryText("WithSetLastError.rsp").Replace("\r\n", "\n"));
            }
            finally { Directory.Delete(directory, true); }
        }

        [DataTestMethod]
        [DataRow("x86", 4, "/TC")]
        [DataRow("x64", 8, "/TC")]
        [DataRow("arm64", 8, "/TC")]
        [DataRow("x86", 4, "/TP")]
        [DataRow("x64", 8, "/TP")]
        [DataRow("arm64", 8, "/TP")]
        public void NativeCompiler_OrdinaryAndMetadataDefinesPreserveObjectAbi(string arch, int pointerSize, string language)
        {
            using var fixture = new Fixture();
            fixture.AssertNativeAbi(arch, pointerSize, language);
        }

        [DataTestMethod]
        [DataRow("_Win32_SetLastError_\n_Win32_SetLastError_\n")]
        [DataRow("__attribute__((annotate(\"ThirdParty.Annotation\")))\n_Win32_SetLastError_\n")]
        public void RepeatedAndNeighboringAnnotations_DoNotDuplicateBehavior(string prefix)
        {
            using var fixture = new Fixture();
            var result = fixture.Scrape(prefix + Declaration);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            Assert.IsTrue(ImportedMethods(pe.GetMetadataReader()).Single()
                .GetImport().Attributes.HasFlag(MethodImportAttributes.SetLastError));
        }

        internal sealed class Fixture : IDisposable
        {
            private readonly string directory = Path.Combine(Path.GetTempPath(), "last-error-header-" + Guid.NewGuid().ToString("N"));
            public string GeneratedSource => Path.Combine(this.directory, "generated", "Test.cs");
            public string DirectoryPath => this.directory;
            public string DiscoveredRemaps => File.ReadAllText(Path.Combine(this.directory, "remaps.rsp"));
            public IEnumerable<string> ConstantOutput { get; private set; } = Array.Empty<string>();
            public string EmissionDiagnostics { get; private set; } = "";

            public Fixture()
            {
                Directory.CreateDirectory(this.directory);
                Directory.CreateDirectory(Path.GetDirectoryName(this.GeneratedSource)!);
                File.Copy(Path.Combine(RepositoryRoot(), "generation", "WinSDK", "RecompiledIdlHeaders",
                    "shared", "win32metadata_annotations.h"), Path.Combine(this.directory, "win32metadata_annotations.h"));
                File.Copy(Path.Combine(RepositoryRoot(), "generation", "WinSDK", "inc", "sal.h"),
                    Path.Combine(this.directory, "sal.h"));
                File.Copy(Path.Combine(RepositoryRoot(), "generation", "WinSDK", "RecompiledIdlHeaders",
                    "shared", "concurrencysal.h"), Path.Combine(this.directory, "concurrencysal.h"));
                File.WriteAllText(Path.Combine(Path.GetDirectoryName(this.GeneratedSource)!, "Metadata.manual.cs"),
                    "namespace Test { public class NativeTypeNameAttribute : System.Attribute { public NativeTypeNameAttribute(string name) {} } }");
            }

            public (int ExitCode, string Output) Scrape(string header, string target = "x86_64-pc-windows-msvc",
                bool legacy = false, string? remap = null, bool repeatInclude = false, bool metadata = true, string language = "c++",
                bool sal = false, bool transitive = false, string extraSettings = "", string? includedHeader = null,
                string? scraperPath = null, string libraryPath = "test.dll", string namespaceName = "Test",
                IReadOnlyDictionary<string, string>? headers = null)
            {
                if (File.Exists(this.GeneratedSource)) File.Delete(this.GeneratedSource);
                if (headers != null)
                    foreach (var headerFile in headers)
                        File.WriteAllText(Path.Combine(this.directory, headerFile.Key), headerFile.Value);
                if (sal)
                {
                    File.Copy(Path.Combine(RepositoryRoot(), "generation", "WinSDK", "manual", "Metadata.cs"),
                        Path.Combine(Path.GetDirectoryName(this.GeneratedSource)!, "Attributes.manual.cs"), true);
                    File.WriteAllText(Path.Combine(Path.GetDirectoryName(this.GeneratedSource)!, "Usings.manual.cs"),
                        "global using Windows.Win32.Foundation.Metadata;");
                }
                File.WriteAllText(Path.Combine(this.directory, "input.h"), "#include \"win32metadata_annotations.h\"\n" +
                    (sal ? "#include \"sal.h\"\n" : "") + (transitive ? "#include \"inner.h\"\n" : header));
                if (transitive) File.WriteAllText(Path.Combine(this.directory, "inner.h"), header);
                if (includedHeader != null)
                {
                    File.WriteAllText(Path.Combine(this.directory, "inner.h"), includedHeader);
                    File.WriteAllText(Path.Combine(this.directory, "input.h"),
                        "#include \"inner.h\"\n" + File.ReadAllText(Path.Combine(this.directory, "input.h")));
                }
                File.WriteAllText(Path.Combine(this.directory, "main.cpp"),
                    "#ifdef __cplusplus\nextern \"C\" {\n#endif\n#include \"input.h\"\n" +
                    (repeatInclude ? "#include \"input.h\"\n" : "") + "#ifdef __cplusplus\n}\n#endif\n");
                string rsp = Path.Combine(this.directory, "settings.rsp");
                File.WriteAllText(rsp, $@"--file
{Path.Combine(this.directory, "main.cpp")}
--output
{this.GeneratedSource}
--language
{language}
--std
{(language == "c" ? "c17" : "c++17")}
--namespace
{namespaceName}
--include-directory
{this.directory}
--traverse
{Path.Combine(this.directory, transitive ? "inner.h" : "input.h")}
--libraryPath
{libraryPath}
--methodClassName
Apis
--config
compatible-codegen
generate-cpp-attributes
--additional
-target
{target}
{(sal ? "-D_USE_DECLSPECS_FOR_SAL=1\n-D_PREFAST_=1" : "")}
-Wno-ignored-attributes
{(metadata ? "-DWIN32METADATA" : "")}
{(legacy ? "--with-setlasterror\nExample" : "")}
{(remap != null ? "--remap\nExample=" + remap : "")}
{extraSettings}
");
                string scraper = scraperPath ?? Path.Combine(AppContext.BaseDirectory,
                    RuntimeInformation.RuntimeIdentifier, "Win32MetadataScraper.dll");
                Assert.IsTrue(File.Exists(scraper), "Missing production RID scraper: " + scraper);
                return Run("dotnet", scraper, Path.Combine(this.directory, "remaps.rsp"), "@" + rsp);
            }

            public string Emit(Dictionary<string, string>? memberRemaps = null, Dictionary<string, string>? requiredNamespaces = null,
                HashSet<string>? reducePointerLevels = null, Dictionary<string, Dictionary<string, string>>? enumAdditions = null)
            {
                reducePointerLevels ??= new HashSet<string>();
                var compilation = ClangSharpSourceCompilation.Create(
                    Path.GetDirectoryName(this.GeneratedSource), "crossarch",
                    memberRemaps ?? new Dictionary<string, string>(), enumAdditions ?? new Dictionary<string, Dictionary<string, string>>(),
                    Array.Empty<string>(), new Dictionary<string, string>(), requiredNamespaces ?? new Dictionary<string, string>(),
                    reducePointerLevels, Array.Empty<string>(), new Dictionary<string, string>(), new Dictionary<string, string>());
                var diagnostics = compilation.GetDiagnostics();
                this.EmissionDiagnostics = string.Join(Environment.NewLine, diagnostics.Select(d => d.ToString()));
                var errors = diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
                Assert.AreEqual(0, errors.Length, string.Join(Environment.NewLine, errors.Select(d => d.ToString())));
                string output = Path.Combine(this.directory, "Test.winmd");
                var generator = ClangSharpSourceWinmdGenerator.GenerateWindmdForCompilation(compilation,
                    new Dictionary<string, string>(), reducePointerLevels, new HashSet<string>(),
                    new Version(1, 0, 0, 0), output);
                this.EmissionDiagnostics += Environment.NewLine + string.Join(Environment.NewLine, generator.GetDiagnostics());
                Assert.IsTrue(generator.WroteWinmd, string.Join(Environment.NewLine, generator.GetDiagnostics()));
                return output;
            }

            public Dictionary<string, string> ScrapeConstants(string? enums = null)
            {
                string path = Path.Combine(this.directory, "enums.json");
                if (enums != null) File.WriteAllText(path, enums);
                var remaps = new Dictionary<string, string>();
                this.ConstantOutput = MetadataUtils.ConstantsScraper.ScrapeConstants(enums == null ? Array.Empty<string>() : new[] { path },
                    "Test", Path.GetDirectoryName(this.GeneratedSource)!, "using System;", new HashSet<string>(),
                    new Dictionary<string, string> { [Path.Combine(this.directory, "input.h")] = "Test" },
                    new Dictionary<string, string>(), remaps, new Dictionary<string, string>(),
                    new Dictionary<string, string>()).Output.ToArray();
                return remaps;
            }

            public string NativeObject => Path.Combine(this.directory, "abi.obj");
            public string OrdinaryNativeObject => Path.Combine(this.directory, "ordinary.obj");
            public string MetadataNativeObject => Path.Combine(this.directory, "metadata.obj");

            public void AssertNativeAbi(string arch, int pointerSize, string language, string additionalDeclarations = "")
            {
                string source = Path.Combine(this.directory, "abi.c");
                File.WriteAllText(source, $@"#include ""win32metadata_annotations.h""
typedef char VerifyPointerSize[(sizeof(void*) == {pointerSize}) ? 1 : -1];
#ifdef __cplusplus
extern ""C"" {{
#endif
_Win32_SetLastError_
_Win32_PreserveResult_
_Win32_ImportLibrary_(""hhctrl.ocx"")
_Win32_SupportedOS_WindowsXP_
{Declaration}
#define Low 1
#define High 0x80000000UL
_Win32_Enum_(Access, unsigned long, Low);
_Win32_FlagsEnum_(Options, unsigned long, Low, High);
enum _Win32_SupportedOS_Windows7_ Option {{ One = 1 }};
struct _Win32_SupportedOS_WindowsVista_ Record {{ int value; }};
typedef _Win32_SupportedOS_Windows8_ int (__stdcall *AvailabilityCallback)(int);
_Win32_AssociatedEnum_(Option) int __stdcall ParameterAbi(
    _Win32_Retained_ void* buffer, _Win32_Retval_ int* result,
    _Win32_ContainsInteriorPointers_ void* interior, _Win32_AssociatedEnum_(Option) unsigned long option);
typedef int (__stdcall *ExpectedParameterSignature)(void*, int*, void*, unsigned long);
ExpectedParameterSignature parameterSignatureCheck = &ParameterAbi;
typedef int (__stdcall *ExpectedSignature)(void*, unsigned long);
ExpectedSignature signatureCheck = &Example;
int __stdcall Caller(void) {{ return Example(0, 3); }}
{additionalDeclarations}
#ifdef __cplusplus
}}
#endif
");
                string script = "$ErrorActionPreference = 'Stop'; . " + Quote(Path.Combine(RepositoryRoot(), "scripts", "CommonUtils.ps1")) +
                    "; $compiler = Join-Path (Get-VcDirPath -Arch " + Quote(arch) + " -HostArch x64) 'cl.exe'; " +
                    "foreach ($mode in 'ordinary', 'metadata') { " +
                    "$arguments = @('/nologo', '/c', " + Quote(language) + ", " + Quote(source) +
                    ", " + Quote("/I" + this.directory) +
                    ", " + Quote("/Fo" + Path.Combine(this.directory, "abi.obj")) + "); " +
                    "if ($mode -eq 'metadata') { $arguments += '/DWIN32METADATA' }; " +
                    "& $compiler @arguments; if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }; " +
                    "Copy-Item -LiteralPath " + Quote(Path.Combine(this.directory, "abi.obj")) +
                    " -Destination (" + Quote(this.directory + Path.DirectorySeparatorChar) + " + $mode + '.obj') }";
                var result = Run("pwsh", "-NoProfile", "-NonInteractive", "-Command", script);
                Assert.AreEqual(0, result.ExitCode, result.Output);
                byte[] ordinary = File.ReadAllBytes(Path.Combine(this.directory, "ordinary.obj"));
                byte[] metadata = File.ReadAllBytes(Path.Combine(this.directory, "metadata.obj"));
                Assert.AreEqual(arch == "x86" ? 0x14c : arch == "x64" ? 0x8664 : 0xaa64, BitConverter.ToUInt16(ordinary, 0));
                // COFF timestamps are not part of the native ABI; compare every other byte.
                Array.Clear(ordinary, 4, 4);
                Array.Clear(metadata, 4, 4);
                CollectionAssert.AreEqual(ordinary, metadata);
            }

            public void Dispose() => Directory.Delete(this.directory, true);
        }

        private static string Quote(string value) => "'" + value.Replace("'", "''") + "'";

        private static MethodDefinition[] ImportedMethods(MetadataReader reader) =>
            reader.TypeDefinitions.Select(reader.GetTypeDefinition)
                .Single(type => reader.GetString(type.Name) == "Apis")
                .GetMethods().Select(reader.GetMethodDefinition).ToArray();

        internal static string RetainedAvailabilitySettings(string revision, IEnumerable<string> names)
        {
            var original = Run("git", "-C", RepositoryRoot(), "show",
                revision + ":generation/WinSDK/supportedOS.rsp");
            Assert.AreEqual(0, original.ExitCode, original.Output);
            var selectors = new HashSet<string>(names, StringComparer.Ordinal);
            foreach (string name in names.Where(name => name.EndsWith("A", StringComparison.Ordinal) ||
                name.EndsWith("W", StringComparison.Ordinal)))
                selectors.Add(name.Substring(0, name.Length - 1));
            string[] retained = original.Output.Replace("\r\n", "\n").Split('\n')
                .Where(line => line.IndexOf('=') > 0 && selectors.Contains(line.Substring(0, line.IndexOf('='))))
                .ToArray();
            return retained.Length == 0 ? "" : "\n--with-attribute\n" + string.Join("\n", retained);
        }

        internal static string RepositoryRoot()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "BuildTools", "BuildTools.proj")))
                directory = directory.Parent;
            return directory?.FullName ?? throw new InvalidOperationException("Cannot locate repository root.");
        }

        private static readonly Lazy<string> SdkPath = new(ResolveSdkPackagePath);

        internal static string SdkPackagePath()
        {
            string path = SdkPath.Value;
            Assert.AreEqual("10.0.28000.2705", Path.GetFileName(path.TrimEnd(Path.DirectorySeparatorChar)));
            Assert.IsTrue(Directory.Exists(path), "Missing test project's declared SDK package: " + path);
            return path;
        }

        private static string ResolveSdkPackagePath()
        {
            string script = ". " + Quote(Path.Combine(RepositoryRoot(), "scripts", "CommonUtils.ps1")) +
                "; Get-NugetPropsProperty -name PkgMicrosoft_Windows_SDK_CPP " +
                "-projectName ClangSharpSourceToWinmdTests.csproj 6>$null";
            var result = Run("pwsh", "-NoProfile", "-NonInteractive", "-Command", script);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            return result.Output.Trim();
        }

        internal static (int ExitCode, string Output) Run(string executable, params string[] arguments)
        {
            using var process = new Process { StartInfo = new ProcessStartInfo(executable) {
                UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true } };
            foreach (string argument in arguments) process.StartInfo.ArgumentList.Add(argument);
            process.Start();
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            process.WaitForExit();
            return (process.ExitCode, stdout.GetAwaiter().GetResult() + stderr.GetAwaiter().GetResult());
        }
    }
}
