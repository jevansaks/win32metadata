using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using ClangSharpSourceToWinmd;
using MetadataTasks;
using Microsoft.Build.Utilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;

namespace ClangSharpSourceToWinmdTests
{
    [TestClass]
    public class SynchronizationLastErrorHeaderTests
    {
        public TestContext TestContext { get; set; } = null!;

        [DataTestMethod]
        [DataRow("synchapi.h", "i686-pc-windows-msvc")]
        [DataRow("synchapi.h", "x86_64-pc-windows-msvc")]
        [DataRow("synchapi.h", "aarch64-pc-windows-msvc")]
        [DataRow("threadpoolapiset.h", "i686-pc-windows-msvc")]
        [DataRow("threadpoolapiset.h", "x86_64-pc-windows-msvc")]
        [DataRow("threadpoolapiset.h", "aarch64-pc-windows-msvc")]
        [DataRow("WinBase.h", "i686-pc-windows-msvc")]
        [DataRow("WinBase.h", "x86_64-pc-windows-msvc")]
        [DataRow("WinBase.h", "aarch64-pc-windows-msvc")]
        public void SynchronizationCompleteOwners_PreserveLastErrorAndExistingNativeFacts(string owner, string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string include = Path.Combine(LastErrorHeaderTests.SdkPackagePath(), "c", "include", "10.0.28000.0");
            string[] names = owner == "synchapi.h"
                ? new[] { "WaitForSingleObject", "WaitForSingleObjectEx", "WaitForMultipleObjects", "WaitForMultipleObjectsEx", "SignalObjectAndWait" }
                : owner == "threadpoolapiset.h"
                    ? new[] { "CreateThreadpool", "CreateThreadpoolCleanupGroup", "CreateThreadpoolIo", "CreateThreadpoolTimer", "CreateThreadpoolWait", "CreateThreadpoolWork" }
                    : new[] { "SignalObjectAndWait", "UnregisterWait" };
            string control = owner == "synchapi.h" ? "SleepEx" : owner == "threadpoolapiset.h" ? "CloseThreadpool" : "AreFileApisANSI";
            string[] allNames = names.Append(control).ToArray();
            string[] files = { "synchapi.h", "threadpoolapiset.h", "WinBase.h", "winnt.h", "fileapi.h" };
            var compilerInclude = LastErrorHeaderTests.Run("pwsh", "-NoProfile", "-NonInteractive", "-Command",
                ". '" + Path.Combine(root, "scripts", "CommonUtils.ps1").Replace("'", "''") +
                "'; [IO.Path]::GetFullPath((Join-Path (Get-VcDirPath -Arch x64 -HostArch x64) '..\\..\\..\\include'))");
            Assert.AreEqual(0, compilerInclude.ExitCode, compilerInclude.Output);
            string settings = "--include-directory\n" +
                Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um") + "\n" +
                Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "shared") + "\n" +
                string.Join("\n", new[] { "um", "shared", "ucrt", "winrt" }.Select(folder => Path.Combine(include, folder))) +
                "\n" + compilerInclude.Output.Trim() +
                "\n--remap\nHANDLE__=void\nHWND__=void" +
                "\n--additional\n-DWINVER=0x0A00\n-D_WIN32_WINNT=0x0A00";
            using var fixture = new LastErrorHeaderTests.Fixture();
            string? existingTypes = null;
            if (owner == "threadpoolapiset.h")
            {
                string[] typeNames = { "PTP_POOL", "PTP_CLEANUP_GROUP", "PTP_IO", "PTP_TIMER", "PTP_WAIT", "PTP_WORK", "PTP_CALLBACK_INSTANCE" };
                var types = AutoTypeHelpers.GetAutoTypesFromFiles(new[] { Path.Combine(root, "generation", "WinSDK", "autoTypes.json") })
                    .Where(type => typeNames.Contains(type.Name)).ToArray();
                Assert.AreEqual(typeNames.Length, types.Length);
                allNames = names.Concat(types.Where(type => !string.IsNullOrWhiteSpace(type.CloseApi))
                    .Select(type => type.CloseApi!)).Append(control).Distinct().ToArray();
                existingTypes = Path.Combine(fixture.DirectoryPath, "retained-threadpool-types.json");
                File.WriteAllText(existingTypes, JsonConvert.SerializeObject(types));
                string typeSettings = Path.Combine(fixture.DirectoryPath, "retained-threadpool-types.rsp");
                Assert.IsTrue(new PrepSettingsForAutoTypes
                {
                    AutoTypes = new[] { new TaskItem(existingTypes) },
                    ScraperAutoTypesRsp = typeSettings,
                }.Execute());
                const string activationContext = "_ACTIVATION_CONTEXT*=IntPtr";
                CollectionAssert.Contains(File.ReadAllLines(Path.Combine(root, "generation", "WinSDK", "scraper.settings.rsp")), activationContext);
                settings += "\n@" + typeSettings + "\n--remap\n" + activationContext +
                    "\n--traverse\n" + Path.Combine(fixture.DirectoryPath, "threadpool-native-dependencies.h");
            }
            settings += LastErrorHeaderTests.RetainedAvailabilitySettings(
                "e2fbf7b2e9c51a05653443f0e9f692423e280fd8", allNames);
            byte[]? expected = null;
            var implementationFlags = new Dictionary<string, MethodImplAttributes>();
            foreach (bool native in new[] { false, true })
            {
                var headers = new Dictionary<string, string>();
                foreach (string file in files)
                {
                    if (native)
                        headers[file] = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", file));
                    else
                    {
                        var original = LastErrorHeaderTests.Run("git", "-C", root, "show",
                            "e2fbf7b2e9c51a05653443f0e9f692423e280fd8:generation/WinSDK/RecompiledIdlHeaders/um/" + file);
                        Assert.AreEqual(0, original.ExitCode, original.Output);
                        headers[file] = original.Output;
                    }
                }
                if (existingTypes != null)
                {
                    // Traverse the exact native dependency block without scraping all of winnt.h.
                    string winnt = headers["winnt.h"];
                    var dependencies = Regex.Matches(winnt,
                        @"(?ms)^typedef DWORD TP_VERSION,[^\r\n]*\r?\n.*?(?=^#if !defined\(MIDL_PASS\))");
                    Assert.AreEqual(1, dependencies.Count);
                    string block = dependencies[0].Value;
                    const string includeDependencies = "#include \"threadpool-native-dependencies.h\"\n";
                    headers["threadpool-native-dependencies.h"] = block;
                    headers["winnt.h"] = winnt.Replace(block, includeDependencies);
                    Assert.AreEqual(winnt, headers["winnt.h"].Replace(includeDependencies, block));
                }
                string selector = string.Join("|", allNames.Select(Regex.Escape));
                string declarationSource = headers[owner] + (owner == "WinBase.h" ? "\n" + headers["fileapi.h"] : "");
                string[] declarations = Regex.Matches(declarationSource,
                    @"(?m)^(?:_Win32_[^\r\n]+\r?\n(?:\r?\n)*)*WINBASEAPI\r?\n(?:_Must_inspect_result_\r?\n)?" +
                    @"(?:DWORD|BOOL|VOID|PTP_POOL|PTP_CLEANUP_GROUP|PTP_IO|PTP_TIMER|PTP_WAIT|PTP_WORK)\r?\nWINAPI\r?\n(?:" +
                    selector + @")\s*\([^;]*\);").Cast<Match>().Select(match => match.Value).ToArray();
                Assert.AreEqual(allNames.Length, declarations.Length, owner);
                string mode = nameof(SynchronizationLastErrorHeaderTests) + "-" + owner + "-" + target + (native ? "-native" : "-legacy");
                var result = fixture.Scrape("#include <windows.h>\n" + string.Join("\n", declarations), target, sal: true,
                    libraryPath: "kernel32.dll", extraSettings: settings +
                    (native ? "" : "\n--with-setlasterror\n" + string.Join("\n", names)), headers: headers,
                    namespaceName: "Windows.Win32.System.Threading");
                foreach (string file in headers.Keys.Append("input.h").Append("settings.rsp"))
                    SaveEvidence(Path.Combine(fixture.DirectoryPath, file), mode);
                Assert.AreEqual(0, result.ExitCode, result.Output);
                SaveEvidence(fixture.GeneratedSource, mode);
                if (existingTypes != null)
                {
                    SaveEvidence(existingTypes, mode);
                    SaveEvidence(Path.Combine(fixture.DirectoryPath, "retained-threadpool-types.rsp"), mode);
                    string sourceDirectory = Path.GetDirectoryName(fixture.GeneratedSource)!;
                    var namespaces = MetadataUtils.ScraperUtils.GetNameToNamespaceMap(sourceDirectory,
                        MetadataUtils.ScraperUtils.NameOptions.Methods | MetadataUtils.ScraperUtils.NameOptions.Structs |
                        MetadataUtils.ScraperUtils.NameOptions.Delegates);
                    string typeSource = Path.Combine(sourceDirectory, "retained-autotypes.cs");
                    using (var stream = File.Create(typeSource))
                        NativeTypedefStructsCreator.WriteToStream(namespaces,
                            AutoTypeHelpers.GetAutoTypesFromFiles(new[] { existingTypes }), stream);
                    SaveEvidence(typeSource, mode);
                }
                string output = fixture.Emit();
                SaveEvidence(output, mode);
                using var pe = new PEReader(File.OpenRead(output));
                var reader = pe.GetMetadataReader();
                var methods = reader.TypeDefinitions.Select(reader.GetTypeDefinition)
                    .Single(type => reader.GetString(type.Name) == "Apis").GetMethods()
                    .Select(reader.GetMethodDefinition).Where(method => !method.GetImport().Module.IsNil).ToArray();
                Assert.AreEqual(allNames.Length, methods.Length);
                foreach (string name in allNames)
                {
                    var method = methods.Single(method => reader.GetString(method.Name) == name);
                    var import = method.GetImport();
                    Assert.AreEqual("kernel32.dll", reader.GetString(reader.GetModuleReference(import.Module).Name));
                    Assert.AreEqual(name, reader.GetString(import.Name));
                    Assert.IsTrue(method.Attributes.HasFlag(MethodAttributes.PinvokeImpl), name);
                    Assert.AreEqual(names.Contains(name), import.Attributes.HasFlag(MethodImportAttributes.SetLastError), name);
                    if (!native) implementationFlags.Add(name, method.ImplAttributes);
                    else Assert.AreEqual(implementationFlags[name], method.ImplAttributes, name);
                }
                byte[] bytes = File.ReadAllBytes(output);
                if (!native) expected = bytes;
                else CollectionAssert.AreEqual(expected!, bytes, "The entire legacy/native image and existing native contracts must be identical.");
            }

            void SaveEvidence(string path, string mode)
            {
                string directory = Path.Combine(TestContext.ResultsDirectory!, mode);
                Directory.CreateDirectory(directory);
                string destination = Path.Combine(directory, Path.GetFileName(path));
                File.Copy(path, destination, overwrite: false);
                TestContext.AddResultFile(destination);
            }
        }
    }
}
