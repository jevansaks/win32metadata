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
    public class ComOutputHeaderTests
    {
        private static string PreRetirementCommit(string root)
        {
            var introduction = LastErrorHeaderTests.Run("git", "-C", root, "log", "--diff-filter=A",
                "--format=%H", "HEAD", "--", "tests/ClangSharpSourceToWinmdTests/ComOutputHeaderTests.cs");
            Assert.AreEqual(0, introduction.ExitCode, introduction.Output);
            string[] commits = introduction.Output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            Assert.AreEqual(1, commits.Length, "Expected one reachable introduction of the COM migration fixture.");
            var parent = LastErrorHeaderTests.Run("git", "-C", root, "rev-parse", commits[0] + "^");
            Assert.AreEqual(0, parent.ExitCode, parent.Output);
            return parent.Output.Trim();
        }
        internal static readonly string[] Selectors =
        {
            "StgCreateStorageEx::ppObjectOpen", "StgOpenStorageEx::ppObjectOpen",
            "OleCreateDefaultHandler::lplpObj", "OleCreateEmbeddingHelper::lplpObj",
            "OleLoadFromStream::ppvObj", "OleCreateFontIndirect::lplpvObj",
            "OleCreatePictureIndirect::lplpvObj", "OleLoadPicture::lplpvObj",
            "OleLoadPicturePath::ppvRet", "IClassFactory2::CreateInstanceLic::ppvObj",
            "IServiceProvider::QueryService::ppvObject", "IUnknown_QueryInterface_Proxy::ppvObject",
        };

        [TestMethod]
        public void CompleteCoreOwnerInventory_RetiresOnlyTheTwelveExactRecords()
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            var old = LastErrorHeaderTests.Run("git", "-C", root, "show",
                PreRetirementCommit(root) + ":generation/WinSDK/emitter.settings.rsp");
            Assert.AreEqual(0, old.ExitCode, old.Output);
            string original = old.Output.Replace("\r\n", "\n");
            Assert.AreEqual(237, original.Split('\n').Count(line => line.Contains("[ComOutPtr]", StringComparison.Ordinal)));
            foreach (string selector in Selectors) StringAssert.Contains(original, selector + "=[ComOutPtr]\n");
            string expected = DirectXComOutputHeaderTests.RetireRecords(string.Join("\n", original.Split('\n')
                .Where(line => !Selectors.Concat(UrlMonComOutputHeaderTests.Selectors).Concat(ShellItemComOutputHeaderTests.Selectors)
                    .Concat(PropertyComOutputHeaderTests.Selectors)
                    .Concat(ShellComOutputHeaderTests.Selectors)
                    .Any(selector => line == selector + "=[ComOutPtr]"))));
            CollectionAssert.AreEqual(SyncComOutputHeaderTests.RetireRecords(ImagingComOutputHeaderTests.RetireRecords(AudioComOutputHeaderTests.RetireRecords(ClrComOutputHeaderTests.RetireRecords(ServiceComOutputHeaderTests.RetireRecords(MediaFoundationComOutputHeaderTests.RetireRecords(expected)))))).Split('\n'),
                FullHeaderMigrationExperimentTests.ReadRecoveryText("emitter.settings.rsp")
                    .Replace("\r\n", "\n").Split('\n'));
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void ShippedNativeDeclarations_HeaderOnlyPreservesComOutputContracts(string target)
            => AssertShippedDeclarations(target, Path.Combine(LastErrorHeaderTests.RepositoryRoot(),
                "generation", "WinSDK", "RecompiledIdlHeaders", "um"));

        internal static void AssertShippedDeclarations(string target, string headers)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string parent = PreRetirementCommit(root);
            string prefix = @"
#define WINOLEAPI HRESULT __stdcall
#define WINOLECTLAPI HRESULT __stdcall
#define STDMETHODCALLTYPE __stdcall
#define IN
#define OUT
#define FAR
#define __RPC_FAR
#define __RPC__in _In_
#define __RPC__deref_out _Outptr_
#define __RPC__deref_out_opt _Outptr_result_maybenull_
typedef long HRESULT;
typedef unsigned long DWORD;
typedef int BOOL;
typedef unsigned short WCHAR;
typedef unsigned long OLE_COLOR;
typedef long LONG;
struct GUID { unsigned long Data1; unsigned short Data2, Data3; unsigned char Data4[8]; };
typedef const GUID& REFIID;
typedef const GUID& REFGUID;
typedef const GUID& REFCLSID;
typedef void* LPVOID;
typedef void* PVOID;
typedef WCHAR* BSTR;
typedef WCHAR* LPOLESTR;
struct IUnknown { virtual HRESULT __stdcall QueryInterface(REFIID riid, _COM_Outptr_ void** ppvObject) = 0; };
typedef IUnknown* LPUNKNOWN;
struct IStream : IUnknown {};
typedef IStream* LPSTREAM;
struct IClassFactory : IUnknown {};
typedef IClassFactory* LPCLASSFACTORY;
struct FONTDESC { unsigned int size; };
typedef FONTDESC* LPFONTDESC;
struct PICTDESC { unsigned int size; };
typedef PICTDESC* LPPICTDESC;
struct STGOPTIONS { unsigned short usVersion, reserved; unsigned long ulSectorSize; const WCHAR* pwcsTemplateFile; };
typedef void* PSECURITY_DESCRIPTOR;
";
            string declarations = "";
            string legacyDeclarations = "";
            foreach (var owner in new[] {
                ("coml2api.h", new[] { "StgCreateStorageEx", "StgOpenStorageEx" }),
                ("Ole2.h", new[] { "OleCreateDefaultHandler", "OleCreateEmbeddingHelper", "OleLoadFromStream" }),
                ("OleCtl.h", new[] { "OleCreateFontIndirect", "OleCreatePictureIndirect", "OleLoadPicture", "OleLoadPicturePath" }) })
            {
                string text = File.ReadAllText(Path.Combine(headers, owner.Item1));
                string original = ReadParent(owner.Item1);
                foreach (string name in owner.Item2)
                {
                    Match declaration = Regex.Match(text, @"WINOLE(?:CTL)?API\s+" + name + @"\s*\([^;]+;");
                    Assert.IsTrue(declaration.Success, owner.Item1 + ": " + name);
                    declarations += declaration.Value + "\n";
                    Match old = Regex.Match(original, @"WINOLE(?:CTL)?API\s+" + name + @"\s*\([^;]+;");
                    Assert.IsTrue(old.Success);
                    legacyDeclarations += old.Value + "\n";
                }
            }
            foreach (var method in new[] { ("ocidl.h", "IClassFactory2", "CreateInstanceLic"),
                ("servprov.h", "IServiceProvider", "QueryService") })
            {
                string text = File.ReadAllText(Path.Combine(headers, method.Item1));
                // Both physical IServiceProvider C++ variants must carry the same fact.
                var methods = Regex.Matches(text, @"virtual[^;{}]*\b" + method.Item3 + @"\s*\([^;]+?=\s*0;");
                Assert.AreEqual(method.Item1 == "servprov.h" ? 2 : 1, methods.Count, method.Item1);
                foreach (Match native in methods) StringAssert.Contains(native.Value, "_COM_Outptr_");
                declarations += "struct __declspec(uuid(\"64abea93-aac7-4f3b-a257-976deba89f04\")) " +
                    method.Item2 + " { " + methods[0].Value + " };\n";
                Match old = Regex.Match(ReadParent(method.Item1), @"virtual[^;{}]*\b" + method.Item3 + @"\s*\([^;]+?=\s*0;");
                Assert.IsTrue(old.Success);
                legacyDeclarations += "struct __declspec(uuid(\"64abea93-aac7-4f3b-a257-976deba89f04\")) " +
                    method.Item2 + " { " + old.Value + " };\n";
            }
            foreach (string owner in new[] { "Unknwn.h", "Unknwnbase.h" })
            {
                string text = File.ReadAllText(Path.Combine(headers, owner));
                var proxies = Regex.Matches(text, @"HRESULT STDMETHODCALLTYPE IUnknown_QueryInterface_Proxy\([^;]+;");
                Assert.AreEqual(2, proxies.Count, owner);
                foreach (Match native in proxies) StringAssert.Contains(native.Value, "_COM_Outptr_");
                if (owner == "Unknwn.h")
                {
                    declarations += proxies[0].Value + "\n";
                    legacyDeclarations += Regex.Match(ReadParent(owner),
                        @"HRESULT STDMETHODCALLTYPE IUnknown_QueryInterface_Proxy\([^;]+;").Value + "\n";
                }
            }
            using var fixture = new LastErrorHeaderTests.Fixture();
            var remaps = Selectors.ToDictionary(selector => selector, _ => "[ComOutPtr]", StringComparer.Ordinal);
            var result = fixture.Scrape(prefix + legacyDeclarations, target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            AssertFinalFacts(fixture.Emit(remaps));
            string enumOwner = File.ReadAllText(Path.Combine(headers, "Ole2.h"));
            var constants = Regex.Matches(enumOwner, @"(?m)^#define EMBDHLP_\w+\s+[^\r\n]+")
                .Cast<Match>().ToArray();
            Assert.AreEqual(4, constants.Length);
            var group = Regex.Match(enumOwner, @"(?m)^_Win32_FlagsEnum_\(EMBDHLP_FLAGS,[^\r\n]+");
            Assert.IsTrue(group.Success);
            string dependencies = string.Join("\n", constants.Select(match => match.Value)) + "\n" + group.Value + "\n";
            result = fixture.Scrape(prefix + dependencies + declarations, target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            AssertFinalFacts(output);
            byte[] expected = File.ReadAllBytes(output);
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(remaps)));

            string ReadParent(string owner)
            {
                var result = LastErrorHeaderTests.Run("git", "-C", root, "show",
                    parent + ":generation/WinSDK/RecompiledIdlHeaders/um/" + owner);
                Assert.AreEqual(0, result.ExitCode, result.Output);
                return result.Output;
            }
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void HlinkCppQuoteExports_HeaderOnlyPreservesEveryFinalMetadataByte(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string[] names = { "HlinkCreateFromMoniker", "HlinkCreateFromString", "HlinkCreateFromData",
                "HlinkClone", "HlinkCreateBrowseContext", "HlinkCreateExtensionServices", "HlinkResolveShortcut" };
            string native = File.ReadAllText(Path.Combine(LastErrorHeaderTests.SdkPackagePath(),
                "c", "include", "10.0.28000.0", "um", "HLink.h"));
            string current = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", "HLink.h"));
            string idl = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", "HLink.Idl"));
            string quotes = string.Join("\n", Regex.Matches(idl, @"(?m)^cpp_quote\(""(?<line>[^""]*)""\)")
                .Select(match => match.Groups["line"].Value));
            string sidecars = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "emitter.settings.rsp"));
            var remaps = names.ToDictionary(name => name + "::ppvObj", _ => "[ComOutPtr]", StringComparer.Ordinal);
            string before = "", after = "";
            foreach (string name in names)
            {
                string pattern = @"STDAPI\s+" + Regex.Escape(name) + @"\s*\([^;]+;";
                Match original = Regex.Match(native, pattern);
                Assert.AreEqual(1, Regex.Matches(native, pattern).Count, name);
                Match declaration = Regex.Match(current, pattern);
                Assert.AreEqual(1, Regex.Matches(current, pattern).Count, name);
                Assert.AreEqual(original.Value.Replace("void ** ppvObj", "_COM_Outptr_ void ** ppvObj"),
                    declaration.Value, "Preserve every other native declaration byte: " + name);
                Assert.AreEqual(Regex.Replace(declaration.Value, @"\s+", " "),
                    Regex.Replace(Regex.Match(quotes, pattern).Value, @"\s+", " "), "Actual cpp_quote owner: " + name);
                Assert.IsFalse(sidecars.Contains(name + "::ppvObj=", StringComparison.Ordinal), name);
                before += original.Value + "\n";
                after += declaration.Value + "\n";
            }
            const string prefix = @"
