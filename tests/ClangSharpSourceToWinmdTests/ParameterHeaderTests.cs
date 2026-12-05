using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ClangSharpSourceToWinmdTests
{
    [TestClass]
    public class ParameterHeaderTests
    {
        [DataTestMethod]
        [DataRow("Win32Metadata.Retval(extra)", "int*", "Unknown")]
        [DataRow("Win32Metadata.AssociatedEnum(Missing)", "int*", "existing native enum")]
        [DataRow("Win32Metadata.AssociatedEnum(Option)", "float*", "integer or native enum storage")]
        [DataRow("Win32Metadata.Retained", "int", "pointer parameter")]
        [DataRow("Win32Metadata.ContainsInteriorPointers", "int*", "caller-owned output")]
        [DataRow("Win32Metadata.AssociatedEnum(Option,Other)", "int*", "Unknown or malformed")]
        public void InvalidOwnedFacts_KeepNativeSourceDiagnostic(string payload, string type, string diagnostic)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("enum Option { One = 1 };\nint __stdcall Example(__attribute__((annotate(\"" +
                payload + "\"))) " + type + " value);", sal: true);
            Assert.AreNotEqual(0, result.ExitCode);
            StringAssert.Contains(result.Output, diagnostic);
            StringAssert.Contains(result.Output, "input.h:");
        }

        [TestMethod]
        public void ConflictingLegacyAssociation_CannotOverwriteNativeFact()
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("enum Option { One = 1 };\nint __stdcall Example(" +
                "__attribute__((annotate(\"Win32Metadata.AssociatedEnum(Option)\"))) int value);", sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            var error = Assert.ThrowsException<AggregateException>(() => fixture.Emit(
                new Dictionary<string, string> { ["Example::value"] = "[AssociatedEnum(\"Different\")]" }));
            StringAssert.Contains(error.Message, "Example::value");
            StringAssert.Contains(error.Message, "conflicts with native AssociatedEnum");
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void ComMethod_PreservesNativeOutPointerAndRetval(string target)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(@"struct __declspec(uuid(""64abea93-aac7-4f3b-a257-976deba89f04"")) IExample {
    virtual int __stdcall Method(_COM_Outptr_ void** output, _Out_ _Win32_Retval_ int* value) = 0;
};", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(m => reader.GetString(m.Name) == "Method");
            var parameters = method.GetParameters().Select(reader.GetParameter).ToArray();
            AssertAttribute(reader, parameters[0], "ComOutPtrAttribute");
            AssertAttribute(reader, parameters[1], "RetValAttribute");
            Assert.IsTrue(parameters.All(p => p.Attributes == ParameterAttributes.Out));
        }

        [TestMethod]
        public void RedeclarationsAndRepeatedIncludes_PreserveOneOwnedParameterFact()
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("#pragma once\nint __stdcall Example(_Win32_Retained_ int* value);\n" +
                "int __stdcall Example(int* value);", repeatInclude: true, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(m => reader.GetString(m.Name) == "Example");
            AssertAttribute(reader, reader.GetParameter(method.GetParameters().Single()), "RetainedAttribute");
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void NativeComResultNullability_PreservesIndependentAtOptionality(string target)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(@"int __stdcall Example(
    _COM_Outptr_result_maybenull_ void** resultOnly,
    _COM_Outptr_result_maybenull_ _At_(*storageOptional, _Out_opt_) void** storageOptional);", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(method => reader.GetString(method.Name) == "Example");
            var parameters = method.GetParameters().Select(reader.GetParameter).ToArray();
            CollectionAssert.AreEqual(new[] { ParameterAttributes.Out, ParameterAttributes.Out | ParameterAttributes.Optional },
                parameters.Select(parameter => parameter.Attributes).ToArray());
            foreach (var parameter in parameters) AssertAttribute(reader, parameter, "ComOutPtrAttribute");
            CollectionAssert.AreEqual(new byte[] { 0x0f, 0x0f, 0x01, 0x0f, 0x0f, 0x01 },
                reader.GetBlobBytes(method.Signature).TakeLast(6).ToArray());
        }

        [TestMethod]
        public void LateOnlyParameterAnnotation_IsDiagnosedInsteadOfSilentlyLost()
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("int __stdcall Example(int* value);\n" +
                "int __stdcall Example(_Win32_Retained_ int* value);", sal: true);
            Assert.AreNotEqual(0, result.ExitCode);
            StringAssert.Contains(result.Output, "input.h:");
            StringAssert.Contains(result.Output, "first native declaration");
        }

        [DataTestMethod]
        [DataRow("c")]
        [DataRow("c++")]
        public void TransitiveOwnedHeader_UsesTheSameNativeTransport(string language)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("#pragma once\nint __stdcall Example(_Win32_Retained_ int* value);",
                language: language, sal: true, repeatInclude: true, transitive: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(m => reader.GetString(m.Name) == "Example");
            AssertAttribute(reader, reader.GetParameter(method.GetParameters().Single()), "RetainedAttribute");
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void ReservedPointer_HeaderOnlyAndMatchingLegacyRemainExact(string target)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("int __stdcall Example(_In_opt_ void* reserved);", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            var remaps = new Dictionary<string, string> { ["Example::reserved"] = "[Reserved]" };
            byte[] legacy = File.ReadAllBytes(fixture.Emit(remaps));
            result = fixture.Scrape("int __stdcall Example(_In_opt_ _Reserved_ void* reserved);", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            CollectionAssert.AreEqual(legacy, File.ReadAllBytes(fixture.Emit()));
            CollectionAssert.AreEqual(legacy, File.ReadAllBytes(fixture.Emit(remaps)));
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void D3D12ClearRects_HeaderOnlyPreservesCompleteMetadataAndCountIndexes(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string native = Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um");
            string original = File.ReadAllText(Path.Combine(SdkPatchTests.Direct3DPackagePath(),
                "build", "native", "include", "d3d12.h"));
            string control = System.Text.Encoding.Latin1.GetString(PropertyComOutputHeaderTests.ReadOriginalBytes(
                "RecompiledIdlHeaders/um/d3d12.h", "b14e3f3800d9280569a0f2b6544886bc9ea5881e"));
            string current = File.ReadAllText(Path.Combine(native, "d3d12.h"));
            string idl = File.ReadAllText(Path.Combine(native, "d3d12.idl"));
            string One(string text, string pattern)
            {
                var matches = Regex.Matches(text, pattern);
                Assert.AreEqual(1, matches.Count, pattern);
                return matches[0].Value;
            }
            string prefix = "#define STDMETHODCALLTYPE __stdcall\ntypedef unsigned int UINT;\n" +
                "typedef unsigned char UINT8;\ntypedef float FLOAT;\ntypedef __SIZE_TYPE__ SIZE_T;\n" +
                "typedef struct { long left, top, right, bottom; } RECT;\ntypedef RECT D3D12_RECT;\n" +
                One(original, @"typedef struct D3D12_CPU_DESCRIPTOR_HANDLE\s*\{[^}]+\}[^;]+;") + "\n" +
                One(original, @"typedef\s+enum D3D12_CLEAR_FLAGS\s*\{[^}]+\}\s*D3D12_CLEAR_FLAGS;") + "\n" +
                "struct __declspec(uuid(\"5b160d0f-ac1b-4185-8ba8-b3ae42a5a455\")) ID3D12GraphicsCommandList {\n";
            string before = prefix, after = prefix;
            var remaps = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string name in new[] { "ClearDepthStencilView", "ClearRenderTargetView" })
            {
                string pattern = @"virtual void STDMETHODCALLTYPE " + name + @"\([^;]+?=\s*0;";
                string old = One(control, pattern), declaration = One(current, pattern);
                Assert.AreEqual(old.Replace("_In_reads_(NumRects)", "_In_reads_opt_(NumRects)",
                    StringComparison.Ordinal), declaration, name);
                string owner = One(idl, @"void " + name + @"\([^;]+?\);");
                StringAssert.Contains(owner, "[annotation(\"_In_reads_opt_(NumRects)\")] const D3D12_RECT* pRects");
                before += old + "\n";
                after += declaration + "\n";
                remaps.Add("ID3D12GraphicsCommandList::" + name + "::pRects", "[Optional]");
            }
            before += "};";
            after += "};";
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(before, target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            result = fixture.Scrape(after, target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(remaps)));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            var type = NativeTypedefHeaderTests.Type(reader, "ID3D12GraphicsCommandList");
            foreach (var method in type.GetMethods().Select(reader.GetMethodDefinition))
            {
                string name = reader.GetString(method.Name);
                var parameters = method.GetParameters().Select(reader.GetParameter).ToArray();
                Assert.AreEqual(name == "ClearDepthStencilView" ? 6 : 4, parameters.Length, name);
                var rects = parameters.Last();
                Assert.AreEqual("pRects", reader.GetString(rects.Name));
                Assert.AreEqual(ParameterAttributes.In | ParameterAttributes.Optional, rects.Attributes);
                AssertAttribute(reader, rects, "ConstAttribute");
                var count = reader.GetBlobReader(rects.GetCustomAttributes().Select(reader.GetCustomAttribute)
                    .Single(attribute => AttributeName(reader, attribute) == "NativeArrayInfoAttribute").Value);
                Assert.AreEqual((ushort)1, count.ReadUInt16());
                Assert.AreEqual((ushort)1, count.ReadUInt16());
                Assert.AreEqual((byte)0x53, count.ReadByte());
                Assert.AreEqual((byte)0x06, count.ReadByte());
                Assert.AreEqual("CountParamIndex", count.ReadSerializedString());
                Assert.AreEqual((short)(name == "ClearDepthStencilView" ? 4 : 2), count.ReadInt16());
                Assert.AreEqual(0, count.RemainingBytes);
                Assert.IsFalse(parameters.Take(parameters.Length - 1)
                    .Any(parameter => parameter.Attributes.HasFlag(ParameterAttributes.Optional)));
                var signature = reader.GetBlobReader(method.Signature);
                signature.ReadSignatureHeader();
                Assert.AreEqual(parameters.Length, signature.ReadCompressedInteger());
                Assert.AreEqual(SignatureTypeCode.Void, signature.ReadSignatureTypeCode());
                NativeTypedefHeaderTests.AssertReference(reader, ref signature, "D3D12_CPU_DESCRIPTOR_HANDLE");
                if (name == "ClearDepthStencilView")
                {
                    NativeTypedefHeaderTests.AssertReference(reader, ref signature, "D3D12_CLEAR_FLAGS");
                    Assert.AreEqual(SignatureTypeCode.Single, signature.ReadSignatureTypeCode());
                    Assert.AreEqual(SignatureTypeCode.Byte, signature.ReadSignatureTypeCode());
                }
                else
                {
                    Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
                    Assert.AreEqual(SignatureTypeCode.Single, signature.ReadSignatureTypeCode());
                }
                Assert.AreEqual(SignatureTypeCode.UInt32, signature.ReadSignatureTypeCode());
                Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
                NativeTypedefHeaderTests.AssertReference(reader, ref signature, "RECT");
                Assert.AreEqual(0, signature.RemainingBytes);
            }
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void CandidatePageIndex_HeaderOnlyPreservesOptionalOutputCapacity(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string control = System.Text.Encoding.Latin1.GetString(PropertyComOutputHeaderTests.ReadOriginalBytes(
                "RecompiledIdlHeaders/um/msctf.h", "810932b1f330531c35c68742055c542f4060ea42"));
            string current = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", "msctf.h"));
            const string pattern = @"virtual HRESULT STDMETHODCALLTYPE GetPageIndex\([^;]+?=\s*0;";
            var old = Regex.Matches(control, pattern);
            var native = Regex.Matches(current, pattern);
            Assert.AreEqual(1, old.Count);
            Assert.AreEqual(1, native.Count);
            const string prefix = "#define STDMETHODCALLTYPE __stdcall\ntypedef long HRESULT;\ntypedef unsigned int UINT;\n" +
                "struct __declspec(uuid(\"ea1ea138-19df-11d7-a6d2-00065b84435c\")) ITfCandidateListUIElement {\n";
            var remaps = new Dictionary<string, string> { ["ITfCandidateListUIElement::GetPageIndex::pIndex"] = "[Optional]" };
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(prefix + old[0].Value + "\n};", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            result = fixture.Scrape(prefix + native[0].Value + "\n};", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(remaps)));
            Assert.AreEqual(old[0].Value.Replace("_Out_writes_to_(uSize,*puPageCnt)",
                "_Out_writes_to_opt_(uSize,*puPageCnt)", StringComparison.Ordinal), native[0].Value);
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            var method = NativeTypedefHeaderTests.Type(reader, "ITfCandidateListUIElement")
                .GetMethods().Select(reader.GetMethodDefinition).Single();
            var parameters = method.GetParameters().Select(reader.GetParameter)
                .Where(parameter => parameter.SequenceNumber != 0).ToArray();
            CollectionAssert.AreEqual(new[] { "pIndex", "uSize", "puPageCnt" },
                parameters.Select(p => reader.GetString(p.Name)).ToArray());
            CollectionAssert.AreEqual(new[] { ParameterAttributes.Out | ParameterAttributes.Optional,
                ParameterAttributes.In, ParameterAttributes.Out }, parameters.Select(p => p.Attributes).ToArray());
            var count = reader.GetBlobReader(parameters[0].GetCustomAttributes().Select(reader.GetCustomAttribute)
                .Single(a => AttributeName(reader, a) == "NativeArrayInfoAttribute").Value);
            Assert.AreEqual((ushort)1, count.ReadUInt16());
            Assert.AreEqual((ushort)1, count.ReadUInt16());
            Assert.AreEqual((byte)0x53, count.ReadByte());
            Assert.AreEqual((byte)0x06, count.ReadByte());
            Assert.AreEqual("CountParamIndex", count.ReadSerializedString());
            Assert.AreEqual((short)1, count.ReadInt16());
            Assert.AreEqual(0, count.RemainingBytes);
            var signature = reader.GetBlobReader(method.Signature);
            signature.ReadSignatureHeader();
            Assert.AreEqual(3, signature.ReadCompressedInteger());
            Assert.AreEqual(SignatureTypeCode.Int32, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.UInt32, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.UInt32, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.UInt32, signature.ReadSignatureTypeCode());
            Assert.AreEqual(0, signature.RemainingBytes);
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void HttpReservedInputs_RetiringEitherOptionalRowPreservesCompleteMetadata(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string native = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", "http.h"));
            var declarations = Regex.Matches(native, @"HTTPAPI_LINKAGE\s+ULONG\s+WINAPI\s+HttpSendResponseEntityBody\(\s*IN HANDLE RequestQueueHandle,[^;]+\);");
            Assert.AreEqual(1, declarations.Count);
            const string prefix = "#define HTTPAPI_LINKAGE\n#define WINAPI __stdcall\n#define IN\n#define OUT\n#define OPTIONAL\n" +
                "typedef void* HANDLE;\ntypedef unsigned long long HTTP_REQUEST_ID;\ntypedef unsigned long ULONG;\n" +
                "typedef unsigned short USHORT;\ntypedef void* PVOID;\ntypedef ULONG* PULONG;\n" +
                "typedef struct HTTP_DATA_CHUNK HTTP_DATA_CHUNK, *PHTTP_DATA_CHUNK;\ntypedef struct OVERLAPPED* LPOVERLAPPED;\n" +
                "typedef struct HTTP_LOG_DATA* PHTTP_LOG_DATA;\n";
            var remaps = new Dictionary<string, string> { ["HttpSendResponseEntityBody::Reserved1"] = "[Optional]",
                ["HttpSendResponseEntityBody::Reserved2"] = "[Optional]" };
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(prefix + declarations[0].Value, target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(
                new Dictionary<string, string> { [remaps.Keys.First()] = "[Optional]" })));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(
                new Dictionary<string, string> { [remaps.Keys.Last()] = "[Optional]" })));
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(m => reader.GetString(m.Name) == "HttpSendResponseEntityBody");
            var parameters = method.GetParameters().Select(reader.GetParameter)
                .Where(parameter => parameter.SequenceNumber != 0).ToArray();
            Assert.AreEqual(10, parameters.Length);
            var signature = reader.GetBlobReader(method.Signature);
            signature.ReadSignatureHeader();
            Assert.AreEqual(10, signature.ReadCompressedInteger());
            Assert.AreEqual(SignatureTypeCode.UInt32, signature.ReadSignatureTypeCode());
            foreach (int i in new[] { 6, 7 })
            {
                Assert.AreEqual("Reserved" + (i - 5), reader.GetString(parameters[i].Name));
                Assert.AreEqual(ParameterAttributes.Optional, parameters[i].Attributes);
                AssertAttribute(reader, parameters[i], "ReservedAttribute");
            }
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void OlePictureLoad_HeaderOnlyPreservesOutputPointer(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string original = System.Text.Encoding.Latin1.GetString(PropertyComOutputHeaderTests.ReadOriginalBytes(
                "RecompiledIdlHeaders/um/OleCtl.h", "d94837084ad28609c84605195f7109fe7c4b0618"));
            string current = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", "OleCtl.h"));
            const string pattern = @"WINOLECTLAPI OleLoadPictureEx\([^;]+\);";
            var old = Regex.Matches(original, pattern);
            var native = Regex.Matches(current, pattern);
            Assert.AreEqual(1, old.Count);
            Assert.AreEqual(1, native.Count);
            const string prefix = "#define WINOLECTLAPI HRESULT __stdcall\n#define FAR\n" +
                "typedef long HRESULT;\ntypedef void* LPSTREAM;\ntypedef long LONG;\ntypedef int BOOL;\n" +
                "struct GUID { unsigned long Data1; unsigned short Data2, Data3; unsigned char Data4[8]; };\n" +
                "typedef const GUID* REFIID;\ntypedef unsigned long DWORD;\ntypedef void* LPVOID;\n";
            var remaps = new Dictionary<string, string> { ["OleLoadPictureEx::lplpvObj"] = "[Out]" };
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(prefix + old[0].Value, target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            CollectionAssert.AreNotEqual(expected, File.ReadAllBytes(fixture.Emit()),
                "The old native declaration must not already supply this Out fact.");
            result = fixture.Scrape(prefix + native[0].Value, target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(remaps)));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(m => reader.GetString(m.Name) == "OleLoadPictureEx");
            var parameters = method.GetParameters().Select(reader.GetParameter)
                .Where(p => p.SequenceNumber != 0).ToArray();
            Assert.AreEqual(8, parameters.Length);
            Assert.AreEqual("lplpvObj", reader.GetString(parameters[7].Name));
            Assert.AreEqual(ParameterAttributes.Out, parameters[7].Attributes);
            Assert.IsFalse(parameters[7].GetCustomAttributes().Select(reader.GetCustomAttribute)
                .Any(a => AttributeName(reader, a) == "ComOutPtrAttribute"));
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void SystemIcons_HeaderOnlyPreservesNullableNativeHandles(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string original = System.Text.Encoding.Latin1.GetString(PropertyComOutputHeaderTests.ReadOriginalBytes(
                "RecompiledIdlHeaders/um/CommCtrl.h", "d94837084ad28609c84605195f7109fe7c4b0618"));
            string current = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", "CommCtrl.h"));
            const string prefix = "#define WINCOMMCTRLAPI\n#define WINAPI __stdcall\ntypedef long HRESULT;\n" +
                "struct HINSTANCE__ { int unused; }; struct HICON__ { int unused; };\n" +
                "typedef HINSTANCE__* HINSTANCE;\ntypedef HICON__* HICON;\ntypedef const wchar_t* PCWSTR;\n";
            string enums = Regex.Match(current, @"enum _LI_METRIC\s*\{[^}]+\};").Value;
            Assert.IsTrue(enums.Length > 0);
            var remaps = new Dictionary<string, string> { ["LoadIconMetric::hinst"] = "[In][Optional]",
                ["LoadIconWithScaleDown::hinst"] = "[In][Optional]" };
            string Declarations(string source) => string.Join("\n", remaps.Keys.Select(key =>
            {
                string name = key.Split("::")[0];
                var matches = Regex.Matches(source, @"WINCOMMCTRLAPI HRESULT WINAPI " + name + @"\([^;]+\);");
                Assert.AreEqual(1, matches.Count);
                return matches[0].Value;
            }));
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(prefix + enums + "\n" + Declarations(original), target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            CollectionAssert.AreNotEqual(expected, File.ReadAllBytes(fixture.Emit()),
                "The old native declarations must not already supply these nullable inputs.");
            result = fixture.Scrape(prefix + enums + "\n" + Declarations(current), target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(
                new Dictionary<string, string> { ["LoadIconMetric::hinst"] = "[In][Optional]" })));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(
                new Dictionary<string, string> { ["LoadIconWithScaleDown::hinst"] = "[In][Optional]" })));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(remaps)));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            foreach (string name in new[] { "LoadIconMetric", "LoadIconWithScaleDown" })
            {
                var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                    .Single(m => reader.GetString(m.Name) == name);
                var parameters = method.GetParameters().Select(reader.GetParameter)
                    .Where(p => p.SequenceNumber != 0).ToArray();
                Assert.AreEqual(name == "LoadIconMetric" ? 4 : 5, parameters.Length);
                Assert.AreEqual("hinst", reader.GetString(parameters[0].Name));
                Assert.AreEqual(ParameterAttributes.In | ParameterAttributes.Optional, parameters[0].Attributes);
                Assert.IsFalse(parameters.Skip(1).Any(p => p.Attributes.HasFlag(ParameterAttributes.Optional)));
            }
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void WbemOptionalOutputs_RetiringEitherRowPreservesCompleteMetadata(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string native = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", "WbemCli.h"));
            var declarations = Regex.Matches(native, @"virtual HRESULT STDMETHODCALLTYPE Get\([^;]+?=\s*0;")
                .Cast<Match>().Where(m => Regex.IsMatch(m.Value, @"\bCIMTYPE\s*\*\s*pType\b")).ToArray();
            Assert.AreEqual(1, declarations.Length);
            const string prefix = "#include \"rpcsal.h\"\n#define STDMETHODCALLTYPE __stdcall\ntypedef long HRESULT;\n" +
                "typedef const wchar_t* LPCWSTR;\ntypedef long CIMTYPE;\nstruct VARIANT { int tag; };\n" +
                "struct __declspec(uuid(\"dc12a681-737f-11cf-884d-00aa004b2e24\")) IWbemClassObject {\n";
            var remaps = new Dictionary<string, string> { ["IWbemClassObject::Get::pType"] = "[Out][Optional]",
                ["IWbemClassObject::Get::plFlavor"] = "[Out][Optional]" };
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(prefix + declarations[0].Value + "\n};", target, sal: true,
                extraSettings: "--include-directory\n" + Path.Combine(root,
                    "generation", "WinSDK", "RecompiledIdlHeaders", "shared"));
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(
                new Dictionary<string, string> { [remaps.Keys.First()] = "[Out][Optional]" })));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(
                new Dictionary<string, string> { [remaps.Keys.Last()] = "[Out][Optional]" })));
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            var method = NativeTypedefHeaderTests.Type(reader, "IWbemClassObject")
                .GetMethods().Select(reader.GetMethodDefinition).Single();
            var parameters = method.GetParameters().Select(reader.GetParameter)
                .Where(p => p.SequenceNumber != 0).ToArray();
            Assert.AreEqual(5, parameters.Length);
            foreach (int i in new[] { 3, 4 })
            {
                Assert.AreEqual(i == 3 ? "pType" : "plFlavor", reader.GetString(parameters[i].Name));
                Assert.AreEqual(ParameterAttributes.In | ParameterAttributes.Out | ParameterAttributes.Optional, parameters[i].Attributes);
            }
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void DebugPropertyEnumeration_HeaderOnlyPreservesOutputCapacity(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string original = System.Text.Encoding.Latin1.GetString(PropertyComOutputHeaderTests.ReadOriginalBytes(
                "RecompiledIdlHeaders/um/DbgProp.h", "d94837084ad28609c84605195f7109fe7c4b0618"));
            string current = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", "DbgProp.h"));
            string Declaration(string source)
            {
                var matches = Regex.Matches(source, @"virtual /\* \[local\] \*/ HRESULT STDMETHODCALLTYPE Next\([^;]+?=\s*0;")
                    .Cast<Match>().Where(m => Regex.IsMatch(m.Value, @"\bDebugPropertyInfo\s*\*\s*pi\b")).ToArray();
                Assert.AreEqual(1, matches.Length);
                return matches[0].Value;
            }
            const string prefix = "#define STDMETHODCALLTYPE __stdcall\ntypedef long HRESULT;\ntypedef unsigned long ULONG;\n" +
                "struct DebugPropertyInfo { int tag; };\n" +
                "struct __declspec(uuid(\"51973c51-cb0c-11d0-b5c9-00a0244a0e7a\")) IEnumDebugPropertyInfo {\n";
            var remaps = new Dictionary<string, string>
                { ["IEnumDebugPropertyInfo::Next::pi"] = "[NativeArrayInfo(CountParamIndex = 0)]" };
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(prefix + Declaration(original) + "\n};", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            CollectionAssert.AreNotEqual(expected, File.ReadAllBytes(fixture.Emit()),
                "The old native declaration must not already supply this capacity.");
            result = fixture.Scrape(prefix + Declaration(current) + "\n};", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(remaps)));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            var method = NativeTypedefHeaderTests.Type(reader, "IEnumDebugPropertyInfo")
                .GetMethods().Select(reader.GetMethodDefinition).Single();
            var parameters = method.GetParameters().Select(reader.GetParameter)
                .Where(p => p.SequenceNumber != 0).ToArray();
            CollectionAssert.AreEqual(new[] { "celt", "pi", "pcEltsfetched" },
                parameters.Select(p => reader.GetString(p.Name)).ToArray());
            CollectionAssert.AreEqual(new[] { ParameterAttributes.In, ParameterAttributes.Out, ParameterAttributes.Out },
                parameters.Select(p => p.Attributes).ToArray());
            var count = reader.GetBlobReader(parameters[1].GetCustomAttributes().Select(reader.GetCustomAttribute)
                .Single(a => AttributeName(reader, a) == "NativeArrayInfoAttribute").Value);
            Assert.AreEqual((ushort)1, count.ReadUInt16());
            Assert.AreEqual((ushort)1, count.ReadUInt16());
            Assert.AreEqual((byte)0x53, count.ReadByte());
            Assert.AreEqual((byte)0x06, count.ReadByte());
            Assert.AreEqual("CountParamIndex", count.ReadSerializedString());
            Assert.AreEqual((short)0, count.ReadInt16());
            Assert.AreEqual(0, count.RemainingBytes);
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void CloudDhcpAndWts_HeaderOnlyPreserveNativeContracts(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string folder = Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um");
            string[] files = { "cfapi.h", "dhcpsapi.h", "WtsApi32.h" };
            string[] patterns = { @"STDAPI_\(VOID\)\s*CfReleaseTransferKey\([^;]+\);",
                @"DWORD DHCP_API_FUNCTION\s*DhcpEnumSubnets\([^;]+\);",
                @"HANDLE\s*WINAPI\s*WTSVirtualChannelOpen\([^;]+\);" };
            string Declarations(bool original) => string.Join("\n", files.Select((file, i) =>
            {
                string text = original
                    ? System.Text.Encoding.Latin1.GetString(PropertyComOutputHeaderTests.ReadOriginalBytes(
                        "RecompiledIdlHeaders/um/" + file, "343fb5aae41a36e3cf3d04aeec0161249e3c50a9"))
                    : File.ReadAllText(Path.Combine(folder, file));
                var matches = Regex.Matches(text, patterns[i]);
                Assert.AreEqual(1, matches.Count, file);
                return matches[0].Value;
            }));
            const string prefix = "#define STDAPI_(type) type __stdcall\n#define DHCP_API_FUNCTION __stdcall\n" +
                "#define DHCP_CONST const\n#define WINAPI __stdcall\n#define IN\n" +
                "typedef void VOID; typedef void* HANDLE; typedef long long CF_TRANSFER_KEY;\n" +
                "typedef unsigned long DWORD; typedef wchar_t WCHAR; typedef char* LPSTR;\n" +
                "typedef unsigned long DHCP_RESUME_HANDLE;\n" +
                "struct DHCP_IP_ARRAY { DWORD NumElements; DWORD* Elements; };\n" +
                "typedef DHCP_IP_ARRAY* LPDHCP_IP_ARRAY;\n";
            var remaps = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["CfReleaseTransferKey::TransferKey"] = "[-Out][In]",
                ["DhcpEnumSubnets::EnumInfo"] = "[-In]",
                ["WTSVirtualChannelOpen::hServer"] = "[Optional][Reserved]",
            };
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(prefix + Declarations(true), target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            foreach (string missing in remaps.Keys)
            {
                var partial = remaps.Where(pair => pair.Key != missing)
                    .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
                CollectionAssert.AreNotEqual(expected, File.ReadAllBytes(fixture.Emit(partial)), missing);
            }
            result = fixture.Scrape(prefix + Declarations(false), target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            for (int mask = 1; mask < 8; mask++)
            {
                var matching = remaps.Where((pair, i) => (mask & (1 << i)) != 0)
                    .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
                CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(matching)), mask.ToString());
            }
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            Parameter[] Parameters(string name) => reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(method => reader.GetString(method.Name) == name).GetParameters()
                .Select(reader.GetParameter).Where(parameter => parameter.SequenceNumber != 0).ToArray();
            var key = Parameters("CfReleaseTransferKey");
            Assert.AreEqual(2, key.Length);
            Assert.AreEqual("TransferKey", reader.GetString(key[1].Name));
            Assert.AreEqual(ParameterAttributes.In, key[1].Attributes);
            var dhcp = Parameters("DhcpEnumSubnets");
            Assert.AreEqual(6, dhcp.Length);
            Assert.AreEqual(ParameterAttributes.In | ParameterAttributes.Out, dhcp[1].Attributes);
            Assert.AreEqual("EnumInfo", reader.GetString(dhcp[3].Name));
            Assert.AreEqual(ParameterAttributes.Out, dhcp[3].Attributes);
            var channel = Parameters("WTSVirtualChannelOpen");
            Assert.AreEqual(3, channel.Length);
            Assert.AreEqual("hServer", reader.GetString(channel[0].Name));
            Assert.AreEqual(ParameterAttributes.Optional, channel[0].Attributes);
            AssertAttribute(reader, channel[0], "ReservedAttribute");
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void SysAllocStringByteLen_HeaderOnlyPreservesNullableBinaryCount(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string original = System.Text.Encoding.Latin1.GetString(PropertyComOutputHeaderTests.ReadOriginalBytes(
                "RecompiledIdlHeaders/um/OleAuto.h", "343fb5aae41a36e3cf3d04aeec0161249e3c50a9"));
            string current = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", "OleAuto.h"));
            string Declaration(string text)
            {
                var matches = Regex.Matches(text, @"WINOLEAUTAPI_\(BSTR\)\s*SysAllocStringByteLen\([^;]+\);");
                Assert.AreEqual(1, matches.Count);
                return matches[0].Value;
            }
            const string prefix = "#define WINOLEAUTAPI_(type) type __stdcall\n" +
                "typedef wchar_t* BSTR; typedef const char* LPCSTR; typedef unsigned int UINT;\n";
            var remaps = new Dictionary<string, string>
                { ["SysAllocStringByteLen::psz"] = "[NativeArrayInfo(CountParamIndex = 1)]" };
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(prefix + Declaration(original), target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            CollectionAssert.AreNotEqual(expected, File.ReadAllBytes(fixture.Emit()));
            string declaration = Declaration(current);
            Assert.IsFalse(declaration.Contains("_z_", StringComparison.Ordinal));
            result = fixture.Scrape(prefix + declaration, target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(remaps)));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(method => reader.GetString(method.Name) == "SysAllocStringByteLen");
            var parameters = method.GetParameters().Select(reader.GetParameter)
                .Where(parameter => parameter.SequenceNumber != 0).ToArray();
            Assert.AreEqual(2, parameters.Length);
            Assert.AreEqual("psz", reader.GetString(parameters[0].Name));
            Assert.AreEqual(ParameterAttributes.In | ParameterAttributes.Optional, parameters[0].Attributes);
            AssertAttribute(reader, parameters[0], "ConstAttribute");
            var attributes = parameters[0].GetCustomAttributes().Select(reader.GetCustomAttribute).ToArray();
            Assert.IsFalse(attributes.Any(attribute => AttributeName(reader, attribute) == "MemorySizeAttribute"));
            Assert.IsFalse(attributes.Any(attribute => AttributeName(reader, attribute) == "NotNullTerminatedAttribute"));
            var count = reader.GetBlobReader(attributes
                .Single(attribute => AttributeName(reader, attribute) == "NativeArrayInfoAttribute").Value);
            Assert.AreEqual((ushort)1, count.ReadUInt16());
            Assert.AreEqual((ushort)1, count.ReadUInt16());
            Assert.AreEqual((byte)0x53, count.ReadByte());
            Assert.AreEqual((byte)0x06, count.ReadByte());
            Assert.AreEqual("CountParamIndex", count.ReadSerializedString());
            Assert.AreEqual((short)1, count.ReadInt16());
            Assert.AreEqual(0, count.RemainingBytes);
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void WmLicenseRequest_HeaderOnlyPreservesInputByteCount(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string original = System.Text.Encoding.Latin1.GetString(PropertyComOutputHeaderTests.ReadOriginalBytes(
                "RecompiledIdlHeaders/um/wmsdkidl.h", "343fb5aae41a36e3cf3d04aeec0161249e3c50a9"));
            string current = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", "wmsdkidl.h"));
            string Declaration(string text)
            {
                var matches = Regex.Matches(text, @"virtual HRESULT STDMETHODCALLTYPE ParseLicenseRequestMsg\([^;]+?=\s*0;");
                Assert.AreEqual(1, matches.Count);
                return matches[0].Value;
            }
            const string prefix = "#define STDMETHODCALLTYPE __stdcall\ntypedef long HRESULT;\n" +
                "typedef unsigned char BYTE; typedef unsigned long DWORD; typedef wchar_t* BSTR;\n" +
                "struct INSSBuffer { int tag; }; struct DRM_VAL16 { BYTE data[16]; };\n" +
                "struct __declspec(uuid(\"A73A0072-25A0-4c99-B4A5-EDE8101A6C39\")) IWMDRMMessageParser {\n";
            var remaps = new Dictionary<string, string>
            {
                ["IWMDRMMessageParser::ParseLicenseRequestMsg::pbLicenseRequestMsg"] =
                    "[NativeArrayInfo(CountParamIndex = 1)]",
            };
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(prefix + Declaration(original) + "\n};", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            CollectionAssert.AreNotEqual(expected, File.ReadAllBytes(fixture.Emit()));
            result = fixture.Scrape(prefix + Declaration(current) + "\n};", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(remaps)));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            var method = NativeTypedefHeaderTests.Type(reader, "IWMDRMMessageParser")
                .GetMethods().Select(reader.GetMethodDefinition).Single();
            var parameters = method.GetParameters().Select(reader.GetParameter)
                .Where(parameter => parameter.SequenceNumber != 0).ToArray();
            CollectionAssert.AreEqual(new[] { "pbLicenseRequestMsg", "cbLicenseRequestMsg",
                "ppDeviceCert", "pDeviceSerialNumber", "pbstrAction" },
                parameters.Select(parameter => reader.GetString(parameter.Name)).ToArray());
            Assert.AreEqual(ParameterAttributes.In, parameters[0].Attributes);
            Assert.AreEqual(ParameterAttributes.In, parameters[1].Attributes);
            var count = reader.GetBlobReader(parameters[0].GetCustomAttributes().Select(reader.GetCustomAttribute)
                .Single(attribute => AttributeName(reader, attribute) == "NativeArrayInfoAttribute").Value);
            Assert.AreEqual((ushort)1, count.ReadUInt16());
            Assert.AreEqual((ushort)1, count.ReadUInt16());
            Assert.AreEqual((byte)0x53, count.ReadByte());
            Assert.AreEqual((byte)0x06, count.ReadByte());
            Assert.AreEqual("CountParamIndex", count.ReadSerializedString());
            Assert.AreEqual((short)1, count.ReadInt16());
            Assert.AreEqual(0, count.RemainingBytes);
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void NativeSal_PreservesDirectionOptionalReservedComPointerAndByteCapacity(string target)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(@"int __stdcall Example(
    _In_ const int* input,
    _Out_ int* output,
    _Inout_opt_ int* both,
    _Reserved_ void* reserved,
    _COM_Outptr_ void** object,
    _Out_writes_bytes_to_opt_(capacity, *written) void* buffer,
    unsigned long capacity,
    _Out_ unsigned long* written);", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(m => reader.GetString(m.Name) == "Example");
            var parameters = method.GetParameters().Select(reader.GetParameter).ToArray();
            CollectionAssert.AreEqual(new[] { ParameterAttributes.In, ParameterAttributes.Out,
                ParameterAttributes.In | ParameterAttributes.Out | ParameterAttributes.Optional,
                ParameterAttributes.Optional, ParameterAttributes.Out, ParameterAttributes.Out | ParameterAttributes.Optional,
                ParameterAttributes.In, ParameterAttributes.Out }, parameters.Select(p => p.Attributes).ToArray(),
                string.Join(", ", parameters.Select(p => p.Attributes)));
            AssertAttribute(reader, parameters[0], "ConstAttribute");
            AssertAttribute(reader, parameters[3], "ReservedAttribute");
            AssertAttribute(reader, parameters[4], "ComOutPtrAttribute");
            AssertAttribute(reader, parameters[5], "MemorySizeAttribute");
            var memory = reader.GetBlobReader(parameters[5].GetCustomAttributes().Select(reader.GetCustomAttribute)
                .Single(a => AttributeName(reader, a) == "MemorySizeAttribute").Value);
            Assert.AreEqual((ushort)1, memory.ReadUInt16());
            Assert.AreEqual((ushort)1, memory.ReadUInt16());
            Assert.AreEqual((byte)0x53, memory.ReadByte(), "Named field");
            Assert.AreEqual((byte)0x06, memory.ReadByte(), "Int16");
            Assert.AreEqual("BytesParamIndex", memory.ReadSerializedString());
            Assert.AreEqual((short)6, memory.ReadInt16());
            Assert.AreEqual(0, memory.RemainingBytes);
            var signature = reader.GetBlobReader(method.Signature);
            signature.ReadSignatureHeader();
            Assert.AreEqual(8, signature.ReadCompressedInteger());
            Assert.AreEqual(SignatureTypeCode.Int32, signature.ReadSignatureTypeCode());
            foreach (var type in new[] { SignatureTypeCode.Int32, SignatureTypeCode.Int32,
                SignatureTypeCode.Int32, SignatureTypeCode.Void })
            {
                Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
                Assert.AreEqual(type, signature.ReadSignatureTypeCode());
            }
            Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.Void, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.Void, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.UInt32, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.UInt32, signature.ReadSignatureTypeCode());
            Assert.AreEqual(0, signature.RemainingBytes);
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void ReturnAssociation_UsesSequenceZeroAndStringConstructor(string target)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("enum Option { One = 1 };\n_Win32_AssociatedEnum_(Option) " +
                "unsigned long __stdcall Example(int value);", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(m => reader.GetString(m.Name) == "Example");
            var parameters = method.GetParameters().Select(reader.GetParameter).ToArray();
            var returnParameter = parameters.Single(p => p.SequenceNumber == 0);
            var association = reader.GetCustomAttribute(returnParameter.GetCustomAttributes().Single());
            Assert.AreEqual("AssociatedEnumAttribute", AttributeName(reader, association));
            var constructor = reader.GetBlobReader(association.Constructor.Kind == HandleKind.MethodDefinition ?
                reader.GetMethodDefinition((MethodDefinitionHandle)association.Constructor).Signature :
                reader.GetMemberReference((MemberReferenceHandle)association.Constructor).Signature);
            constructor.ReadSignatureHeader();
            Assert.AreEqual(1, constructor.ReadCompressedInteger());
            Assert.AreEqual(SignatureTypeCode.Void, constructor.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.String, constructor.ReadSignatureTypeCode());
            Assert.AreEqual(0, constructor.RemainingBytes);
            var blob = reader.GetBlobReader(association.Value);
            Assert.AreEqual((ushort)1, blob.ReadUInt16());
            Assert.AreEqual("Option", blob.ReadSerializedString());
            Assert.AreEqual((ushort)0, blob.ReadUInt16());
            Assert.AreEqual(0, blob.RemainingBytes);
            Assert.AreEqual(ParameterAttributes.None, returnParameter.Attributes);
            Assert.AreEqual(ParameterAttributes.In, parameters.Single(p => p.SequenceNumber == 1).Attributes);
        }

        [TestMethod]
        public void NativeCountsAndDoubleNull_KeepUnitsAndNoOwnedFallback()
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(@"int __stdcall Example(
    _Out_writes_(capacity) _Post_ _NullNull_terminated_ wchar_t* names,
    unsigned long capacity, void* ordinary, unsigned long long wide);", sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(m => reader.GetString(m.Name) == "Example");
            var parameters = method.GetParameters().Select(reader.GetParameter).ToArray();
            AssertAttribute(reader, parameters[0], "NullNullTerminatedAttribute");
            AssertAttribute(reader, parameters[0], "NativeArrayInfoAttribute");
            var blob = reader.GetBlobReader(parameters[0].GetCustomAttributes().Select(reader.GetCustomAttribute)
                .Single(a => AttributeName(reader, a) == "NativeArrayInfoAttribute").Value);
            Assert.AreEqual((ushort)1, blob.ReadUInt16());
            Assert.AreEqual((ushort)1, blob.ReadUInt16());
            Assert.AreEqual((byte)0x53, blob.ReadByte());
            Assert.AreEqual((byte)0x06, blob.ReadByte());
            Assert.AreEqual("CountParamIndex", blob.ReadSerializedString());
            Assert.AreEqual((short)1, blob.ReadInt16());
            Assert.AreEqual(0, blob.RemainingBytes);
            Assert.AreEqual(ParameterAttributes.In | ParameterAttributes.Out, parameters[2].Attributes);
            Assert.AreEqual(ParameterAttributes.In, parameters[3].Attributes);
            var signature = reader.GetBlobReader(method.Signature);
            signature.ReadSignatureHeader();
            Assert.AreEqual(4, signature.ReadCompressedInteger());
            Assert.AreEqual(SignatureTypeCode.Int32, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.UInt16, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.UInt32, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.Void, signature.ReadSignatureTypeCode());
            Assert.AreEqual(SignatureTypeCode.UInt64, signature.ReadSignatureTypeCode());
            Assert.AreEqual(0, signature.RemainingBytes);
            Assert.IsFalse(parameters.SelectMany(p => p.GetCustomAttributes()).Select(reader.GetCustomAttribute)
                .Any(a => new[] { "MemorySizeAttribute", "RetValAttribute", "RetainedAttribute",
                    "ComOutPtrAttribute", "ContainsInteriorPointersAttribute", "AssociatedEnumAttribute" }
                    .Contains(AttributeName(reader, a))));
        }

        [DataTestMethod]
        [DataRow("RetVal", "RetValAttribute")]
        [DataRow("Retained", "RetainedAttribute")]
        [DataRow("ContainsInteriorPointers", "ContainsInteriorPointersAttribute")]
        [DataRow("AssociatedEnum(Option)", "AssociatedEnumAttribute")]
        public void OwnedParameterFacts_HeaderOnlyMatchesLegacy(string payload, string attribute)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            string declaration = "enum Option { One = 1 };\nint __stdcall Example(_Out_ int* value);";
            if (payload == "ContainsInteriorPointers") declaration = declaration.Replace("_Out_", "_Out_writes_(2)");
            var legacy = fixture.Scrape(declaration, sal: true);
            Assert.AreEqual(0, legacy.ExitCode, legacy.Output);
            string arguments = payload.StartsWith("AssociatedEnum") ? "(\"Option\")" : "";
            var remaps = new Dictionary<string, string> { ["Example::value"] = "[" + attribute.Replace("Attribute", "") + arguments + "]" };
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            var header = fixture.Scrape(declaration.Replace("int* value", "__attribute__((annotate(\"Win32Metadata." + payload + "\"))) int* value"), sal: true);
            Assert.AreEqual(0, header.ExitCode, header.Output);
            string output = fixture.Emit();
            using (var pe = new PEReader(File.OpenRead(output)))
            {
                var reader = pe.GetMetadataReader();
                AssertAttribute(reader, reader.GetParameter(reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                    .Single(m => reader.GetString(m.Name) == "Example").GetParameters().Single()), attribute);
            }
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(remaps)));
        }

        internal static void AssertAttribute(MetadataReader reader, Parameter parameter, string name)
        {
            var attributes = parameter.GetCustomAttributes().Select(reader.GetCustomAttribute)
                .Where(a => AttributeName(reader, a) == name).ToArray();
            Assert.AreEqual(1, attributes.Length, name);
            var blob = reader.GetBlobReader(attributes[0].Value);
            Assert.AreEqual((ushort)1, blob.ReadUInt16(), "Custom attribute prolog");
        }

        internal static string AttributeName(MetadataReader reader, CustomAttribute attribute)
        {
            if (attribute.Constructor.Kind == HandleKind.MethodDefinition)
                return reader.GetString(reader.GetTypeDefinition(reader.GetMethodDefinition(
                    (MethodDefinitionHandle)attribute.Constructor).GetDeclaringType()).Name);
            var parent = reader.GetMemberReference((MemberReferenceHandle)attribute.Constructor).Parent;
            return reader.GetString(reader.GetTypeReference((TypeReferenceHandle)parent).Name);
        }
    }
}
