using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ClangSharpSourceToWinmdTests
{
    [TestClass]
    public class SupportedOSHeaderTests
    {
        [TestMethod]
        public void LegacyHeaderBothAndNeither_PreserveExactFinalMetadata()
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            byte[]? expected = null;
            foreach (var mode in new[] { (Header: false, Legacy: true), (Header: true, Legacy: false),
                (Header: true, Legacy: true), (Header: false, Legacy: false) })
            {
                var result = fixture.Scrape((mode.Header ? "_Win32_SupportedOS_WindowsXP_\n" : "") +
                    "int __stdcall Example(void);", sal: true,
                    extraSettings: mode.Legacy ? "--with-attribute\nExample=SupportedOSPlatform(\"windows5.1.2600\")" : "");
                Assert.AreEqual(0, result.ExitCode, result.Output);
                string output = fixture.Emit();
                using var pe = new PEReader(File.OpenRead(output));
                var reader = pe.GetMetadataReader();
                var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                    .Single(method => reader.GetString(method.Name) == "Example");
                Assert.AreEqual(mode.Header || mode.Legacy ? "windows5.1.2600" : null,
                    Platform(reader, method.GetCustomAttributes().ToArray()));
                if (expected == null) expected = File.ReadAllBytes(output);
                if (mode.Header) CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            }
        }

        [DataTestMethod]
        [DataRow("Win32Metadata.SupportedOSPlatform")]
        [DataRow("Win32Metadata.SupportedOSPlatform(windows5.0)")]
        [DataRow("Win32Metadata.SupportedOSPlatform(\"windows11\")")]
        [DataRow("Win32Metadata.SupportedOSPlatform(\"windows5.0\", \"windows6.1\")")]
        public void MalformedPayloads_FailAtTheSource(string payload)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("__attribute__((annotate(\"" +
                payload.Replace("\"", "\\\"") + "\"))) int Example(void);", sal: true);
            Assert.AreNotEqual(0, result.ExitCode, result.Output);
            StringAssert.Contains(result.Output, "input.h:");
            Assert.IsFalse(File.Exists(fixture.GeneratedSource));
        }

        [DataTestMethod]
        [DataRow("_Win32_SupportedOS_WindowsXP_ _Win32_SupportedOS_Windows7_ int Example(void);")]
        [DataRow("_Win32_SupportedOS_WindowsXP_ int Example(void);\n_Win32_SupportedOS_Windows7_ int Example(void);")]
        [DataRow("struct _Win32_SupportedOS_WindowsXP_ Record;\nstruct _Win32_SupportedOS_Windows7_ Record { int value; };")]
        [DataRow("struct Interface { virtual _Win32_SupportedOS_WindowsXP_ _Win32_SupportedOS_Windows7_ int Method() = 0; };")]
        [DataRow("int Example(_Win32_SupportedOS_WindowsXP_ int* value);")]
        [DataRow("struct Record { _Win32_SupportedOS_WindowsXP_ int value; };")]
        [DataRow("typedef _Win32_SupportedOS_WindowsXP_ int Scalar;")]
        [DataRow("typedef int (*Callback)(int); typedef _Win32_SupportedOS_WindowsXP_ Callback Alias;")]
        [DataRow("struct Record { int value; }; typedef _Win32_SupportedOS_WindowsXP_ struct Record Alias;")]
        [DataRow("__attribute__((annotate(\"Win32Metadata.SupportedOSPlatform(\\\"windows5.0\\\")\", 1))) int Example(void);")]
        public void ConflictingAndUnsupportedTargets_FailWithoutOutput(string header)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(header, sal: true);
            Assert.AreNotEqual(0, result.ExitCode, result.Output);
            StringAssert.Contains(result.Output, "input.h:");
            Assert.IsFalse(File.Exists(fixture.GeneratedSource));
        }

        [TestMethod]
        public void ConflictingLegacyAvailability_IsNotSilentlyOverridden()
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("_Win32_SupportedOS_WindowsXP_ int Example(void);", sal: true,
                extraSettings: "--with-attribute\nExample=SupportedOSPlatform(\"windows6.1\")");
            Assert.AreNotEqual(0, result.ExitCode, result.Output);
            StringAssert.Contains(result.Output, "Legacy SupportedOSPlatform conflicts");
            StringAssert.Contains(result.Output, "input.h:");
            Assert.IsFalse(File.Exists(fixture.GeneratedSource));
        }

        [TestMethod]
        public void NativeInlineConstCallbackOverload_RetainsExactLegacyAvailabilityFallback()
        {
            string path = Path.Combine(LastErrorHeaderTests.RepositoryRoot(), "generation", "WinSDK",
                "RecompiledIdlHeaders", "um", "dpa_dsa.h");
            string owner = File.ReadAllText(path);
            string callbacks = Regex.Match(owner,
                @"typedef int \(CALLBACK \*PFNDAENUMCALLBACK\).*?;\s*" +
                @"typedef int \(CALLBACK \*PFNDAENUMCALLBACKCONST\).*?;").Value;
            string handle = Regex.Match(owner, @"struct _DSA;\s*typedef struct _DSA \*HDSA;").Value;
            string declaration = Regex.Match(owner,
                @"WINCOMMCTRLAPI void\s+WINAPI DSA_DestroyCallback\([^;]+;").Value;
            string overload = Regex.Match(owner,
                @"extern ""C\+\+"" __inline void DSA_DestroyCallback\([^{]+\{[^}]+\}").Value;
            foreach (string part in new[] { callbacks, handle, declaration, overload })
                Assert.IsFalse(string.IsNullOrEmpty(part), "Missing complete native DSA owner.");
            string prefix = "#define CALLBACK __stdcall\n#define WINAPI __stdcall\n" +
                "#define WINCOMMCTRLAPI\n" + callbacks + "\n" + handle + "\n";
            using var fixture = new LastErrorHeaderTests.Fixture();
            var legacy = fixture.Scrape(prefix + declaration + "\n" + overload, sal: true,
                extraSettings: "--with-attribute\nDSA_DestroyCallback=SupportedOSPlatform(\"windows6.0.6000\")");
            Assert.AreEqual(0, legacy.ExitCode, legacy.Output);
            StringAssert.Contains(File.ReadAllText(fixture.GeneratedSource),
                "SupportedOSPlatform(\"windows6.0.6000\")");
            var native = fixture.Scrape(prefix + "_Win32_SupportedOS_WindowsVista_\n" +
                declaration + "\n" + overload, sal: true);
            Assert.AreNotEqual(0, native.ExitCode, native.Output);
            StringAssert.Contains(native.Output, "overload");
            Assert.IsFalse(File.Exists(fixture.GeneratedSource));
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void EarlierUnannotatedNativeHeader_StillEmitsFinalFunctionAvailability(bool remap)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var baseline = fixture.Scrape("int __stdcall Example(void);", sal: true,
                remap: remap ? "Renamed" : null,
                extraSettings: "--with-attribute\n" + (remap ? "Renamed" : "Example") +
                    "=SupportedOSPlatform(\"windows5.1.2600\")");
            Assert.AreEqual(0, baseline.ExitCode, baseline.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit());
            var result = fixture.Scrape("_Win32_SupportedOS_WindowsXP_ int __stdcall Example(void);", sal: true,
                includedHeader: "int __stdcall Example(void);", remap: remap ? "Renamed" : null);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(method => reader.GetString(method.Name) == (remap ? "Renamed" : "Example"));
            Assert.AreEqual("windows5.1.2600", Platform(reader, method.GetCustomAttributes().ToArray()));
        }

        [TestMethod]
        public void RepeatedDeclarationsAndAnnotations_EmitOneFact()
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("_Win32_SupportedOS_WindowsXP_\n" +
                "_Win32_SupportedOS_WindowsXP_ int Example(void);\nint Example(void);", sal: true, repeatInclude: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(method => reader.GetString(method.Name) == "Example");
            Assert.AreEqual("windows5.1.2600", Platform(reader, method.GetCustomAttributes().ToArray()));
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc", false)]
        [DataRow("i686-pc-windows-msvc", true)]
        [DataRow("x86_64-pc-windows-msvc", false)]
        [DataRow("x86_64-pc-windows-msvc", true)]
        [DataRow("aarch64-pc-windows-msvc", false)]
        [DataRow("aarch64-pc-windows-msvc", true)]
        public void ShippedMidlDefinitions_EitherIncludeOrderPreservesFinalAvailability(string target, bool baseFirst)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string Header(string owner) => File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", owner));
            AssertMidlAvailability(Header(baseFirst ? "ObjIdlbase.h" : "ObjIdl.h"),
                Header(baseFirst ? "ObjIdl.h" : "ObjIdlbase.h"), target);
        }

        internal static void AssertMidlAvailability(string firstHeader, string secondHeader, string target)
        {
            string Definitions(string text)
            {
                string declarations = "";
                foreach (string name in new[] { "IMalloc", "ISequentialStream", "IStream" })
                {
                    var forward = Regex.Match(text, @"struct _Win32_SupportedOS_Windows2000_ " + name + @";");
                    Assert.IsTrue(forward.Success, name);
                    var definition = Regex.Match(text, @"MIDL_INTERFACE\([^\r\n]+\)\s+" +
                        name + @"\s*:\s*public\s+\w+\s*\{.*?\r?\n    \};", RegexOptions.Singleline);
                    Assert.IsTrue(definition.Success, name);
                    declarations += forward.Value + "\n#ifndef __" + name + "_INTERFACE_DEFINED__\n#define __" + name +
                        "_INTERFACE_DEFINED__\n" + definition.Value + "\n#endif\n";
                }
                return declarations;
            }
            string header = @"
#define MIDL_INTERFACE(id) struct __declspec(uuid(id)) __declspec(novtable)
#define STDMETHODCALLTYPE __stdcall
typedef long HRESULT;
typedef unsigned long DWORD;
typedef unsigned long ULONG;
typedef __SIZE_TYPE__ SIZE_T;
struct GUID { unsigned long Data1; unsigned short Data2, Data3; unsigned char Data4[8]; };
typedef const GUID& REFIID;
struct LARGE_INTEGER { long long QuadPart; };
struct ULARGE_INTEGER { unsigned long long QuadPart; };
struct STATSTG { unsigned long type; };
enum STGC { STGC_DEFAULT = 0 };
enum LOCKTYPE { LOCK_WRITE = 1 };
enum STATFLAG { STATFLAG_DEFAULT = 0 };
MIDL_INTERFACE(""00000000-0000-0000-C000-000000000046"")
IUnknown {
    virtual HRESULT __stdcall QueryInterface(REFIID riid, void** value) = 0;
    virtual ULONG __stdcall AddRef(void) = 0;
    virtual ULONG __stdcall Release(void) = 0;
};
";
            header += Definitions(firstHeader) + Definitions(secondHeader);
            using var fixture = new LastErrorHeaderTests.Fixture();
            var baseline = fixture.Scrape(header.Replace("_Win32_SupportedOS_Windows2000_", ""), sal: true,
                target: target,
                extraSettings: "--config\ngenerate-native-inheritance-attribute\n--with-attribute\n" +
                    string.Join("\n", new[] { "IMalloc", "ISequentialStream", "IStream" }
                        .Select(name => name + "=SupportedOSPlatform(\"windows5.0\")")));
            Assert.AreEqual(0, baseline.ExitCode, baseline.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit());
            var result = fixture.Scrape(header, target, sal: true,
                extraSettings: "--config\ngenerate-native-inheritance-attribute");
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            foreach (var expectedType in new[] { ("IMalloc", 6), ("ISequentialStream", 2), ("IStream", 9) })
            {
                var type = reader.TypeDefinitions.Select(reader.GetTypeDefinition)
                    .Single(type => reader.GetString(type.Name) == expectedType.Item1);
                Assert.AreEqual("windows5.0", Platform(reader, type.GetCustomAttributes().ToArray()));
                Assert.AreEqual(expectedType.Item2, type.GetMethods().Count, expectedType.Item1);
                foreach (var method in type.GetMethods().Select(reader.GetMethodDefinition))
                    Assert.IsNull(Platform(reader, method.GetCustomAttributes().ToArray()), reader.GetString(method.Name));
            }
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void AnnotatedForwardDeclaration_ReachesFinalInterface(bool repeatInclude)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(@"
struct _Win32_SupportedOS_Windows2000_ IMalloc;
#ifndef FIXTURE_INTERFACES_DEFINED
#define FIXTURE_INTERFACES_DEFINED
struct __declspec(uuid(""00000000-0000-0000-C000-000000000046"")) IUnknown {
    virtual int __stdcall Query(void) = 0;
};
struct __declspec(uuid(""00000002-0000-0000-C000-000000000046"")) IMalloc : public IUnknown {
    virtual int __stdcall Method(void) = 0;
};
#endif", sal: true, repeatInclude: repeatInclude, extraSettings: "--config\ngenerate-native-inheritance-attribute");
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var type = reader.TypeDefinitions.Select(reader.GetTypeDefinition)
                .Single(type => reader.GetString(type.Name) == "IMalloc");
            Assert.AreEqual("windows5.0", Platform(reader, type.GetCustomAttributes().ToArray()));
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void NativeVersionGuardsWithoutAnnotations_DoNotInventAvailability(bool metadata)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("#if _WIN32_WINNT >= 0x0601\nint Example(void);\n#endif\n" +
                (metadata ? "" : "_Win32_SupportedOS_Windows7_\n") + "int Unannotated(void);", sal: true,
                metadata: metadata, extraSettings: "--additional\n-D_WIN32_WINNT=0x0A00");
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            foreach (var method in reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Where(method => reader.GetString(method.Name) is "Example" or "Unannotated"))
                Assert.IsNull(Platform(reader, method.GetCustomAttributes().ToArray()));
        }

        [TestMethod]
        public void HistoricalGeneratedHeaders_OnlyAddAuthoredAvailability()
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            using var legacyInputs = ZipFile.OpenRead(Path.Combine(root, "tests",
                "ClangSharpSourceToWinmdTests", "SupportedOSLegacyInputs.zip"));
            foreach (string owner in new[] { "ObjIdlbase.h", "ObjIdl.h" })
            {
                string path = "RecompiledIdlHeaders/um/" + owner;
                var legacy = legacyInputs.GetEntry("generation/WinSDK/" + path);
                Assert.IsNotNull(legacy, path);
                using var reader = new StreamReader(legacy.Open());
                AssertOnlyAvailabilityEdits(reader.ReadToEnd().Replace("\r\n", "\n"),
                    Encoding.UTF8.GetString(ProductionSalLocalHeaderTests.ReadBeforeCutover(path)).Replace("\r\n", "\n"));
            }
        }

        private static void AssertOnlyAvailabilityEdits(string legacy, string annotated)
        {
            string unannotated = Regex.Replace(annotated,
                @"#if defined\(__cplusplus\) && !defined\(CINTERFACE\)\n(?:struct _Win32_SupportedOS_Windows2000_ \w+;\n){3}#endif\n", "");
            Assert.AreEqual(legacy, Regex.Replace(unannotated, @"(?m)^[ \t]*_Win32_SupportedOS_\w+_\n", "")
                .Replace("#include <win32metadata_annotations.h>\n",
                    legacy.Contains("#include <win32metadata_annotations.h>\n") ? "#include <win32metadata_annotations.h>\n" : ""));
        }

        [TestMethod]
        public void OwningDeclarations_RetireOnlyExactlyMatchingSidecars()
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            // Complete original files exported from 19ab9e3800c641060f47d0e8369227e83ced55f3.
            using var legacyInputs = ZipFile.OpenRead(Path.Combine(root, "tests",
                "ClangSharpSourceToWinmdTests", "SupportedOSLegacyInputs.zip"));
            string Legacy(string path)
            {
                var entry = legacyInputs.GetEntry(path);
                Assert.IsNotNull(entry, path);
                using var reader = new StreamReader(entry.Open());
                return reader.ReadToEnd().Replace("\r\n", "\n");
            }
            string helper = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders",
                "shared", "win32metadata_annotations.h"));
            var versions = Regex.Matches(helper,
                @"#define _WIN32META_OS_VERSION_(\w+) ""SupportedOSPlatform\(\\""([^""]+)\\""\)""")
                .Cast<Match>().ToDictionary(match => match.Groups[1].Value, match => match.Groups[2].Value);
            Assert.AreEqual(20, versions.Count);
            var retired = new Dictionary<string, string>();
            int declarationCount = 0;
            string oldSidecar = Legacy("generation/WinSDK/supportedOS.rsp");
            var oldNames = Regex.Matches(oldSidecar, @"(?m)^(\w+)=").Cast<Match>()
                .Select(match => match.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
            foreach (string owner in new[] { "winhttp.h", "errhandlingapi.h", "handleapi.h", "combaseapi.h", "objbase.h", "ObjIdlbase.h", "ObjIdl.h" })
            {
                string path = "generation/WinSDK/RecompiledIdlHeaders/um/" + owner;
                string current = FullHeaderMigrationExperimentTests.ReadRecoveryText(
                    "RecompiledIdlHeaders/um/" + owner).Replace("\r\n", "\n");
                if (owner is not "ObjIdlbase.h" and not "ObjIdl.h")
                    AssertOnlyAvailabilityEdits(Legacy(path), current);
                foreach (Match match in Regex.Matches(current,
                    @"(?m)^[ \t]*(?:struct )?_Win32_SupportedOS_(\w+)_(?:\n| )([^;]+;)"))
                {
                    declarationCount++;
                    string declaration = match.Groups[2].Value;
                    string name;
                    if (owner is "ObjIdlbase.h" or "ObjIdl.h")
                        name = Regex.Match(declaration, @"^(\w+);").Groups[1].Value;
                    else
                    {
                        declaration = Regex.Replace(declaration, @"//[^\r\n]*|/\*.*?\*/", "", RegexOptions.Singleline);
                        name = Regex.Matches(declaration, @"\b(\w+)\s*\(").Cast<Match>()
                            .Select(call => call.Groups[1].Value).Where(oldNames.Contains).Single();
                    }
                    Assert.IsFalse(string.IsNullOrEmpty(name), match.Value);
                    string value = $"SupportedOSPlatform(\"{versions[match.Groups[1].Value]}\")";
                    if (retired.TryGetValue(name, out var existing)) Assert.AreEqual(existing, value, name);
                    retired[name] = value;
                }
            }
            Assert.AreEqual(178, retired.Count);
            Assert.AreEqual(182, declarationCount);
            foreach (string owner in new[] { "ObjIdl", "ObjIdlbase" })
                Assert.IsFalse(File.Exists(Path.Combine(root, "generation", "WinSDK", "patches", "post-midl", owner + ".h.patch")));
            string idl = FullHeaderMigrationExperimentTests.ReadRecoveryText("RecompiledIdlHeaders/um/ObjIdlbase.Idl");
            foreach (string name in new[] { "IMalloc", "ISequentialStream", "IStream" })
                StringAssert.Contains(idl, "cpp_quote(\"struct _Win32_SupportedOS_Windows2000_ " + name + ";\")");
            foreach (var fact in retired)
                StringAssert.Contains(oldSidecar, fact.Key + "=" + fact.Value + "\n");
            string expected = string.Join("\n", oldSidecar.Split('\n').Where(line =>
                !retired.ContainsKey(line.Split('=')[0])));
            Assert.AreEqual(expected, FullHeaderMigrationExperimentTests.ReadRecoveryText("supportedOS.rsp").Replace("\r\n", "\n"));
        }

        [DataTestMethod]
        [DataRow("winhttp.h", "WinHttpCheckPlatform", "windows5.1.2600")]
        [DataRow("errhandlingapi.h", "GetErrorMode", "windows6.0.6000")]
        [DataRow("combaseapi.h", "CoGetCurrentProcess", "windows5.0")]
        public void ShippedNativeDeclarations_ReachFinalWinmdWithoutSidecars(string owner, string name, string version)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string header = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", owner));
            var declaration = Regex.Matches(header, @"(?m)^_Win32_SupportedOS_\w+_\r?\n[^;]+;")
                .Cast<Match>().Single(match => Regex.IsMatch(match.Value, @"\b" + name + @"\s*\("));
            const string prefixes = @"
