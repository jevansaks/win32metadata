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
    public class MemoryLastErrorHeaderTests
    {
        public TestContext TestContext { get; set; } = null!;

        [DataTestMethod]
        [DataRow("i686-pc-windows-msvc")]
        [DataRow("x86_64-pc-windows-msvc")]
        [DataRow("aarch64-pc-windows-msvc")]
        public void MemoryOwners_PreserveLastErrorAndNativeSignaturesWithoutSidecars(string target)
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string include = Path.Combine(LastErrorHeaderTests.SdkPackagePath(), "c", "include", "10.0.28000.0");
            string[] moved = { "VirtualAlloc", "VirtualProtect", "VirtualProtectEx", "VirtualFreeEx", "VirtualQuery", "HeapSetInformation" };
            string[] existing = { "VirtualAllocEx", "VirtualFree" };
            const string control = "HeapAlloc";
            string[] names = moved.Concat(existing).Append(control).ToArray();
            var compilerInclude = LastErrorHeaderTests.Run("pwsh", "-NoProfile", "-NonInteractive", "-Command",
                ". '" + Path.Combine(root, "scripts", "CommonUtils.ps1").Replace("'", "''") +
                "'; [IO.Path]::GetFullPath((Join-Path (Get-VcDirPath -Arch x64 -HostArch x64) '..\\..\\..\\include'))");
            Assert.AreEqual(0, compilerInclude.ExitCode, compilerInclude.Output);
            using var fixture = new LastErrorHeaderTests.Fixture();
            string settings = "--include-directory\n" +
                Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um") + "\n" +
                Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "shared") + "\n" +
                string.Join("\n", new[] { "um", "shared", "ucrt", "winrt" }.Select(folder => Path.Combine(include, folder))) +
                "\n" + compilerInclude.Output.Trim() +
                "\n--remap\nHANDLE__=void\n--traverse\n" + Path.Combine(fixture.DirectoryPath, "memory-native-record.h") +
                "\n" + Path.Combine(fixture.DirectoryPath, "memory-native-enum.h") +
                "\n--additional\n-DWINVER=0x0A00\n-D_WIN32_WINNT=0x0A00";
            string selector = string.Join("|", names.Select(Regex.Escape));
            string pattern = @"(?m)^(?:(?:_Win32_[^\r\n]+|WINBASEAPI|DECLSPEC_ALLOCATOR|_Ret_maybenull_|_[A-Za-z0-9_]+_\([^\r\n]*\)|" +
                @"_When_\([^\r\n]*\r?\n[ \t]+__drv_reportError\([^\r\n]*\)\))\r?\n(?:\r?\n)*)*" +
                @"(?:LPVOID|SIZE_T|BOOL)\r?\nWINAPI\r?\n(?<name>" + selector + @")\s*\([^;{}]*\);";
            byte[]? expected = null;
            foreach (bool native in new[] { false, true })
            {
                var headers = new Dictionary<string, string>();
                foreach (string file in new[] { "memoryapi.h", "heapapi.h", "winnt.h" })
                    headers[file] = File.ReadAllText(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", file));
                string[] declarations = new[] { "memoryapi.h", "heapapi.h" }.SelectMany(file =>
                    Regex.Matches(headers[file], pattern).Cast<Match>()).Select(match => match.Value).ToArray();
                Assert.AreEqual(names.Length, declarations.Length, "Select imported declarations, never App-only inline bodies.");
                foreach (string name in moved)
                {
                    string declaration = declarations.Single(value => Regex.IsMatch(value, @"(?m)^" + name + @"\("));
                    Assert.AreEqual(1, Regex.Matches(declaration, @"(?m)^_Win32_SetLastError_\r?$").Count, name);
                }
                if (!native)
                {
                    foreach (string file in new[] { "memoryapi.h", "heapapi.h" })
                        headers[file] = Regex.Replace(headers[file], pattern, match => moved.Contains(match.Groups["name"].Value)
                            ? Regex.Replace(match.Value, @"(?m)^_Win32_SetLastError_\r?\n", "") : match.Value);
                    declarations = declarations.Select(declaration =>
                        moved.Any(name => Regex.IsMatch(declaration, @"(?m)^" + name + @"\("))
                            ? Regex.Replace(declaration, @"(?m)^_Win32_SetLastError_\r?\n", "") : declaration).ToArray();
                }
                // Traverse the exact native dependencies without copying layouts or scraping all of winnt.h.
                string winnt = headers["winnt.h"];
                var blocks = Regex.Matches(winnt,
                    @"(?ms)^typedef (?:struct _MEMORY_BASIC_INFORMATION \{|enum _HEAP_INFORMATION_CLASS \{).*?^\} (?:MEMORY_BASIC_INFORMATION, \*PMEMORY_BASIC_INFORMATION|HEAP_INFORMATION_CLASS);");
                Assert.AreEqual(2, blocks.Count);
                foreach (Match block in blocks)
                {
                    string dependency = block.Value.Contains("*PMEMORY_BASIC_INFORMATION") ? "record" : "enum";
                    string replacement = "#include \"memory-native-" + dependency + ".h\"";
                    headers["memory-native-" + dependency + ".h"] = block.Value;
                    headers["winnt.h"] = headers["winnt.h"].Replace(block.Value, replacement);
                }
                string reconstructed = headers["winnt.h"];
                foreach (string dependency in new[] { "record", "enum" })
                    reconstructed = reconstructed.Replace("#include \"memory-native-" + dependency + ".h\"", headers["memory-native-" + dependency + ".h"]);
                Assert.AreEqual(winnt, reconstructed);
                string mode = nameof(MemoryLastErrorHeaderTests) + "-" + target + (native ? "-native" : "-legacy");
                var result = fixture.Scrape("#include <Windows.h>\n" + string.Join("\n", declarations),
                    target, sal: true, libraryPath: "kernel32.dll", headers: headers,
                    namespaceName: "Windows.Win32.System.Memory",
                    extraSettings: settings + (native ? "" : "\n--with-setlasterror\n" + string.Join("\n", moved)));
                foreach (string file in headers.Keys.Append("input.h").Append("settings.rsp"))
                    SaveEvidence(Path.Combine(fixture.DirectoryPath, file), mode);
                Assert.AreEqual(0, result.ExitCode, result.Output);
                SaveEvidence(fixture.GeneratedSource, mode);
                string output = fixture.Emit();
                SaveEvidence(output, mode);
                using var pe = new PEReader(File.OpenRead(output));
                var reader = pe.GetMetadataReader();
                var methods = reader.TypeDefinitions.Select(reader.GetTypeDefinition)
                    .Single(type => reader.GetString(type.Name) == "Apis").GetMethods()
                    .Select(reader.GetMethodDefinition).Where(method => !method.GetImport().Module.IsNil).ToArray();
                Assert.AreEqual(names.Length, methods.Length);
                foreach (string name in names)
                {
                    var method = methods.Single(method => reader.GetString(method.Name) == name);
                    var import = method.GetImport();
                    Assert.AreEqual("kernel32.dll", reader.GetString(reader.GetModuleReference(import.Module).Name));
                    Assert.AreEqual(name, reader.GetString(import.Name));
                    Assert.IsTrue(method.Attributes.HasFlag(MethodAttributes.PinvokeImpl), name);
                    Assert.AreEqual(name != control, import.Attributes.HasFlag(MethodImportAttributes.SetLastError), name);
                }
                byte[] bytes = File.ReadAllBytes(output);
                if (!native) expected = bytes;
                else CollectionAssert.AreEqual(expected!, bytes, "Preserve the complete image, including native enum, SAL, signature and implementation facts.");
            }
        }

        [TestMethod]
        public void MemoryPatches_ReplayWholeDirectlyConsumedSdkOwners()
        {
            string root = LastErrorHeaderTests.RepositoryRoot();
            string include = Path.Combine(LastErrorHeaderTests.SdkPackagePath(), "c", "include", "10.0.28000.0");
            using var fixture = new LastErrorHeaderTests.Fixture();
            string headers = Path.Combine(fixture.DirectoryPath, "headers");
            Directory.CreateDirectory(Path.Combine(headers, "um"));
            foreach (string owner in new[] { "memoryapi.h", "heapapi.h" })
                File.Copy(Path.Combine(include, "um", owner), Path.Combine(headers, "um", owner));
            var result = LastErrorHeaderTests.Run("pwsh", "-NoProfile", "-NonInteractive", "-Command",
                "& '" + Path.Combine(root, "scripts", "ApplySDKPatches.ps1").Replace("'", "''") +
                "' -Phase post-midl -HeaderRoot '" + headers.Replace("'", "''") +
                "' -SdkVersion 10.0.28000.2705 -MidlInputRoot '" + include.Replace("'", "''") +
                "' -SelectedPatches @('post-midl/memoryapi.h.patch','post-midl/heapapi.h.patch')");
            Assert.AreEqual(0, result.ExitCode, result.Output);
            foreach (string owner in new[] { "memoryapi.h", "heapapi.h" })
                CollectionAssert.AreEqual(File.ReadAllBytes(Path.Combine(root, "generation", "WinSDK", "RecompiledIdlHeaders", "um", owner)),
                    File.ReadAllBytes(Path.Combine(headers, "um", owner)), owner);
        }

        private void SaveEvidence(string path, string mode)
        {
            string directory = Path.Combine(TestContext.ResultsDirectory!, mode);
            Directory.CreateDirectory(directory);
            string destination = Path.Combine(directory, Path.GetFileName(path));
            File.Copy(path, destination, overwrite: false);
            TestContext.AddResultFile(destination);
        }
    }
}
