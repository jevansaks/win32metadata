# Intentional API deltas

This journal records source-backed semantic corrections separately from
annotation transfers. Entries do not claim hosted qualification until the
published head's ordinary CI and actual output have been accepted.

## GDI mapping-mode boundary aliases

The native `HDC_MAP_MODE` transfer exposes three original public `wingdi.h`
macros that the legacy enum path omitted:

| Public constant in `Windows.Win32.Graphics.Gdi` | Original SDK expression | Native and emitted type | Value |
| --- | --- | --- | ---: |
| `MM_MIN` | `MM_TEXT` | Int32 | 1 |
| `MM_MAX` | `MM_ANISOTROPIC` | Int32 | 8 |
| `MM_MAX_FIXEDSCALE` | `MM_TWIPS` | Int32 | 6 |

These are source-correct additions, not invented enum members or a reader
fix. The eight-member HDC_MAP_MODE enum retains its exact values, order,
Int32 storage and non-Flags/unscoped representation; GetMapMode and SetMapMode
retain their native signed-int signatures and gain the existing association.
The selected SDK definitions are unchanged. Compiler static assertions and
final emitted-field type/value/public-identity checks pass on x86/x64/ARM64.
Complete pinned patch replay and actual common GDI consumer readback pass.
The original legacy-pass/native-fail zero-new-alias repro and paired TRX
remain intact as evidence of the difference, not proof it is a defect.
Actual full ordinary-image confirmation remains pending.

## WinSNMP native signed-storage associations

The two WinSNMP group transfers and final use extension expose three
pre-existing enum-storage substitutions. Neither enum's own UInt32
representation, member set, order
or values changes.

| Existing group | Exact native use | Previous declaration storage | Native declaration storage and annotation |
| --- | --- | --- | --- |
| `SNMP_PDU_TYPE` | `SnmpCreatePdu::PDU_type` | UInt32 enum | `smiINT`: signed Int32 scalar with `AssociatedEnum("SNMP_PDU_TYPE")` |
| `SNMP_ERROR` | `SnmpGetPduData::error_status` | UInt32 enum pointer | `smiLPINT`: signed Int32 pointer with `AssociatedEnum("SNMP_ERROR")` |
| `SNMP_PDU_TYPE` | `SnmpGetPduData::PDU_type` | UInt32 enum pointer | `smiLPINT`: signed Int32 pointer with `AssociatedEnum("SNMP_PDU_TYPE")` |

The authoritative, directly shipped `WinSnmp.h` declares `smiINT` as
signed Windows `long` and `smiLPINT` as its pointer. Only the exact three
existing JSON uses are annotated; native `IN`/`OUT`, pointer depth and all
other declaration bytes are conserved. The unchanged actual `b475` image
supplies the previous enum representations and 25 member values. Complete
pinned SDK patch replay, raw-byte conservation and real x86/x64/ARM64
scraper readback pass. The final ordinary-image comparison remains pending;
these three source-proven corrections are not parity transfers or part of
the earlier signedness review cases. The final `PDU_type` pointer extension
is subsequent to published `3f45d266`; that checkpoint has only the first
two corrections.

## Native COM and ASF unsigned output-pointer associations

Two further exact native uses remove signed-enum pointer substitutions:

| Existing group | Exact native use | Previous declaration storage | Native declaration storage and annotation |
| --- | --- | --- | --- |
| `OLEMISC` | `IOleObject::GetMiscStatus::pdwStatus` | Int32 enum pointer | `DWORD *`: UInt32 pointer with `AssociatedEnum("OLEMISC")` |
| `ASF_STATUSFLAGS` | `IMFASFSplitter::GetNextSample::pdwStatusFlags` | Int32 enum pointer | `DWORD *`: UInt32 pointer with `AssociatedEnum("ASF_STATUSFLAGS")` |

Original `OleIdl.Idl` and `Wmcontainer.idl` supply the exact native
declarations. The latter explicitly documents the ASF_STATUSFLAGS
association. Both existing enum definitions retain their actual b475
Int32 representation, complete members and values; only the use-site
storage changes signedness, preserving width and pointer depth.
Exact original-IDL/SDK patch replay, whole-header native-byte conservation
and actual common Ole/all-three-architecture ASF scraper readback pass.
These are separate from the three WinSNMP corrections and the earlier
nine signedness review cases. Final ordinary-image confirmation remains
pending; no full-image parity is claimed.

## 2026-11-27: WSAGetLastError must retrieve the existing error

**Delta:** remove `SetLastError=true` from `WS2_32.dll!WSAGetLastError`.
The getter's incorrect RSP entry is retired without adding a replacement
marker in either `WinSock2.h` or `winsock.h`. This is one intentional semantic
correction, not one of this batch's 33 annotation transfers at 46 native sites.

**Reason:** [WSAGetLastError](https://learn.microsoft.com/windows/win32/api/winsock/nf-winsock-wsagetlasterror)
retrieves the calling thread's existing error. Modern .NET
[clears the native error before calls marked SetLastError=true](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.dllimportattribute.setlasterror),
erasing the value the getter must retrieve. On .NET 10.0.15/X64, seeded
errors 10022, 10035 and 10061 are returned and preserved by the false getter;
the true getter returns zero and clears the native and cached errors.
This corrects pre-existing metadata wrongness, not a new runtime regression.

**Conservation:** return type, parameters, calling convention, PreserveSig,
module, entrypoint and every other API contract are unchanged. The complete
unmasked API changes only by removing this getter's flag: SHA256
`F781562FA67BCBEDA63572343132C368260EF2A7D6A4255090055B7FEBC83821`
becomes `93793909FF04C8B475A979E66BB29CD7093DC53156D16C4FDD08754C2D544D29`.
The owner fixture preserves explicit original-legacy true, corrected-legacy
false and native false paths, compares complete corrected images, and
reconstructs every original/corrected byte with verified deterministic identity.

**Evidence:** `NetworkLastErrorHeaderTests` covers both complete native owners
on x86, x64 and ARM64. Private immutable runtime proof
`3F8B780EA0C09F32BC20A5AD4B12A56B66C696FFD201C5D1DFA64373B60976A7`
and independent technical approval
`1522FD9915119159300305FA0C5B62E9878209E8466E368C7EBF6B3F69FF2E8A`
bind the native/runtime cause, whole-image reconstruction, SDK replay and
protected contracts. [Observed problems](PROBLEMS.md) and
[checkpoint history](RECOVERY.md) retain superseded proposals and failures;
their saved-only status describes the frozen proposal, not a later publication.