#define WINHTTPAPI __declspec(dllimport)
#define WINBASEAPI __declspec(dllimport)
#define WINOLEAPI_(type) __declspec(dllimport) type __stdcall
#define WINAPI __stdcall
typedef unsigned long DWORD;
typedef unsigned int UINT;
typedef int BOOL;
typedef void VOID;
";
            using var fixture = new LastErrorHeaderTests.Fixture();
            var legacy = fixture.Scrape(prefixes + Regex.Replace(declaration.Value,
                @"_Win32_SupportedOS_\w+_", ""), sal: true,
                extraSettings: $"--with-attribute\n{name}=SupportedOSPlatform(\"{version}\")");
            Assert.AreEqual(0, legacy.ExitCode, legacy.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit());
            var result = fixture.Scrape(prefixes + declaration.Value, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(method => reader.GetString(method.Name) == name);
            Assert.AreEqual(version, Platform(reader, method.GetCustomAttributes().ToArray()));
            Assert.IsFalse(File.ReadAllLines(Path.Combine(root, "generation", "WinSDK", "supportedOS.rsp"))
                .Any(line => line.StartsWith(name + "=", StringComparison.Ordinal)));
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void WsdFactories_AllNativeDeclarationsPreserveFinalMetadata(string target)
        {
            const string predecessor = "e12b5a4aa7b4136880b00b3cc2cdc853de3463a8";
            string root = LastErrorHeaderTests.RepositoryRoot();
            string oldSidecar = Encoding.UTF8.GetString(PropertyComOutputHeaderTests.ReadOriginalBytes(
                "supportedOS.rsp", predecessor));
            string currentSidecar = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "supportedOS.rsp"));
            string source = "";
            var facts = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var owner in new[] { ("Wsdattachment", 1), ("Wsdbase", 4), ("Wsdclient", 3),
                ("Wsddisco", 4), ("Wsdhost", 3), ("Wsdxml", 2) })
            {
                string path = "RecompiledIdlHeaders/um/" + owner.Item1 + ".h";
                string header = Encoding.Latin1.GetString(File.ReadAllBytes(Path.Combine(root, "generation",
                    "WinSDK", path.Replace('/', Path.DirectorySeparatorChar))));
                var declarations = Regex.Matches(header,
                    @"(?m)^(_Win32_SupportedOS_(WindowsVista|Windows7)_)\r?\n(HRESULT WINAPI\r?\n(WSD\w+)\([^;]+;)")
                    .Cast<Match>().ToArray();
                Assert.AreEqual(owner.Item2, declarations.Length, owner.Item1);
                string restored = header;
                foreach (var declaration in declarations)
                {
                    string name = declaration.Groups[4].Value;
                    string version = declaration.Groups[2].Value == "Windows7" ? "windows6.1" : "windows6.0.6000";
                    StringAssert.Contains(oldSidecar, name + "=SupportedOSPlatform(\"" + version + "\")");
                    Assert.IsFalse(Regex.IsMatch(currentSidecar, @"(?m)^" + name + "="), name);
                    facts.Add(name, version);
                    source += declaration.Value + "\n";
                    restored = restored.Replace(declaration.Value, declaration.Groups[3].Value, StringComparison.Ordinal);
                }
                CollectionAssert.AreEqual(PropertyComOutputHeaderTests.ReadOriginalBytes(path, predecessor),
                    Encoding.Latin1.GetBytes(restored), owner.Item1 + ": conserve every other native byte.");
            }
            Assert.AreEqual(17, facts.Count);
            string include = Path.Combine(LastErrorHeaderTests.SdkPackagePath(), "c", "include", "10.0.28000.0");
            var compilerInclude = LastErrorHeaderTests.Run("pwsh", "-NoProfile", "-NonInteractive", "-Command",
                ". '" + Path.Combine(root, "scripts", "CommonUtils.ps1").Replace("'", "''") +
                "'; [IO.Path]::GetFullPath((Join-Path (Get-VcDirPath -Arch x64 -HostArch x64) '..\\..\\..\\include'))");
            Assert.AreEqual(0, compilerInclude.ExitCode, compilerInclude.Output);
            string settings = "--include-directory\n" + string.Join("\n",
                new[] { "um", "shared", "ucrt", "winrt" }.Select(folder => Path.Combine(include, folder))) +
                "\n" + compilerInclude.Output.Trim() +
                "\n--traverse\n" + string.Join("\n", new[] { "wsdxmldom.h", "wsdtypes.h", "Wsdutil.h",
                    "Wsdbase.h", "Wsdhost.h", "Wsdclient.h", "Wsddisco.h", "Wsdattachment.h", "Wsdxml.h",
                    "unknwnbase.h", "objidlbase.h", "winnt.h", "wincrypt.h", "minwinbase.h" }
                    .Select(header => Path.Combine(include, "um", header))
                    .Concat(new[] { "wtypesbase.h", "minwindef.h" }
                        .Select(header => Path.Combine(include, "shared", header)))
                    .Append(Path.Combine(compilerInclude.Output.Trim(), "excpt.h"))) +
                "\n--config\nexclude-com-proxies\nexclude-funcs-with-body" +
                "\n--additional\n-DWINVER=0x0A00\n-D_WIN32_WINNT=0x0A00\n-DNTDDI_VERSION=0x0A00000C";
            const string prefix = "#include <windows.h>\n#include <wsdapi.h>\n";
            using var fixture = new LastErrorHeaderTests.Fixture();
            var legacy = fixture.Scrape(prefix + Regex.Replace(source, @"(?m)^_Win32_SupportedOS_\w+_\r?\n", ""),
                target, sal: true, libraryPath: "wsdapi.dll", extraSettings: settings + "\n--with-attribute\n" +
                string.Join("\n", facts.Select(fact => fact.Key + "=SupportedOSPlatform(\"" + fact.Value + "\")")));
            Assert.AreEqual(0, legacy.ExitCode, legacy.Output);
            RetainFactoryDependencyClosure();
            byte[] expected = File.ReadAllBytes(fixture.Emit());
            var native = fixture.Scrape(prefix + source, target, sal: true, libraryPath: "wsdapi.dll", extraSettings: settings);
            Assert.AreEqual(0, native.ExitCode, native.Output);
            RetainFactoryDependencyClosure();
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            foreach (var fact in facts)
            {
                var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                    .Single(method => reader.GetString(method.Name) == fact.Key);
                Assert.AreEqual(fact.Value, Platform(reader, method.GetCustomAttributes().ToArray()), fact.Key);
                ImportLibraryHeaderTests.AssertImport(output, fact.Key, fact.Key, "wsdapi.dll");
            }

            void RetainFactoryDependencyClosure()
            {
                var unit = CSharpSyntaxTree.ParseText(File.ReadAllText(fixture.GeneratedSource)).GetCompilationUnitRoot();
                var ns = unit.Members.OfType<NamespaceDeclarationSyntax>().Single();
                var declarations = ns.Members.Where(member => member is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax)
                    .ToDictionary(member => member is BaseTypeDeclarationSyntax type ? type.Identifier.ValueText :
                        ((DelegateDeclarationSyntax)member).Identifier.ValueText, StringComparer.Ordinal);
                var originalApis = (ClassDeclarationSyntax)declarations["Apis"];
                var groups = originalApis.Members.OfType<MethodDeclarationSyntax>()
                    .Where(method => facts.ContainsKey(method.Identifier.ValueText) &&
                        method.Modifiers.Any(SyntaxKind.ExternKeyword))
                    .GroupBy(method => method.Identifier.ValueText).ToArray();
                Assert.AreEqual(facts.Count, groups.Length);
                foreach (var group in groups)
                {
                    Assert.AreEqual(2, group.Count(), group.Key + ": SDK declaration and replayed owner.");
                    Assert.AreEqual(group.First().ReturnType.ToString(), group.Last().ReturnType.ToString(), group.Key);
                    Assert.AreEqual(group.First().ParameterList.ToString(), group.Last().ParameterList.ToString(), group.Key);
                }
                var methods = groups.Select(group => group.Last()).ToArray();
                var apis = originalApis.WithMembers(new SyntaxList<MemberDeclarationSyntax>(methods));
                var retained = new HashSet<string>(StringComparer.Ordinal) { "Apis" };
                var pending = new Queue<MemberDeclarationSyntax>();
                pending.Enqueue(apis);
                while (pending.TryDequeue(out var declaration))
                {
                    foreach (var name in declaration.DescendantNodes().OfType<IdentifierNameSyntax>()
                        .Select(identifier => identifier.Identifier.ValueText))
                    {
                        if (declarations.TryGetValue(name, out var dependency) && retained.Add(name))
                            pending.Enqueue(dependency);
                    }
                }

                // Keep complete genuine dependency definitions, not unrelated SDK APIs or fabricated pointer types.
                var members = ns.Members.Where(member => declarations.Any(entry =>
                    entry.Value == member && retained.Contains(entry.Key)))
                    .Select(member => member == originalApis ? apis : member);
                File.WriteAllText(fixture.GeneratedSource,
                    unit.ReplaceNode(ns, ns.WithMembers(new SyntaxList<MemberDeclarationSyntax>(members))).ToFullString());
            }
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void NativeUseSites_ReachFinalWinmd(string target)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(@"
_Win32_SupportedOS_WindowsXP_ int __stdcall Example(void);
struct _Win32_SupportedOS_WindowsVista_ Record { int value; };
enum _Win32_SupportedOS_Windows7_ Choice { First = 1 };
struct __declspec(uuid(""00000000-0000-0000-C000-000000000046"")) Interface {
    virtual _Win32_SupportedOS_Windows8_ int __stdcall Method(void) = 0;
};
typedef _Win32_SupportedOS_Windows81_ int (__stdcall *Callback)(int);
int __stdcall Unannotated(void);
", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            foreach (var expected in new[] { ("Example", "windows5.1.2600"), ("Record", "windows6.0.6000"),
                ("Choice", "windows6.1"), ("Method", "windows8.0"), ("Callback", "windows8.1") })
            {
                var attributes = reader.TypeDefinitions.Select(reader.GetTypeDefinition)
                    .Where(type => reader.GetString(type.Name) == expected.Item1)
                    .SelectMany(type => type.GetCustomAttributes())
                    .Concat(reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                        .Where(method => reader.GetString(method.Name) == expected.Item1)
                        .SelectMany(method => method.GetCustomAttributes()));
                Assert.AreEqual(expected.Item2, Platform(reader, attributes.ToArray()), expected.Item1);
            }
            var unannotated = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(method => reader.GetString(method.Name) == "Unannotated");
            Assert.IsNull(Platform(reader, unannotated.GetCustomAttributes().ToArray()));
            var interfaceMethod = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(method => reader.GetString(method.Name) == "Method");
            Assert.AreEqual("Interface", reader.GetString(reader.GetTypeDefinition(interfaceMethod.GetDeclaringType()).Name));
        }

        [DataTestMethod]
        [DataRow("DirectML.h", "DML_CREATE_DEVICE_FLAGS", "DMLCreateDevice", "windows10.0.10240")]
        [DataRow("ShlObj_core.h", "KNOWN_FOLDER_FLAG", "SHGetKnownFolderIDList", "windows6.0.6000")]
        public void NativeEnumOperatorBoundary_LeavesAvailabilityOnTheFollowingExport(
            string owner, string flags, string name, string version)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string headers = Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um");
            string header = File.ReadAllText(Path.Combine(headers, owner));
            var following = Regex.Match(header, @"DEFINE_ENUM_FLAG_OPERATORS\(" + flags + @"\)([^;]+;)");
            Assert.IsTrue(following.Success, "Missing complete native export after enum operators.");
            StringAssert.Contains(following.Groups[1].Value, name + "(");
            string sdk = Path.Combine(LastErrorHeaderTests.SdkPackagePath(), "c", "include", "10.0.28000.0");
            var compilerInclude = LastErrorHeaderTests.Run("pwsh", "-NoProfile", "-NonInteractive", "-Command",
                ". '" + Path.Combine(root, "scripts", "CommonUtils.ps1").Replace("'", "''") +
                "'; [IO.Path]::GetFullPath((Join-Path (Get-VcDirPath -Arch x64 -HostArch x64) '..\\..\\..\\include'))");
            Assert.AreEqual(0, compilerInclude.ExitCode, compilerInclude.Output);
            string settings = "--include-directory\n" + string.Join("\n",
                new[] { "um", "shared", "ucrt", "winrt" }.Select(folder => Path.Combine(sdk, folder))) +
                "\n" + compilerInclude.Output.Trim() +
                "\n--remap\nHANDLE__=void\n--additional\n-DWINVER=0x0A00\n-D_WIN32_WINNT=0x0A00\n-DNTDDI_VERSION=0x0A00000C";
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("#include <windows.h>\n#include \"" + owner + "\"\n" +
                following.Groups[1].Value, sal: true, extraSettings: settings,
                headers: new Dictionary<string, string>
                {
                    [owner] = header,
                    ["winnt.h"] = File.ReadAllText(Path.Combine(headers, "winnt.h")),
                });
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string generated = File.ReadAllText(fixture.GeneratedSource);
            int declaration = generated.IndexOf(" " + name + "(", StringComparison.Ordinal);
            Assert.IsTrue(declaration >= 0, "The native exported declaration must be generated.");
            int start = generated.LastIndexOf("\n\n", declaration, StringComparison.Ordinal);
            StringAssert.Contains(generated.Substring(start < 0 ? 0 : start,
                declaration - (start < 0 ? 0 : start)), "SupportedOSPlatform(\"" + version + "\")");
        }

        internal static string? Platform(MetadataReader reader, CustomAttributeHandle[] attributes)
        {
            var values = attributes.Select(reader.GetCustomAttribute).Where(attribute =>
            {
                var constructor = reader.GetMemberReference((MemberReferenceHandle)attribute.Constructor);
                var type = reader.GetTypeReference((TypeReferenceHandle)constructor.Parent);
                return reader.GetString(type.Name) == "SupportedOSPlatformAttribute";
            }).Select(attribute =>
            {
                var blob = reader.GetBlobReader(attribute.Value);
                Assert.AreEqual(1, blob.ReadUInt16());
                return blob.ReadSerializedString();
            }).ToArray();
            Assert.IsTrue(values.Length <= 1, "Availability must be non-repeatable.");
            return values.SingleOrDefault();
        }
    }
}
