using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ClangSharpSourceToWinmdTests
{
    [TestClass]
    public class FullHeaderMigrationExperimentTests
    {
        public TestContext TestContext { get; set; } = null!;

        // Historical one-layer byte audits must not bind to the evolving migration corpus.
        internal static byte[] ReadRecoveryBytes(string path) => PropertyComOutputHeaderTests.ReadOriginalBytes(
            path, "a9a5406f7a52b144094d2d6c9972907bdaa2540d");

        internal static string ReadRecoveryText(string path)
        {
            using var reader = new StreamReader(new MemoryStream(ReadRecoveryBytes(path)));
            return reader.ReadToEnd();
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void FileApiProducer_RequiresCleanupDeclarationBeforeTypedOperand(string target)
        {
            string native = Sdk("um", "fileapi.h");
            string producer = Slice(native, @"WINBASEAPI\s+HANDLE\s+WINAPI\s+FindFirstVolumeW\s*\([^;]+;");
            string cleanup = Slice(native, @"WINBASEAPI\s+BOOL\s+WINAPI\s+FindVolumeClose\s*\([^;]+;");
            const string types = "#define WINBASEAPI\n#define WINAPI __stdcall\n" +
                "typedef int BOOL; typedef unsigned long DWORD; typedef void* HANDLE; typedef wchar_t* LPWSTR;\n";
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(types + "_Win32_RAIIFree_(FindVolumeClose)\n" + producer,
                target, sal: true);
            Assert.AreNotEqual(0, result.ExitCode);
            StringAssert.Contains(result.Output, "undeclared identifier 'FindVolumeClose'");
            result = fixture.Scrape(types + cleanup + "\n_Win32_RAIIFree_(FindVolumeClose)\n" + producer,
                target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(item => reader.GetString(item.Name) == "FindFirstVolumeW");
            var returned = method.GetParameters().Select(reader.GetParameter)
                .Single(item => item.SequenceNumber == 0);
            Assert.AreEqual(1, returned.GetCustomAttributes().Select(reader.GetCustomAttribute)
                .Count(item => ParameterHeaderTests.AttributeName(reader, item) == "RAIIFreeAttribute"));
        }

        [TestMethod]
        public void OldAmsiCommentCarrier_DoesNotReplaceCurrentAvailabilityTransport()
        {
            string declaration = Slice(Sdk("um", "amsi.h"),
                @"STDAPI_\(VOID\)\s+AmsiUninitialize\s*\([^;]+;");
            const string types = "#define STDAPI_(type) type __stdcall\n" +
                "typedef void VOID; typedef struct HAMSICONTEXT__* HAMSICONTEXT;\n";
            const string comment =
                "/* Win32Metadata: function ::AmsiUninitialize => SupportedOSPlatform(\"windows10.0.10240\") */\n";
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(types + comment + declaration, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            AssertAvailability(fixture.Emit(), expected: false);
            result = fixture.Scrape(types + "_Win32_SupportedOS_10240_\n" + declaration, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            AssertAvailability(fixture.Emit(), expected: true);
        }

        [TestMethod]
        public void OldGrGlobalGroup_ProjectsPointerSentinelAsIncorrectUInt32()
        {
            string sentinel = Slice(Sdk("um", "winuser.h"),
                @"(?m)^#define GR_GLOBAL\s+\(\(HANDLE\)-2\)[^\r\n]*");
            string group = Slice(ExperimentInput(),
                @"typedef _WIN32META_ANNOTATION_\(""Enum\(GR_GLOBAL\)"",\s*\(unsigned int\)-2\)\s*unsigned int GET_GUI_RESOURCES_FLAGS;");
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("typedef void* HANDLE;\n" + sentinel + "\n" + group, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var field = reader.FieldDefinitions.Select(reader.GetFieldDefinition)
                .Single(item => reader.GetString(item.Name) == "GR_GLOBAL");
            var constant = reader.GetConstant(field.GetDefaultValue());
            Assert.AreEqual(ConstantTypeCode.UInt32, constant.TypeCode);
            Assert.AreEqual(0xfffffffeU, reader.GetBlobReader(constant.Value).ReadUInt32());
        }

        [TestMethod]
        public void GenuineHandleIdentity_StillNeedsExplicitNominalProjectionPolicy()
        {
            string handle = Slice(Sdk("um", "winnt.h"), @"typedef void \*HANDLE;");
            string borrowed = Slice(Sdk("um", "processthreadsapi.h"),
                @"WINBASEAPI\s+HANDLE\s+WINAPI\s+GetCurrentProcess\s*\([^;]+;");
            string input = "#define WINBASEAPI\n#define WINAPI __stdcall\ntypedef void VOID;\n" + handle + "\n" + borrowed;
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(input, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using (var pe = new PEReader(File.OpenRead(fixture.Emit())))
            {
                var reader = pe.GetMetadataReader();
                Assert.IsFalse(reader.TypeDefinitions.Select(reader.GetTypeDefinition)
                    .Any(item => reader.GetString(item.Name) == "HANDLE"));
            }
            result = fixture.Scrape(input, sal: true, extraSettings: "--native-typedef\nHANDLE");
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using (var pe = new PEReader(File.OpenRead(fixture.Emit())))
            {
                var reader = pe.GetMetadataReader();
                Assert.IsTrue(reader.TypeDefinitions.Select(reader.GetTypeDefinition)
                    .Any(item => reader.GetString(item.Name) == "HANDLE"));
                Assert.IsFalse(reader.CustomAttributes.Select(reader.GetCustomAttribute)
                    .Any(item => ParameterHeaderTests.AttributeName(reader, item) == "RAIIFreeAttribute"));
            }
        }

        [TestMethod]
        public void ServiceErrorGroup_RequiresConstantFromItsActualOwner()
        {
            string group = Slice(ExperimentInput(),
                @"_Win32_AssociatedConstant_\(SERVICE_NO_CHANGE\)\s+_Win32_Enum_\(SERVICE_ERROR,[^;]+;");
            string values = string.Join("\n", Regex.Matches(Sdk("um", "winnt.h"),
                @"(?m)^#define SERVICE_ERROR_\w+\s+[^\r\n]+").Select(match => match.Value));
            string sentinel = Slice(Sdk("um", "winsvc.h"), @"(?m)^#define SERVICE_NO_CHANGE\s+[^\r\n]+");
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(values + "\n" + group, sal: true);
            Assert.AreNotEqual(0, result.ExitCode);
            StringAssert.Contains(result.Output, "undeclared identifier 'SERVICE_NO_CHANGE'");
            result = fixture.Scrape(values + "\n" + sentinel + "\n" + group, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
        }

        [TestMethod]
        public void RegionToGenericGdiHandle_StillConflictsAfterDeclarationOrderIsRepaired()
        {
            string macro = Slice(Sdk("um", "winnt.h"),
                @"(?m)^#define DECLARE_HANDLE\(name\) struct name##__\{int unused;\}; typedef struct name##__ \*name");
            string region = Slice(Sdk("shared", "minwindef.h"), @"DECLARE_HANDLE\(HRGN\);");
            string generic = Slice(Sdk("shared", "windef.h"), @"typedef void NEAR\* HGDIOBJ;");
            string association = Slice(ExperimentInput(), @"_Win32_AlsoUsableFor_\(HGDIOBJ\) typedef HRGN HRGN;");
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(macro + "\n" + region + "\n" + association, sal: true);
            Assert.AreNotEqual(0, result.ExitCode);
            StringAssert.Contains(result.Output, "undeclared identifier 'HGDIOBJ'");
            result = fixture.Scrape("#define NEAR\n" + macro + "\n" + region + "\n" +
                generic + "\n" + association, sal: true);
            Assert.AreNotEqual(0, result.ExitCode);
            StringAssert.Contains(result.Output, "AlsoUsableFor target 'HGDIOBJ' has conflicting native storage.");
            Assert.IsFalse(File.Exists(fixture.GeneratedSource));
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void RegionProducer_RejectsGenuineGenericGdiCleanupDespiteEarlierDeclaration(string target)
        {
            string macro = Slice(Sdk("um", "winnt.h"),
                @"(?m)^#define DECLARE_HANDLE\(name\) struct name##__\{int unused;\}; typedef struct name##__ \*name");
            string region = Slice(Sdk("shared", "minwindef.h"), @"DECLARE_HANDLE\(HRGN\);");
            string generic = Slice(Sdk("shared", "windef.h"), @"typedef void NEAR\* HGDIOBJ;");
            string native = Sdk("um", "wingdi.h");
            string cleanup = Slice(native, @"WINGDIAPI\s+BOOL\s+WINAPI\s+DeleteObject\s*\([^;]+;");
            string producer = Slice(native, @"WINGDIAPI\s+HRGN\s+WINAPI\s+CreateRectRgn\s*\([^;]+;");
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(
                "#define NEAR\n#define WINGDIAPI\n#define WINAPI __stdcall\ntypedef int BOOL;\n" +
                macro + "\n" + region + "\n" + generic + "\n" + cleanup +
                "\n_Win32_RAIIFree_(DeleteObject, -1, 0)\n" + producer, target, sal: true);
            Assert.AreNotEqual(0, result.ExitCode);
            StringAssert.Contains(result.Output, "accepting exactly the produced resource type");
            Assert.IsFalse(File.Exists(fixture.GeneratedSource));
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void MinidumpNativePack_RetiredOverridesLeaveEveryMetadataByteUnchanged(string target)
        {
            string sdk = Path.Combine(LastErrorHeaderTests.SdkPackagePath(), "c", "include", "10.0.28000.0");
            string native = File.ReadAllText(Path.Combine(LastErrorHeaderTests.RepositoryRoot(),
                "generation", "WinSDK", "RecompiledIdlHeaders", "um", "minidumpapiset.h"));
            string source = "typedef unsigned long ULONG32; typedef unsigned __int64 ULONG64; typedef ULONG64 RVA64;\n" +
                string.Join("\n", Regex.Matches(native, @"(?m)^#define MINIDUMP_THREAD_INFO_\w+[^\r\n]+")
                    .Select(match => match.Value)) + "\n" +
                Slice(native, @"_Win32_Enum_\(MINIDUMP_THREAD_INFO_DUMP_FLAGS,[^;]+;") + "\n" +
                Slice(native, @"(?m)^#include <pshpack4.h>") + "\n";
            var remaps = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string name in new[] { "MINIDUMP_LOCATION_DESCRIPTOR64", "MINIDUMP_THREAD_INFO" })
            {
                source += Slice(native, @"typedef struct _" + name + @"\s*\{[^}]+\}[^;]+;") + "\n";
                remaps.Add(name, "[StructLayout(LayoutKind.Sequential, Pack = 4)]");
            }
            source += Slice(native, @"(?m)^#include <poppack.h>");
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(source, target, sal: true, headers: new Dictionary<string, string>
            {
                ["pshpack4.h"] = File.ReadAllText(Path.Combine(sdk, "shared", "pshpack4.h")),
                ["poppack.h"] = File.ReadAllText(Path.Combine(sdk, "shared", "poppack.h")),
            });
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            foreach (string name in remaps.Keys)
                CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(new Dictionary<string, string>
                    { [name] = remaps[name] })), name);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            foreach (string name in remaps.Keys)
                Assert.AreEqual(4, NativeTypedefHeaderTests.Type(reader, name).GetLayout().PackingSize, name);
        }

        [TestMethod]
        public void IneffectiveNoreturnRows_DoNotResurrectAnEmptyImportOrAbsentOwner()
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            File.WriteAllText(fixture.GeneratedSource, @"
                using System.Runtime.InteropServices;
                namespace Test {
                    public static class Apis {
                        [DllImport("""", ExactSpelling = true)]
                        public static extern void DbgRaiseAssertionFailure();
                        [DllImport(""kernel32"", ExactSpelling = true)]
                        public static extern uint GetLastError();
                    }
                }
                ");
            byte[] expected = File.ReadAllBytes(fixture.Emit());
            foreach (string name in new[] { "EngDebugBreak", "DbgRaiseAssertionFailure" })
                CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(new Dictionary<string, string>
                    { [name] = "[DoesNotReturn]" })), name);
            string output = fixture.Emit(new Dictionary<string, string>
                { ["EngDebugBreak"] = "[DoesNotReturn]", ["DbgRaiseAssertionFailure"] = "[DoesNotReturn]" });
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            CollectionAssert.AreEqual(new[] { "GetLastError" }, NativeTypedefHeaderTests.Type(reader, "Apis").GetMethods()
                .Select(reader.GetMethodDefinition).Select(method => reader.GetString(method.Name)).ToArray());
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void DeprecatedLoaderFlags_StandardCarrierPreservesLegacyMetadata(string target)
        {
            string Declarations(string header) =>
                "typedef unsigned char BYTE; typedef unsigned short WORD; typedef unsigned long DWORD;\n" +
                "typedef unsigned __int64 ULONGLONG;\n#define IMAGE_NUMBEROF_DIRECTORY_ENTRIES 16\n" +
                Slice(header, @"typedef struct _IMAGE_DATA_DIRECTORY\s*\{[^}]+\}[^;]+;") + "\n" +
                Slice(header, @"typedef struct _IMAGE_OPTIONAL_HEADER\s*\{[^}]+\}[^;]+;") + "\n" +
                Slice(header, @"typedef struct _IMAGE_OPTIONAL_HEADER64\s*\{[^}]+\}[^;]+;");
            string source = Declarations(Sdk("um", "winnt.h"));
            string native = Declarations(File.ReadAllText(Path.Combine(LastErrorHeaderTests.RepositoryRoot(),
                "generation", "WinSDK", "RecompiledIdlHeaders", "um", "winnt.h")));
            const string annotation = "#if defined(WIN32METADATA) && defined(__cplusplus) && defined(__clang__)\n" +
                "    [[deprecated]]\n#endif\n";
            Assert.AreEqual(2, native.Replace("\r\n", "\n").Split(annotation).Length - 1);
            Assert.AreEqual(source.Replace("\r\n", "\n"), native.Replace("\r\n", "\n").Replace(annotation, ""));
            var remaps = new Dictionary<string, string>
            {
                ["IMAGE_OPTIONAL_HEADER32::LoaderFlags"] = "[Obsolete]",
                ["IMAGE_OPTIONAL_HEADER64::LoaderFlags"] = "[Obsolete]",
            };
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(source, target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            File.WriteAllText(Path.Combine(Path.GetDirectoryName(fixture.GeneratedSource)!, "System.manual.cs"),
                "global using System;");
            byte[] baseline = File.ReadAllBytes(fixture.Emit(remaps));
            Save("legacy.winmd", baseline);
            byte[] unannotated = File.ReadAllBytes(fixture.Emit());
            result = fixture.Scrape(native, target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(baseline, File.ReadAllBytes(output));
            Save("native.winmd", File.ReadAllBytes(output));
            Save("native.cs", File.ReadAllBytes(fixture.GeneratedSource));
            Save("input.h", File.ReadAllBytes(Path.Combine(fixture.DirectoryPath, "input.h")));
            Save("api.txt", System.Text.Encoding.UTF8.GetBytes(EnumHeaderTests.Decompile(output)));
            Save("diagnostics.txt", System.Text.Encoding.UTF8.GetBytes(result.Output + "\n" + fixture.EmissionDiagnostics));
            using (var pe = new PEReader(File.OpenRead(output)))
            {
                var reader = pe.GetMetadataReader();
                foreach (string name in new[] { "IMAGE_OPTIONAL_HEADER32", "IMAGE_OPTIONAL_HEADER64" })
                {
                    var fields = NativeTypedefHeaderTests.Type(reader, name).GetFields()
                        .Select(reader.GetFieldDefinition).ToArray();
                    CollectionAssert.AreEqual(new[] { "LoaderFlags", "NumberOfRvaAndSizes", "DataDirectory" },
                        fields.TakeLast(3).Select(field => reader.GetString(field.Name)).ToArray());
                    foreach (var field in fields)
                    {
                        var obsolete = field.GetCustomAttributes().Select(reader.GetCustomAttribute)
                            .Where(attribute => ParameterHeaderTests.AttributeName(reader, attribute) == "ObsoleteAttribute").ToArray();
                        bool selected = reader.GetString(field.Name) == "LoaderFlags";
                        Assert.AreEqual(selected ? 1 : 0, obsolete.Length);
                        if (!selected) continue;
                        EnumAssociationHeaderTests.AssertSignature(reader, field.Signature, 0, SignatureTypeCode.UInt32);
                        CollectionAssert.AreEqual(new byte[] { 1, 0, 0, 0 }, reader.GetBlobBytes(obsolete[0].Value));
                        var constructor = reader.GetMemberReference((MemberReferenceHandle)obsolete[0].Constructor);
                        var attributeType = reader.GetTypeReference((TypeReferenceHandle)constructor.Parent);
                        Assert.AreEqual("System", reader.GetString(attributeType.Namespace));
                        CollectionAssert.AreEqual(new byte[] { 0x20, 0, 1 }, reader.GetBlobBytes(constructor.Signature));
                    }
                }
                Assert.AreEqual(2, reader.CustomAttributes.Select(reader.GetCustomAttribute)
                    .Count(attribute => ParameterHeaderTests.AttributeName(reader, attribute) == "ObsoleteAttribute"));
            }
            CollectionAssert.AreEqual(baseline, File.ReadAllBytes(fixture.Emit(remaps)));
            foreach (string language in new[] { "c", "c++" })
            {
                result = fixture.Scrape(native, target, sal: true, metadata: false, language: language);
                Assert.AreEqual(0, result.ExitCode, result.Output);
                CollectionAssert.AreEqual(unannotated, File.ReadAllBytes(fixture.Emit()));
                Save(language.Replace("+", "p") + "-ordinary.winmd", File.ReadAllBytes(Path.Combine(fixture.DirectoryPath, "Test.winmd")));
            }
            result = fixture.Scrape(native, target, sal: true, language: "c");
            Assert.AreEqual(0, result.ExitCode, result.Output);
            CollectionAssert.AreEqual(unannotated, File.ReadAllBytes(fixture.Emit()));

            void Save(string name, byte[] bytes)
            {
                string path = Path.Combine(TestContext.TestResultsDirectory!, target + "-loaderflags-" + name);
                File.WriteAllBytes(path, bytes);
                TestContext.AddResultFile(path);
            }
        }

        private static string ExperimentInput() =>
            File.ReadAllText(Path.Combine(LastErrorHeaderTests.RepositoryRoot(),
                "tests", "ClangSharpSourceToWinmdTests", "FullHeaderMigrationExperimentFixtures.h"));

        private static string Sdk(string directory, string name) =>
            File.ReadAllText(Path.Combine(LastErrorHeaderTests.SdkPackagePath(),
                "c", "include", "10.0.28000.0", directory, name));

        private static string Slice(string source, string expression)
        {
            var matches = Regex.Matches(source, expression);
            Assert.AreEqual(1, matches.Count, expression);
            return matches[0].Value;
        }

        private static void AssertAvailability(string path, bool expected)
        {
            using var pe = new PEReader(File.OpenRead(path));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(item => reader.GetString(item.Name) == "AmsiUninitialize");
            Assert.AreEqual(expected, method.GetCustomAttributes().Select(reader.GetCustomAttribute)
                .Any(item => ParameterHeaderTests.AttributeName(reader, item) == "SupportedOSPlatformAttribute"));
        }
    }
}