#define STDAPI HRESULT __stdcall
typedef long HRESULT;
typedef unsigned long DWORD;
typedef unsigned short WCHAR;
typedef const WCHAR* LPCWSTR;
typedef void* HWND;
struct GUID { unsigned long Data1; unsigned short Data2, Data3; unsigned char Data4[8]; };
typedef const GUID& REFIID;
struct IUnknown { virtual HRESULT __stdcall QueryInterface(REFIID riid, _COM_Outptr_ void** output) = 0; };
struct IMoniker : IUnknown {};
struct IDataObject : IUnknown {};
struct IHlinkSite : IUnknown {};
struct IHlink : IUnknown {};
";
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(prefix + before, target, sal: true, libraryPath: "hlink.dll");
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            result = fixture.Scrape(prefix + after, target, sal: true, libraryPath: "hlink.dll");
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(remaps)));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            var methods = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Where(method => method.Attributes.HasFlag(MethodAttributes.PinvokeImpl)).ToArray();
            CollectionAssert.AreEquivalent(names, methods.Select(method => reader.GetString(method.Name)).ToArray());
            foreach (var method in methods)
            {
                Assert.AreEqual("hlink.dll", reader.GetString(reader.GetModuleReference(method.GetImport().Module).Name));
                var parameter = method.GetParameters().Select(reader.GetParameter)
                    .Single(parameter => reader.GetString(parameter.Name) == "ppvObj");
                Assert.AreEqual(ParameterAttributes.Out, parameter.Attributes, reader.GetString(method.Name));
                ParameterHeaderTests.AssertAttribute(reader, parameter, "ComOutPtrAttribute");
            }
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void QuotedCallbackSdkOwners_HeaderOnlyPreservesEveryFinalMetadataByte(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string native = Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um");
            string sdk = Path.Combine(LastErrorHeaderTests.SdkPackagePath(), "c", "include", "10.0.28000.0", "um");
            const string prefix = @"
#define WINAPI __stdcall
#define STDAPICALLTYPE __stdcall
typedef long HRESULT;
typedef long LONG;
typedef unsigned long DWORD;
typedef __SIZE_TYPE__ SIZE_T;
struct HWND__ { int unused; };
typedef HWND__* HWND;
struct GUID { unsigned long Data1; unsigned short Data2, Data3; unsigned char Data4[8]; };
typedef const GUID& REFIID;
typedef const void* LPCVOID;
typedef const wchar_t* LPCWSTR;
";
            var owners = new[]
            {
                (Idl: "OleAcc.idl", Header: "oleacc.h", Names: new[]
                    { "LPFNACCESSIBLEOBJECTFROMWINDOW", "LPFNCREATESTDACCESSIBLEOBJECT" }, Parameter: "ppvObject"),
                (Idl: "d3d12.idl", Header: "d3d12.h", Names: new[]
                    { "PFN_D3D12_CREATE_ROOT_SIGNATURE_DESERIALIZER",
                      "PFN_D3D12_CREATE_VERSIONED_ROOT_SIGNATURE_DESERIALIZER",
                      "PFN_D3D12_CREATE_VERSIONED_ROOT_SIGNATURE_DESERIALIZER_FROM_SUBOBJECT_IN_LIBRARY" },
                    Parameter: "ppRootSignatureDeserializer"),
            };
            string before = prefix, after = prefix;
            var remaps = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var owner in owners)
            {
                string original = File.ReadAllText(owner.Idl == "d3d12.idl"
                    ? Path.Combine(SdkPatchTests.Direct3DPackagePath(), "build", "native", "include", owner.Header)
                    : Path.Combine(sdk, owner.Header));
                string current = File.ReadAllText(Path.Combine(native, owner.Header));
                string quotes = string.Join("\n", Regex.Matches(File.ReadAllText(Path.Combine(native, owner.Idl)),
                    @"cpp_quote\s*\(\s*""((?:\\.|[^""\\])*)""\s*\)")
                    .Select(match => match.Groups[1].Value.Replace("\\\"", "\"")));
                foreach (string name in owner.Names)
                {
                    string pattern = @"typedef\s+HRESULT\s*\((?:WINAPI|STDAPICALLTYPE)\s*\*\s*" +
                        Regex.Escape(name) + @"\)\s*\([^;]+;";
                    string old = Regex.Match(original, pattern).Value;
                    string declaration = Regex.Match(current, pattern).Value;
                    Assert.IsTrue(old.Length > 0, name);
                    StringAssert.Contains(declaration, "_COM_Outptr_ void** " + owner.Parameter);
                    string expected = owner.Idl == "OleAcc.idl"
                        ? old.Replace("void** " + owner.Parameter, "_COM_Outptr_ void** " + owner.Parameter)
                        : old.Replace("_Out_ void** " + owner.Parameter, "_COM_Outptr_ void** " + owner.Parameter);
                    Assert.AreEqual(expected, declaration, name);
                    Assert.AreEqual(declaration.Replace("\r\n", "\n"), Regex.Match(quotes, pattern).Value, owner.Idl);
                    before += old + "\n";
                    after += declaration + "\n";
                    remaps.Add(name + "::" + owner.Parameter, "[ComOutPtr]");
                }
            }
            string sidecars = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "emitter.settings.rsp"));
            foreach (string selector in remaps.Keys)
                Assert.IsFalse(sidecars.Contains(selector + "=", StringComparison.Ordinal), selector);
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(before, target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expectedBytes = File.ReadAllBytes(fixture.Emit(remaps));
            result = fixture.Scrape(after, target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expectedBytes, File.ReadAllBytes(output));
            CollectionAssert.AreEqual(expectedBytes, File.ReadAllBytes(fixture.Emit(remaps)));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            foreach (string name in owners.SelectMany(owner => owner.Names))
            {
                var type = reader.TypeDefinitions.Select(reader.GetTypeDefinition)
                    .Single(type => reader.GetString(type.Name) == name);
                var invoke = type.GetMethods().Select(reader.GetMethodDefinition)
                    .Single(method => reader.GetString(method.Name) == "Invoke");
                var parameter = reader.GetParameter(invoke.GetParameters().Last());
                Assert.AreEqual(ParameterAttributes.Out, parameter.Attributes, name);
                ParameterHeaderTests.AssertAttribute(reader, parameter, "ComOutPtrAttribute");
            }
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void FilterAndDisplaySdkOwners_HeaderOnlyPreservesEveryFinalMetadataByte(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string headers = Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um");
            string Before(string owner) => System.Text.Encoding.Latin1.GetString(
                PropertyComOutputHeaderTests.ReadOriginalBytes("RecompiledIdlHeaders/um/" + owner,
                    "f7dfc8858f17ef86116fd09922fc1dffda0f16b0"));
            string filter = File.ReadAllText(Path.Combine(headers, "Filter.h"));
            string display = File.ReadAllText(Path.Combine(headers, "DSClient.h"));
            string idl = File.ReadAllText(Path.Combine(headers, "Filter.idl"));
            StringAssert.Contains(idl, "[out, annotation(\"_COM_Outptr_\")] void ** ppunk");
            const string filterPattern = @"virtual[^;{}]*\bBindRegion\s*\([^;]+?=\s*0;";
            const string slotPattern = @"SCODE\s*\(\s*STDMETHODCALLTYPE\s*\*BindRegion\s*\)\s*\([^;]+;";
            const string displayPattern = @"STDMETHOD\(GetDisplaySpecifier\)\s*\(THIS_[^;]+?PURE;";
            string oldFilter = Regex.Match(Before("Filter.h"), filterPattern).Value;
            string newFilter = Regex.Match(filter, filterPattern).Value;
            string oldDisplay = Regex.Match(Before("DSClient.h"), displayPattern).Value;
            string newDisplay = Regex.Match(display, displayPattern).Value;
            Assert.IsTrue(oldFilter.Length > 0 && oldDisplay.Length > 0);
            Assert.AreEqual(oldFilter.Replace("_Out_  void **ppunk", "_COM_Outptr_  void **ppunk"), newFilter);
            Assert.AreEqual(oldDisplay.Replace("void **ppv", "_COM_Outptr_ void **ppv"), newDisplay);
            var oldSlots = Regex.Matches(Before("Filter.h"), slotPattern);
            var newSlots = Regex.Matches(filter, slotPattern);
            Assert.AreEqual(2, oldSlots.Count);
            Assert.AreEqual(2, newSlots.Count);
            for (int i = 0; i < oldSlots.Count; i++)
                Assert.AreEqual(oldSlots[i].Value.Replace("_Out_  void **ppunk", "_COM_Outptr_  void **ppunk"),
                    newSlots[i].Value, "Both IFilter and inherited IPixelFilter slots retain the same contract.");
            string[] selectors = { "IFilter::BindRegion::ppunk", "IDsDisplaySpecifier::GetDisplaySpecifier::ppv" };
            string sidecars = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "emitter.settings.rsp"));
            foreach (string selector in selectors)
                Assert.IsFalse(sidecars.Contains(selector + "=", StringComparison.Ordinal), selector);
            const string prefix = @"
#define STDMETHODCALLTYPE __stdcall
#define STDMETHOD(name) virtual HRESULT __stdcall name
#define THIS_
#define PURE = 0
typedef long HRESULT;
typedef long SCODE;
typedef unsigned long ULONG;
typedef unsigned int UINT;
typedef unsigned char BYTE;
typedef float FLOAT;
typedef const wchar_t* LPCWSTR;
struct RECT { long left, top, right, bottom; };
struct GUID { unsigned long Data1; unsigned short Data2, Data3; unsigned char Data4[8]; };
typedef const GUID& REFIID;
struct IUnknown { virtual HRESULT __stdcall QueryInterface(REFIID riid, _COM_Outptr_ void** output) = 0; };
";
            string region = Regex.Match(filter, @"typedef struct tagFILTERREGION\s*\{[^}]+\}\s*FILTERREGION;").Value;
            Assert.IsTrue(region.Length > 0);
            string imageTypes = Regex.Match(filter,
                @"typedef\s+enum IMAGE_PIXELFORMAT\s*\{[^}]+\}\s*IMAGE_PIXELFORMAT;\s*typedef struct IMAGE_INFO\s*\{[^}]+\}\s*IMAGE_INFO;").Value;
            string pixelMethods = Regex.Match(filter,
                @"virtual HRESULT STDMETHODCALLTYPE GetImageInfo\s*\([^{}]+?GetPixelsForImage\s*\([^{}]+?=\s*0;").Value;
            Assert.IsTrue(imageTypes.Length > 0 && pixelMethods.Length > 0);
            const string filterOwner = "struct __declspec(uuid(\"89bcb740-6119-101a-bcb7-00dd010655af\")) IFilter : IUnknown { ";
            const string pixelOwner = "struct __declspec(uuid(\"3d7df9a7-8da6-4fbf-a45b-7592f06d93a9\")) IPixelFilter : IFilter { ";
            const string displayOwner = "struct __declspec(uuid(\"1ab4a8c0-6a0b-11d2-ad49-00c04fa31a86\")) IDsDisplaySpecifier : IUnknown { ";
            string Declarations(string method, string macro) => prefix + region + "\n" + imageTypes + "\n" +
                filterOwner + method + " };\n" + pixelOwner + pixelMethods + " };\n" + displayOwner + macro + " };\n";
            var remaps = selectors.ToDictionary(selector => selector, _ => "[ComOutPtr]", StringComparer.Ordinal);
            const string inheritance = "--config\ngenerate-native-inheritance-attribute";
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(Declarations(oldFilter, oldDisplay), target, sal: true, extraSettings: inheritance);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            result = fixture.Scrape(Declarations(newFilter, newDisplay), target, sal: true, extraSettings: inheritance);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(remaps)));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            var pixel = reader.TypeDefinitions.Select(reader.GetTypeDefinition)
                .Single(type => reader.GetString(type.Name) == "IPixelFilter");
            Assert.AreEqual(1, pixel.GetInterfaceImplementations().Count,
                "Production inheritance keeps inherited BindRegion on IFilter, not a flattened IPixelFilter copy.");
            CollectionAssert.AreEqual(new[] { "GetImageInfo", "GetPixelsForImage" },
                pixel.GetMethods().Select(reader.GetMethodDefinition).Select(method => reader.GetString(method.Name)).ToArray());
            foreach (string selector in selectors)
            {
                string[] parts = selector.Split("::");
                var type = reader.TypeDefinitions.Select(reader.GetTypeDefinition)
                    .Single(type => reader.GetString(type.Name) == parts[0]);
                var method = type.GetMethods().Select(reader.GetMethodDefinition)
                    .Single(method => reader.GetString(method.Name) == parts[1]);
                var parameter = reader.GetParameter(method.GetParameters().Last());
                Assert.AreEqual(parts[2], reader.GetString(parameter.Name));
                Assert.AreEqual(ParameterAttributes.Out, parameter.Attributes);
                ParameterHeaderTests.AssertAttribute(reader, parameter, "ComOutPtrAttribute");
                if (parts[0] == "IFilter")
                {
                    var signature = reader.GetBlobReader(method.Signature);
                    signature.ReadSignatureHeader();
                    Assert.AreEqual(3, signature.ReadCompressedInteger());
                    Assert.AreEqual(SignatureTypeCode.Int32, signature.ReadSignatureTypeCode(), "Native SCODE stays Int32.");
                }
            }
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void PrintingDirectSdkOwners_HeaderOnlyPreservesEveryFinalMetadataByte(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string[] selectors = { "IPrintClassObjectFactory::GetPrintClassObject::ppNewObject",
                "IPrintCoreHelper::CreateInstanceOfMSXMLObject::ppv", "RouterGetPrintClassObject::ppv" };
            const string prefix = @"
#define MIDL_INTERFACE(id) struct __declspec(uuid(id))
#define STDMETHODCALLTYPE __stdcall
#define STDMETHOD(name) virtual HRESULT __stdcall name
#define THIS_
#define PURE = 0
#define IN
#define OUT
#define WINAPI __stdcall
typedef long HRESULT;
typedef unsigned long DWORD;
typedef void VOID;
typedef void* LPVOID;
typedef const wchar_t* PCWSTR;
struct GUID { unsigned long Data1; unsigned short Data2, Data3; unsigned char Data4[8]; };
typedef const GUID& REFIID;
typedef const GUID& REFCLSID;
struct IUnknown { virtual HRESULT __stdcall QueryInterface(REFIID riid, _COM_Outptr_ void** output) = 0; };
typedef IUnknown* LPUNKNOWN;
";
            string Declaration(string owner, bool sdk)
                => File.ReadAllText(Path.Combine(sdk
                    ? Path.Combine(LastErrorHeaderTests.SdkPackagePath(), "c", "include", "10.0.28000.0")
                    : Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders"), "um", owner));
            const string factoryPattern = @"MIDL_INTERFACE\(""9af593dd-9b02-48a8-9bad-69ace423f88b""\)\s*" +
                @"IPrintClassObjectFactory\s*:\s*public IUnknown\s*\{.*?\n\s*\};";
            const string helperPattern = @"STDMETHOD\(CreateInstanceOfMSXMLObject\)\s*\(THIS_[^;]+?PURE;";
            const string routerPattern = @"HRESULT\s+WINAPI\s+RouterGetPrintClassObject\s*\([^;]+;";
            string before = prefix, after = prefix;
            foreach (string owner in new[] { "filterpipeline.h", "prcomoem.h", "prnasntp.h" })
            {
                string original = Declaration(owner, sdk: true);
                string current = Declaration(owner, sdk: false);
                if (owner == "filterpipeline.h")
                {
                    const string ownerPattern = @"#ifndef __IPrintClassObjectFactory_INTERFACE_DEFINED__.*?" +
                        @"#endif\s*/\*\s*__IPrintClassObjectFactory_INTERFACE_DEFINED__\s*\*/";
                    string originalOwner = Regex.Match(original, ownerPattern, RegexOptions.Singleline).Value;
                    string currentOwner = Regex.Match(current, ownerPattern, RegexOptions.Singleline).Value;
                    Assert.AreEqual(2, Regex.Matches(originalOwner, @"_Outptr_\s+void \*\*ppNewObject").Count);
                    Assert.AreEqual(2, Regex.Matches(currentOwner, @"_COM_Outptr_\s+void \*\*ppNewObject").Count,
                        "Both native C++ and C-vtable declarations must own COM output.");
                    string old = Regex.Match(original, factoryPattern, RegexOptions.Singleline).Value;
                    string declaration = Regex.Match(current, factoryPattern, RegexOptions.Singleline).Value;
                    Assert.IsTrue(old.Length > 0);
                    Assert.AreEqual(old.Replace("_Outptr_", "_COM_Outptr_"), declaration);
                    before += old + "\n";
                    after += declaration + "\n";
                }
                else if (owner == "prcomoem.h")
                {
                    var old = Regex.Matches(original, helperPattern);
                    var declarations = Regex.Matches(current, helperPattern);
                    Assert.AreEqual(4, old.Count);
                    Assert.AreEqual(4, declarations.Count);
                    for (int i = 0; i < old.Count; i++)
                        Assert.AreEqual(old[i].Value.Replace("OUT LPVOID", "_COM_Outptr_ LPVOID"), declarations[i].Value,
                            "Preserve each native base/Uni/Uni2/PS declaration.");
                    StringAssert.Contains(original, "DEFINE_GUID(IID_IPrintCoreHelper, 0xa89ec53e, 0x3905, 0x49c6, 0x9c, 0x1a, 0xc0, 0xa8, 0x81, 0x17, 0xfd, 0xb6)");
                    const string wrapper = "struct __declspec(uuid(\"a89ec53e-3905-49c6-9c1a-c0a88117fdb6\")) IPrintCoreHelper : IUnknown { ";
                    before += wrapper + old[0].Value + " };\n";
                    after += wrapper + declarations[0].Value + " };\n";
                }
                else
                {
                    Match old = Regex.Match(original, routerPattern);
                    Match declaration = Regex.Match(current, routerPattern);
                    Assert.IsTrue(old.Success);
                    Assert.IsTrue(declaration.Success);
                    Assert.AreEqual(old.Value.Replace("_Outptr_", "_COM_Outptr_"), declaration.Value);
                    before += old.Value + "\n";
                    after += declaration.Value + "\n";
                }
            }
            string sidecars = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "emitter.settings.rsp"));
            foreach (string selector in selectors) Assert.IsFalse(sidecars.Contains(selector + "=", StringComparison.Ordinal), selector);
            var remaps = selectors.ToDictionary(selector => selector, _ => "[ComOutPtr]", StringComparer.Ordinal);
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(before, target, sal: true, libraryPath: "SPOOLSS.dll");
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit(remaps));
            result = fixture.Scrape(after, target, sal: true, libraryPath: "SPOOLSS.dll");
            Assert.AreEqual(0, result.ExitCode, result.Output);
            string output = fixture.Emit();
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(output));
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit(remaps)));
            using var pe = new PEReader(File.OpenRead(output));
            var reader = pe.GetMetadataReader();
            string[] names = selectors.Select(selector => selector.Split("::")[^2]).ToArray();
            var methods = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Where(method => names.Contains(reader.GetString(method.Name))).ToArray();
            Assert.AreEqual(3, methods.Length);
            foreach (var method in methods)
            {
                var parameter = method.GetParameters().Select(reader.GetParameter).Last();
                Assert.AreEqual(ParameterAttributes.Out, parameter.Attributes, reader.GetString(method.Name));
                ParameterHeaderTests.AssertAttribute(reader, parameter, "ComOutPtrAttribute");
                if (method.Attributes.HasFlag(MethodAttributes.PinvokeImpl))
                    Assert.AreEqual("SPOOLSS.dll", reader.GetString(reader.GetModuleReference(method.GetImport().Module).Name));
            }
        }

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void NativeSalVariants_DoNotInferComFromNamesIidsOrBorrowedPointers(string target)
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape(@"
int __stdcall Variants(
    _COM_Outptr_ void** required,
    _COM_Outptr_result_maybenull_ void** nullableResult,
    _COM_Outptr_opt_ void** optionalStorage,
    _COM_Outptr_opt_result_maybenull_ void** optionalBoth,
    _COM_Outptr_ void*** deep,
    _Outptr_ void** ppvObject,
    _In_ const void* riid,
    _In_ void** borrowed,
    void** unmarked);
_COM_Outptr_ void** __stdcall WrongSite(void);
", target, sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            using var pe = new PEReader(File.OpenRead(fixture.Emit()));
            var reader = pe.GetMetadataReader();
            var method = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(m => reader.GetString(m.Name) == "Variants");
            var parameters = method.GetParameters().Select(reader.GetParameter).ToArray();
            for (int i = 0; i < parameters.Length; i++)
            {
                if (i < 5) ParameterHeaderTests.AssertAttribute(reader, parameters[i], "ComOutPtrAttribute");
                else Assert.IsFalse(parameters[i].GetCustomAttributes().Select(reader.GetCustomAttribute)
                    .Any(a => ParameterHeaderTests.AttributeName(reader, a) == "ComOutPtrAttribute"));
            }
            CollectionAssert.AreEqual(new[] { ParameterAttributes.Out, ParameterAttributes.Out,
                ParameterAttributes.Out | ParameterAttributes.Optional, ParameterAttributes.Out | ParameterAttributes.Optional,
                ParameterAttributes.Out, ParameterAttributes.Out, ParameterAttributes.In, ParameterAttributes.In,
                ParameterAttributes.In | ParameterAttributes.Out }, parameters.Select(p => p.Attributes).ToArray());
            var signature = reader.GetBlobReader(method.Signature);
            signature.ReadSignatureHeader();
            Assert.AreEqual(9, signature.ReadCompressedInteger());
            Assert.AreEqual(SignatureTypeCode.Int32, signature.ReadSignatureTypeCode());
            for (int i = 0; i < 9; i++)
            {
                for (int depth = 0; depth < (i == 4 ? 3 : i == 6 ? 1 : 2); depth++)
                    Assert.AreEqual(SignatureTypeCode.Pointer, signature.ReadSignatureTypeCode());
                Assert.AreEqual(SignatureTypeCode.Void, signature.ReadSignatureTypeCode());
            }
            Assert.AreEqual(0, signature.RemainingBytes);
            var wrong = reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                .Single(m => reader.GetString(m.Name) == "WrongSite");
            Assert.IsFalse(wrong.GetParameters().Select(reader.GetParameter).SelectMany(p => p.GetCustomAttributes())
                .Select(reader.GetCustomAttribute).Any(a => ParameterHeaderTests.AttributeName(reader, a) == "ComOutPtrAttribute"));
        }

        internal static void AssertFinalFacts(string path)
        {
            using var pe = new PEReader(File.OpenRead(path));
            var reader = pe.GetMetadataReader();
            var found = new HashSet<string>(StringComparer.Ordinal);
            foreach (var handle in reader.MethodDefinitions)
            {
                var method = reader.GetMethodDefinition(handle);
                string name = reader.GetString(method.Name);
                string owner = reader.GetString(reader.GetTypeDefinition(method.GetDeclaringType()).Name);
                foreach (var parameter in method.GetParameters().Select(reader.GetParameter))
                {
                    string selector = (method.Attributes.HasFlag(MethodAttributes.PinvokeImpl) ? name : owner + "::" + name) +
                        "::" + reader.GetString(parameter.Name);
                    if (!Selectors.Contains(selector)) continue;
                    Assert.IsTrue(found.Add(selector), selector);
                    Assert.AreEqual(ParameterAttributes.Out, parameter.Attributes, selector);
                    ParameterHeaderTests.AssertAttribute(reader, parameter, "ComOutPtrAttribute");
                    var attribute = parameter.GetCustomAttributes().Select(reader.GetCustomAttribute)
                        .Single(a => ParameterHeaderTests.AttributeName(reader, a) == "ComOutPtrAttribute");
                    CollectionAssert.AreEqual(new byte[] { 1, 0, 0, 0 }, reader.GetBlobBytes(attribute.Value), selector);
                }
            }
            CollectionAssert.AreEquivalent(Selectors, found.ToArray());
        }

        [TestMethod]
        public void NativeSalComposition_PreservesExplicitInputAndMatchingLegacyDeduplicates()
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("int __stdcall Example(_In_ _COM_Outptr_ void** value);", sal: true);
            Assert.AreEqual(0, result.ExitCode, result.Output);
            byte[] expected = File.ReadAllBytes(fixture.Emit());
            using (var pe = new PEReader(File.OpenRead(fixture.Emit(
                new Dictionary<string, string> { ["Example::value"] = "[ComOutPtr]" }))))
            {
                var reader = pe.GetMetadataReader();
                var parameter = reader.GetParameter(reader.MethodDefinitions.Select(reader.GetMethodDefinition)
                    .Single(m => reader.GetString(m.Name) == "Example").GetParameters().Single());
                Assert.AreEqual(ParameterAttributes.In | ParameterAttributes.Out, parameter.Attributes);
                ParameterHeaderTests.AssertAttribute(reader, parameter, "ComOutPtrAttribute");
            }
            CollectionAssert.AreEqual(expected, File.ReadAllBytes(fixture.Emit()));
        }

        [TestMethod]
        public void MalformedNativeSal_IsACompilerFailureNotAnInventedOwnedFact()
        {
            using var fixture = new LastErrorHeaderTests.Fixture();
            var result = fixture.Scrape("int __stdcall Example(_COM_Outptr_(unexpected) void** value);", sal: true);
            Assert.AreNotEqual(0, result.ExitCode, result.Output);
            StringAssert.Contains(result.Output, "input.h:");
            Assert.IsFalse(File.Exists(fixture.GeneratedSource));
        }
    }
}
