# Working-first recovery and sidecar reduction

## Current overall checkpoint and eight-producer WFP continuation

The actual-qualified source control is
`76db709fb5dc6e6d03a5f7e920b1d797f7f6d0f1` (ordinary run `48229887949`).
The source-inventory starting point is `60188deb6ed2c22b14a5df028897b3a941a5d2aa`;
the independently retained OLD WinMD comparison is
`4390a35a04c7712b58321ad40f8285801a831ee3`. These are distinct baselines,
even where their source counts coincide. Older sections below describe their
own checkpoints; they do not supersede this current inventory.

| Non-header input | Original source inputs | Previous actual 9709 | Current actual-qualified 76db | Next private twelve | Next private fifteen |
| --- | ---: | ---: | ---: | ---: | ---: |
| LastError rows | 3,362 | 6 | 6 | 6 | 6 |
| Availability rows | 17,070 | 519 | 519 | 519 | 519 |
| Manual-library rows | 385 | 175 | 175 | 175 | 175 |
| Emitter member remaps | 2,295 | 1,219 | 1,219 | 1,219 | 1,219 |
| Enum JSON records | 1,070 | 269 | 269 | 267 | 267 |
| Named enum producers / use extensions | 1,000 / 70 | 252 / 17 | 244 / 25 | 232 / 35 | 229 / 38 |
| Explicit enum descriptors / use records | 5,133 / 2,324 | 1,859 / 713 | 1,796 / 713 | 1,397 / 713 | 1,360 / 713 |
| Enum auto-population rules | 309 | 68 | 68 | 68 | 67 |
| autoTypes records | 444 | 436 | 436 | 436 | 436 |
| Callback alias pairs | 27 | 4 | 4 | 4 | 4 |
| Namespace assignments | 2,462 | 2,259 | 2,259 | 2,259 | 2,259 |

These are net input counts, not uniformly new migrated facts: native
redundancies and ineffective-input retirement remain separately credited.
The actual member-remap ledger stays **1,531 native transfers /80 native
redundancies /four manual redundancies /1,538 ineffective retirements**,
with **1,219 remaps /1,243 total emitter rows /22 ComOutPtr occurrences**.
The proposed enum-producer transfer does not alter that ledger.

The complete unmasked actual OLD-to-9709 ledger retains **4,324 ordered
records /4,284 unique strings**, classified into 17 categories with zero
mechanically unclassified records. Classification is not compatibility
approval. Of 1,607 enum-to-native-storage records, 1,593 retain width and
signedness and 14 retain width with different signedness; no width or pointer
depth changes were found. The 33 LastError additions are separately verified
without changing module, entrypoint, calling convention or other import
options. The actual complete API remains SHA256 `F30682C9...`, the hosted
patch `3492A56E...`, and all 899,133 actual metadata rows remain accounted.
Whole-project comparison receipt SHA256:
`F13DE1729D15AD914C88420E2AC25FACFC374871BC64D62FD002D81D6D18DDF6`.

The now-qualified eight-producer cohort moved **eight producers /57 genuine members**
through authoritative `iketypes.idl`, `ipsectypes.idl` and `fwpmtypes.idl`
and their real generated headers: `IKEEXT_CERT_FLAGS`, `IKEEXT_CERT_AUTH`,
`IKEEXT_POLICY_FLAG`, `IPSEC_SA_BUNDLE_FLAGS`, `IPSEC_POLICY_FLAG`,
`IPSEC_DOSP_FLAGS`, `FWPM_SUBSCRIPTION_FLAGS` and `FWPM_FILTER_FLAGS`.
Subscription remains non-Flags, filter NONE remains zero, and every producer
uses the native unsigned-long storage. All **19 nominal field uses remain
sidecars**; there is no use, whole-record or member-remap retirement credit.
Six nonexistent legacy descriptors are separately ineffective; correctly
spelled native constants and newer unselected flags remain ordinary constants.

Complete selected-SDK patch replay and production-switch MIDL generation
match all three retained baselines and additive-only candidates. Complete WFP
ingestion explicitly admits the two new pre-MIDL patch assets alongside the
existing IKE patch; three owning-patch regression cases verify that recipe
and reproduce every authored IDL byte from the selected SDK. Complete WFP
scrapes/constants on x86/x64/ARM64 preserve all ordinary constants, all prior
native producers and all 19 use remaps. The only main-source differences are
27 line-derived anonymous locators per architecture (81 total); owner-path
relocations are 241 per target. Full bounded emitted APIs are equal without
masks, and all 6,209 bounded metadata rows are verified. Physical encoding is
not identical: referenced Blob encoding shrinks 14 bytes and alignment grows
two, giving metadata-end delta -12 with complete outer-PE accounting. This
does not predict the eventual actual full image. MSVC C/C++ modern/downlevel
checks preserve all non-timestamp bytes in 36 objects across 12 groups.

The three new architecture-specific producer regressions and the three prior
Kerberos regressions pass. The new cases cover all 98 real macro-family
constants, seven Flags producers and the non-Flags subscription producer;
the complete production proof, not fabricated fixture structs, covers the
19 nominal uses. Initial private replay-envelope/fixture-context/retention
mistakes and the refused old zero-encoding-delta assumption are retained,
not classified as reader gaps. The unchanged derived-Blob verifier passes
self/reverse and five semantic/PE mutation-refusal controls.

**The eight-producer source is actual-qualified at
`76db709fb5dc6e6d03a5f7e920b1d797f7f6d0f1` under checkpoint `10DCEA1F`;
its sole automatic ordinary run is `48229887949`, attempt 1.** All ten jobs
and eight original reports pass, preserving every prior identity and
multiplicity across 2,756 distinct executions. The original observer records
native exit 0 directly. Credit is exactly eight producers/57 genuine members;
six ineffective descriptors are separate, all 19 nominal uses remain, and
the entire member-remap ledger is unchanged.

The full API remains `F30682C9`, the hosted patch remains `3492A56E`, every
553,715 ordered OLD-comparison byte and all 899,133 decoded metadata rows
remain exact. Actual full-image accounting independently derives referenced
Blob -18, legal alignment 1 to 3, and metadata-end -16: not the bounded -12
observation. Image size stays 24,205,824 bytes, but 8,066,307 positional bytes
differ; no binary identity is claimed.

No production reader/helper, namespace policy, CI policy or
performance policy changes are included. Native/consumer/semantic holds in
[PROBLEMS.md](PROBLEMS.md) remain explicit; supported authoring is not exhausted.

### Next clean twelve-producer proposal, not actual qualification

The separate private continuation moves `FWP_ACTION_TYPE` and eleven UI
Automation ID producers through authoritative `fwptypes.idl` and
`UIAutomationClient.idl` and their real generated headers. All **399 genuine
members** are source-backed: eight composed action macros retain UInt32 and
three ordinary action-flag macros; 391 UIA `const long` objects retain Win32
LLP64 Int32 storage. No new namespace, width, signedness or Flags policy is
introduced.

The UIA groups are `UIA_PATTERN_ID`, `UIA_EVENT_ID`, `UIA_PROPERTY_ID`,
`UIA_TEXTATTRIBUTE_ID`, `UIA_CONTROLTYPE_ID`, `UIA_ANNOTATIONTYPE`,
`UIA_STYLE_ID`, `UIA_LANDMARKTYPE_ID`, `UIA_HEADINGLEVEL_ID`,
`UIA_CHANGE_ID` and `UIA_METADATA_ID`. All **57 existing nominal UIA uses**
remain exact use-only sidecars. No member-remap or use migration is credited.
The no-use action and `UIA_CHANGE_ID` records disappear; ten UIA records
become use-only extensions. All 713 prior use records and the entire
member-remap ledger remain unchanged. No JSON corpus or RSP fallback is
restored for this clean cohort.

Separate complete WFP and WinAuto three-architecture scrapes/constants and
unmasked bounded emitted APIs pass. The unchanged derived-Blob/PE verifier
accounts all 6,224 action and 9,747 UIA metadata rows, with self/reverse and
five mutation-refusal controls. Bounded action encoding has zero referenced
Blob/metadata-end delta; UIA referenced encoding shrinks 135 bytes and
trailing alignment changes 1 to 0, giving metadata-end delta -136. These
are bounded observations, not predictions of actual full-image encoding
or binary identity.

Both real SDK patch owners replay, and full production-switch MIDL output
matches each original and candidate header byte. UIA carriers stay outside
the completed IDL library; existing native declarations and availability
annotations are conserved. Each producer-family trial passes 36 native
C/C++ COFF objects across 12 architecture/language/version groups. UIA also
checks all 391 actual C11 constant symbols in each of 18 objects (7,038
values), since genuine C `const long` objects are not C11 integer constant
expressions. Retained fixture/path/casing preparation refusals are not
reclassified as reader defects. Focused source-backed producer and SDK
replay regressions accompany this proposal. All eight final identities pass.
The original 17-execution history retains six missing-private-runtime and
three incorrect-private-baseline failures, not production reader defects.
The later distinct ordinary ARM64 pass makes 18 MSTest executions/nine
failures/194 actual registered references; neither passing ARM64 execution
registered files. Those original reports retain five of the six passing
producer image pairs, plus the failed-run references, not six complete pairs.
One separate DIRECT execution of the unchanged compiled ARM64 UIA fixture
passed and synchronously captured all 25 actual registrations and copies.
Independent D447692B review closes the sixth raw/API pair alongside both
complete production pairs. DIRECT custody neither repairs a TRX nor adds
25 to 194. The logger/lifecycle cause remains unproven. These receipts stay
separate from future ordinary full-image qualification.

### Additive three-producer WinUser successor, preparation only

The next private successor adds `SHOW_WINDOW_CMD`, `MENU_ITEM_FLAGS` and
`MENU_ITEM_STATE` above the frozen twelve-producer proposal. It moves 51
genuine native members: 37 explicit descriptors and the 14 additional MF
members previously discovered by one auto-population rule. All 26 nominal
uses remain byte-preserved sidecars, and all 713 prior uses and the entire
member-remap ledger remain unchanged. The combined private census is 267
enum records, 229 named producers, 38 use extensions, 1,360 explicit
descriptors and 67 auto-population rules. Actual qualification remains 76db;
neither this successor nor the twelve-producer source receives actual credit.

The real selected SDK's directly consumed WinUser header is authoritative;
its complete post-MIDL patch replay matches every candidate header byte.
Existing NOSHOWWINDOW, NOMENUS and WINVER guards remain. SHOW retains Int32;
both menu groups retain UInt32 and Flags. Complete MenuRc production
scrapes/constants/emission on x86/x64/ARM64 preserve the entire unmasked
bounded API and all 14,101 decoded metadata rows. Independently derived
referenced-Blob/alignment/metadata-end deltas are zero, but 9,321 positional
image bytes differ: this is not binary identity or full-image qualification.
All 36 selected-owner native C/C++ objects across twelve groups match
outside COFF timestamps. Complete generated-source accounting admits only
the three producers, 51 native backing constants and eight line-derived
locators per architecture; copied owner paths have an exact raw inverse.
Legacy `.enums` informational diagnostic filenames intentionally differ.

Four final focused cases pass and retain all 75 registered files, including
25 from each architecture, plus the complete real SDK replay. The first
three private baseline failures remain preserved: their reconstruction
omitted six existing MENU_ITEM_FLAGS-qualified MFS aliases. Correcting only
those genuine legacy qualifications resolves the fixture; no production
reader change, API mask, JSON corpus restoration or RSP fallback was used.
The first SDK pass is retained separately, giving eight local executions
with three failures across the complete WinUser history.

The twelve-producer custody history is separately preserved: 18 MSTest
executions, nine failures and 194 actual registered references. Its two
passing ARM64 executions registered no files. One separately released DIRECT
invocation of the unchanged compiled ARM64 fixture passed and synchronously
retained all 25 actual registrations and copies. This does not repair either
original TRX, invent an original execution identity or turn 194 into 219.
All six passing fixture pairs now pass independent review under D447692B,
alongside both complete production pairs. Full-image qualification of the
private fifteen/450 source and its publication remain separately held.

Native PR-body repair is complete under C8CBD3CD: every approved 65,523
byte of body 5C087EDB is restored, with an empty unmasked approved-to-actual
diff. The sole native result returned guard dd0d6f7fbda5. Original D6CD/774e,
the four historical transcription edits and the first offline audit refusal
remain evidence, not current body state. No additional write is authorized;
a future preflight must freshly read the entire live PR and concurrency guard.

The combined offline identity contract preserves all 2,756 actual baseline
executions and their exact multiplicities. Three SDK cases belong only to
report 0; nine producer cases belong to each of reports 1 and 4. The resulting
prospective counts are 181/1191/17/63/1191/17/63/54 = 2,777, not actual new
executions. Utility display multiplicity three remains exact, and
NoSuggestedRemappings remains exactly once in report 7. The twelve-only
2,770 builder was frozen before execution. No observer has been derived or
started for this combined preparation, and no CI admission is released.

Supported authoring is not exhausted. Versioned queue flags, dependent PEEK
flags, native pseudo-handles, missing MWMO_NONE, guarded window/class indices
and MESSAGEBOX_RESULT owner closure remain distinct bounded-source questions.
ADDRESS_FAMILY alias exposure and consumer/native semantic holds remain
unresolved choices, not authorization for new reader or policy behavior.

`ADDRESS_FAMILY` is explicitly **not included**. Its native USHORT producer,
three genuine AF members, SDK replay and native objects pass, but complete
unmasked metadata exposes three previously omitted PF aliases. The
[retained boundary](PROBLEMS.md#address-family-native-alias-discovery-boundary)
and a separate three-name omission experiment do not authorize a new API
or exclusion policy. This does not block the twelve clean producers.

## Five honest native SAL transfers after qualified 343f

The next scoped subset retires five complete member-remap rows using existing
stock SAL, with no reader, vocabulary, projection-policy or helper changes.
Ordinary CI and actual image/API/raw qualification are still pending;
`343fb5aae41a36e3cf3d04aeec0161249e3c50a9` remains the actual-qualified control.

The directly consumed owners now express the already-published contract:
`CfReleaseTransferKey::TransferKey` is `_In_`, not the getter's `_Out_`;
`DhcpEnumSubnets::EnumInfo` is required `_Out_` receiving storage while
`ResumeHandle` remains In/Out; and `WTSVirtualChannelOpen::hServer` is the
documented `_Reserved_` NULL sentinel, preserving Optional/Reserved without
inventing an In flag. This WTS selector is separate from the held WTS15
native-direction corrections. Their existing complete post-MIDL patches
replay from the genuine selected SDK.

`SysAllocStringByteLen::psz` uses `_In_reads_opt_(len)`, not a false z-string
precondition: NULL, embedded NULs and nonterminated binary storage are valid.
Its element is one-byte CHAR, so the existing count index 1 is preserved
without changing to MemorySize or adding NotNullTerminated. Native consumers
cover NULL and a nonterminated three-byte buffer containing an embedded NUL.

Authoritative queued `wmsdkidl.idl` corrects
`ParseLicenseRequestMsg`'s `size_is(pbLicenseRequestMsg)` self-reference to
`size_is(cbLicenseRequestMsg)`, the adjacent UInt32 byte count. Genuine
pre-MIDL patching, complete import/include conversion and production MIDL
switches reproduce the retained owned baseline exactly. Only the two
selected C++/C-vtable SAL sites change in the complete candidate; the
complete `dshowasf` reverse candidate and its fresh baseline both equal the
unchanged retained header. These two physical sites are one logical fact.

The sixth attempted selector,
`INetCfgComponentUpperEdge::AddInterfacesToAdapter::pAdapter`, remains a
replay hold, not an unsupported SAL-reader claim. Its honest `_In_` candidate
changes only the two selected sites relative to its own fresh MIDL baseline,
but that OWN unchanged baseline differs from retained `netcfgn.h` at
50 RPC This lines and zero other unique/optional sites. The entire unmasked
baseline/candidate/drift is retained privately. Neither those unrelated
changes nor a hand-grafted generated-header edit is published: original
`netcfgn.idl`, `netcfgn.h`, project selection and the complete sidecar row
remain byte-unchanged. This is separate from the Netcfgx Optional boundary.

All 62 related parameter/owning-patch regressions pass, including nine new
three-target identities, complete legacy/header-only/matching WinMD byte
comparisons, all eight matching sidecar subsets for the three direct facts,
and individual missing-old-row controls. The genuine whole Windows Media
owning-patch/MIDL replay regression also passes. MSVC C/C++ x86/x64/ARM64
passes 18 complete consumers with all COFF bytes except timestamps identical,
using the unchanged production `inc/sal.h`.

All four configured production scrape modes are captured for Cloudapi, Dhcp,
ComOle, TermServ, WmFormat and Media.DShow. Twelve complete source pairs
represent six distinct current producers and six selected physical bindings:
four direct APIs plus the WM wrapper/delegate. Every nonselected source byte,
repeated-source hash and complete build/producer warning sequence is exact;
Media.DShow is entirely unchanged. Proofs use the exact proposed overlay
with unchanged retained reverse/held headers, not fresh substituted controls.
Source-conservation SHA256:
`DD8C392A0D2F5385B636B251986C7BB77637AFB1394B3F7F417CF3DBE3B295D3`.
Final five-only production patch replay SHA256:
`8480F04FEE14530066FB4328F5AA903EFF827726CF021905B4D637D4C21C3C75`.

Pending actual qualification, scoped ledgers are **1,529 native transfers /
80 native redundancies /four manual redundancies /1,538 ineffective-input
retirements**, with **1,221 member remaps /1,245 emitter rows /22 ComOutPtr
occurrences**. This batch is five transfers, not redundancy cleanup.
The corrected bounded SAL census would leave 92 rows/91 selectors: six
replay-boundary rows, 36 correction rows/35 selectors, 21 policy rows and
29 missing-proof rows including 17 fields. All six ordinary hypotheses in
this particular selection have been attempted; that is not global exhaustion.
Audio/OLEDB, descriptor/TranslateColor/size-field corrections, WTS/ActiveObject/
MSI readbacks and all earlier compatibility/policy holds remain explicit.

## Actual 343f qualification closed

Exact `343fb5aae41a36e3cf3d04aeec0161249e3c50a9` is now the
actual-qualified control. Its sole ordinary run `47448061160`, attempt 1/
pull_request, succeeds in all ten jobs in 67m14s. All eight authenticated
actual TRX preserve every original identity and execution multiplicity:
**175/1143/17/63/1143/17/63/54**. Precisely twelve intended identities
are added in each emitter suite; the original utility display multiplicity
three survives, and actual `NoSuggestedRemappings` passes. TRX receipt:
`5C87F3F6AE87C4EE79C015F6B2065BB461E93656668AB192BA553F231A2E12C6`.

Independent final15905200208/build15904722169 images agree:
24,205,824 bytes, SHA256
`0BF77786678C6856A62348C9CDCF096EE1459D0FECB22A18929C7234FF5F7367`.
The whole 36,311,697-byte API and entire 551,548-byte OLD cumulative
comparison equal qualified d948, including all 4,301 records/4,261 unique
records, multiplicities and classifications. The full incremental API patch
is empty; direct comparison exits zero. Fresh d948-to-343f raw proof finds
exactly 23 identity bytes (timestamp 4/build 1/revision 2/MVID 16); every
other image byte and stream/table/heap layout is identical. This does not
relabel the distinct earlier WHV TypeRef/layout discrepancy.
Accounting/raw receipt SHA256s:
`78CDB7A46A7A19030D6D1EAA17999FDD22F66A0481A4E8F6C57FF34383C28B2A`,
`D6BFAFC67198E084220574A3F61C37AB71FABCB894BEC76894C6982338A2B507`.

Both gates close at **1,524 native transfers /80 native redundancies /
four manual redundancies /1,538 ineffective-input retirements**, with
**1,226 member remaps /1,250 emitter rows /22 ComOutPtr occurrences**.
The batch is four transfers plus two redundancies, not six new facts.
This closure supersedes the pending statements in the publication record
below. The remaining six honest source-owner hypotheses are still
unqualified; no further credit follows from their selection. Audio/OLEDB,
native-contract corrections and all earlier policy holds remain explicit.

## Direct native SAL and debug enumeration after qualified d948

The next locally qualified subset retires **six complete member-remap rows**:
four source-authored transfers and two separately counted native redundancies.
Its ordinary/actual-image gate is still pending; actual-qualified `d9483708`
remains the control.

`LoadIconMetric::hinst` and `LoadIconWithScaleDown::hinst` gain honest stock
`_In_opt_` in the directly consumed `CommCtrl.h`. Both APIs expressly allow
NULL for system icons or icon files. `OleLoadPictureEx::lplpvObj` gains `_Out_`
in directly consumed `OleCtl.h`: the caller supplies receiving storage; a
returned NULL interface value does not make that storage address optional.
No new ComOutPtr fact is inferred. Existing post-MIDL patches reproduce both
complete headers from the genuine selected SDK.

`IEnumDebugPropertyInfo::Next::pi` gains
`_Out_writes_to_(celt,*pcEltsfetched)` in authoritative queued `DbgProp.idl`.
Native local/call-as declarations, direction, storage and parameter order stay
intact. The selected pre-MIDL patch replays completely. The owned fresh MIDL
baseline equals the retained d948 header byte-for-byte; the candidate differs
only at three SAL sites: C++ method, C-vtable slot and local proxy.
Both complete reverse candidates (`activdbg`, `activdbg100`) equal their own
fresh controls. Their unrelated baseline drift remains unincorporated:
204 changed lines in activdbg (202 RPC This and two optional callback sites),
and 46 in activdbg100 (44 RPC This and two old retval spellings).
Neither reverse header is replaced. All production proofs use this exact
published overlay, not freshly regenerated reverse controls.

`IWbemClassObject::Get::{pType,plFlavor}` already have genuine
`__RPC__inout_opt`, supplying their existing Optional/In/Out flags. Retiring
these two rows is native redundancy cleanup, not new source-authoring credit.
Three-target regressions use genuine declarations and RPC SAL dependencies.
They compare complete metadata bytes with both/either/neither Wbem row, and
legacy-only/header-only/matching rows for the four authored transfers.
Missing-native controls distinguish transfers from existing redundancy.
The debug capacity remains index 0, not a new initialized-extent field.
All **69 related parameter/experiment/owning-patch cases** pass after
retirement, including the twelve new three-target cases.

Native MSVC C/C++ x86/x64/ARM64 checks pass 18 compilations with every COFF
byte except the timestamp identical. Typed signatures cover both icon
functions, the complete eight-argument picture loader, debug Next/vtable slot
3 and Wbem Get/slot 4. This uses the existing production `inc/sal.h`.
A separate unchanged-control compile with stock SDK SAL fails on the two
pre-existing `_Out_retval_` sites in retained activdbg100; that failure is
preserved, not reported as a successful stock-SAL profile or fixed by a shim.
The production SAL definition already existed and is unchanged.

Fresh Controls, ComOle, Debug, Debug.ActiveScript and Wmi scans cover all four
configured modes. Eighteen complete source pairs represent nine distinct
producers. Only selected SAL changes at 16 distinct bindings: six icon
functions, one picture loader and nine debug wrapper/delegate/local-proxy
sites. Every other source byte, repeated-source hash, and complete build and
producer warning sequence is conserved. Wmi and ActiveScript are byte-exact.
The empty-import debug local proxies remain nonpublished output, not three
extra facts. Source-conservation receipt SHA256:
`FA971928187B1C61A874140422B64937CDB71F1550D57551189B37BA9DC7CC15`.

Pending actual qualification, scoped candidate ledgers are **1,524 native
transfers**, **80 native redundancies**, four manual-input redundancies and
1,538 ineffective-input retirements. Retained emitter input is
**1,250 = 13 additions + zero Flags + 1,226 member remaps + 11 imports**;
ComOutPtr occurrences remain 22. Physical SAL or inherited sites do not add
logical retirement credit. The scoped ledger/native-byte receipt SHA256 is
`6F9F1812CCCCDDAB70F2C12AE81DD335B22554418FCF4D6998E218BA3349C92E`.
Its lossless byte inverse preserves the genuine non-UTF8 DbgProp IDL comments;
Git's LF/worktree CRLF policy is kept distinct from annotation changes.

### Audio replay hold and corrected residual SAL census

The two `IAudioProcessingObjectConfiguration::LockForProcess` array counts
were genuinely attempted using existing `_In_reads_` in their IDL owner.
The candidate changes only four intended generated sites, and the complete
extension candidate equals its own fresh baseline. However, the unchanged
owned Audio baseline already drifts from retained output: 33 changed lines
(29 RPC This and four pOppositeFormat optionality sites). The extension has
32 removed/34 added lines (30 RPC This and two scalar annotation/comment
splits). Both authored IDL edits, their experimental patch and selection were
removed; both complete sidecars and all original Audio bytes are retained.
The captured inputs, outputs and unmasked drift remain under session
`owner-continuation/stock-sal-eight-d948`. This is a preparation/replay
boundary, not evidence that the existing count vocabulary or reader fails.
Reconcile that genuine baseline separately before retrying; do not graft
selected annotations onto a generated header or accept the unrelated drift.

The immutable 103-row/102-selector SAL census and its separate five-contract
correction supplement remain preserved. Picture and TranslateColor require
review-only Optional additions rather than false nonnull SAL for parity.
Font nullability is contradictory in the official documentation. The two
caller-initialized-size records do not justify whole-struct `_Inout_`.
After this locally qualified subset, the scoped census residue is 97 rows/
96 selectors: six unattempted ordinary hypotheses, five replay-boundary
rows (including these two Audio rows), 36 predicted flag-correction rows/
35 selectors, 21 policy holds and 29 missing-proof rows including 17 fields.
These are classifications, not a guaranteed movable count or exhaustion
claim. WTS/ActiveObject/MSI/OLEDB, const/layout and compatibility holds remain.

### Actual d948 qualification closed

Ordinary run `47433382997`, attempt 1, exact d948, succeeded in all ten jobs.
All eight authenticated TRX cohorts preserve original class/method/display
identity multisets and execution multiplicities, with counts
**175/1131/17/63/1131/17/63/54**. Precisely six new emitter identities occur
in each emitter cohort; actual `NoSuggestedRemappings` passes.
TRX aggregate SHA256:
`6780BAEEE7B4CB5976485179BD44A36B58A8DA76724C3351E1CFDF7B6708C1AB`.

Independent actual final/build images equal
`07AF43BDE1723D04B27037E7671FA9C5618AA66E4E2753D640E6E5E40390DA5A`.
The complete 36,311,697-byte API and entire OLD cumulative comparison remain
byte-exact to qualified 810932, including all 4,301 records/4,261 unique
records, multiplicities and classifications. The full incremental API patch
is empty. Fresh raw comparison finds exactly 23 identity bytes (timestamp
4/build 1/revision 2/MVID 16); every other byte and stream/table layout is
unchanged. This closes the earlier section's pending gate: d948 is qualified
at **1,520 native transfers/78 native redundancies/1,232 member remaps**,
not three new facts for its one-transfer/two-redundancy batch. Prior distinct
WHV TypeRef/layout findings are not relabeled by this pair-specific proof.

## Optional candidate-page output and existing HTTP reserved metadata after 810932

This locally qualified three-row candidate separates **one native-input-row
transfer** from **two native redundancies**. Ordinary/actual-image qualification
is pending; qualified `810932` below remains the control.

`ITfCandidateListUIElement::GetPageIndex::pIndex` moves its existing Optional
fact to stock `_Out_writes_to_opt_(uSize,*puPageCnt)` in authoritative queued
`msctf.idl`. Native out/size/length attributes, UInt32 pointer storage, parameter
order and both count expressions remain unchanged. The final count remains
capacity index 1, not a new initialized-extent field. The pinned pre-MIDL patch
replays through the production applier. Actual `/sal /sal_local` regeneration
has an exact unchanged-810932 owner baseline and exactly three selected header
sites: the base C++ method and base/inherited C-vtable slots. Every other
generated byte and EOL is unchanged. The other three outputs in this owner's
reverse closure (`ctffunc`, `ctfspui`, `ctfutb`) equal both their fresh baseline
and retained headers; no dependent header needs incorporation.

`HttpSendResponseEntityBody::{Reserved1,Reserved2}` already have native
`_Reserved_`, supplying Optional and Reserved without In/Out. Removing their
Optional sidecars is redundancy cleanup, not new header authoring or transfer
credit. Reserved1 stays a void pointer; Reserved2 stays a UInt32 scalar.
Three-target genuine-declaration comparisons preserve complete WinMD bytes
with both, either or neither sidecar. The TSF cases preserve complete
legacy-only/header-only/matching-legacy WinMD bytes and read actual direction,
Optional, count payload and the entire native signature. All six new cases
and **55 related parameter/experiment cases** pass after retirement.

Native MSVC C/C++ x86/x64/ARM64 probes pass 18 compilations with every COFF byte
except timestamp unchanged. Typed calls include both TSF interface generations,
C-vtable slot 12 and HTTP's complete ten-parameter signature. Four production
scan modes cover Tsf and HttpServer. Crossarch and x86 regenerate the same
common files; x64/ARM64 reuse those common producers rather than producing
additional sources. Four complete before/after captured pairs represent two
distinct files. HTTP is byte-exact. Only pIndex SAL changes on four distinct
base/inherited wrapper/delegate bindings; every other TSF byte is exact.
Repeated common hashes and all warning sets match, including the existing
partial-scan WinSock remap warnings. Source-conservation receipt SHA256:
`FF29858D48A78F59D6A7C26647CEED652D080E063C98BA79F1F835C5DF62E683`.
The historical Tsf/HttpServer supplement is not relabeled fresh evidence.

Only the three complete RSP rows are removed; every other RSP byte is
conserved. Scoped continuation ledgers become **1,520 native-input-row
transfers**, **78 native redundancies**, four manual-input redundancies and
1,538 ineffective-input retirements. Retained emitter input becomes
**1,256 = 13 additions + zero Flags + 1,232 member remaps + 11 imports**;
ComOutPtr occurrences remain 22. These continuation units are not the raw
disposition totals of the broader historical migration CSV.

### Two attempted ordinary selectors retained at a preparation boundary

`IScopedOperations::{Copy,Move}::pAuthenticate` were also actually attempted,
not silently omitted from the original five-row selection. Changing only their
two local64 `_In_` annotations to `_In_opt_` in included `scpops.idl` produces
exactly six selected OLE DB method/vtable/local-proxy changes. The seven
pre-existing optional authentication sites remain intact. Missing-native
fixtures genuinely fail complete metadata-byte equality on all three targets.
The existing SAL vocabulary can express both facts.

However, unchanged current-source OLE DB replay already differs from retained
810932, including RPC `This` direction and explicit-unique optional SAL on
unrelated methods. `cmdtree` and `oledbdep` also have unchanged replay drift.
The combined exploratory reverse closure actually generates all eight owner
outputs; every candidate dependent equals its own fresh baseline. This
distinguishes existing preparation drift from the six desired owner sites.
The gate rejects wholesale incorporation of that drift. Neither scpops edits,
its experimental patch/selection, nor the failing transfer fixture is
published; both sidecars remain with **zero credit**. Complete native inputs,
before/after MIDL outputs, full drift patches and negative fixtures are retained
under session `owner-continuation\stock-sal-five-8109`.

The bounded next step for these two selectors is to reconcile and separately
review the genuine existing OLE DB replay changes before retrying their SAL
transfer, not to patch the generated owner directly, mask output differences
or expand the reader. WTS/Reserved direction corrections, layout/const/field
transport findings, the four noreturn holds and other previously documented
policy/projection boundaries stay distinct. This batch is not evidence that
ordinary non-COM authoring is exhausted.

## Optional clear rectangles and separate metadata cleanup after qualified b14

This coherent six-row candidate contains three different accounting units:

| Retired input | Classification and authoritative evidence |
| --- | --- |
| `ID3D12GraphicsCommandList::ClearDepthStencilView::pRects` | One existing Optional fact moves to stock `_In_reads_opt_(NumRects)` in genuine queued `d3d12.idl`; existing In, const, native storage and count index 4 remain |
| `ID3D12GraphicsCommandList::ClearRenderTargetView::pRects` | One existing Optional fact moves to the same stock carrier; existing In, const, native storage and count index 2 remain |
| `MINIDUMP_LOCATION_DESCRIPTOR64`, `MINIDUMP_THREAD_INFO` | Two exact native Pack4 redundancies, not newly authored header facts |
| `EngDebugBreak`, `DbgRaiseAssertionFailure` | Two ineffective noreturn rows, not newly transported native facts |

Both clear methods document NULL rectangles as clearing the entire view. Their
existing native input/count SAL already supplies In; this is not WTS's proposed
new-direction correction. The actual supplier is the selected Direct3D 1.619.3
overlay, not a substituted SDK header. Only two annotations change in its
authoritative pre-MIDL owner. The complete pinned patch replays through existing
production selection; both source inverses preserve every other qualified-b14
IDL/header byte and EOL. The generated header has **24 physical sites**: two
C++ declarations and twenty-two base/inherited C-vtable slots. These remain
**two logical native-input-row transfers**, not twenty-four facts.

The current reverse MIDL closure contains nine queued outputs and uses **37
catalogued converted IDLs plus four explicitly raw uncatalogued dependencies**,
as production does. Actual `/sal /sal_local` regeneration uses identical
baseline/candidate paths and switches. The fresh unchanged b14 owner equals
its retained complete header; the candidate differs only at those 24 sites.
Three dependent headers also equal their retained controls. Five retain the
previously recorded, unincorporated replay drift: `d3d12compatibility`,
`d3d12compiler`, `d3d12sdklayers`, `windows.ai.machinelearning.native` and
`Windows.Graphics.Holographic.Interop`. For all eight dependent outputs,
the complete candidate equals its own freshly regenerated b14 baseline.
No dependent header or pre-existing drift is incorporated.

The missing-optional native regression fails on all three targets. All **49
related parameter/experiment cases** then pass, including seven new cases.
The final post-retirement run passes **50 cases**, adding the existing strict
graphics SDK patch/conversion/MIDL whole-header replay guard.
The three D3D12 cases compare complete legacy-only, header-only and
matching-legacy WinMD bytes and read actual In/Optional, Const, count indexes
4/2, parameter ordering and native signatures. The regression uses qualified
b14 declaration bytes, preserving its existing MIDL annotation comments rather
than confusing those comments with the unmodified package's older spelling.

Actual owner-header MSVC C/C++ x86/x64/ARM64 probes pass **18 compilations**,
preserving every COFF byte except the timestamp. Typed calls/member pointers
cover all eleven command-list generations and C-vtable slots 47/48.
Four configured scan modes cover Direct3D12, Direct3D11on12, Mf, WinRT.ML and
WinRT.Holographic. Fourteen complete before/after source pairs represent
seven distinct files. Only pRects SAL changes on **44 distinct base/inherited
method/delegate bindings**; all other source bytes, input SAL, returns and
storage are exact, and all warning sets match. Crossarch and x86 both produce
the same common files, so the 88 captured changed bindings are not 88 distinct
bindings. The collector verifies those repeated whole-file hashes; no scan was
repeated to correct its initial cardinality assumption.

Neither cleanup pair changes a native owner. The two MINIDUMP records already
have the exact native pack region and explicit Pack4 in all three retained
consumers. Three genuine-declaration tests use the original SDK pshpack4 and
poppack includes, not reconstructed pragmas or sizeof-based inference.
Complete WinMD bytes match with both, either or neither legacy override; final
PackingSize remains 4.

The qualified complete API contains no occurrence of either noreturn name.
EngDebugBreak has no current-retained raw owner; historical Gdi also omits it.
All three current-retained Backup consumers declare DbgRaiseAssertionFailure
with an empty DllImport module, which the existing emitter drops before remaps.
The exact empty-import/absent-owner shape preserves complete WinMD bytes with
both, either or neither noreturn row, while an ordinary import survives.
This is ineffective-input retirement, not proof of DoesNotReturn transport.
FatalExit, FreeLibraryAndExitThread, ExitProcess and ExitThread remain retained
with zero new credit.

The six complete RSP removals preserve every other RSP byte. Scoped ledgers
become **1,519 native-input-row transfers**, **76 native redundancies** and
**1,538 ineffective-input retirements**, with four manual-input redundancies
unchanged. Retained emitter input is **1,259 = 13 additions + zero Flags +
1,235 member remaps + 11 imports**, including **22** ComOutPtr occurrences.
Only the two Optional rows advance the native-transfer ledger.

### Actual qualification at 810932

Exact `810932b1f330531c35c68742055c542f4060ea42` is now the qualified control.
Its sole ordinary [run 47414557609](https://github.com/jevansaks/win32metadata/actions/runs/47414557609),
attempt 1 / pull_request, completes all ten jobs SUCCESS in 78m07s. All eight
actual hosted TRX fully execute and pass: SDK 175, standalone 1,125/17/63 and
full 1,125/17/63/54. Every original b14 identity and multiplicity survives.
Both emitter suites add exactly three clear-rectangle targets, three MINIDUMP
targets and one ineffective-noreturn case. Actual NoSuggestedRemappings passes.
The three original LibScraper theory executions share a truncated display and
testId but have distinct executionIds; strict ordinal multiset comparison
preserves multiplicity three, not a deduplicated proxy. The initial session
verifier's rejection of those displays is not a production or test failure.
The eight-TRX receipt SHA256 is
`E2E6AFC0F55774B81375529362C8A9547C1734CAF589521CEAE83E87661FB086`.

Independent final 15890888312 and build 15890915939 images match at 24,205,824
bytes / SHA256
`944E1D4192095744AEC926AC847F52DA9075304809DFA734BCC3B8C757789A79`.
The complete 36,311,697-byte API equals b14, SHA256
`174D53A77548F285D0DA0E4FD99D8C6CCFE5295303093402DBF1171C0A9CA919`;
direct comparison exits zero with an empty complete incremental API patch.
The entire 551,548-byte OLD comparison remains SHA256
`76627A8B9EECAD1178FBBF13B6D08EF92EE4851807E3DE9FAC93A5D02AAA0239`,
with all 4,301 records / 4,261 unique and every multiplicity/classification
unchanged. Both hosted complete patches, dumps and baseline provenance agree.

Fresh b14-to-810932 raw comparison finds exactly 21 identity bytes:
COFF timestamp three, assembly build one / revision two and MVID fifteen.
Every other byte and stream/table layout is identical. This pair-specific
proof does not relabel dfab-to-a3's distinct WHV TypeRef/layout discrepancy.
Version 71.0.235.3250 becomes 71.0.236.28647. Actual Actions checkout
`6fe7ac54453ce829630430e24c4d1ab184dd64a9` uses the unchanged synthetic
comparison parent, not a PR-base change. Accounting JSON SHA256 is
`E9566B7CB47039D52E5A35AB9F449CEF22C28D3CACC309C6518746504E6F8CF5`;
fresh raw-proof SHA256 is
`4EF78DAB642E95288947EABD622AC327320FC32F3D2593744510E5EDEDB8EF6A`.
Thus 1,519/76/4/1,538 and 1,259 emitter rows above are actual-qualified,
not inferred from scoped tests or borrowed from b14.

### Bounded residual audit, not exhaustion

All 81 original StructLayout rows were audited read-only. Apart from the two
exact MINIDUMP redundancies retired here, 56 selectors lack the requested
explicit outer layout in at least one current-retained consumer. Another
23 USB/TXF/PXE selectors have no current-retained raw consumer. A separately
hashed historical Buses/Fs/Wds/DevInst supplement also lacks the requested
outer layout, but is inherited historical input, not fresh b14 evidence.
Native pack regions already exist; do not re-author them or infer an ABI
defect from this explicit-metadata difference.

PCEVENT_DESCRIPTOR/PCCERT_CONTEXT are genuine native const typedefs whose
alias spelling loses expanded constness on the current path. Import::piid is
genuinely nonconst IID*: adding const is instead a native interface-contract
choice. The two LoaderFlags Obsolete rows have an accepted standard deprecated
carrier but field transport remains unqualified. These are distinct from the
four retained noreturn transport holds and GetCommandLine projection choices.

WTS's fifteen optional-input candidates remain review-only because honest
input SAL predicts new In flags. GetActiveObject/RevokeActiveObject's genuine
null-only Reserved pointers also do not predict parity: stock `_Reserved_`
adds Optional and prevents the existing no-flags In/Out fallback. No misleading
SAL or direction suppression is used. Four inspected MSI scalar Reserved
rows were not selected as zero-diff transfers. These findings do not establish
that other ordinary Optional/Reserved/NotNull authoring is exhausted.
Const/ownership/CLR/deferred-array policy, compatibility sources, MsHtmHst
replay drift, Netcfgx Optional and optional Identity2 remain separate.

## Filter and display COM-output owners after qualified f7df

Two more existing `[ComOutPtr]` rows now use stock `_COM_Outptr_` on their
actual selected-SDK owners:

| Retired selector | Authoritative input and physical closure |
| --- | --- |
| `IFilter::BindRegion::ppunk` | Queued `Filter.idl`; generated C++ method, IFilter C-vtable and inherited IPixelFilter C-vtable |
| `IDsDisplaySpecifier::GetDisplaySpecifier::ppv` | Directly consumed `DSClient.h`; native STDMETHOD declaration |

These are **two logical input-row transfers and four physical SAL sites**.
The SDK has no DSClient IDL or queued output; its existing
`DECLARE_INTERFACE_IID_` is already in the original SDK, not a transformation
introduced here. Both complete pinned patches replay from SDK
10.0.28000.2705 through the existing production selection rules. Inverting
only the selected annotations and two complete RSP removals restores every
qualified-f7df owner/RSP byte, including EOLs.

The genuine Filter reverse MIDL closure contains three outputs. Both sides
use all **118 catalogued, converted import/include inputs**, with no raw
fallback, and actual `/sal /sal_local` flags. All three freshly regenerated
controls match their retained headers byte-for-byte. The candidate Filter
header changes only its three selected SAL sites; `filtereg.h` and
`SearchApi.h` remain completely identical and are not incorporated.

The missing-annotation fixture fails on all three targets. An intermediate
fixture then exposed an extra ComOutPtr on a flattened IPixelFilter copy:
it had omitted production's `generate-native-inheritance-attribute` setting.
Adding the real derived methods alone did not fix that mismatch. Using the
existing production setting does, without a reader change or extra legacy
selector. The complete legacy/header-only/matching-legacy WinMD comparisons
remain strict; final readback checks Out/ComOutPtr, native SCODE as Int32,
one IPixelFilter base interface and only its two genuine declared methods.
All **87** filtered COM-output cases pass, including the three new cases.

Actual owner-header MSVC C/C++ probes pass all **18** architecture/mode
combinations and conserve every COFF byte except timestamps. Typed calls and
member/function pointers cover both IFilter and inherited IPixelFilter;
C-vtable slot offsets remain seven, and the display method remains slot five.
The native harness includes the same `shlobj_core.h` prerequisite as the
real ActiveDirectory main; an initial missing-prerequisite failure also
occurred with the unchanged control and is not a migration failure.

The physical include closure covers **ActiveDirectory, IndexSrv, Search and
Lwef**. Four requested production scan modes produce twelve before/after
captures covering six distinct complete generated files. All six selected
bindings gain only the expected stock output SAL: two display
delegate/method copies and four base/inherited Filter delegate/method copies.
Every other byte, including input SAL and native return types, is conserved.
Search's three architecture files and Lwef remain wholly byte-identical:
their inclusion of the header does not make it a selected declaration owner.
The successful first crossarch control already produced six outputs, not
four; the collector's mistaken cardinality was corrected and those untouched
outputs reused rather than rerunning that scan.

The scoped crossarch/x86 warnings name ActiveDirectory's discovered
`IN_ADDR`, `SOCKADDR` and `TIMEVAL` aliases versus the retained WinSock x86
declarations. The complete warning sets are identical with the frozen
f7df and candidate headers; x64/ARM64 have none. This is controlled evidence
that these two SAL changes introduce no warning, not a claim that arbitrary
WinSock warnings are harmless or a reason to alter that unrelated owner.

The independently ordinary-qualified native-input-row ledger is **1,517** at
`b14e3f3800d9280569a0f2b6544886bc9ea5881e`. Retained emitter input is **1,265** rows:
thirteen additions, no Flags, **1,241** member remaps and eleven imports,
including **22** ComOutPtr occurrences. Other category counts are unchanged.
MsHtmHst's unchanged-replay drift, Netcfgx Optional, the four noreturn
selectors, compatibility sources, held policies and Identity2 remain outside
this batch. This is another ordinary source-owner cohort, not an exhausted
or minimal-residue claim.

The sole ordinary run `47398463350`, attempt 1, completes all ten jobs
successfully. All eight actual hosted TRX fully execute and pass: SDK 175,
standalone emitter/utility/scraper 1,118/17/63 and full 1,118/17/63/54.
Every original f7 test identity survives; exactly three new Filter/display
identities appear in each emitter suite. Actual NoSuggestedRemappings passes.
Final/build images 15879179391/15879819690 are identical, 24,205,824 bytes,
SHA256 `EE3DCB7BFFC42E74264633BF490864D667B04EB5CA23C2B316BF3AF3A00EFF42`.
The complete 36,311,697-byte API equals f7, SHA256
`174D53A77548F285D0DA0E4FD99D8C6CCFE5295303093402DBF1171C0A9CA919`.
Direct comparison exits zero with an empty incremental patch. The entire
551,548-byte OLD comparison, SHA256
`76627A8B9EECAD1178FBBF13B6D08EF92EE4851807E3DE9FAC93A5D02AAA0239`,
retains all 4,301 records/4,261 unique with every multiplicity/classification.
The fresh f7-to-b14 proof finds exactly 22 identity bytes: four timestamps,
one assembly build, two revision and fifteen MVID bytes. Every other image
byte and stream/table layout is identical. This does not reclassify the
earlier dfab-to-a3 TypeRef/layout discrepancy.
Actual Actions checkout 0cb241c20b34e96d79f134751f1b484302730893 uses the
unchanged synthetic comparison parent; PR base 4390 remains unchanged.
Accounting/raw-proof SHA256:
`B4B2AAB7C2D00B68AFC5F8AAE93FA5B31A537952903799EFC18168395C10C651` /
`8430E47CAEB6042ABE158DF979557B5D876DD91F9A2734CDAC31718A37907428`.

## Quoted callback COM-output owners after qualified 8d55

Five existing `[ComOutPtr]` rows now use stock `_COM_Outptr_` on their
genuine queued IDL callback declarations:

| Retired callback selector (output parameter) | Authoritative input |
| --- | --- |
| `LPFNACCESSIBLEOBJECTFROMWINDOW` (`ppvObject`) | `OleAcc.idl` quoted typedef |
| `LPFNCREATESTDACCESSIBLEOBJECT` (`ppvObject`) | `OleAcc.idl` quoted typedef |
| `PFN_D3D12_CREATE_ROOT_SIGNATURE_DESERIALIZER` (`ppRootSignatureDeserializer`) | `d3d12.idl` quoted typedef |
| `PFN_D3D12_CREATE_VERSIONED_ROOT_SIGNATURE_DESERIALIZER` (`ppRootSignatureDeserializer`) | `d3d12.idl` quoted typedef |
| `PFN_D3D12_CREATE_VERSIONED_ROOT_SIGNATURE_DESERIALIZER_FROM_SUBOBJECT_IN_LIBRARY` (`ppRootSignatureDeserializer`) | `d3d12.idl` quoted typedef |

These are five logical transfers and five physical SAL sites. Complete
selected pre-MIDL patches replay against the actual production suppliers:
SDK 10.0.28000.2705 for OleAcc, and its selected Direct3D 1.619.3 overlay
for d3d12. Actual `/sal /sal_local` regeneration uses the 44-input
import/include closure: forty production-catalogued converted IDLs and four
explicit raw dependencies excluded from that catalogue, as in production.
The output filename is lowercased as in the actual recipe. Inverting just
the five SAL changes restores every previous owner IDL/header byte, including
CRLF. Exactly five complete RSP rows retire; every other RSP byte survives.

The reverse closure contains twelve queued outputs. Besides the two owners,
five regenerate byte-identically to their retained headers. The other five
expose **pre-existing**, unincorporated replay drift:

| Unchanged dependent owner | Complete retained-header versus fresh-baseline delta |
| --- | --- |
| `d3d12compatibility` | 34 RPC input SAL lines |
| `d3d12compiler` | 38 RPC input SAL lines |
| `d3d12sdklayers` | 197 RPC input SAL lines |
| `windows.ai.machinelearning.native` | 21 RPC input lines, four optional-input lines and two input-count lines |
| `Windows.Graphics.Holographic.Interop` | Eight stock retval SAL spelling lines; native retval comments remain |

For each of those five, replaying the **old 8d55 IDLs** produces exactly the
same complete header bytes as the callback candidate. Full unmasked patches
and both outputs are retained. They are not effects of these five annotations,
new reader diagnoses, migration credit, or permission to regenerate unrelated
owners. None of those five headers changes in this batch.

The missing-native-SAL fixture first fails on all three targets. The subsequent
filtered COM-output run passes all 84 cases, including all three new callback
cases. They compare complete legacy, header-only and matching-legacy WinMD
bytes and verify final Out/ComOutPtr. Eighteen real-header MSVC C/C++
compilations across x86/x64/ARM64 preserve all COFF bytes except timestamps.
Four configured scan modes cover WinAuto, Direct3D12, Direct3D11on12, Mf,
WinRT.ML and WinRT.Holographic. All eight complete generated-source files
are conserved except native SAL on the five selected output parameters;
input SAL, calling conventions, aliases and other declarations remain exact.
The corresponding third deserializer export remains untouched and absent
from the qualified API; it is not synthesized from its callback.

The cumulative native-input-row ledger advances **1,510 to 1,515**.
Retained emitter input is **1,267** rows: thirteen additions, no Flags,
**1,243** member remaps and eleven imports, including **24** ComOutPtr
occurrences. Other categories are unchanged. Netcfgx's actual Optional
contract, the four noreturn selectors, compatibility sources, Identity2 and
other policy holds remain separate. This is not an exhausted/minimal-residue
claim.

The callback checkpoint is independently qualified at
`f7dfc8858f17ef86116fd09922fc1dffda0f16b0`, ordinary run `47375534775`
attempt 1, all ten jobs successful. Actual hosted SDK 175/175, standalone
emitter/utility/scraper 1,115/17/63 and full 1,115/17/63/54 suites all
execute and pass, including the three quoted-callback identities and actual
NoSuggestedRemappings method. Final/build images 15870666402/15867489596
are identical, SHA256
`7954DED86D062197811C79216F238E9BA1C43FF691B462965B28B792BB0F5388`.
The complete API SHA256 remains
`174D53A77548F285D0DA0E4FD99D8C6CCFE5295303093402DBF1171C0A9CA919`;
the incremental API patch is empty and the complete OLD comparison retains
all 4,301 records/4,261 unique with every multiplicity and category. The
fresh 8d55-to-f7df proof finds exactly 22 changed identity bytes: four COFF
timestamp, one Assembly build, two revision and fifteen MVID bytes. Every
other image byte and stream/table layout is identical. This pair-specific
proof does not reclassify dfab-to-a3's TypeRef/layout discrepancy.
Actual Actions checkout f3b8b5329018ee60d556288c0edc7e96943605da uses the
unchanged synthetic comparison base; the PR parent remains 4390.

## Printing direct SDK COM-output owners after qualified 349

Three more existing `[ComOutPtr]` facts now live in their actual native
declarations, using stock `_COM_Outptr_`:

| Retired member-remap selector | Actual selected-SDK owner and physical closure |
| --- | --- |
| `IPrintClassObjectFactory::GetPrintClassObject::ppNewObject` | `filterpipeline.h`: C++ method and C-vtable slot |
| `IPrintCoreHelper::CreateInstanceOfMSXMLObject::ppv` | `prcomoem.h`: base, Uni, Uni2 and PS declarations |
| `RouterGetPrintClassObject::ppv` | `prnasntp.h`: native export prototype |

These are three logical transfers and seven physical SAL sites, not seven
retired facts. The final metadata inherits the helper's base method rather
than declaring four independent output facts. All three are directly consumed
selected-SDK headers. The SDK ships none of their corresponding IDLs, and
none is an output in the captured production MIDL queue; the factory header's
generated banner does not make it a queued output. Complete pinned post-MIDL
patches therefore use the existing direct-header ingestion rule. No missing
upstream IDL or generator is claimed to have been edited.

All three patches replay byte-exactly from SDK 10.0.28000.2705 with the actual
full selected SDK as `MidlInputRoot`; the existing production wildcard selects
the two new patches without a recipe change. Removing only the seven new SAL
spellings restores every qualified-349 native header byte, including CRLF
and the three existing SPOOLSS import-library annotations. The RSP inverse,
using the repository's configured worktree EOL filters, removes exactly
the three complete rows and preserves every other byte.

The whole focused COM-output class passes fifteen cases. The new actual-owner
fixture compares complete legacy, header-only and matching-legacy WinMD bytes
on x86/x64/ARM64, with the same Out/ComOutPtr facts and SPOOLSS import.
All eighteen genuine SDK-header MSVC C/C++ compilations conserve complete
COFF bytes apart from the existing timestamp exclusion. Four configured
Printing scan modes pass; all 33 architecture-specific selected bindings
gain native COM SAL, retain their signatures/import, and every nonselected
generated-source byte is conserved. The initial fixture's file-wide factory
count also found an unrelated `IXpsDocumentConsumer` output; narrowing to the
actual factory interface fixed that test selector, not a reader defect.

Printing is independently qualified at
`8d559f553370a032e319fb9c0b23b19812848413`, ordinary run `47356289733`
attempt 1, all ten jobs successful. Actual hosted SDK 175/175, standalone
emitter/utility/scraper 1,112/17/63 and full 1,112/17/63/54 suites all
execute and pass, including the three Printing identities and the actual
NoSuggestedRemappings method. Final/build images 15857627476/15857826781
are identical, SHA256
`CEEE935A16F9C430E2E537036354F3F5D118C36B403341EE6C4BD1CDD4DF7616`.
The complete API SHA256 remains
`174D53A77548F285D0DA0E4FD99D8C6CCFE5295303093402DBF1171C0A9CA919`;
the incremental API patch is empty and the complete OLD comparison retains
all 4,301 records/4,261 unique with every multiplicity and category.
The fresh 349-to-8d55 proof finds exactly 23 changed build-identity bytes
and every other image byte identical. The previous a3-to-349 22-byte proof
is a different pair. Neither reclassifies dfab-to-a3's TypeRef/layout change.
Actual Actions checkout 02a5aa6729dbe82ea064a19a6afdd47598657cfa uses the
unchanged synthetic comparison base; the PR parent remains 4390.

These three rows join the same cumulative native-input-row transfer ledger
as the preceding seven HLink rows: **1,510** transfers, not a physical-site
count. At that checkpoint retained emitter input was **1,272** rows, including **1,248**
member remaps and **29** `[ComOutPtr]` occurrences. Other categories and
the four held noreturn selectors remain unchanged. No policy, compatibility
source, Identity2, reader or vocabulary change is included; supported
authoring is not claimed exhausted.

## HLink quoted COM-output owners after the qualified a3 checkpoint

Seven remaining COM-output facts now live in their actual queued
`HLink.Idl` `cpp_quote` prototypes: `HlinkCreateFromMoniker`,
`HlinkCreateFromString`, `HlinkCreateFromData`, `HlinkClone`,
`HlinkCreateBrowseContext`, `HlinkCreateExtensionServices` and
`HlinkResolveShortcut`, all on `ppvObj`. Each uses stock `_COM_Outptr_`;
only those seven exact `[ComOutPtr]` member-remap rows are retired.
No reader, native signature, enum, lifetime policy or CLR exception changes.

The complete pinned pre-MIDL patch replays against SDK 10.0.28000.2705.
Actual `/sal /sal_local` regeneration uses the complete fifteen-input converted
import/include closure. Removing just the seven new SAL tokens restores every previous
header byte, including the three native enum Flags forwards, the earlier
forty native HLink Optional facts, original spacing and CRLF. The IDL and
RSP inverses likewise preserve every other byte of the qualified
`a3ba6fec72c8f76c90a082bbc02ab7ca18e9f6a5` inputs.

The focused actual-owner fixture compares complete legacy, header-only and
matching-legacy WinMD bytes on x86/x64/ARM64; all three are identical.
The existing SAL and native Flags controls pass too (ten focused cases).
All eighteen actual-header MSVC C/C++ compilations preserve complete COFF
bytes apart from the existing timestamp exclusion. Four configured Shell
scan modes pass; all twenty-one architecture-specific export bindings
retain their signatures and `hlink.dll` imports and gain the native COM SAL
transport. The qualified a3 image already has `[Out][ComOutPtr]` at all
seven sites; this batch therefore expects no API change, but full-candidate
qualification still belongs to the exact-head ordinary CI/image comparison.

At that checkpoint member remaps were **1,251** (previously 1,258); complete-emitter
`[ComOutPtr]` row occurrences are **32** (previously 39). autoTypes 436,
enum JSON 269, scraper remaps 542, availability 519, LastError 6 and manual
libraries 175 are unchanged. The Flags-only `EApiCategories` record remains
separate: its real copied owner is tracked `AdditionalHeaders\mscoree.h`,
not a selected-SDK shipped header or queued MIDL output. This batch does
not alter that compatibility source, the nine CLR output exceptions or
the other deferred/projection decisions. This is another source-owner
checkpoint, not a claim that supported authoring is exhausted.

## Actual-image direction and composite-owner corrections

The unmasked actual `b475` to emitted `24b7` comparison has 338 records,
including 307 parameter-attribute changes: 283 Optional additions and 24
other direction/count changes. The comparator's introductory line is not
another record. `24b7` is emitted evidence, not CI-qualified: its tooling
and full-test jobs failed the four historical audits described below.

All 24 non-Optional changes were checked against actual native contracts,
not merely attributed to regeneration:

| Actual parameter changes | Native evidence and disposition |
| --- | --- |
| Audio callback `OnNotify.pNotify` and hardware `GetEngineFormat` / `SetEngineDeviceFormat` (3) | `endpointvolume.idl` explicitly documents an input notification; `AudioEngineEndpoint.idl` declares output format / input device format. Keep the newly effective native directions. |
| ASF indexer optional outputs / stream-config extension buffer (3) | Native `wmcontainer.h` declares two `[optional][out]` parameters and the `[out][size_is]` buffer. Keep Out and its actual count; do not infer caller optionality from MIDL `[optional]`. |
| NDES VerifyRequest inputs and issued-certificate notification (3) | `CertPol.Idl` declares `[in, ref]` and describes incoming certificate/request blobs. Keep In only. |
| `SetSIDs`, APPX block hash, context callback and OLE QueryStatus array (4) | `sbe.idl` has `[in, size_is(cSIDs)]`; `AppxPackaging.idl` has `[out, size_is(, *bufferSize), retval]`; `ctxtcall.idl` supplies the native callback prototype/default input; `DocObj.Idl` has `[size_is(cCmds)][in, out]`. Keep those native direction/count facts. |
| DirectDraw media-sample allocator output (1) | `amstream.idl` omitted direction entirely, contradicting the documented output. Add native `[out]`; the new In-only result was not an API correction. |
| ISDB shared/individual EMM message length and buffer (4) | `DvbSiParser.idl` literally commented out the four `[out]` tokens. Restore them. Microsoft's method documentation also specifies Out; do not preserve the old blanket In/Out inference. |
| EAP config2/config3 result buffers and sizes (6) | `RrasCfg.Idl` left them unqualified despite separate input-buffer/output-result signatures, the existing base output conventions, and GetGlobalConfig's explicit instruction to write the output size. Author `[out]` on these six result parameters. |

The [DirectDraw contract](https://learn.microsoft.com/en-us/previous-versions/ms785045(v=vs.85))
explicitly calls its result `[out]`. The pinned Microsoft documentation
sources for [shared EMM messages](https://github.com/MicrosoftDocs/sdk-api/blob/656e9656bfaef34dd29cd7ee9e1146aec17e924c/sdk-api-src/content/dvbsiparser/nf-dvbsiparser-iisdb_emm-getsharedemmmessage.md)
and [individual EMM messages](https://github.com/MicrosoftDocs/sdk-api/blob/656e9656bfaef34dd29cd7ee9e1146aec17e924c/sdk-api-src/content/dvbsiparser/nf-dvbsiparser-iisdb_emm-getindividualemmmessage.md)
specify Out on both results. A third-party projection mirror says In/Out
and is not the native semantic authority.

The three owning IDL patches replay in full against the selected SDK.
Actual `/sal /sal_local` regeneration changes only 26 selected C++/inherited
C-vtable annotation sites across their three headers; all other generated
native bytes are identical. These eleven parameter corrections receive no
sidecar-transfer credit and intentionally differ from the old In/Out
heuristic where the native output contract is more precise.

The two lost availability facts had incomplete composite regeneration,
not unsupported availability syntax. The earlier DirectShow composite
regeneration already carries `ICodecAPI`'s existing Windows XP fact into
`strmif.h`. Regenerating `Unknwn.Idl` with its complete converted import
and `#include` closure now carries the existing Windows 2000
`IClassFactory` preamble from `Unknwnbase.Idl` into `Unknwn.h`; every other
byte of that header is unchanged. Actual Com, Media.DShow, Eap and MsTv
scrapes retain both OS payloads and stock Out on all eleven corrected
parameters. This readback is not a substitute for final actual-image
comparison or ordinary CI.

## Native quoted-export availability

Another 135 effective availability rows now move to their actual native
exports: 68 in `Mfidl.idl` and 67 in `propsys.idl`. The existing helper is
emitted with `cpp_quote` immediately before each complete prototype.
This includes both split `STDAPI` / function-name quotes and `PSSTDAPI`
or typed `PSSTDAPI_(...)` prefixes that the earlier authoring pass did not
recognize. These were unfinished supported authoring, not reader gaps.
No new vocabulary, declaration, alias, function signature or reader is added.

Both complete pre-MIDL patches replay against the pinned SDK. Real
`/sal /sal_local` regeneration changes only the 135 selected availability
prefixes; every other generated header byte is conserved. Reverse native
IDL-include inspection finds no other composite header requiring replay
for these two owners. Actual Mf x86/x64/ARM64 and common Properties bindings
retain exactly one matching version and the same imported library on all
135 exports, with explicit native-annotation transport after their RSP
rows are removed. These are native transfers, not ineffective-row cleanup.
Final ordinary-image accounting is still required.

Another 77 effective export versions now move through the same existing
vocabulary: 25 Shell exports in `ShObjIdl_core.idl` / `ShObjIdl.idl`,
11 Windows Media Format exports, nine WIC exports, six more Media Foundation
exports and 26 virtual-disk exports. The IDL authoring covers the actual
`SHSTDAPI`, typed return and `HRESULT STDMETHODCALLTYPE` / `WINAPI` quoted
prototype forms; none required a reader change. Real MIDL regeneration of
all seven affected roots with 35 converted import/include dependencies
changes only the 51 selected availability prefixes.

The virtual-disk declarations belong to the directly consumed `virtdisk.h`.
The conditional `VDS_MIDL_PASS` copies in `vdssys.idl` are not independently
consumed normal-C++ exports: that branch includes the actual native header.
Removing only the 26 new prefixes conserves every previous native byte,
including the nineteen native flag attributes already transferred above.
All eight complete pinned SDK ingestion patches replay exactly. Actual
Mf, Shell, Wic, WmFormat, Vhd and VirtualDiskService consumer scrapes pass;
the 77 effective versions and imported libraries are unchanged across
x86/x64/ARM64 and shared bindings (139 distinct binding occurrences).
The inventory records all 77 as native transfers, not dead-row cleanup.
Final ordinary-image accounting remains pending.

The whole verified standalone-IDL inventory yields sixteen more effective
quoted exports in `Mfobjects`, `Mftransform`, `Wmcontainer`, `mfplay` and
`opmapi`. All five complete pre-MIDL patches replay; actual MIDL with
36 converted dependencies changes only those sixteen prefixes. Actual Mf
bindings retain all sixteen versions and imported libraries across all
three architectures (48 binding occurrences).

## Legacy native interface owners

Another 38 availability rows move to complete, nongenerated
`DECLARE_INTERFACE_` definitions across nineteen directly shipped headers.
These macros do not carry a GUID argument, so the earlier GUID-macro-only
authoring pass did not discover them. Each accepted owner has one actual
interface identity, a matching complete native method set, and effective
annotation transport in its actual consumer. The existing guarded native
record-forward syntax refers to those real, complete types; no interface,
GUID, namespace, scope, signature or reader is invented.

All previous native header bytes are conserved after removing the selected
metadata-only preambles. All nineteen complete SDK patches replay, including
the actual `shared\d3d9.h` root rather than assuming every header is under
`um`. Actual production consumers bind all 38 matching version payloads
(56 architecture/common binding occurrences). Record payloads remain
`NativeAnnotation` in scraper C# until the existing emitter materializes
the final availability attribute; scraper readback is not final-image proof.
The existing declaration/record/scoped-availability mechanism tests pass
133 cases. Raw git-blob byte audits retain every original line and BOM in
all 29 changed native source/header files, allowing only CRLF normalization
and the selected ASCII availability additions.

The rejected `IWordBreaker` trial is explicitly restored, including its
original source and ingestion patch. HtmlHelp excludes the same-name
`infotech.h` declaration; matching a method set does not establish that it
owns the emitted Search interface. Its actual `indexsrv.h` provenance must
be qualified separately. The following continuation qualifies eighteen of the
inherited-vtable/alternate-macro cases; an unmatched macro form alone is not
a demonstrated reader failure.

## Further complete native owners and composite roots

The next coherent checkpoint transfers 105 more facts using existing
vocabulary: eighteen inherited native-interface versions, 26 native-export
versions, sixty included-IDL/native-pipe-interface versions and one native
flag request. These are native transfers, not redundancy or ineffective-row
cleanup. The continuation above the emitted `24b7` checkpoint therefore has
572 native transfers, 74 already-native redundancies and 1,534 ineffective
macro/helper retirements.

The eighteen complete interface owners span eight existing shipped headers.
Their actual base identities and ordered own/inherited vtables match the
qualified `b475` image. `IAVIStream` uses its real `_WIN32` `SetInfo` branch,
not the inactive sixteen-bit reserved slots. The 26 exports span nine
headers and include valid `__cdecl`, `SEC_ENTRY`, `PDH_FUNCTION`,
`SNMP_FUNC_TYPE`, `PASCAL` and bare return prefixes. Their earlier omission
was unfinished authoring, not unsupported syntax. Actual production
consumers preserve every exact version, imported library and last-error
capture flag: eighteen distinct interface bindings and 56 export bindings.

The sixty composite facts have complete native source owners: thirty OPC
interfaces in three included IDLs, 27 Search interfaces in ten included
IDLs and three `NEW_PIPE_INTERFACE` expansions in `ObjIdlbase.Idl`.
Four real roots (`msopc`, `SearchApi`, `ObjIdlbase`, `ObjIdl`) are regenerated
with their converted import and include closure. All fourteen complete
pre-MIDL patches replay against SDK 10.0.28000.2705. Reverse include-root
inspection finds no additional generated consumer requiring propagation.
Actual common/x86/x64/ARM64 consumers retain all sixty versions in 114
distinct bindings.

Every original byte and BOM is conserved in the fourteen authored IDLs.
Three complete root headers conserve every previous byte after removing
only the selected metadata preambles. Search regeneration additionally
has 197 explicitly reviewed native transport-line changes: 33 implicit
C-vtable `This` input annotations, 150 `_Out_retval_` to `_Out_` spellings
whose authoritative `[retval]` comments are unchanged, and fourteen
stock-SAL optionality spellings backed by existing native `[unique]`.
The existing reader consumes those MIDL retval comments; this is not
permission to drop RetVal. These line counts include inherited/C-vtable
copies and are not counts of newly changed APIs. Actual-image accounting
must establish the resulting metadata delta.

`DRAWPROGRESSFLAGS` now carries the same guarded standard
`[[clang::flag_enum]]` pattern as the previous native flags. Its common
Variant binding has exactly one Flags fact, no ScopedEnum, the unchanged
six native members and the actual `b475` Int32 representation. All seventeen
current direct-header ingestion patches replay exactly. Raw git-blob
audits cover all 35 changed native source/header files, accounting
separately for the exact flag guard and reviewed Search transport sites.

The inventory also records 127 specific generated-header provenance holds:
34 Azroles, seven CertAdm and 86 CertEnroll selectors. Their actual GUIDs
and versions match the generated headers, but the corresponding original
IDLs are not available under their expected tracked/selected-SDK
`um`/`shared`/`winrt` basenames. Direct consumption does not make those
generated files the durable authoring source. Finding the actual OS IDL
or deliberately approving a generated-header exception remains a policy
decision, not a missing availability-reader feature.

Four additional VDS private-interface trials remain sidecars. Their
GUID-matched `vdshwprv` definitions are not consumed by the actual
VirtualDiskService partition, which explicitly excludes that root.
All trial fragment/header/recipe edits are restored; no transfer or
ineffective-row credit is taken. Actual metadata presence is not by itself
proof that a same-name native declaration is its production owner.

## Durable named-enum flag owners

Another 25 effective flag requests move to their actual native enum owners.
Twenty-four have genuine named definitions in nine original SDK IDLs:
`WTypesbase`, `WTypes`, `dxgi`, `d3d11`, `dxgidebug`, `ShObjIdl`,
`ShObjIdl_core`, `WbemCli` and `propsys`. Guarded `cpp_quote` preambles
apply standard `[[clang::flag_enum]]` to forward declarations of those
existing tags. The compiler carries the fact to their complete definitions;
no tag, type, enum member, scope, helper vocabulary or reader is invented.
This also covers the four Shell tags whose emitted names use existing
remaps. `PSTIME_FLAGS` uses its real `tagPSTIME_FLAGS` definition in the
directly shipped `propvarutil.h`. The separate native `VARENUM` fallback
in `ks.h` carries the same guarded fact.

All nine complete pre-MIDL patches and both direct-header patches replay
against SDK 10.0.28000.2705. Real MIDL with thirty converted import/include
dependencies changes only the selected preambles in all nine generated
headers. Raw-byte audits preserve every original IDL/header byte and BOM
apart from the exact metadata additions and newline normalization. The
existing compiler-fact mechanism test now exercises an attributed enum
forward followed by its unchanged typedef definition on x86/x64/ARM64.

Actual Base, Com, Dxgi, Direct3D11, Shell, Properties, Wmi and Variant
consumers bind all 25 names in 43 common/architecture occurrences, each
with one Flags fact and no added scope. The previous actual `b475` image
has all 25 effective flag contracts with the same storage and ordered
native member sets. Its two `CLSCTX` member additions still come from the
unchanged emitter rows; they are not native enum members or claimed header
transfers. Final ordinary-image comparison remains pending.

The continuation above `24b7` now has 597 native transfers, 74 already-native
redundancies and 1,534 ineffective macro/helper retirements. The remaining
24 flag requests are not all established reader gaps. For example,
`IdentityUpdateEvent` has a real generated `IdentityCommon.h` definition,
but neither expected `IdentityCommon.idl` nor `IdentityProvider.idl` is
tracked or present under the selected SDK's `um`/`shared`/`winrt` basenames.
That is an original-source provenance hold, not permission to patch the
generated header. Anonymous/generated-tag forms need separate source and
transport decisions; no fictional stable enum tags are introduced.

## Remaining WinSNMP groups

The last two WinSNMP JSON groups, `SNMP_PDU_TYPE` and `SNMP_ERROR`, now
live beside their actual macros in the directly shipped `WinSnmp.h`.
Their 25 existing member assignments, order, values and UInt32 enum
representation are unchanged. The PDU group intentionally retains the
existing six-member subset; the other native PDU constants are neither
added to the group nor removed from the header.

The exact two legacy uses move to `_Win32_AssociatedEnum_` on
`SnmpCreatePdu::PDU_type` and `SnmpGetPduData::error_status`. These are
native signed `smiINT` and `smiLPINT`, respectively. The reader preserves
that Int32 storage and pointer depth instead of replacing them with
UInt32 enum storage. These are two explicit native-storage corrections,
not parity or a new transport capability. Existing `IN`/`OUT` tokens,
other uses and every other native declaration byte remain unchanged.

The complete pinned SDK patch replays, the raw git-blob byte audit passes,
and all three actual architecture consumers preserve the group members
and carry exactly the intended associations and signed native storage.
Final ordinary-image comparison remains pending. The continuation now has
599 native transfers, 74 already-native redundancies and 1,534 ineffective
macro/helper retirements. The remaining JSON has 288 enum records, 1,904
member assignments and 769 uses; this is an inventory, not a claim that
all remaining rows are unsupported or the smallest reasonable residue.

## BCrypt operation and padding groups

Two further single-owner groups, `BCRYPT_OPERATION` and `BCRYPT_FLAGS`,
move from JSON to existing `_Win32_FlagsEnum_` declarations in the directly
shipped `shared/bcrypt.h`. The eleven existing members, values, order,
UInt32 enum representation and Flags facts remain unchanged; later native
operation constants are not silently added to the existing six-member subset.

The five exact native uses now carry associations: `BCryptEnumAlgorithms`
`dwAlgOperations`, and `BCryptEncrypt`, `BCryptDecrypt`, `BCryptSignHash`
and `BCryptVerifySignature` `dwFlags`. Their native `ULONG` storage remains
UInt32, not enum substitution. These preserve width and signedness and are
separate from the two WinSNMP signed-storage corrections.

Raw native bytes and the complete pinned SDK patch replay are conserved.
The actual common Security.Cryptography consumer has both unchanged,
unscoped flag groups and all five precise associations. All four production
scrape commands succeed; this partition produces a common binding rather
than separate architecture files. Initial readback assumptions about output
location and stock-SAL attribute adjacency were corrected in the checker,
not in the source or reader. Final ordinary-image comparison remains pending.

The continuation now has 601 native transfers, 74 already-native redundancies
and 1,534 ineffective macro/helper retirements. The remaining JSON has 286
enum records, 1,893 member assignments and 764 uses. The cross-header
`BCRYPT_INTERFACE` and `NCRYPT_FLAGS` groups have not been transferred or
declared unsupported; their combined member/producer closure still needs
coherent authoring and qualification.

## Native existing-enum use extensions

Four more JSON records move to their actual native owners without defining
or changing any enum. The final `SNMP_PDU_TYPE` use extension now annotates
`SnmpGetPduData::PDU_type` in `WinSnmp.h`: its native `smiLPINT` is a signed
Int32 pointer, not a UInt32 enum pointer. This is the third exact WinSNMP
signed-storage correction; published `3f45d266` includes only the first two.
All three corrections and the unchanged UInt32 enum representations are
separately recorded in [the correction journal](INTENTIONAL_DELTAS.md).

The other three records cover 24 exact `lFlags` uses: 22 `IWbemServices`
methods using `WBEM_GENERIC_FLAG_TYPE`, and `IWbemClassObject::GetNames`
and `CompareTo` using `WBEM_CONDITION_FLAG_TYPE` and
`WBEM_COMPARISON_FLAG`. Existing parameter carriers are authored after the
complete interfaces in original `WbemCli.Idl`, inside its native family
guard. Their signed native `long` remains Int32 with an association rather
than enum substitution; width and signedness do not change. Actual
`IWbemObjectAccess` inherited GetNames/CompareTo bindings also carry those
base facts; these are not two extra authored inputs.

The original-IDL patch and complete direct-header patch replay. Real MIDL
with the retained thirty converted import/include dependencies changes only
the 24 selected carrier lines in the complete header after CRLF
normalization. Raw source audits conserve all other bytes. All four scrape
commands succeed; the actual WMI common consumer has all 24 explicit uses
plus the two inherited bindings, and all three WinSNMP architecture
consumers have the precise signed-pointer extension. Final ordinary-image
accounting remains pending. The continuation now has 605 native transfers,
74 already-native redundancies and 1,534 ineffective macro/helper
retirements; JSON retains 282 records, 1,893 members and 739 uses.

The four Cloud Files policy use extensions remain an explicit projection
boundary, not four presumed missing integral annotations. In actual
`cfapi.h`, C++ `DEFINE_USHORT_ENUM` creates real `*_USHORT` wrapper structs
with a `USHORT us` field, constructors and enum conversions; the policy
fields use those records, not integer typedefs. Current metadata instead
exposes the enums through four deliberate enum-width overrides, four wrapper
exclusions and the four JSON use substitutions. Those controls are retained
together; no transparent-record unwrapping rule, modified native enum width
or unsupported-reader claim is invented.

### Remaining existing SDK enum uses

Ten further whole JSON records now move twelve precise uses to original
`ComAdmin.Idl`, `ExDisp.Idl`, `oaidl.Idl`, `OleIdl.Idl` and
`Wmcontainer.idl`. Four COMAdmin option parameters and four ShellWindows
class/option parameters retain native Int32 storage. `FUNCDESC.wFuncFlags`
and `VARDESC.wVarFlags` retain native UInt16 storage and their existing enum
representation overrides. `IOleObject.GetMiscStatus.pdwStatus` and
`IMFASFSplitter.GetNextSample.pdwStatusFlags` retain native DWORD pointers:
their former signed-enum pointer substitutions become UInt32 pointers with
associations. Those two source-backed signedness corrections, with unchanged
enum definitions, are separately recorded in the correction journal.

All five complete original-IDL patches replay against the pinned SDK.
Real MIDL with 27 converted import/include dependencies conserves every
complete header byte after removing only the twelve exact carriers and
normalizing CRLF. Four actual production scrape commands and strict readback
qualify 22 binding occurrences, plus the two genuinely inherited COMAdmin
InstallApplication/ExportApplication bindings. Inherited copies are not
extra authored inputs. Final ordinary-image comparison remains pending.
The continuation now has 615 native transfers, 74 already-native
redundancies and 1,534 ineffective macro/helper retirements. JSON retains
272 records, 1,893 members and 727 uses.

The initial wider trial did not qualify 23 uses. Its regex-shaped partition
filter selected no partitions despite successful command exits; exact
semicolon-separated partition names and strict output readback exposed that
validation mistake. The real selection then rejected a
`FILE_FLAGS_AND_ATTRIBUTES` association because its producer still exists
only in manual C#, not as a native enum/group in the translation unit.
The eleven dependent tentative uses of that group, `PROCESS_CREATION_FLAGS`,
`REG_VALUE_TYPE`, `R2_MODE` and `STGM` were withdrawn; all six original
dependent JSON records remain intact. No partial retirement or supported
header transport is claimed for them.

These are not five newly discovered unsupported annotations. R2_MODE
producer authoring is unfinished. The historical FILE/registry/process
dependent-constant integration trials and STGM documentation-import repro
below remain the more specific evidence for those complete closures.
Five cross-namespace legacy substitutions within the retained FILE/registry/
STGM records also need projection-contract qualification, not an invented
C++ namespace or presumed reader failure. The four Cloud Files wrapper
records remain the separate native-record boundary described above.

### GDI raster/font owners and source-correct mapping aliases

`wingdi.h` now owns `R2_MODE` through its seventeen original SDK macros,
with exact GetROP2 return and SetROP2 parameter associations. Its manual C#
definition and complete JSON use/auto-population record are retired together.
The eight native `FONT_CLIP_PRECISION` macros and two LOGFONTA/W BYTE field
associations also move to that owner. The former ninth member,
`CLIP_DFA_OVERRIDE`, is not an SDK macro: its exact compatibility value remains
in the existing `--enumAddition` syntax as an alias of `CLIP_DFA_DISABLE`.
No native constant was invented. This is a mixed native/compatibility
transfer, not a fully header-owned font contract.

The complete pinned SDK patch replays. The real common GDI consumer preserves
all twenty-five SDK member values/order, both enum storage types, Flags and
four exact use sites; every unrelated native/manual/config byte is conserved
apart from CRLF normalization. Fourteen focused mechanism cases pass, including
three final-image targets proving the retained ninth font member's byte
storage, value/order, Flags and field association. Full ordinary-candidate
readback remains pending. Attribution is two further whole input transfers
(one JSON use record and one manual definition), plus the separate mixed font
transfer: **617 native transfers / 74 native redundancies / 1,534 ineffective
helper retirements**. Two JSON rows were physically removed; the font alias
is now one retained RSP row, not an eliminated compatibility fact.

The independent `HDC_MAP_MODE` trial initially reproduced a dependent-constant
difference with the current reader and actual SDK macros.
The unchanged legacy JSON control passes a zero-loose-alias assertion;
the native group fails it with three new globals, `MM_MIN`, `MM_MAX` and
`MM_MAX_FIXEDSCALE`. None exists in the actual 77348 control API. The failing
assertion, complete paired TRX and fixture are retained in the session's
`owner-continuation` artifacts, not disabled or masked. That proves a
difference, not that the added output is wrong.

The bounded native review resolves the provisional hold: the selected SDK
defines those public aliases as MM_TEXT=1, MM_ANISOTROPIC=8 and MM_TWIPS=6.
All three target compilers prove their expressions have native `int` type;
all three final-image fixtures prove the exact three public Int32 constants
and their values. The native producer and GetMapMode/SetMapMode associations
are therefore readmitted, retiring the complete eight-member/two-use JSON
record. The eight enum members retain their values, order, Int32 storage and
unscoped/non-Flags representation. No alias is invented or suppressed to
preserve the old omission, and no reader fix is claimed.

Complete SDK patch replay and the actual common GDI readback pass for all
three native groups, 33 SDK members and six use sites; seventeen focused
mechanism cases pass. The three newly exposed source-correct globals are
separately journaled in [intentional deltas](INTENTIONAL_DELTAS.md), pending
the actual ordinary image. Including the twelve original-IDL exports below,
that checkpoint has 630 whole native-input transfers, plus the separate
mixed font transfer; redundancy and ineffective-input counts are unchanged.

### Actual emitted 77348 checkpoint

Ordinary run `47249379569`, source head
`77348d635b906963a5cbaee1991153e564dedf68`, produced WinMD artifact
`15805099978` from Actions merge
`187aae15593d8999c6aa7e81d67e3c49a1fe0c28`. Its image SHA256 is
`F33A06B43FB747DE87D61AE7F958D61FE37BE6346AF7E497AE53EE5990AF4B81`;
the unchanged-tool complete API dump SHA256 is
`540878AC1858AE2166BE8E126964BE145B5B442290C265B57A67C0C4B80534D9`.
Build/test/package succeeded, but SDK/tooling cancellations made the ordinary
run unqualified and the migration aggregate fail closed.

The existing unmasked actual b475-to-77348 comparison has 342 records:
290 Optional additions, 23 other native SAL direction/count changes,
27 K32 version/error-capture corrections, and two availability restorations
(DMLCreateDevice and SHGetKnownFolderIDList). It reports no type/member
changes. Complete API dumps and the hosted patch retain attribute-ordering
differences; the metadata comparison is not whole-image byte identity.

Seven Search Optional additions map exactly to the fourteen previously
reviewed native-unique transport lines, two C++/C-vtable copies per actual
parameter. Original selected-SDK `SearchCrawlScopeManager.idl` lines 173/247
declare both Next.pceltFetched parameters `[in, out, unique]`.
`SearchQuery.idl` lines 138/148/160/170 declare the content-properties,
select-columns, where-restrictions and sorting property setters
`[in, string, unique]`; line 194 declares WriteProperties.pftGatherModifiedTime
`[in, unique]`. These are existing native nullable caller-storage contracts,
not new custom Optional annotations, returned-pointee optionality or
direction changes. The coordinator retains cumulative parent-to-candidate
accounting; this is the incremental actual-image evidence only.

## Native virtual-disk flag enums

Nineteen `--enumMakeFlags` rows now live on their actual `virtdisk.h` enum
definitions as standard `[[clang::flag_enum]]` attributes, using the accepted
specification and existing compiler-fact reader. There is no new custom
flags macro, synthetic enum, typedef, enum member, type substitution or
reader change. The attributes are guarded for metadata Clang C++; ordinary
C/C++ and native MIDL retain the original declaration tokens. In particular,
the existing `__midl`/`[v1_enum]` access-mask branch is unchanged.

The original header exactly matches selected SDK 10.0.28000.2705. Removing
only the 19 attribute guards conserves all original native declaration
bytes after newline normalization. The complete new post-MIDL patch
replays the entire header exactly; the recipe already selects all such
patches. `vdssys.idl` includes `virtdisk.h` and generates a normal-C++ include
of that same owner. Its MIDL-pass copies are not additional independently
consumed C++ enum definitions to annotate.

Actual Vhd and VirtualDiskService production scrapes succeed without the
19 emitter rows; Vhd emits all 19 native flags. This is native authoring,
not the already-native scope cleanup below. Complete actual-image parity
remains to be established by the ordinary candidate comparison.

The same standard compiler attribute also transfers the three existing
`COINIT`, `JOB_OBJECT_NET_RATE_CONTROL_FLAGS` and `PATHCCH_OPTIONS` flag
requests to their complete native `objbase.h`, `winnt.h` and `PathCch.h`
enum definitions. No function availability, result policy, parameter type,
member or storage changes accompany these transfers. That checkpoint left 57
`--enumMakeFlags` rows, not a claim that those 57 need new syntax.
Actual Com, Backup x86/x64/ARM64 and Shell x86/x64/ARM64 outputs bind exactly
one flag attribute to each owner, without adding scope. Backup is the actual
`winnt.h` traversal; JobObjects only traverses `jobapi.h` and `jobapi2.h`.
The pinned actual `b475` image confirms all 22 transferred enum identities
already exist: 21 have Int32 storage, while PATHCCH_OPTIONS has UInt32
storage. Current native bindings preserve those exact representations.

Seven further rows now move to existing native owners: `MINIDUMP_TYPE`,
`TASKDIALOG_FLAGS`, `MFT_ENUM_FLAG`, `PROPVAR_COMPARE_FLAGS`,
`PROPVAR_CHANGE_FLAGS`, `OPEN_AS_INFO_FLAGS` and `MOUSE_EVENT_FLAGS`.
The first six use the same guarded standard compiler attribute on the
complete native enum. The last changes its already-authored WinUser
synthetic declaration from `_Win32_Enum_` to `_Win32_FlagsEnum_`, retaining
the exact native member list, UInt32 storage and field/parameter associations.
It is not a new invented enum or another JSON restoration.

All six complete direct-header patches replay exactly. Removing only these
six guards and the one macro-name change conserves the previous complete
native headers after newline normalization. Actual Debug, Controls, Mf,
Variant, Shell and MenuRc consumers carry exactly one Flags fact and no
scope fact on every architecture. The two Variant enums use their common
binding; the other five have separate x86/x64/ARM64 bindings. All seven
storage representations match the pinned actual `b475` image: six Int32,
one UInt32. This makes 29 flag transfers in this continuation and leaves
50 emitter flag requests before the progress-flag transfer above; final
ordinary-image comparison remains pending.

## Historical SAL conservation audits

Ordinary `24b7` tooling and full-test jobs each report the same four
historical byte-audit failures in Audio, Imaging, MediaFoundation and
Service COM output tests. These reconstruct a single earlier SAL migration
but still compared it with today's availability-annotated IDL/header corpus.
The existing `ReadRecoveryBytes` helper already supplies the immutable
`a9a5406f` layer snapshot specifically for such audits. All four comparisons
now explicitly use that same snapshot and are named `HistoricalNativeEdits`;
every whole-byte, line-change, native retval and selected-site assertion
remains. Audio's two later result-policy additions are not part of that
earlier SAL snapshot; their independent result-policy coverage is unchanged.

All four strict historical audits pass. The existing native-flag
whole-image compatibility/conflict cases also pass on x86/x64/ARM64.
No assertion is disabled, no broad annotation-stripping mask is added,
and no production source or output correction is reverted to make the
historical audit pass. These fixture repairs receive no transfer credit.
Current production source remains subject to SDK patch replay, actual
consumer readback and the unmasked ordinary image comparison.

The later ordinary tooling run also exposed three architecture rows of the
PathOptions fixture whose extraction regex still expected an unguarded
`typedef enum`. The fixture now slices the exact guarded native declaration
and additionally checks one Flags attribute and no ScopedEnum attribute.
Its existing complete member count, native integer association, matching
sidecar byte-idempotence and conflicting substitution assertions remain.
All three targeted architecture cases pass; this is a fixture repair with
no sidecar-transfer credit.

## Last main-scraper module override

The explicit VerifierEnumerateResource module row outside
`libMappingsManual.rsp` now moves from `scraper.settings.rsp` to the complete
native `ULONG NTAPI` declaration in `avrfsdk.h`. The existing
`_Win32_ImportLibrary_("verifier.dll")` vocabulary matches the
[documented native export](https://learn.microsoft.com/en-us/windows/win32/api/avrfsdk/nf-avrfsdk-verifierenumerateresource).
The complete pinned SDK patch replays exactly, and the actual
ApplicationVerifier consumer still imports that exact name from
`verifier.dll`. The default library scanner is unchanged. This is one
additional native transfer, not a change to the 175 manual compatibility
rows or a new import-library mechanism.

## Ineffective function-like macro availability selectors

Another 941 availability rows are removed as ineffective legacy inputs, not
header transfers. Each selector names an actual function-like macro in the
selected SDK and current native header, across 48 owning headers. The
qualified actual `b475` image has no availability attribute for the selector,
its A/W variants or its native import name; the check covers methods,
types and fields, not just imported functions. Selectors with a separately
parsed declaration, configured remap, manual-module entry or compatibility
hold are not in this cleanup.

The control is ordinary run `47201942118`, WinMD artifact `15779413659`,
SHA256 `BC802B3C33CC2CC4C242FBD301DD4D1A19E2DDAE1A5C06F9FD36E0A53EE7FB8E`.
The [exact inventory](source-owner-interface-retirements.csv) records each
removed row, real native macro spelling and source owner. Examples include
AmsiResultIsMalware, BCRYPT_INIT_AUTH_MODE_INFO and the ordinary CommCtrl,
Vfw and windowsx message-wrapper families. No native macro, declaration or
functional metadata API is added or removed. An unprojected macro is not a
failed declaration-annotation reader; exposing a new functional API for it
would be a separate projection decision. Other unmatched selectors are
not presumed ineffective. Actual Controls x86/x64/ARM64 and Multimedia
consumer scrapes still succeed; final-image parity remains an ordinary-CI
comparison requirement.

Another 593 rows address unchanged native helper bodies rather than emitted
APIs: 237 MI helpers, 107 integer-safety helpers, 73 string-safety helpers
and 176 other SDK helper selectors. Every current native definition is
checked unchanged across 32 owners. The actual qualified `b475` image has
no corresponding type, method or field identity, including A/W alternatives.
These rows are separately inventoried as ineffective-input cleanup, not
593 header transfers. In particular, `PixelFormat` is not swept into this
cleanup: its actual field identity requires separate review.

Another 58 generic availability selectors are already represented by exact
native A/W declarations in six unchanged headers. Removing these redundant
generic rows preserves all effective native versions and imported libraries
in the actual Audio, Multimedia and Rpc consumers (200 binding occurrences).
These are already-native redundancies, not newly authored facts.

The current three RSP residues are **6 LastError / 565 availability /
175 manual libraries**. This cleanup is separate from the 171 composite-IDL
transfers and 16 already-native enum-scope redundancies below.

## Current cross-category inventory

The qualified-9709 counts below supersede the earlier mixed checkpoint
inventory; the pending WFP source delta is distinguished explicitly.
Counts are input records/occurrences, not unique APIs; properties can overlap.
None of these raw totals is a count of demonstrated reader gaps.

| Input | Current retained inventory | Classification and concrete boundary |
| --- | --- | --- |
| `autoTypes.json` | 436 records; 424 `NativeTypedef` properties (409 true, 15 false), 12 absent; 147 `CloseApi`, 223 invalid-value lists, 10 `AlsoUsableFor` properties | Mixed explicit nominal-projection/namespace choices and contextual lifetime semantics. Native storage/alias discovery already exists in `NativeTypedefs`; copying type-wide cleanup to borrowed and owned producers would be wrong. HMODULE from LoadLibrary and GetModuleHandle cannot share an inferred ownership claim. AlsoUsableFor requires compiler-resolved canonical-compatible aliases; matching width alone does not qualify every strict handle conversion. |
| `enums.json` | Qualified 9709: 269 records, 252 named producers, 17 use extensions, 1,859 explicit descriptors, 713 use records, 68 auto-population rules. Pending WFP: 244 named producers, 25 extensions, 1,796 descriptors; all other totals unchanged. | Ordinary native-owner authoring remains alongside precise closure/projection holds; these are not 269 unsupported annotations. Eight genuine producers now have locally qualified authoritative IDL/header carriers while retaining all 19 nominal-use sidecars. FONT_CLIP_PRECISION's non-SDK alias remains an emitter addition. Native member provenance, owner/include closure and storage require per-group proof; legacy aliases are not invented as SDK constants. |
| `functionPointerFixups.json` | Four alias pairs; two request pointer-level reduction | Current task generates four remaps/exclusions plus the two reductions. PTHREAD_START_ROUTINE/LPTHREAD_START_ROUTINE and the other exact pairs require whole alias/partition/public-name proof before retirement; generic callback SAL recovery alone is not that proof. No new callback annotation is needed. |
| `emitter.settings.rsp` | 1,243 rows: 11 type imports, 13 enum additions, no flag requests, 1,219 member remaps; 22 ComOutPtr occurrences | Mixed native/SAL/enum authoring and projection/compatibility decisions, including the non-SDK CLIP_DFA_OVERRIDE alias. Deferred field-relative counts and nine CLR exception selectors remain separate. No ContainsInteriorPointers rows remain here. The 13 enum additions are not all native enum-class facts. |
| `scraper.settings.rsp` | 542 remaps, 51 type overrides, 114 exclusions, nine auto-remap exclusions, plus two configuration options | Mixed native relationships and explicit compatibility policy. Native tag discovery is per translation unit; a partial-partition match is insufficient to delete global cross-partition routing. ABI namespace flattening, DWORD_PTR/UIntPtr projection and explicit exclusions are different from a missing native typedef. Its last explicit module override moved to the real avrfsdk owner above. |
| `ConstantsScraper.settings.rsp` | 614 rows: 15 attributes, 445 type overrides, 154 exclusions | Native constant-value/width authoring remains alongside deliberate constant-surface exclusions. HRESULT/NTSTATUS native type hints and address-family ushort overrides are concrete examples, not evidence that every row requires new syntax. |
| Namespace and external type identity | 2,259 namespace assignments; the 11 emitter type imports above | Projector/assembly ownership, including external WinRT contract identities. Do not invent C++ namespaces or native declarations to encode them. |
| Generated library scan and documentation | 26,376 scanned module rows; 90,502 documentation mappings | Scanner output remains the default, not a header migration target. Documentation routing is outside functional WinMD equivalence. |

Within the 519 availability rows, the 18 demonstrated exported-name/C++
overload cases, partial IRangeException/IResourceManager identities, missing
upstream generator sources and four conditional MSXML6 namespace cases
remain separate review categories. Missing IDL or a generated banner alone
is not an ingestion prohibition: genuinely shipped direct headers outside
the captured production MIDL queue are being re-evaluated under the existing
SDK patch rule. The 175 manual-module
rows remain 145 p2p, 27 CLR and three OPMXbox compatibility cases. The six
LastError entries are the explicit AllJoyn compatibility hold.
Unfinished supported authoring remains, so this is not a claim that the
remaining totals are the final minimal non-header set.

## Direct shipped generated-header owners

The complete copied-input production MIDL queue contains 407 actual outputs.
None of `azroles.h`, `CertAdm.h`, `certenroll.h`, `d2d1.h`, `d2d1_1.h`,
`d2d1_2.h`, `d2d1_3.h` or `d2d1effectauthor.h` is one of them.
These are genuinely selected-SDK shipped headers consumed directly by
Authorization/Authorization.UI, Certificates and Direct2D, not restored
compatibility copies or AdditionalHeaders. Applying the existing
[ingestion rule](../../sdk_patches.md#patch-format-and-validation), their
generated banners do not forbid direct SDK-ingestion patches.
Missing upstream generator sources remain porting-provenance notes:
no absent OS XML/IDL generator is claimed to have been edited.

This group retires 204 exact availability rows: 34 Azroles, seven CertAdm,
86 CertEnroll and 77 D2D. Every prior effective version and qualified
interface GUID is covered. Guarded C++ annotated forward declarations
retain every prior native-header byte; all eight complete pinned patches
replay byte-exactly under the actual production queue. The existing
post-MIDL wildcard already selects them; the project recipe is unchanged.
Actual configured consumer modes produce 204 exact native GUID/version
bindings. Matching repeated preprocessing carriers remain one final fact;
the existing forward-declaration fixture now covers repeated inclusion
outside the native interface guard. All 134 availability mechanism cases
pass. No new vocabulary or production tooling is introduced.

That checkpoint contained 834 whole native-input transfers, 74 native
redundancies and 1,534 ineffective-input retirements, plus the mixed font
transfer. Availability had 1,166 rows. The refreshed original 713
generated-owner cohort consists of the 127 Azroles/certificate facts just
moved and 586 further admissible direct-header facts still requiring
authoring and actual-consumer qualification. Across the complete retained
typed-owner matrix, 601 rows in 54 owners are admissible, eight require
actual queued/composite-IDL identity review, and 26 lack complete native
identity/owner evidence. These are unfinished work and distinct evidence
categories, not 635 proven reader limitations.

## Completing the admitted shipped-owner cohort

The remaining 601 admissible availability facts now have native owners in
54 selected-SDK shipped headers, including the WinRT, COM+, Active Directory,
Fax, Tablet, Task Scheduler, WIA and synchronization families. Complete
production ownership still places all 54 outside the 407-output MIDL queue;
available but unqueued IDLs are not silently reclassified as queued outputs,
nor are SDK-ingestion patches described as edits to separate upstream generators.
The existing post-MIDL wildcard selects every complete pinned patch without
changing the project recipe.

All 54 complete patches replay byte-exactly from the selected SDK. Every
previous native byte is conserved outside the new guarded compiler prefixes.
All four configured consumer modes succeed across 43 scoped partitions;
readback verifies 601 exact GUID/version facts in 699 actual bindings.
Alternative WIA header sites share facts rather than receiving duplicate
transfer credit. These are scoped consumer scrapes, not an additional complete
reference/candidate SDK generation or a claim that every fact has four
independently generated architecture bindings.

The same direct-owner rule also applies to the actual named native enum
`tag_IdentityUpdateEvent` in `IdentityProvider.h`. Its existing
`[[clang::flag_enum]]` compiler-forward form replaces one emitter Flags row,
without introducing a synthetic enum, changing Int32 storage or reordering
the eight native values. Actual generated C# carries Flags before emitter
sidecars. Three genuine-source target fixtures and eight existing native
storage cases pass; its two parameter-association rows remain separate work.

The continuation now has **1,436 whole native-input transfers**, 74 native
redundancies and 1,534 ineffective-input retirements, plus the separate mixed
font transfer. Current RSP residue is **6 / 565 / 175**. Enum JSON remains
269 records / 1,876 members / 721 uses; emitter residue is now **1,305 rows**
(13 additions, 23 Flags rows, 1,258 member remaps and 11 imports).
All original 713 generated-owner facts have native authoring and actual
fact-level consumer readback; across the old 899-row typed-owner matrix,
eight queued/composite-IDL cases and 26 incomplete identity cases remain.
The latter include non-GUID native types: failure of a GUID-oriented
catalog match is not proof of missing native identity or a reader limitation.
The wider residue still includes ordinary unfinished source authoring.

Scoped builds retain cross-partition warnings for `in_addr`, `in6_addr`,
`sockaddr` and `timeval`, varying by mode. The warning audit now reproduces
all four against both the actual full-CI 952386 WinSock binding and the local
binding: each has the four correctly named native records and no raw-tag
record. `CheckCrossPartitionRemapConsistency` scans entire public lines and
misreads `const struct tag` inside inline `NativeTypeName` string arguments
on methods/delegates as C# record declarations. These are concrete verifier
false positives, not evidence that these 62 changed owners lost typedef
discovery. No includes, global remaps, production fix or empty integrity
scratch directory were added. Raw warnings and exact scanner-replay evidence
remain preserved. Ordinary run `47273072417` evaluates published 952386,
not this subsequent group; final-image qualification remains pending.

## Source-coupled positional fallback repair

The actual 952386 tooling artifact `15813537579` retains 1,173 passing cases
and one failure: the unchanged
`CoreLifetimeInventory_AndNativeResultMigrationRemainHeaderOwned` guard.
Its diagnosis is a missed dependent production edit, not stale test ownership:
the 33-line d2d1 availability prefix moved the existing anonymous interpolation
enum from line 90 to line 123, but its retained RSP remap still selected L90.
The actual generated binding in artifact `15812383766` exposes eight loose
constants instead of `D2D1_INTERPOLATION_MODE_DEFINITION`.

The exact fallback is corrected from
`__AnonymousEnum_d2d1_L90_C1=D2D1_INTERPOLATION_MODE_DEFINITION` to
`__AnonymousEnum_d2d1_L123_C1=D2D1_INTERPOLATION_MODE_DEFINITION`.
All tracked retained RSPs were checked: there are ten line/column anonymous
selectors, and d2d1 is the only owning header changed across 952386 and 5b06.
The other nine selectors belong to unchanged dwrite, ObjIdl and WinUser owners;
no unrelated selector is rewritten. This repairs a retained naming fallback,
not a native transfer or a new annotation mechanism.

The unchanged guard and a genuine-header, actual-scrape/final-WinMD fixture
pass four cases. The three-target fixture uses the real declaration at its
actual filename/line and the retained production remap; it preserves Int32
storage and all eight ordered native names/values 0 through 7. Original
failing hosted evidence is retained. The published head remains unqualified,
and no full SDK generation, extra gate or reader redesign was introduced.

## Queued XML owner and manual VDS boundary

Four further availability facts now belong to their actual queued
`MsXml6.Idl` owner: `IXMLHTTPRequest2`/`2Callback` retain Windows 8 and
`IXMLHTTPRequest3`/`3Callback` retain Windows 8.1. The guarded forward
declarations preserve the header's optional `MSXML6` namespace. The complete
pinned pre-MIDL patch replays exactly; both import and `#include` IDL
dependencies are converted. The captured 407-output queue has only one
affected XML output, `MsXml6.h`. Actual production readback verifies all
four GUID/version identities after removing their RSP entries.

Regeneration is not described as byte-equivalent. All 3,104 changed physical
lines are classified: 1,293 replace nonstock `_Out_retval_` with stock `_Out_`
while preserving authoritative native `[retval]` comments; 1,723 add MIDL
C-vtable `This` input annotations; 59 expose the existing native IDispatch
`cNames` range; and 29 transport explicit native `[unique]` input optionality.
The existing six C/C++/three-target final-WinMD guards and an actual paired
comment/SAL scrape retain canonical retval facts. These native regeneration
effects are not additional annotation-transfer credit; ordinary-image
comparison must still expose their actual output.

The paired VDS attempt instead exposes a consumer/ownership boundary.
`VirtualDiskService/main.cpp` includes `vds.h` and explicitly excludes
`vdshwprv.h`; listing the latter in `--traverse` does not include it.
`IVdsAdmin`, `IVdsHwProviderPrivate`, `IVdsHwProviderPrivateMpio` and
`IVdsProviderPrivate` come from retained `manual/VirtualDiskService.cs`.
Their exact GUIDs and Windows Vista versions are already authored there
and appear once in the retained actual metadata. Their four redundant RSP
entries are removed as **manual-input redundancies**, not native transfers.
Their attempted native IDL/patch/header edits are removed from publication
and retained as a failed-transfer repro; the four manual declarations remain
unchanged. Native adoption requires admitting that separate header without
duplicating the public VDS surface, not new annotation vocabulary.

The captured queue/include audit visits 550 IDL sources with no unresolved
IDL imports/includes: the three private VDS fragments affect only
`vdshwprv.h`. Its 50 native-unique SAL changes and 32 previously authored
availability forwards are retained with the unpublished repro, not claimed
as this change's output or credit.

The continuation now has **1,440 whole native-input transfers**, 74 native
redundancies, **4 manual-input redundancies**, and 1,534 ineffective-input
retirements, plus the separate mixed font transfer. RSP residue is
**6 / 557 / 175**. The wider residue still includes unfinished supported
authoring; this is not a minimal-residue or completed-continuation claim.

Run `47273072417` has now finished unqualified. Its emitted build-WinMD
artifact is `15813884896`, SHA256
`AF5EC787A6B9E9705B85C99CE894A9DCA136428429FC9C0FC9483D67CB2150A1`;
the unchanged-tool complete API dump SHA256 is
`C11B795C91B4F429A58D4038125E39CB85F974DEE42E65E01821E374BCF5241F`.
Both retained tooling cohorts have the same sole D2D guard failure
(1,093/1,094 emitter cases; 17/17 utility and 63/63 scraper cases).
No later integrity/package or hosted API-comparison result is claimed.
The actual image confirms the missing D2D enum and eight added loose globals.
All previous cumulative changes remain; the other new output consists of
43 reviewed native-use changes, 43 corresponding associations and the three
source-reviewed map-mode aliases. The SDK-patch job is cancelled with no
passing TRX. No retry, timeout change or CI repair is included.

## Declspec, macro and remapped native owners

Sixteen more actual native availability facts cover **18 complete RSP input
rows** across seven shipped, directly consumed headers outside the captured
407-output production MIDL queue. This is existing-vocabulary authoring, not
a reader change or a new generated-header exception.

The first eight facts cover three `RTWorkQ.h` `DECLSPEC_UUID` interfaces,
three `TextServ.h` interfaces, and the two actual native underscore-tagged
Fax callback interfaces. The projected `IFaxAccountNotify` and
`IFaxServerNotify2` identities are respectively
`B9B3BC81-AC1B-46F3-B39D-0ADC30E1B788` and
`EC9C69B9-5FE7-4805-9467-82FCD96AF903`, not the different excluded bare SDK
interfaces. Both source-name and projected-name selector spellings are
removed. Removing only the latter left actual legacy availability attributes
in the consumer, so those two additional rows are counted as input transfers,
**not two additional native facts**. `IRicheditUiaOverrides` genuinely has
no GUID; its native declaration, inheritance and all three architecture
bindings establish identity without inventing one.

The next eight facts cover seven `DECLARE_MAPI_INTERFACE_` WAB owners and
the plain `IXMLGraphBuilder` interface. Their absence from a UUID-attribute-only
owner catalog or an incomplete local generated-file set was not a reader gap.
The existing native `DEFINE_GUID` declarations retain the two actual IIDs for
`IWABExtInit` and `IXMLGraphBuilder`; the other six WAB interfaces retain their
actual lack of GUIDs. Four new complete SDK-version-pinned patches are selected
by the existing post-MIDL wildcard, without changing production admission.

All seven complete patches replay exactly against SDK 10.0.28000.2705 with
the captured production queue. Every pre-existing native header byte survives.
Actual scoped production scrapes cover crossarch, x86, x64 and ARM64
configurations; readback verifies 22 native bindings across seven generated
files with no surviving legacy availability attribute on the sixteen targets.
The complete generated-source comparison retains native signatures, type
names, inheritance, declaration order, field layouts and all unrelated
attributes. Apart from the explicitly moved attributes, it exposes three
physical `WabDefs.h` anonymous-union `NativeTypeName` locations moving
`834 -> 841`, `974 -> 981` and `1239 -> 1246`, all at column 5. Their original
union declaration bytes, CLR fields/types and storage are unchanged; no
retained scraper/emitter positional selector refers to these locations.
`Media.DShow.Xml` also drops its now-unused `System.Runtime.Versioning`
using. These are explicitly classified generated-source differences, **not
normalization or waivers of the ordinary WinMD/API comparison**.

The continuation now has **1,458 whole native-input row transfers**, 74 native
redundancies, 4 manual-input redundancies and 1,534 ineffective-input
retirements, plus the separate mixed font transfer. RSP residue is
**6 / 539 / 175**; other category counts are unchanged. Ten typed availability
selectors remain: three effective queued/multi-owner selectors and seven
historically ineffective date rows still requiring source review. The other
529 availability rows and other categories retain unfinished classifications
and authoring. This is neither a minimal-residue nor completed-continuation
claim. Focused source/consumer qualification is complete for this cohort;
its actual ordinary emitted image and cumulative API effects remain pending.

## Queued and distinct qualified interface owners

Three more complete availability selectors now cover **five qualified types**,
with **four newly authored native facts** and one already-native fact preserved.
Bare-name coverage was not treated as sufficient:

| Selector | Exact native identity and owner | Effective version |
|---|---|---|
| `IAMFilterGraphCallback` | DirectShow, `IUnknown` base; native `EXTERN_GUID` `56a868fd-0ad4-11ce-b0a3-0020af0ba770`; CPP-quoted definition in `axextend.idl` | `windows5.0` |
| `IResourceManager` | DirectShow, `IUnknown` base, `56a868ac-0ad4-11ce-b03a-0020af0ba770`, `axextend.idl` | `windows5.0` |
| `IResourceManager` | DistributedTransactionCoordinator, `IUnknown` base, `13741d21-87eb-11ce-8081-0080c758527e`, shipped `TxDtc.h` | `windows5.0` |
| `IRangeException` | WindowsSync, `IUnknown` base, `75ae8777-6848-49f7-956c-a3a92f5096e8`, shipped `winsync.h` | `windows6.1` |
| `IRangeException` | MsHtml, **`IDispatch`** base, `3051072d-98b5-11cf-bb82-00aa00bdce0b`, existing native `MsHTML` owner unchanged | `windows6.1` |

Two forwards are authored in the existing original-IDL prefix of `axextend.idl`.
Actual production MIDL regeneration uses **one root, `strmif.idl`**, and 22
converted import/include dependencies. Removing only those two exact new
forward lines restores the complete prior `strmif.h` byte-for-byte; this cohort
introduces no additional SAL regeneration changes. `TxDtc.h` and `winsync.h`
are shipped direct consumers outside the captured production regeneration
queue, so their existing complete post-MIDL patches remain the ingestion
owners. No upstream generator-source edit is claimed. All three complete
SDK-version-pinned patches replay exactly.

Actual crossarch, x86, x64 and ARM64 consumer configurations pass. Native-only
readback verifies all five namespace/GUID/base/version identities across four
complete generated files without a matching legacy date on any target.
`IAMFilterGraphCallback` retains its existing native GUID constant rather
than acquiring a synthetic record GUID attribute; its native calling
conventions are unchanged. All pre-existing native declaration bytes survive.

The complete generated-source comparison separately retains four physical
`strmif.h` anonymous-record coordinates: `5659:36 -> 5661:36`,
`5661:24 -> 5663:24`, `5666:24 -> 5668:24` and
`23997:5 -> 23999:5`. Original declaration bytes, CLR identities and storage
are unchanged, and no retained positional remap refers to these locations.
`DTC.cs` drops one now-unused `System.Runtime.Versioning` using. These are
classified source differences, not an ordinary WinMD/API comparison mask.

The continuation now has **1,461 whole native-input row transfers**, 74 native
redundancies, 4 manual-input redundancies and 1,534 ineffective-input
retirements, plus the separate mixed font transfer. RSP residue is
**6 / 536 / 175**. The seven remaining typed date rows lack availability in
the prior actual output but still require final-owner review: raw scraped C#
does contain legacy dates for `IUnknown` and the three shader-reflection
types. They are not established scraper gaps or automatically safe native
date transfers. The other 529 availability rows and other categories retain
unfinished authoring. This cohort is locally source/consumer-qualified;
ordinary emitted-image and cumulative API qualification remain pending.

## Source-coupled synchronization conservation guards

Ordinary `15a` run `47281663351` reports two failures among 1,100 emitter
tooling cases. Both are unchanged synchronization whole-header guards whose
frozen parent predates the new availability prefixes: 53 forwards in
`winsync.h` and eight in `syncregistration.h`. The four-fact local cohort above
adds the remaining `IRangeException` forward, bringing those exact owner sets
to 54 and eight. This is a source-coupled fixture regression, not evidence of
changed synchronization method contracts.

The guards now independently derive the complete allowed forward identities
from **frozen original native MIDL definitions intersected with frozen
`supportedOS.rsp` Windows 7 rows**. They require the exact guarded helper
prefix, no extra or missing forwards, and the same versions. After validating
only that new prefix, they still compare every remaining native byte with
the original header plus exactly the existing 35 `_COM_Outptr_` additions.
All sidecar, direction, parameter storage and final metadata assertions remain
unchanged. The existing five-case synchronization fixture passes, including
all three final-metadata target architectures. No reader, CI timeout,
ordinary comparison mask or full SDK generation is added.

## Actual emitted 15a checkpoint

Ordinary run `47281663351`, attempt 1, completed **emitted but unqualified**.
Its build-WinMD artifact `15819820721` contains the 24,205,824-byte image
with SHA256
`45AF8DA16A70E90BEC71FBDA00F4FB54D44C5C1C8296B67A5B6EFBE6CC31D59D`.
The unchanged WinmdUtils complete dump contains 35,385 types and has SHA256
`2502391DB85ECBA78DEFF727B325CF1974334895242ADB630241AB8006DE4192`.
These are actual `15a` outputs, not the later local native-owner cohort.

All three architecture scrapes, metadata emission, package creation and
sample builds succeeded. Both retained tooling cohorts report the same two
synchronization conservation failures above: 1,098/1,100 emitter cases,
17/17 utility and 63/63 scraper cases. The full-test command stopped there;
no later Windows.Win32 integrity success is claimed. The SDK-patch job
explicitly exceeded its unchanged 40-minute execution limit, without a final
passing TRX. Comparison dependencies and the migration aggregate failed
closed; no hosted complete API artifact was produced. Complete cumulative
API classification remains the coordinator's independent accounting task.

Independent cumulative accounting now retains all 4,250 preceding nondefect
records, removes exactly the 17 D2D regression records, and adds **11
`Optional` facts across seven MSXML methods**: 4,261 records / 4,221 unique.
The complete unnormalized 6,726-byte incremental patch has no other
signature, storage, availability or retval changes. Its restored D2D enum,
eight members and removed eight loose globals confirm the source-selector
repair in the actual image, not just a fixture.

All seven corresponding method declarations below are byte-identical to
selected-SDK `MsXml6.Idl`; the four authored availability forwards do not
change them. Each newly visible caller-nullability fact has explicit native
`[unique]` ownership, not a dereferenced-result or blanket pointer default:

| Exact native use sites | Unchanged native IDL attributes | Physical regenerated sites |
|---|---|---|
| `IXMLHTTPRequest2::Open::{pwszUserName,pwszPassword,pwszProxyUserName,pwszProxyPassword}` | Each `[in, string, unique] const WCHAR *` | 12: four parameters in C++, its C vtable and the inherited HTTP3 C vtable |
| `IXMLHTTPRequest2::Send::pBody` | `[in, unique] ISequentialStream *` | 3, with the same inherited C materialization |
| `IXMLHTTPRequest2::SetRequestHeader::pwszValue` | `[in, string, unique] const WCHAR *` | 3, with the same inherited C materialization |
| `IXMLHTTPRequest2::GetCookie::pwszName` | `[in, unique, string] const WCHAR *` | 3, with the same inherited C materialization |
| `IXMLHTTPRequest3::SetClientCertificate::{pbClientCertificateHash,pwszPin}` | `[in, unique, size_is(cbClientCertificateHash)] const BYTE *`; `[in, string, unique] const WCHAR *` | 4: two parameters in C++ and C |
| `IXMLHTTPRequest3Callback::OnClientCertificateRequested::rgpwszIssuerList` | `[in, string, unique, size_is(cIssuerList)] const WCHAR **` | 2: C++ and C |
| `IXMLHTTPRequest3Callback::OnServerCertificateReceived::rgServerCertificateChain` | `[in, unique, size_is(cServerCertificateChain)] const XHR_CERT *` | 2: C++ and C |

The **29 physical regeneration lines are eleven logical parameter facts**,
not 29 emitted additions or extra native-authoring transfers. The native
buffer counts and parameter storage remain unchanged in the actual image.

The local repaired synchronization fixture passes all five existing cases;
eight additional dependent service/audio native and final-metadata cases
also pass. These bounded results do not turn the failed `15a` run green.
Source PR 2365, accepted contract PR 2402 and immediate parent `4390` were
freshly revalidated unchanged before normal publication. No CI limits,
manual dispatch, retry, extra full SDK generation or lower stack change is
included.

## Remaining native enum Flags owners

The final **23 `--enumMakeFlags` rows** are resolved as 22 effective native
transfers and one ineffective singular selector. This is the complete
remaining Flags cohort, not a smaller pilot. Every real enum retains its
complete selected-SDK declaration, existing MIDL tag and existing name
remap. Compiler-native `[[clang::flag_enum]]` forwards carry the fact;
no new vocabulary, enum renaming, reader change or synthetic enum is added.

| Authoritative owner | Existing enum names |
|---|---|
| `axextend.idl`, through actual `strmif.idl` regeneration | `ADVISE_TYPE`, `REG_PINFLAG` |
| `amstream.idl` | `AMMSF_MMS_INIT_FLAGS`, `AMMSF_MS_FLAGS`, `AMMSF_RENDER_FLAGS`, `OUTPUT_STATE` |
| `DbgProp.idl` | `DBGPROP_ATTRIB_FLAGS`, `DBGPROP_INFO` |
| `ddstream.idl` | `DDSFF_FLAGS` |
| `HLink.Idl` | `HLBWIF_FLAGS`, `HLFNAMEF`, `HLNF` |
| `bdaiface.idl` | `KSPROPERTY_IPSINK` |
| `Mfidl.idl` | `MF_RESOLUTION_FLAGS` |
| `mmstream.idl` | `MMSSF_GET_INFORMATION_FLAGS` |
| `opmapi.idl` | `OPM_HDCP_FLAGS` |
| `DocObj.Idl` | `PRINTFLAG` |
| `activprof.idl` | `PROFILER_EVENT_MASK`, `PROFILER_HEAP_ENUM_FLAGS`, `PROFILER_HEAP_OBJECT_FLAGS`, `PROFILER_HEAP_OBJECT_RELATIONSHIP_FLAGS` |
| Shipped direct `winsxs.h`, outside the captured production MIDL queue | `ASM_BIND_FLAGS` |

The retirement CSV records every exact native tag. All eleven complete
original-IDL patches replay against the pinned SDK and survive actual
production-switch MIDL with **41 converted import/include dependencies**.
The five newly selected pre-MIDL patches also appear exactly once in the
evaluated recipe. The complete direct `winsxs.h` patch replays byte-for-byte
with ownership derived from the complete input tree. Its missing upstream
generator is a porting-provenance note, not a claimed generator edit.

Four configured production scrape modes yield **36 bindings / 22 names**,
each with exactly one native Flags fact, unchanged enum storage, ordered
members/values and other attributes. All 22 storage types and complete
ordered member/value sets independently match the actual retained `b475`
image. `HLNF=uint` remains necessary and is preserved; this is not a storage
migration. Existing ordinal values in `OUTPUT_STATE` and
`KSPROPERTY_IPSINK` are unchanged: this transfers their previous Flags
interpretation rather than independently reinterpreting native ordinals.
The three-target fixture compares final WinMD bytes against an independent
legacy Flags control while checking each complete original SDK declaration.
It preserves the UInt32 override for `HLNF`; the other 21 have Int32 storage.
All **106 existing enum/result-header cases pass**. No retained positional
anonymous remap in the global or affected partition settings refers to the
changed owners. Existing raw WinSock remap-cache warnings remain visible;
the cohort changes neither network typedefs/includes nor those remap owners.

Six generated headers conserve every previous byte after removing only the
new exact compiler-forward prefix. Five require **179 physical regeneration
replacements**, exhaustively classified without discarding raw differences:

| Generated owner | `/sal_local` This-input additions | Explicit native-unique parameter spellings | Existing unique typedef spellings |
|---|---:|---:|---:|
| `DbgProp.h` | 5 | 4 remote/proxy forms | 0 |
| `ddstream.h` | 25 | 0 | 0 |
| `HLink.h` | 33 | 80, representing 40 logical C++ parameter sites | 5 |
| `mmstream.h` | 20 | 0 | 0 |
| `activprof.h` | 7 | 0 | 0 |

All **40 logical HLink sites across 23 methods** match the following explicit
`[in, unique]` declarations byte-for-byte in unchanged selected-SDK
`HLink.Idl`. They are caller-nullability facts, not blanket pointer defaults:

| Native owner and method | Exact parameters |
|---|---|
| `IHlink::SetHlinkSite` | `pihlSite` |
| `IHlink::SetMonikerReference` | `pimkTarget`, `pwzLocation` |
| `IHlink::SetStringReference` | `pwzTarget`, `pwzLocation` |
| `IHlink::SetFriendlyName` | `pwzFriendlyName` |
| `IHlink::SetTargetFrameName` | `pwzTargetFrameName` |
| `IHlink::Navigate` | `pibc`, `pibsc`, `pihlbc` |
| `IHlink::SetAdditionalParams` | `pwzAdditionalParams` |
| `IHlinkSite::OnNavigationComplete` | `pwzError` |
| `IHlinkTarget::SetBrowseContext` | `pihlbc` |
| `IHlinkTarget::Navigate` | `pwzJumpLocation` |
| `IHlinkTarget::GetMoniker` | `pwzLocation` |
| `IHlinkTarget::GetFriendlyName` | `pwzLocation` |
| `IHlinkFrame::SetBrowseContext` | `pihlbc` |
| `IHlinkFrame::Navigate` | `pbc`, `pibsc`, `pihlNavigate` |
| `IHlinkFrame::OnNavigate` | `pimkTarget`, `pwzLocation`, `pwzFriendlyName` |
| `IHlinkFrame::UpdateHlink` | `pimkTarget`, `pwzLocation`, `pwzFriendlyName` |
| `IHlinkBrowseContext::Register` | `piunk`, `pimk` |
| `IHlinkBrowseContext::GetObject` | `pimk` |
| `IHlinkBrowseContext::SetBrowseWindowInfo` | `phlbwi` |
| `IHlinkBrowseContext::SetInitialHlink` | `pimkTarget`, `pwzLocation`, `pwzFriendlyName` |
| `IHlinkBrowseContext::OnNavigateHlink` | `pimkTarget`, `pwzLocation`, `pwzFriendlyName` |
| `IHlinkBrowseContext::UpdateHlink` | `pimkTarget`, `pwzLocation`, `pwzFriendlyName` |
| `IHlinkBrowseContext::Clone` | `piunkOuter` |

The five typedefs are already explicitly `[unique]` in the same original
IDL: `LPENUMHLITEM`, `LPHLITEM`, `LPHLINKBROWSECONTEXT`, `LPHLBWINFO` and
`LPEXTENSIONSERVICES`. Regeneration adds their `__RPC_unique_pointer`
spelling; it does not author new pointer contracts. Physical C/C++/proxy
materializations are not counted as separate annotation transfers or
predicted final-image additions. Whole ordinary-image accounting remains
pending and must retain any actual downstream effects.

`OBJECT_ATTRIB_FLAG` is absent from both actual prior `b475`/`15a` output and
generated consumers. The already-present native enum is instead
`OBJECT_ATTRIBUTE_FLAGS`, with unsigned-int storage in `shared/ntdef.h`.
Only the stale singular Flags row and its unused `OBJECT_ATTRIB_FLAG=uint`
override are removed; the plural enum is unchanged. These are **two
ineffective-row retirements**, not a reader gap, storage correction or
additional native transfer.

The continuation count advances from 1,461 to **1,483 whole native-input
row transfers**, with 74 native redundancies, four manual-input redundancies
and **1,536 ineffective-input retirements**, plus the separate mixed font
transfer. The three RSP residues remain **6 / 536 / 175**. Emitter residue is
now **1,282 rows: 13 additions, zero Flags rows, 1,258 member remaps and 11
imports**. The scraper has **718 active rows**, including 51 type overrides,
114 exclusions, nine auto-remap exclusions, 542 remaps and two configuration
inputs. These are local source/consumer and focused final-metadata proofs;
they do not claim a green ordinary CI run or full SDK/API equivalence.

The dependent Audio SDK replay initially fails its unchanged complete-byte
`strmif.h` assertion: its selected patch inputs omit `devenum.idl` and
`vmrender.idl`, although both already belong to its 33-source import/include
closure. Falling back to stock SDK copies drops the existing availability
prefixes for `ICreateDevEnum` and sixteen VMR interfaces: exactly 23 physical
lines. The new Flags forwards are identical. Selecting these two original-IDL
patches repairs the source-coupled fixture without changing production inputs,
native declarations, the 33-source closure gate or complete-header/ABI checks.
The repaired Audio case passes in 74.471 seconds; the other two bounded
dependent SDK cases already passed (MediaFoundation, 91.418 seconds; shipped
proofs, 3.942 seconds). This is not a full SDK-suite result and does not
diagnose or resolve the separate hosted execution-limit blocker.

### Complete WSD factory/XML availability

The remaining **17 WSD factory/XML export dates** now precede their actual
native prototypes in six queued original-IDL owners. These prototypes split
`HRESULT WINAPI` and the function name across consecutive `cpp_quote` lines;
earlier bounded exporter discovery missed that authored shape. The existing
reader and availability vocabulary already handle it; no reader change,
new annotation or sidecar fallback is required.

| Original-IDL owner | Export dates transferred |
|---|---:|
| `Wsdattachment.idl` | 1 |
| `Wsdbase.idl` | 4 |
| `Wsdclient.idl` | 3 |
| `Wsddisco.idl` | 4 |
| `Wsdhost.idl` | 3 |
| `Wsdxml.idl` | 2 |

`WSDCreateDeviceProxy2`, `WSDCreateDiscoveryProvider2`,
`WSDCreateDiscoveryPublisher2` and `WSDCreateDeviceHost2` retain
`windows6.1`; the other thirteen retain `windows6.0.6000`. The exact
identities and retired rows are recorded in
`source-owner-interface-retirements.csv`. All six complete pinned pre-MIDL
patches replay against SDK 10.0.28000.2705. Six real MIDL roots use a
21-source converted import/include closure, including the actual imported
`wincrypt.idl` dependency that the output catalog intentionally excludes.
Every generated header byte is identical to predecessor
`e12b5a4aa7b4136880b00b3cc2cdc853de3463a8` after removing only the seventeen
new function prefixes: no declaration, GUID, interface date, SAL, native
storage or ABI change is hidden by normalization.

The first scratch replay used mixed-case command-input basenames and
therefore changed MIDL guard/implicit-interface/anonymous-tag spellings.
That replay was rejected and its raw differences retained. Using the
existing lower-case production-style command spelling conserves every
other byte without changing a reader remap. The retained
`__MIDL___MIDL_itf_wsdxml_0000_0000_0001=WSDXML_OP` mapping still names
the actual production enum; no retained WSD line/column selector needs
updating.

All four real `WebServicesOnDevices` production scrapes pass: crossarch,
x86, x64 and ARM64. Complete actual common-output readback finds exactly
one direct availability attribute and one native transport fact for
each of the seventeen functions, with unchanged `wsdapi.dll`, entrypoint
and disabled error capture. The three-target final-WinMD fixture passes
**3/3**, retaining complete genuine referenced SDK type definitions,
original pointer identities and exact full metadata bytes versus the
independently frozen legacy facts. Its initial missing-dependency control
failures were fixture-scope errors, not a production reader gap. The
fixture retains only the factory/reference closure, not unrelated SDK
exports or fabricated opaque types; SDK/replayed declarations must have
identical return and parameter syntax. The other existing availability
controls pass **40/40**. Neither these checks nor the scoped MIDL replay
are a new complete SDK generation or a passing ordinary CI result.

Continuation totals are now **1,500 whole native-input row transfers**,
74 native redundancies, four manual-input redundancies and 1,536
ineffective-input retirements, plus the separate mixed font transfer.
The RSP residues become **6 LastError / 519 availability / 175
manual-library**; enum JSON, HANDLE/autoTypes, callback, emitter and
scraper counts are unchanged.

The refreshed availability inventory still distinguishes seven typed
rows without a fact in retained actual output, 281 other rows without
a matching output fact, 230 previously imported-method rows and the
nonimported `IsVolumeSnapshotted` row. Of those imported rows, **144
P2P selectors** consume the retained `RecompiledIdlHeaders/um/p2p.h`
compatibility header: the selected SDK ships neither `p2p.h` nor
`p2p.idl`. They are not ordinary selected-shipped-header transfers.
Their provenance and semantic ownership remain explicit review work,
not a reader-feature count or permission to resurrect removed SDK input.

## Dependent SDK replay repair after dfab

Ordinary run `47304519857` at
`dfab8935e4235f68c0a42cd47ea5f387f3d9d478` completes the SDK suite with
**175 executed / 170 passed / 5 failed / zero timed out**. Three bounded
local reproductions retain the complete actual `dwrite.h`, `callobj.h`
and `wincodec.h` outputs and raw unnormalized differences. These identify
three source-coupled fixture defects, not missing annotation vocabulary:

| Fixture | Complete raw difference | Repair |
|---|---|---|
| DirectX | The existing 29-line DWrite helper/availability prolog is absent. | Select the existing pinned `post-midl/dwrite.h.patch`. |
| Service, three targets | Exactly 56 paired C-vtable lines omit `__RPC__in`; every other byte matches. | Match production's `/sal /sal_local`, retaining the complete-header assertion. |
| Imaging | Three inherited `IWICStream` parameter annotations disappear: `IStream::Commit`/`STGC`, `LockRegion`/`LOCKTYPE`, and `Stat`/`STATFLAG`. | Apply the existing exact-case `pre-midl/ObjIdlbase.Idl.patch`, convert that imported SDK source instead of its stock copy, and stage the genuine shared annotation helper. |

The Imaging dependency already belongs to the unchanged **22-source**
import/include closure. Its original input comes directly from the
selected SDK, and its complete patched bytes are checked against the
current authored IDL. The fixture's original three-root/four-direct-owner
historical-byte guards remain unchanged; the later-added imported IDL
does not exist in that fixture's introduction parent. Patch selection
uses the recorded owner casing, while the actual three MIDL command
basenames retain their existing lower-case spellings.

All five originally failing SDK cases now pass in bounded runs: DirectX,
all three Service targets, and Imaging including its three-target native
consumer checks. Complete generated-header comparisons, queued-owner
rejections, native declarations and closure assertions remain intact.
The raw failing controls and intermediate fixture-staging failures are
retained separately. No production input, reader, helper, workflow,
timeout, native fact or retirement count changes in this repair, and no
additional full SDK suite or generation is claimed.

## Actual emitted dfab checkpoint

The same ordinary run succeeds at all three production scrapes,
build/test/package and target-baseline/API comparison. Its independently
verified final image `15831141256` has SHA256
`C3532F77CE17CC6D8240CEAAC8C8315273CAD492A016110E9147373664B572A3`;
the complete API SHA256
`174D53A77548F285D0DA0E4FD99D8C6CCFE5295303093402DBF1171C0A9CA919`
matches the hosted dump. OLD4390-to-dfab accounting is **4,301 records /
4,261 unique**, preserving all 4,261 preceding records with multiplicity
and adding exactly **40 Optional facts across 23 HLink methods**, with
zero removed or unclassified records. The exact entity set equals the
unchanged-native-`[unique]` matrix above: IHlink 11, IHlinkBrowseContext 14,
IHlinkFrame 10, IHlinkSite 1 and IHlinkTarget 4.

The entire 8,127-byte incremental API patch contains only those Optional
changes. All 35,385 type variants, enum-definition storage, `HLNF=uint`
and fourteen prior signed-use corrections remain unchanged. The final
22 Flags and 17 WSD transfers therefore now have actual-output
preservation evidence, not merely scoped expectations. The coordinator
retains the complete classified CSV, SHA256
`43411F9A0114A7E6EAA685ADD410C3EF0A102E94FD4B9C79CBD49D22A8AEAC9B`,
and JSON, SHA256
`5D1703A2FDD9977ACF7229665DB66C09A7AB2FC6370806D3DD24B75D756FD211`.
Actions used checkout `e65c9d47dc85dfcab81649f5ea7660455e0fa5e0`
and the unchanged synthetic comparison base; the PR parent remains4390.

**This is emitted, not qualified.** The SDK failures above and cancelled
standalone Tooling job make migration qualification fail closed. The
Tooling check annotation explicitly says the job exceeded **40m0s**;
head supersession is not its cause. Utility17/17 and scraper63/63 pass,
but no final emitter TRX exists. The SDK TRX separately records
09:22:08.697 to09:32:40.698, summed630.334 case-seconds and a slowest case
of31.188s. `TestTooling.ps1` excludes `SdkPatchTests`, so neither the
SDK job's later completion time nor these five assertions explain the
standalone emitter limit. Existing attachments provide no defensible
critical-path diagnosis. No retry, manual dispatch, timeout increase,
speculative performance fix or extra full suite is used.

## Actual emitted 3f45 checkpoint

Run `47256611340` emitted WinMD artifact `15810782090`, SHA256
`5E30743B40807DA4881B53991EC1C1B39C2FB68F01E863DF9877E866C24E818D`.
The complete hosted API SHA256 is
`A9558CFF26FF19109B0A97FE96199FD755AC48DEE345495A38C8AC7A5A11B486`;
its Actions comparison revision is
`3f4f15044138c3f320114a7fe9ca01007f879ba1`, source head
`3f45d2663ff7a6d5896caa449d6bf03164a2b881`.
The unmasked actual b475 comparison has 363 records: every previous
342 is retained with multiplicity, plus fourteen expected use/association
records and seven source-correct public aliases journaled separately.
CARD_BLOCK_PADDING belongs to the unchanged supplemental card header,
not the selected SDK.

Tooling/workflow tests, all architecture scrapes, build/test/package and API
comparison succeeded. The SDK-patch check annotation explicitly reports
`The job has exceeded the maximum execution time of 40m0s`; its job log
and final SDK TRX are unavailable. The migration aggregate correctly failed
closed. No head supersession, code failure, passing aggregate or unexplained
SDK-test result is inferred. No retry, timeout increase or CI change was made.

## Remaining original-IDL export availability

Twelve further availability rows now belong to their actual original-IDL
declarations: eleven NetworkIsolation exports in `netfw.idl`, and
`CoGetInterceptor` in `callobj.idl`. The former use existing three-fragment
`cpp_quote` prototypes; the latter is a native function in the local
`ICallFrameAPIs` interface. These were unfinished supported authoring, not
new reader limitations. Existing Windows 8, build 10240 and Windows 2000
vocabulary supplies the exact prior effective version for each import.

Both complete pre-MIDL patches replay against the selected SDK. Actual MIDL
with the ten converted import/include dependencies preserves every previous
header byte after removing the twelve exact added carriers and normalizing
CRLF. Actual common WindowsFirewall and Com.CallObj consumers retain all
twelve exact availability payloads, native signatures, imported modules and
error-capture settings after the corresponding RSP rows are removed.
The scanner-selected modules remain the default; no library rows or tooling
are changed. Whole ordinary-image comparison is still pending.

With the subsequent HDC source review above, that checkpoint contained
630 whole native-input transfers, 74 already-native
redundancies and 1,534 ineffective-input retirements, plus the separately
counted mixed font-clip transfer. The three RSP residues are
6 LastError / 1,370 availability / 175 manual libraries.

## Already-native enum scope bridges

Sixteen emitter rows for 15 DXCore/MLOperator types are redundant: their
actual SDK declarations are already `enum class`, and the existing reader
emits `ScopedEnum` from the compiler's `IsScoped` fact. These rows, including
the duplicate DXCoreHardwareTypeFilterFlags bridge, are removed without
inventing an annotation or changing a native declaration. They are recorded
as already-native redundancy, not another 16 header transfers.
Actual DXCore/MachineLearning consumers still generate all 15 scope facts.
The existing three-architecture whole-image native/matching-legacy test
passes; its retired real duplicate input remains an explicit compatibility
control rather than depending on its continued production presence.

At that checkpoint the emitter had 1,360 rows: 11 type imports, 12 enum additions, 79 flag
requests and 1,258 member remaps. The other 13 `ScopedEnum` records are not
silently treated as compiler facts; their native scope/projection intent
still needs individual review.

## Composite DirectShow and VDS source owners

Above `24b7f69e84de79482559e2633f2bb37c8277ffff`, another 171 availability
rows move to their complete native IDL definitions: 121 DirectShow and 50 VDS.
These are ordinary supported authoring, not new reader capability. Their
ten IDL fragments generate `strmif.h` and `vds.h` through actual `#include`
composition; assuming each fragment generates a same-basename header misses
these owners. The existing guarded annotated native forward declarations
retain every control GUID and exact previous OS payload.

The [row inventory](source-owner-interface-retirements.csv) records 75
`axextend`, 17 `axcore`, one `devenum`, seven `dvdif`, five `dyngraph`, 16
`vmrender`, five `vdscmmn`, 15 `vdssp`, 27 `vdshp` and three `vdsvd` transfers.
Their complete pre-MIDL patches, seven newly needed recipe selections,
regenerated real root headers and exact RSP removals change together.
All ten patches replay exactly. Both real roots compile after converting
their 29 import/include dependencies. Removing only the new preambles
conserves the complete previous VDS header; DirectShow additionally carries
the already-qualified ICodecAPI preamble from its included native owner.
Removing that exact existing preamble conserves every remaining byte too.
There is no native SAL, signature, layout or constant change in this group,
and no extra credit for that transitive ICodecAPI fact.

The actual configured `Media.DShow` and `VirtualDiskService` scrapes succeed;
all 171 generated bindings retain their exact GUID and availability payload.
This source/readback proof does not replace the ordinary final-image comparison.
The generic IResourceManager row remains because these roots do not cover
all actual native identities; no partial transfer is counted.

After this composite group, remaining rows were six LastError, 3,344 availability and 175 manual
libraries. Cumulative interface/supplemental/composite transfers above the
direct checkpoint are 2,922 availability and 82 module rows, plus the same
two separately counted ineffective-library cleanups. Other ordinary
supported authoring remains; these three counts are not a minimal
non-header residue.

## Native export availability repairs

The actual `986ec` to `b475` WinMD comparison contains 35 differences, not
only the six newly effective LastError flags. Two availability losses are
migration placement errors: DMLCreateDevice and SHGetKnownFolderIDList had
their prefixes before `DEFINE_ENUM_FLAG_OPERATORS`, attaching them to the
operators instead of the following exported declarations. The prefixes now
immediately precede the complete native `STDAPI` prototypes.

The other 27 differences expose a native export/module identity distinction.
`Psapi.h` uses `PSAPI_VERSION` to rename the older Psapi.dll declarations to
K32 exports in Kernel32.dll. Those K32 exports begin with Windows 7, not the
XP/Vista minimum of the generic Psapi.dll APIs. Each of the 27 owning prefixes
now uses the existing conditional source selection: legacy XP/Vista for
`PSAPI_VERSION <= 1`, Windows 7 for the K32 identity. The native declarations
are unchanged. The generic requirements table alone does not establish
the K32 export minimum; see the native version-selection block and the
[EnumProcesses remarks](https://learn.microsoft.com/en-us/windows/win32/api/psapi/nf-psapi-enumprocesses).

The first repair retained the older name-selector artifact that captured
LastError only for the legacy name; that was not evidence that K32 exports
do not need capture. All 20 documented families, covering 27 A/W exports,
explicitly use GetLastError on failure and describe the legacy wrapper calling
the K32 export. Their existing capture prefixes now apply to both identities.
The [direct inventory](source-owner-direct-retirements.csv) records the exact
27 newly effective K32 flags and per-family documentation as separate native
contract corrections, not extra transfers. The full-image tests compare
explicit documented-name controls against native annotations, not against
the known-incomplete old K32 flags. Actual OLD/NEW comparison must retain
these intentional flag changes. QueryWorkingSetEx's legacy requirements also
mention XP Professional x64; the previous generic Vista minimum does not
express that architecture exception. That separate version/architecture
modeling boundary remains explicit rather than inventing a new policy here.

All three complete ingestion patches and the exact direct-row inventory are
updated together. These are corrections to already-counted transfers, with
no additional retirement credit or restored sidecars. Focused coverage checks
the two real macro/export boundaries and both module/version identities,
including an older Vista API, on x86/x64/ARM64: all eight cases pass.
All three complete SDK patches replay byte-exactly. Actual configured scrapes
read back all 58 affected consumer bindings, including the exact module and
documented capture contract on both sets of 27 PSAPI exports. The final ordinary candidate
still needs its complete unmasked output comparison; this correction is not
a claim of availability-only parity for the larger interface regeneration.

## Current interface and supplemental-source continuation

The next coherent group retires 2,833 existing-vocabulary facts above
`b47504fde1f7b3c62576c1af9e1cba78914f7c7e`: 2,751 availability rows and
82 manual import-library rows. Two ineffective library selectors are removed
separately. The complete [row inventory](source-owner-interface-retirements.csv)
also records the retained partial IRangeException identity, without transfer
credit for that row.

| Input | Previous direct checkpoint | Header/IDL transfers | Ineffective cleanup | Residual |
| --- | ---: | ---: | ---: | ---: |
| `WithSetLastError.rsp` | 6 | 0 | 0 | 6 |
| `supportedOS.rsp` | 6,266 | 2,751 | 0 | 3,515 |
| `libMappingsManual.rsp` | 259 | 82 | 2 | 175 |

The interface group moves 2,590 rows through 224 actual current-SDK IDLs,
their complete pinned pre-MIDL patches and real regenerated headers.
The existing annotated C++ forward-declaration pattern targets native
interfaces with matching control-image GUIDs; no substitute types or
generated-header patches are introduced. A further 80 rows use the same
pattern in 11 genuinely nongenerated SDK headers containing complete
`DECLARE_INTERFACE_IID` definitions. Every selected control GUID matches.
Another 23 effective export rows belong to complete existing `STDAPI`
`cpp_quote` prototypes in eight of those IDL owners: AMSI, DXVA2, Media
Foundation, audio activation, NetCon and Shell. Both conditional native
declarations of AmsiUninitialize are covered. Their eight complete patches
replay exactly, and regenerated outputs differ only by the inventoried
export prefixes.
All 58 remaining DirectWrite interface rows move through their complete
`DWRITE_DECLARE_INTERFACE` definitions in four nongenerated shipped headers.
Every native GUID matches the qualified control identity, the existing
guarded forward-declaration vocabulary is reused, and all four complete
post-MIDL patches replay byte-exactly.
Every previous IDL/header byte is retained, apart from the generated SAL
changes described below and the explicitly inventoried annotation additions.

The generic IRangeException row remains: MsHTML's
`3051072d-98b5-11cf-bb82-00aa00bdce0b` identity is annotated, but WindowsSync's
`75ae8777-6848-49f7-956c-a3a92f5096e8` still lacks an admitted authoritative
IDL owner. Four conditional MSXML6 namespace cases also remain separate.
Actual queued regeneration outputs still require their original IDL.
For unqueued genuinely shipped direct headers, a missing generator source
is an upstream-porting provenance note, not a blanket SDK-ingestion ban.

All 224 MIDL owners compile. After removing the new owner preamble,
67 complete headers conserve all previous bytes; 157 expose existing
production-converter and `/sal /sal_local` regeneration drift. The raw
27,379-hunk review accounts for 26,925 ordinary stock-SAL/native-retval
transports, 453 capacity/range/explicit-unique/inherited-enum annotation
hunks, and one exact ObjIdlbase availability preamble propagated into ObjIdl.
No remaining changed nonannotation declaration tokens were identified.
This analysis is not a WinMD equivalence test or a mask on the API comparison.
Native `[unique]` on TextStor filter buffers and endpoint-volume event GUIDs
now supplies optionality; AppxPackaging's native `GetHash` size/retval list
supplies stock buffer SAL while retaining its retval comment. These facts
must remain visible in actual output review, not be stripped for parity.

The library group covers five authoritative AdditionalHeaders sources
(63 rows), IEObj/IEPMapi (10), AtlThunk (4), and complete existing
NetCon/netfw IDL `cpp_quote` prototypes (2 and 3).
Source/consumed supplemental copies match. The two library-specific MIDL
outputs retain every previous byte after removing exactly five prefixes.
AtlThunk's four declarations exist in the SDK but have no imported method
in the control image; no active-output coverage is claimed for them.
The removed `symsrv` selector has no control import and matches only comment
text in native inputs. ProcessPrng's module already belongs to its manual
C# DllImport; the scraper-only library row does not affect that input.
Neither cleanup is a header transfer.

The 175 remaining manual module rows are 145 p2p, 27 CLR and three OPMXbox
compatibility entries. The six remaining LastError entries are AllJoyn.
These retained compatibility surfaces need an explicit source/SDK policy
decision, not invented native declarations. ProcessPrng's manual C# API
itself remains unchanged. Availability still contains ordinary migration
work alongside ownership and reader boundaries; 1,127 rows match control
types, 572 match control methods, and 1,816 lack a simple control-name match.
The last category is not automatically dead or unsupported: aliases,
selectors and actual native ownership need separate review.
For example, the DirectShow definitions in `axextend.idl` contribute to
`strmif.h`, rather than a same-basename header: this is ordinary include-owner
work, not evidence that the reader cannot annotate those interfaces.
All JSON, enum, emitter, namespace, reader, helper, CI and timeout inputs
remain unchanged.

Existing availability/scope/production replay coverage passes 132 cases;
the earlier supplemental-library mechanism coverage passes 38.
Real SDK scrapes cover AppxPackaging, Com, Audio.Endpoints, MsHtml, Shell,
Audio, Mf, Media.DShow, WindowsFirewall and DirectWrite. The 23 export rows
are read back on every configured consumer architecture, and all 58
DirectWrite interfaces transport their exact prior OS payloads to the emitter.
Complete SDK patch replay and the actual new ordinary WinMD/API diff
remain the production checks; availability-only parity is not assumed in
the presence of authoritative SAL regeneration.

## Previous direct-source-owner continuation

The control is published `986ec0555991a9b1ce3a28393e8277bf18d4d3f1`,
ordinary run [46591395691](https://github.com/jevansaks/win32metadata/actions/runs/46591395691).
This continuation moves 1,791 existing-vocabulary facts through their actual
native owners. The [row-level inventory](source-owner-direct-retirements.csv)
records every moved, cleaned-up or retained selector, original row, annotation
and owning input.

| Input | Control | Header/IDL transfers | Separately counted ineffective cleanup | Residual |
| --- | ---: | ---: | ---: | ---: |
| `WithSetLastError.rsp` | 144 | 128 | 10 | 6 |
| `supportedOS.rsp` | 7,883 | 1,617 | 0 | 6,266 |
| `libMappingsManual.rsp` | 358 | 46 | 53 | 259 |

The direct group conserves every pre-existing byte in 144 directly consumed
shipped headers and updates their complete SDK-10.0.28000.2705 post-MIDL
patches. OleAcc's four LastError and 17 function-availability facts instead
belong to complete `cpp_quote` prototypes in `OleAcc.idl`; its authoritative
pre-MIDL patch and actual generated header are updated together. Production
`/sal /sal_local` regeneration uses all eight import/include IDL dependencies.
After removing exactly the 21 new annotation lines, every original OleAcc
header byte is identical. All 144 final direct patches replay byte-exactly
through the production generated-header ownership checks.

The error setter deliberately retains `_Win32_SetLastError_`: the P/Invoke
flag caches the native error set by `SetLastError` into the managed error
cache. It is not interchangeable with the non-capturing `GetLastError`.
Generic directory selectors now annotate both real A/W declarations.
`CM_WaitNoPendingInstallEvents` retains its native macro-renamed
`CMP_WaitNoPendingInstallEvents` identity. Expected production corrections
are six newly effective capture flags: BroadcastSystemMessageA, CMP's export,
GetCurrentDirectoryA/W and SetCurrentDirectoryA/W. The actual hosted image
must establish this delta; these are not an assumed empty comparison.
EndTask is an authored native export without an imported method in the
control image, not active-output migration coverage.

The 10 removed LastError rows address macros, inline wrappers or interfaces
without a corresponding imported method in the actual control. The 53 manual
library rows have neither a control-image import nor a selector/A/W token in
the tracked native header/IDL set. Both are ineffective-input cleanup,
not header transfers. Generated library-scan results remain unchanged.

Focused coverage passes 72 cases, including all affected historical
whole-owner fixtures, actual alias/setter identity and the existing interface
availability mechanism. The historical fixtures now explicitly retain their
own frozen availability rows while comparing LastError changes; whole-image
equality, exact getter-bit correction and all native/control assertions remain
strict. Earlier failures and the corrected unquoted-library trial are retained
as investigation evidence, not product-reader gaps or passing coverage.

Most untouched availability is still ordinary owner work. A follow-up
inventory identifies 2,591 candidate rows in 224 current-SDK IDL owners,
matching actual interface GUIDs and the production MIDL-output catalog.
Duplicate-name coverage must still include IRangeException's additional
WindowsSync identity; four conditional MSXML6 namespace cases remain separate.
It reuses the already-tested annotated forward-declaration pattern in
ObjIdlbase.Idl, not a new type carrier. Namespaced WinRT lookalikes are excluded.
Some absent-selected-SDK functions have existing authoritative AdditionalHeaders
inputs; those must be distinguished from genuinely restored p2p/AllJoyn
compatibility surfaces. None of these follow-up rows has transfer credit here.
All JSON, enum, emitter, namespace, reader, helper, CI and timeout inputs remain
unchanged in this checkpoint.

Ordinary run [47192459974](https://github.com/jevansaks/win32metadata/actions/runs/47192459974)
at `7b0fe119` exposed two distinct problems before emission. Three prefixes
had been mechanically inserted into continued macros in Uxtheme.h/Vfw.h;
they now precede the complete native declarations, with every original
macro/declaration byte preserved. Separately, 18 exported names have distinct
global inline C++ overloads: eight DPA/DSA callbacks, three Direct2D creation
functions, three PathCch const/nonconst helpers and four PropVariant/Variant
32-bit conversion helpers. The current availability reader rejects these
native overload groups even though the helper bodies are not projected.
Their exact 18 legacy rows remain in supportedOS.rsp,
are marked `retained-sidecar-reader-overload` in the inventory, and receive
no migration credit. No reader behavior or assertion is weakened.
Both d2d1_1 exports are in this retained set; that complete header again
matches the SDK byte-for-byte, so its now-empty patch is removed.
The failed run has no candidate WinMD and cannot establish the expected
six-flag output delta.

The incremental OLD is the actual control `winmd` artifact 15463493202:
WinMD `8F33A5C6815110D8E781E47DB6C40A4F51948E020CBA114F3269FD034E685977`,
complete API `93793909FF04C8B475A979E66BB29CD7093DC53156D16C4FDD08754C2D544D29`.
The separate cumulative comparison remains rooted at parent 4390a35a.
Control timing was 76m09s overall, Tooling 26m37s, SDK preparation 14m07s,
x86 scrape 27m27s and build/test/package 45m13s. It was already over an hour;
new timings must distinguish inherited duration from a new regression.

## Historical memory-management continuation

The user resumed migration after ordinary run
[46549046530](https://github.com/jevansaks/win32metadata/actions/runs/46549046530)
passed all ten jobs at `a581bf1298bb423be69d5a1aa21b19126a2d14f0`.
That head normally merged parent `4390a35a` and inherits the TU-scoped annotation
token cache. Tooling took 33m27s under the unchanged 40-minute limit.
The earlier synchronization timeout and collector failure remain historical;
they are not an extra approval or archive gate on this continuation.

This batch retires exactly six `WithSetLastError.rsp` rows:
`VirtualAlloc`, `VirtualProtect`, `VirtualProtectEx`, `VirtualFreeEx`,
`VirtualQuery`, and `HeapSetInformation`. Five new prefixes belong to the
import declarations in `memoryapi.h`; one belongs to `heapapi.h`.
All six official SDK API return contracts explicitly document GetLastError.
The App-only inline VirtualAlloc/VirtualProtect definitions remain unchanged.
These are directly consumed shipped headers, so their existing SDK-pinned
post-MIDL patches are updated; no generated-header or IDL ownership is bypassed.
No type JSON, enum, reader, namespace, cleanup policy or timeout changes.

The focused test compares complete legacy/native WinMD images on x86, x64
and ARM64, including native signatures, enum associations, SAL and implementation
flags. It preserves VirtualAllocEx/VirtualFree as existing positive controls
and HeapAlloc as a negative control. Native MEMORY_BASIC_INFORMATION and
HEAP_INFORMATION_CLASS declarations are traversed at their real include sites;
whole-header reconstruction guards the dependency slicing. A separate test
replays both complete patches from SDK 10.0.28000.2705 through the production
patch runner. All four cases pass. Initial fixture-only failures exposed inline
body matching, omitted valueless SAL prefixes, and an unnecessarily old NTDDI
override; the corrected fixture keeps the strict complete-image assertions.

The incremental OLD is the actual a581 ordinary `winmd` artifact 15444454098:
WinMD `D0F08B54EE5E868F8EFA9C76F2CD3AE6C1282C36622D155D091A701CF62A89D3`,
complete API `93793909FF04C8B475A979E66BB29CD7093DC53156D16C4FDD08754C2D544D29`.
Its recorded candidate commit is the Actions synthetic merge `057ac20a`.
Its ordinary comparison selected exact parent 4390a35a, not an upstream fallback.
The parent-to-experiment API patch is 1,187,517 bytes, not an empty diff.
The next ordinary candidate must be compared directly to a581 to isolate this
batch; the separate comprehensive OLD/NEW analysis uses parent 4390a35a.

### Actual residual inputs after the six-row move

These are configuration counts, not counts of unsupported annotations. Except
for LastError, this batch changes none of these inputs. Named enum definitions
and use-only records are counted separately; JSON null/missing properties do
not count as members or uses.

| Input | Residual |
| --- | --- |
| `WithSetLastError.rsp` | 144 rows, down from 150 |
| `autoTypes.json` | 436 records; 147 CloseApi, 223 invalid-value lists (including 47 containing only zero), 10 AlsoUsableFor; these properties overlap |
| `enums.json` | 290 records: 266 named definitions and 24 addUsesTo records; 1,929 explicit members, 771 use sites, 71 autoPopulate records |
| `functionPointerFixups.json` | Four alias/pointer fixups |
| `scraper.settings.rsp` | 542 remaps, 52 type overrides, 114 exclusions, nine compatibility-name pins, one library override |
| `emitter.settings.rsp` | 1,274 member-remap rows, 79 enumMakeFlags, 12 enumAddition, 11 type imports |
| `supportedOS.rsp` | 7,883 attribute rows |
| `libMappingsManual.rsp` / `requiredNamespacesForNames.rsp` | 358 library overrides / 2,259 namespace assignments |

The 1,274 member-remap rows comprise 790 pure name/type rows and 484 rows
with attributes (495 attribute occurrences). Examples include 121
AssociatedEnum, 81 StructLayout, 39 ComOutPtr, 30 FreeWith, 30 NativeArrayInfo,
29 ScopedEnum, 29 Optional and 17 Reserved occurrences. Counts overlap where
one row contains multiple attributes. The residual interpretation and specific
mechanism/policy boundaries are in [PROBLEMS.md](PROBLEMS.md).

## Historical qualified checkpoint and saved synchronization12 proposal

FileSystem30 at `e2fbf7b2e9c51a05653443f0e9f692423e280fd8`, ordinary
46138678802 attempt 1, is independently hosted-qualified by `E93C23C8` and
separate record verification `51BF06AA`. Qualified LastError facts are
**305 retired /162 residual**, plus the separately qualified getter correction.
Thirty FileSystem retirements were twenty-six new prefixes and four
already-native generic redundancies covering eight A/W sites. Main
**65/424/290** and zero repair credit are unchanged.

The next family is **saved-only**, above that exact qualified head: twelve
RSP rows, thirteen physical prefixes in synchapi.h, threadpoolapiset.h and
WinBase.h. SignalObjectAndWait has two real declaration owners. All selected
imports already preserve LastError in the genuine qualified parent, and all
twelve official API pages document GetLastError. Candidate **317/150** is
unqualified; no source incorporation, commit, push or publication is released.
All preceding native annotations and every original declaration are conserved.
The three complete directly consumed owners use pinned post-MIDL patches.
No handle/type JSON, enum, cleanup, reader, consumer or semantic journal change.

Actual WinProg/Threading scraping refreshes four whole bodies in the 987-C#
union, retaining 983 bodies and all seventeen other inputs. The 3451 prepared
headers change only those three owners. Complete emission produces
`2223A9A9`; the entire 35,385-type/36,304,763-byte `93793909` API equals the
actual qualified hosted `1949218B` parent unmasked. All 82 actual import
policies preserve library, entrypoint, signature shape and implementation
flags. Thirty-six native C/C++ objects form eighteen complete non-timestamp
pairs; all three entire pinned headers replay byte-exactly.

The original new nine-case fixture is honestly three Passed/six Failed.
Three WinBase cases omitted AreFileApisANSI's actual fileapi.h owner; three
threadpool cases omitted existing opaque-type and callback-environment
dependencies. The fixture now captures the actual control owner, traverses
an exact native winnt.h dependency block with whole-header reconstruction,
and uses seven unchanged autoTypes records through the existing settings
and native typedef writers. All genuine CloseApi declarations are additional
negative controls. These are dependency mechanics, not type migration credit
or invented opaque layouts. The existing fixture emitter and every import,
implementation and entire legacy/native image assertion remain strict.
Separate bounded executions supply passing results for all nine rows.

All intermediate failures remain raw evidence: unsupported `--include`,
missing CloseApi namespace inference, unnecessarily broad namespace imports,
and the CLI treating hidden CS8933 as a failing diagnostic. The last boundary
is an isolated generated-source limitation, not a production annotation
failure: the complete production candidate already emits. SDK-property,
missing-assets and read-only verifier mistakes have zero credit. The complete
and complementary cohorts are recorded separately; focused passing rows do
not replace failing historical results.

All merge/restack, original reference, lower-stack, source, disputed-policy,
consumer and disabled Agent merge holds remain. SDK patches are experimental,
not OS-landed. The earlier checkpoints below remain historical evidence.

## Historical qualified checkpoint and saved FileSystem30 proposal

Published `2b997fc06e67661bb3d1e28da7fa5e54d2e4cb88` is independently
hosted-qualified by ordinary run 46120136302, attempt 1. Qualified LastError
transfers are 275 with 192 residual rows and one separately qualified
WSAGetLastError correction. Main **65/424/290** and zero repair credit remain
unchanged. Its original completed owner is not restarted.

The separate saved-only family retires thirty RSP rows covering thirty-four
concrete FileSystem imports. Twenty-six need new native prefixes; four generic
rows already have markers on eight A/W exports. Keep new marker transfers
and already-native redundancy retirements separate for independent accounting.
Candidate residual 162 is unqualified. Both entire directly consumed headers
use pinned post-MIDL patches and retain every preceding annotation carrier.
No type, enum, handle, contextual-cleanup, disputed status policy, reader,
consumer or semantic journal contract changes.

Actual three-architecture WinProg scraping refreshes three complete bodies,
retaining 984 other C# inputs, accepted constant preambles and all seventeen
non-C# inputs. The 1921-file producer inventory and 3451 prepared headers are
bound. Complete emission yields `2223A9A9`; its entire `93793909` API
(35,385 types, 36,304,763 bytes) matches the genuine qualified hosted `1B77B1EF`
parent unmasked. All thirty-four concrete imports, thirty-three prior policies
and the false AreFileApisANSI control are verified. The complete map retains
4707 pairs/four exclusions; fresh partial discovery has 2644 pairs, zero
additional observations and zero conflicts, with no migration credit.
Both whole pinned SDK replays and twelve fresh native C/C++ object pairs pass.

The isolated original six owner cases pass. The original full 1243-case
cohort is honestly 1237 Passed/6 Failed: retained accepted names are
1234 Passed/3 Failed, new filesystem cases 3 Passed/3 Failed. The protected
cleanup failures come from a narrow test declaration regex dropping existing
RAIIFree carriers when a new SetLastError prefix intervenes. The new WinBase
failures are evidence-directory collisions with EventLog, not native semantic
failures. Exact extraction proof, distinct class-prefixed evidence paths and
unchanged strict assertions address these tightly coupled fixture mechanics.
The existing protected fixture also records its actual emitted artifacts.
Original source/assembly and raw failure histories are preserved separately;
the proposal has nine sources, not the initial anticipated eight.

The corrected bounded run passes all eighty cases from the entire protected
HandleProducer SDK class, the new FileSystem class and the existing EventLog
class, preserving their actual original name multiset. Every original failure
has a separate passing execution with unchanged assertions. No complete-cohort
rerun or replacement passing 1243-case claim is made. Only the fixture DLL
changes during this bounded build; original and corrected module bindings
are retained separately.

Normal complementary suites pass 17 MetadataUtils, 58 scraper and 54 integrity
cases against the actual candidate and genuine fresh scratch logs. Empty
no-restore test commands were rejected as validation; restore followed the
actual missing project.assets.json failure without dependency changes.
Original input-inventory and zero-observation serialization errors remain
separately retained setup evidence, with no test or migration credit.

This scope remains saved-only: no live source incorporation, staging, commit,
push, publication, automatic CI admission, reference regeneration, owner
replacement, merge/restack, consumer change or Agent merge resume is released.
All previous immutable receipts and disputed-policy holds remain unchanged.
Earlier checkpoint text below is preserved historical evidence.

## Historical qualified checkpoint and saved EventLog18 proposal

Published `d7ccbeea131c32f9a54ea803e4c420041ed7c410` is independently
hosted-qualified by ordinary run 46097539652, attempt 1. Qualified LastError
transfers are 257, with 210 residual rows and one separately qualified
WSAGetLastError correction in [INTENTIONAL_DELTAS.md](INTENTIONAL_DELTAS.md).
Main totals **65/424/290** and zero repair credit remain unchanged.

The separate EventLog proposal adds eighteen first-declaration markers:
twelve winevt.h exports and six classic WinBase.h exports. It retains every
old carrier, including ten whose removal in the original trial changed
neighboring functions. Exactly eighteen RSP facts retire; candidate 275/192
remains saved-only and unqualified. No native type, enum, handle, contextual
cleanup, held status policy, semantic journal or reader/helper change is made.

Three actual WinProg architecture bodies and the existing common Wes body
replace only four whole namespace bodies in the accepted 987-source union.
The other 983 sources, their accepted post-constants prefixes and all seventeen
non-C# inputs remain exact. Complete output preserves image `2223A9A9` and
the entire `93793909` API: 35,385 types and 36,304,763 bytes. The actual
qualified hosted parent image is `D8497675`, not a substituted local reference.
All eighteen transfer policies and ten neighboring policies remain true;
both controls, both held Setup policies, the corrected false getter and every
other complete API declaration remain unchanged.

Fresh partial discovery contains 2669 remap pairs and 26 additional
observations, with zero retained-map conflicts. All 4707 complete retained
pairs and four exclusions remain conserved; additional observations receive
no global-map or typedef migration credit. Twelve final native C/C++ pairs
preserve every object byte except the COFF timestamp. Both complete pinned
SDK owners replay raw-byte-exactly through the unchanged patch runner.

The frozen evidence distinguishes six original missing-flag repros from
fixture setup failures, the original passing narrower comparisons from the
real ten-neighbor production regression, and wide fixture dependency failures
from corrected bounded owner checks. The final fixture covers eleven
representative transfers, six neighbors and two controls; actual complete
output is the all-eighteen/all-ten evidence. Raw failed cohorts are not
rewritten or reported as all-passing. MetadataUtils, scraper and actual-image
integrity pass seventeen, fifty-eight and fifty-four cases respectively;
integrity uses byte-bound genuine current production scratch.
The original complete run retains 1234 passes and three modern fixture
dependency failures among 1237 cases, with all 1231 accepted names unchanged
and passing. Corrected affected coverage is six separate passes, not a repeated
complete cohort. Eleven raw reports bind 1467 actual ResultFiles. The final
focused report contains seventy files and ten images; the missing classic
ARM64 pair comes only from its genuine passing full-cohort execution, whose
classic source branch is unchanged. All twenty-four selected original-name
images are dumped once; the six final full image/API pairs agree.

No live source incorporation, publication, hosted CI admission or retry,
reference regeneration, owner/watcher restart, merge/restack, consumer change
or Agent merge resume is released. All existing disputed-policy holds and
immutable accepted receipts remain unchanged. Earlier checkpoint text below
is preserved historical evidence.

## Historical qualified checkpoint and saved SetupAPI/Newdev21 proposal

Published `7422e923bc481b5694a05040e0746d9f39286cdc` is independently
qualified by ordinary
[run 46073524978](https://github.com/jevansaks/win32metadata/actions/runs/46073524978),
attempt 1. Qualified LastError transfers are 236, with 231 residual rows and
one separately qualified WSAGetLastError correction recorded in
[INTENTIONAL_DELTAS.md](INTENTIONAL_DELTAS.md). Main totals **65/424/290** and
zero repair credit remain unchanged.

The separate saved family adds 21 first-declaration markers: 18 in SetupAPI.h,
three in newdev.h, with exactly 21 RSP retirements. Both complete directly
consumed owners replay from SDK 10.0.28000.2705 through the unchanged runner.
SetupDecompressOrCopyFileW and SetupGetFileCompressionInfoW remain mapped;
their status-returning contracts need independent semantic verification
before promotion. No native type, handle, enum, contextual cleanup or other
held policy changes.

The genuine focused comparison uses whole qualified-parent owners plus five
explicit legacy flags, versus the proposed headers without those mappings.
It preserves two existing controls and the entire owner images. Six original
native-flag failures and six final passes are distinct from the initial
missing-record fixture setup failures. The five-export fixture is not claimed
as all-21 coverage. Original focused capture has 70 ResultFiles/ten images;
only the genuine complete-cohort Newdev ARM64 execution supplies the missing
pair. All twelve selected original-name image/API pairs match completely;
the original focused TRX and its incomplete capture remain unchanged.

Actual production refreshes three DevInst bodies plus the existing common
Setup body. The complete 987-C# union conserves 983 other inputs, post-constants
preambles and all 17 non-C# inputs, including 4707 remap pairs/four exclusions.
Fresh partial discovery adds 96 observations with zero retained-map conflicts,
not new global mappings. The newly emitted image `2223A9A9` and entire
35,385-type/36,304,763-byte `93793909` API are unmasked equivalent to the
qualified parent. All 21 actual import policies, retained status policies,
controls and corrected getter remain exact. Twelve native C/C++ pairs,
24 objects and two entire pinned replays pass.

The full Clang/SDK cohort passes all 1231 cases, preserving the complete
1225-name accepted multiset and adding six Setup cases. Separate normal
MetadataUtils, scraper and integrity suites pass 17, 58 and 54 cases.
Cold no-execution test invocations and the initial 53/54 integrity run remain
setup evidence. Integrity's missing default scratch context is repaired only
by copying the genuine fresh production scratch files byte-identically;
its assertions and allow-list remain unchanged. No full Clang repeat or
reference regeneration is performed.

This proposal remains saved-only and unqualified: candidate 257 transfers/
210 residual rows do not change the qualified counters. No incorporation,
publication, hosted CI, new reference, merge/restack, consumer change or
Agent merge resume is released. All existing disputed-policy holds remain.
Earlier checkpoint text below is preserved historical evidence.

## Historical qualified checkpoint and amended saved network proposal

Qualified live head remains 33797f414fd9f3448db2711cfda627297d1a884e:
LastError203/residual265 and separate 65/424/290, repair credit zero.
The original Network34 source669ABE50/diff91F5 and its full evidence are
preserved but unaccepted. The separate saved correction retires 34 rows:
33 genuine annotation transfers at 46 native sites, plus one independently
classified WSAGetLastError semantic correction. Residual candidate231 is
not qualification of either category.

Both complete real WinSock owners omit the newly proposed getter marker.
Legacy-original owner/wrapper and explicit mappings retain its original
true contract; corrected legacy omits that mapping; native uses the exact
amended owner without mappings. The same six final cases assert false for
the native getter, true for the original legacy getter, unchanged policies
for the other exports, and full corrected-legacy/native image equality.
Exact deterministic identity recomputation proves the original image differs
only by the intended getter flag and its derived identity, without ignoring
any final bytes or using an API mask.

Fresh three-owner production scrape, whole namespace overlays and the complete
987-source emission yield image2223A9A9 and entire API93793909. The full
unmasked F781 comparison is exactly one intended import flag correction,
with every other byte conserved. Runtime reproduction on .NET10.0.15/X64
binds seeds10022/10035/10061 to preserved false-getter returns and cleared
true-getter returns. All12 fresh C/C++ native pairs/24 objects and both
whole pinned SDK replays pass; actual-image integrity passes54 cases.

The original one-byte-only fixture proof failed on derived identity bytes;
the final identity-verified fixture gives six genuine old-proposal failures
and six amended passes. Fresh-clone missing NuGet props and no-execution
--no-build setup outputs remain failed setup evidence, with zero cohort
credit. The amended source/API/fixture proposal requires independent review;
no live incorporation, publication, CI, reference, consumer, merge/restack
or held-policy release and no Agent merge resume is authorized.

## Historical superseded saved network LastError34 proposal

Published `33797f414fd9f3448db2711cfda627297d1a884e` is independently
qualified by ordinary
[run 45031800397](https://github.com/jevansaks/win32metadata/actions/runs/45031800397),
attempt 1. PSAPI27 adds to qualified Debug176: 203 LastError facts are
qualified and 265 remain. **65/424/290** and zero repair credit remain separate.
Immutable source approvals, hosted closures and original failed-owner evidence
are unchanged.

The separate saved network proposal retires 34 existing LastError rows,
265 to candidate 231, through 34 first declarations in WinSock2.h and 14
matching legacy declarations in winsock.h. Both complete directly consumed
owners replay from SDK 10.0.28000.2705 through the unchanged patch runner.
Existing helpers, SAL/deprecation/preserve-result prefixes, import policy,
native signatures, SDK pins, readers and production traversal are unchanged.

The same six real-owner cases originally fail genuine missing-LastError
assertions and then pass with native markers. The legacy included owner and
wrapper use the qualified parent's actual source plus explicit legacy mappings;
the native owner and wrapper use the exact candidate without LastError mappings.
Four exports per case retain exact module, entrypoint, parameter-count and
full-image assertions, including the owner-specific unchanged WSAIsBlocking
control. Twelve native C/C++ pairs preserve the ABI apart from COFF timestamps.

All three actual WinSock namespace bodies are refreshed in the complete
987-source compilation union; 984 other sources, accepted post-constants
preambles and complete accepted maps are conserved. Fresh emission preserves
the entire 36,304,784-byte F781 API with zero unmasked delta, and all 54
actual-candidate integrity cases pass. Four x86 remap warnings are retained;
their suggested includes already exist in the production main. Neither a
diagnostic warning nor a partial-map observation establishes a reader limitation.

The initial legacy extraction matched a prose comment and produced three setup
failures; requiring the real PASCAL FAR declaration spelling fixes only that
extraction. A generated patch omitted mandatory SDK metadata/target headers;
the original rejected patches and runner failure are preserved. Initial
integrity execution targeted the missing default image path and failed all
54 cases; the corrected execution binds the actual emitted image. Original
focused capture contains 50 attachments and ten images, not twelve; any
additional image pair must retain its genuine complete-cohort provenance.

P2P import selection is deferred: the pinned SDK has no p2p.h owner. All
149 manual mappings and the retained legacy header stay unchanged. This is
a removed-owner boundary, not an established reader limitation.

Network34 is saved and unqualified. No live incorporation, publication,
CI retry, watcher, reference, merge, restack, base or consumer change is
released. All held GDI/brush/MSI-scalar/contextual-cleanup/type-JSON/NCRYPT/
route/lower-stack policies and the Agent merge pause remain. Earlier proposals
below are preserved historical evidence, not current pending counters.

## Historical saved PSAPI LastError27 proposal (subsequently qualified)

Published `e1a0266332fd9b40b696d694591d1c6c574b8fe4` is independently
qualified through ordinary
[run 45012681244](https://github.com/jevansaks/win32metadata/actions/runs/45012681244),
attempt 1, and the recovered unchanged final guard. The original failed owner
exit and approval-drift receipts remain failed evidence; they were not overwritten
or relabeled. Debug LastError176 is qualified, taking the separate LastError
inventory from 468 to 292. **65/424/290** and zero repair credit remain separate.

The next saved-only proposal retires all 27 existing PSAPI LastError rows,
292 to 265, through 27 first-declaration annotations in the complete real
Psapi.h owner and its pinned post-MIDL patch. The unchanged actual producers
select PSAPI_VERSION 1 and 2. Annotation blocks are conditional on
`PSAPI_VERSION <= 1`: existing PSAPI.dll exports keep LastError, while the
existing K32/KERNEL32.dll aliases keep their no-LastError policy. No RSP
fallback, new import policy, type/JSON retirement or reader change is needed.

Genuine original-owner controls fail the three PSAPI1 LastError assertions and
pass the three PSAPI2 controls. An unconditional-marker trial instead fails
the three K32 policy assertions. Two initial conditional markers followed
the complete SAL prefix and were correctly rejected; moving them before
`_Success_`/`_Ret_range_` corrects migration input placement. Whole-owner native
compilation then exposed a missing owning-header helper include. Adding the
existing canonical helper makes the new owner self-contained; no helper or
reader implementation changed. All discarded inputs and runs remain retained.

The final six real-owner cases preserve exact module, entrypoint, native
parameter-count and full legacy/native byte assertions. Legacy owner and
wrapper remove only LastError markers; the native path has no mappings.
All twelve actual owner images have complete matching pairwise dumps. Twelve
C/C++ native pairs cover both PSAPI versions and all three architectures,
excluding only COFF timestamp bytes 4-7. The complete pinned SDK patch replays
through the unchanged runner; the reused actual 403-output MIDL inventory
proves Psapi.h is a directly consumed owner, not a generated-header exception.

Both actual production owners are refreshed. Their complete namespace bodies
retain the accepted post-constants preambles; 985 other compiler inputs and
all complete accepted maps remain unchanged. Twelve additional partition-local
auto-remaps are genuine Psapi.h typedef discoveries without conflicts, not
extra migration credit or new global remap rows. The final fresh 987-input
emission has the entire 36,304,784-byte `F781562F...` API with zero unmasked
delta. Its image can be byte-identical to accepted saved output without being
reused emission evidence; the new command, inputs, output and dump are bound.

The saved proposal is not published or hosted-qualified. LastError27 remains
pending independent review; live LastError292 and **65/424/290** remain unchanged.
All GDI/brush/MSI-scalar/contextual-cleanup/type-JSON/NCRYPT/route/lower-stack/
base/external-consumer holds and the Agent merge pause remain. No CI retry,
new reference, merge, restack or next live payload is released. The earlier
checkpoint text below is preserved historical evidence.

## Historical a74 checkpoint: native36 and genuine HtmlHelp fixture repair

Published head `a74c977df4e00c92ca4914d3f97b450b9efaaf4f` is independently
qualified by ordinary
[run 44995937734](https://github.com/jevansaks/win32metadata/actions/runs/44995937734).
All ten jobs passed, including all 175 SDK cases and 54 integrity cases.
The actual standalone/comparison/packaged WinMD is
`9123673024D7682A36C550F2D819F6929714C91750D1E68E362EA04B7987F732`;
its complete API dump is
`F781562FA67BCBEDA63572343132C368260EF2A7D6A4255090055B7FEBC83821`.
The two 1107-case tooling cohorts overlap; they are not disjoint coverage.
The earlier `b24738dc`, `16ec4e88`, `d68f08f2`, `aa10b8a9` and
`f156cc0d` failures remain unaccepted. Subsequent bounded repairs have zero
transfer credit.

Published totals are **65 whole JSON retirements / 424 manual emitter rows /
290 enums remaining**. The 151 result-row retirements, 90-method native SAL
refresh and 905 redundant/inert namespace-route removals remain separately
attributable. All 2259 remaining routes and 436 autoTypes records are retained.

### Historical saved native Debug LastError family (subsequently qualified)

The next saved-only family moves exactly 176 existing LastError facts out of
`WithSetLastError.rsp`, decreasing its residual inventory from 468 to 292.
The same facts annotate the first real export declarations in both DbgHelp.h
and ImageHlp.h: 352 new native marker sites. The 23 existing ImageHlp markers
are unchanged. No native type, enum, signature,
library, SDK pin, reader, production main/settings/traversal or held policy
changes. These are LastError retirements, not additional JSON/enum/emitter-row
credit; the independently qualified **65/424/290** quantities stay separate.

The genuine before-transfer six-owner cohort fails the required SymCleanup
LastError flag, with its unchanged C control passing. The same seven cases
pass after source correction. Both paths parse the complete real owning
header and unchanged annotated Winnt.h dependency, but generate only the three
exact extracted declarations. The legacy owner and wrapper remove only
LastError markers and use explicit mappings; the native path has no mappings.
Module, entrypoint, native parameter counts and complete-byte assertions remain.

Eight initial markers followed DBHLP_DEPRECIATED and were correctly rejected:
the markers must precede that existing complete-declaration prefix. The failed
trial is retained; moving those eight markers fixes migration input placement,
not the reader. Fixture/dependency/native proof setup mistakes remain separately
attributed. FreeWith and public-name slices remain unprobed, not limitations.
Actual Debug, FileHistory and WinProg producers are refreshed under unchanged
production inputs. All 19 fresh complete namespace bodies replace their union
bodies; unchanged post-constants compilation preambles are retained. Copying
the earlier ScrapeHeaders-only preambles first produced missing Flags imports,
not a reader failure. The corrected complete 987-source emission is
`F651B5B24111DFF6151337409343AF081650D0953C0784B87BF5BDFA5873313B`;
its entire 36,304,784-byte API is the accepted `F781562F...`, with zero
unmasked delta. Actual-candidate integrity passes all 54 cases. Twelve actual
real-owner images and their complete dumps are identical in each legacy/native
pair. The complete integrated three-suite run passes 1288 cases: 1113 tooling
cases, including the six new real-owner cases, plus all 175 existing SDK cases.
The accepted Clang/SDK and scraper name multisets are conserved. Three existing
MetadataUtils LibScraper rows render different truncated absolute asset paths
on hosted/private machines; their raw labels and unchanged source/actual asset
bindings are retained, not rewritten. These are fresh saved executions, not a
hosted ordinary qualification.
No publication, CI retry, new reference, merge or Agent merge resume is released.

### Qualified stage1 native36 milestone

The independently qualified milestone retires exactly 36 association rows: 35 parameter
facts and one return fact. Contributions are GDI8, DWM2, HtmlHelp2, FlatSB1,
Verifier1, Debug4, LDAP1, SNMP1, task-dialog callback1, known-folder-path1,
Authorization1, parental-controls1, Shell COM5 and DXGI7. Existing native enums
and use-site storage are unchanged. The member-remap/association/exact-parameter
inventory decreases from **1310/157/62 to 1274/121/27**. Qualified totals
are **65/424/290**; inherited/fixture alignment earns zero credit.

Six authoritative IDLs and twelve directly shipped headers carry the new
facts; eight derived headers are regenerated over the complete import/include
closure. New DXGI1_4 and DXGI1_5 pre-MIDL selections supply their own helper
includes. All 22 affected actual production owners are refreshed under their
unchanged mains/settings/traversals and existing architecture policy. The
complete actual emission has the entire accepted `F781562F...` API with zero
unmasked delta. Separate constants, manual sources and enum corpora are retained;
fresh complete native namespace payloads replace affected bodies.

The first GDI13 producer failed because FONT_CHARSET is not an existing native
group. Five rows are individually retained for FONT_CHARSET,
FONT_CLIP_PRECISION and OBJ_TYPE prerequisites; only FONT_CHARSET has a
reproduced failure. The supported GDI8 includes byte-backed font groups on
native DWORD parameters, so old width/signedness rejection is not a current
limitation. An initial full emission also exposed four missing Debug
associations: the production main consumes ImageHlp.h, not its DbgHelp.h
mirror. Both shipped declarations now carry the same facts; no main or sidecar
fallback is changed.

Whole Shell replay exposed an existing fixture's use of the unpatched
ObjIdlbase dependency, losing three already accepted IStream associations in
inherited C-vtable slots. The fixture now applies that existing owning patch
and converts the two preprocessor-included XML IDLs. Strict full-byte
assertions remain unchanged. These inherited replay corrections earn no new
transfer credit. Original wrong-owner output and setup/fixture failures remain
separate evidence.

All 83 cases in the final focused cohort pass: 34 new native declaration,
storage, ABI, callback and whole-owner replay cases, 47 existing association
cases and two existing owning replay controls. The actual candidate also passes
all 54 integrity cases. These local checks are not a hosted ordinary/output gate.

No type/JSON, FreeWith, NCRYPT, namespace-route, brush, four MSI scalar or six
meaningful cleanup-context policy is selected. Unprobed selectors remain
unprobed, not declared reader limitations. Publication, stack/base changes,
new-reference generation and Agent merge resume are not authorized.

### Previously qualified MSI parameter owner continuation

A fresh recount at accepted `78090f60` finds 1340 emitter member-remap rows and
187 AssociatedEnum contributions, including 92 remaining parameter selectors.
The next coherent MSI owner slice transfers 16 associations to four unchanged
native enums in directly consumed Msi.h and its owning post-MIDL patch.
Its exact 16-row RSP deletion leaves four reserved-scalar rows individually
retained. No generated IDL output, whole JSON record or sidecar type fact is
selected. Whole-header replay and the isolated fresh Setup refresh are
complete, and all 60 focused cases pass: 13 MSI cases plus the existing 47
association cases. The final complete actual WinMD is `3F5883A2...`; its
`F781562F...` complete API and the image itself equal the accepted saved local
checkpoint, with a zero-byte unmasked API delta. The hosted `CE6E0011...`
image has a different build identity but the same complete API.
Actual-candidate integrity passes 54/54.
The original private 53/1 stale runtime-allowlist failure remains saved; the
passing run uses the unchanged current tracked asset, not a new allowance.
MSI source/semantic review is accepted as an internal checkpoint at frozen
inventory `B02EF2B1...`; its immutable source bundle and accepted science remain
separate from the next combined proposal. MSI-only publication remains held.
Candidate row totals are 65/374/290, not hosted acceptance.
The fresh proposed-RSP recount is 1324 member-remap rows, 171 AssociatedEnum
contributions and 76 remaining parameter-associated-enum selectors.

The saved 20-site trial proves a separate scalar transport gap: `_Reserved_`
on MsiDatabaseGenerateTransformA/W::iReserved1/iReserved2 retains Reserved but
adds Optional and loses In in the complete actual API. Standard SAL's macro
is pointer/NULL-oriented, and the current emitter makes every Reserved
parameter Optional without examining storage. The four original rows,
MsiQuery.h and its patch are restored exactly; the trial image, complete
unmasked delta and sources remain saved. This is not the Wlan reserved-NULL
cleanup exception, and no scalar/nullability policy or reader repair is
invented here.

The six remaining standalone return-cleanup selectors are exactly
BeginUpdateResourceA/W, CreatePrivateNamespaceA/W and OpenPrivateNamespaceA/W.
They remain held meaningful-context choices, not blockers for MSI parameters.
The separate 30 FreeWith output facts, type/JSON facts, NCRYPT relationships,
active/unresolved namespace routes, lower stack members and consumers are not
changed by this proposal. Published totals remain 65/358/290 until a separately
reviewed new-head ordinary/output gate accepts a later publication.

### Combined parameter milestone: accepted MSI16 plus supported Theme14

Fourteen current Theme property-identifier associations now move from exact RSP
rows to signed native `int` parameters in directly shipped Uxtheme.h and its
owning post-MIDL patch. The existing unsigned THEME_PROPERTY_SYMBOL_ID group,
its complete native constants and the GetThemeBitmap::dwFlags association are
unchanged. This qualifies current width/signedness-independent association
handling rather than repeating the old storage-conflict diagnosis.

All 22 focused cases pass: 13 new Theme cases and nine unchanged Theme controls.
The six C/C++ native pairs preserve the existing strict timestamp-excluded
object comparison and correct machines. Both entire owning Uxtheme/vssym32
headers replay exactly. A fresh three-target Controls refresh, accepted complete
MSI producers/maps and the actual combined emission produce the same
`3F5883A2...` local image and complete `F781562F...` API, with zero-byte full
unmasked delta. Actual-candidate integrity passes 54/54. Accepted MSI16's
60-case cohort remains preserved, not rerun or added as disjoint coverage.

The first new fixtures lacked native FAR/NEAR qualifiers and truncated the
multiline GBF_VALIDBITS dependency. Their original 10/12 and 16/6 outcomes remain
saved; the final fixtures retain complete native dependency definitions.
The first full filtered emission also preserved a separate preparation failure:
raw ScrapeHeaders enum companions use the scraper header, while accepted final
pipeline companions use the constants header with System imports. All six
fresh/accepted Controls enum/constant namespace declaration bodies are identical.
Retaining those exact accepted companions and overlaying only fresh Controls
methods closes the bounded retry without producer edits, a global constants
rescrape, a reader fix or an assertion/metadata mask.

One of the selected 15 rows remains held individually:
GetThemeSysColorBrush::iColorId. The native SDK comment specifies winuser.h
system-color indices (COLOR_SCROLLBAR is 0), while the current official
[documentation](https://learn.microsoft.com/en-us/windows/win32/api/uxtheme/nf-uxtheme-getthemesyscolorbrush)
lists TMT_* values (TMT_SCROLLBAR is 1601). This is a concrete documentation/
native-source conflict, not a demonstrated reader limitation or adjudicated
incorrect association. The main candidate keeps the exact original RSP fact
and leaves the declaration unannotated. A separate saved one-row deletion-only
variant is reserved for bounded semantic review, with no substitute enum and
zero native transfer credit; it is not incorporated into this candidate.

The combined main proposal contains **30 native transfers = MSI16 + Theme14**,
zero new defect retirements and local totals **65/388/290**. A direct recount
finds 1310 member-remap rows, 157 AssociatedEnum contributions and 62 remaining
parameter selectors. Published totals remain **65/358/290**. The four MSI
scalar facts, six meaningful cleanup choices, all type/JSON/NCRYPT/routes,
lower stack/bases/consumers and unrelated tooling remain unchanged.
Combined source review and a later ordinary exact-new-head/output gate are
still required before publication.

### Separately attributable published producer-lifetime checkpoints

The next owning family contains 82 standalone producer-cleanup RSP rows.
Separate core26 and DeviceQuery6 checkpoints move 32 cleanup facts to their
native declarations, preserving the complete semantic API. Their only dump
differences are five identical cleanup declarations moving before producers.
Core and DeviceQuery focused checks each close 12 distinct cases, retaining
the original missing-dependency fixture failures separately.

The next direct-header slice moves 38 further cleanup facts across 20 owners.
Its original-SDK patch replay preserves every complete authored header. Fresh
scraping of 18 actual producer partitions and full emission produce WinMD
`1D101D89...` and complete dump `8E46DB91...`. The entire API delta against the
preceding native32 checkpoint is only the four approved GDI return-attribute
removals and unchanged cleanup declaration ordering. All 27 selected cleanup
declarations retain identical signatures, attributes and namespace placement.
Four independently reviewed
GDI rows retire incorrect associations: recording HDC returns cannot be freed
by DeleteMetaFile/DeleteEnhMetaFile, whose parameters are different resources.
These are **four defect retirements and zero header transfers**; neither native
Close function is substituted and HDC type-level facts remain unchanged.

The published row delta is **74 removals = 70 qualified native transfers + four
approved defect retirements**, not an entire-migration claim.
Exactly eight standalone producer rows remained at this checkpoint. The next
combined candidate handles AmsiInitialize and WlanOpenHandle separately from the
six contextual resource/namespace choices below.

### Published combined candidate: AMSI1, Wlan1 and OLE25

The two accepted lifetime contributions retain their separate source/output
checkpoints. AmsiInitialize uses its authoritative IDL `cpp_quote` declaration,
metadata-only cleanup forward declaration and registered pre-MIDL patch.
WlanOpenHandle uses its real WlanCloseHandle declaration: only additional
non-function pointers with native Reserved-name, precondition and NULL facts
qualify. Optional, unannotated, scalar and name-only arguments remain rejected.
Meaningful context arguments have no default cleanup policy. The existing
shift-left specification records this bounded exception.

The next coherent owning family moves **25 parameter AssociatedEnum facts**
onto 14 Ole2 export parameters and 11 COM parameters owned by OleIdl, ocidl and
vbinterf. All eight existing native enum definitions, identities, storage and
sidecar type facts remain unchanged. Generated headers derive their carriers
from authoritative pre-MIDL IDL; directly shipped Ole2/vbinterf headers retain
their post-MIDL patches. No whole enum JSON record is retired for these uses.

Actual combined WinMD `3F5883A2...` and complete API `F781562F...` are
byte-identical to the accepted saved Wlan checkpoint. Thus the entire OLE-only
API delta is empty. Relative to published native70, the combined complete delta
only reorders the identical AMSI and Wlan producer/cleanup declarations; all
declarations and attributes are preserved. The combined row delta is
**27 native transfers = AMSI1 + Wlan1 + OLE25**, with qualified published totals
**65 whole JSON retirements / 358 manual emitter rows / 290 enums remaining**.
The earlier four GDI defect retirements are not recounted as transfers.

Its first `16ec4e88` ordinary attempt failed the strict CoreCom whole-owner
fixture. The saved preparation had converted import dependencies but omitted
preprocessor-IDL includes. The unchanged converter's complete 15-owner,
31-edge closure, including four such includes, reproduces all three complete
ocidl.h, oleidl.h and amsi.h outputs. The approved repair updates only those
three generated headers, preserving all 27 transfers and the complete API.
Ordinary `78090f60` qualifies the repaired preparation; it does not
retroactively accept the original failed run or weaken any fixture/comparer.

Owning SDK patches replay whole-source equality, the existing 47 association
regressions and actual-candidate 54 integrity cases pass, and only ComOle is
freshly scraped over the accepted complete
AMSI/Wlan producers. Private preparation failures remain retained: shared IDL
imports must resolve to their real owners, MIDL input names follow production
lowercase spelling, and a uniform SDK header root must retain the repository
SAL/include priority. These are evaluation-input corrections, not new reader
fixes or RSP fallbacks; no global constants are rescraped.
The first integrity run retains 53 passes and one stale runtime delegate-
allowlist failure. The already committed RPC dispatch-table row is present in
the source asset; copying the six unchanged authoritative assets closes 54/54.
The original root image and runtime assets are restored afterward.

Exactly six standalone cleanup rows remain: BeginUpdateResourceA/W,
CreatePrivateNamespaceA/W and OpenPrivateNamespaceA/W. Their meaningful context
arguments remain held; neither AMSI nor Wlan establishes a policy for them.
NCRYPT associations, active/unresolved routes, stack, bases and consumers are
unchanged. Further publication requires bounded source/semantic review and its
own ordinary exact-head gate.

## Historical published checkpoint: CryptXML20

Published head `78652d934715afefec83ec8d3febab054195d220` is independently
hosted-qualified by its own ordinary
[run 44490723920](https://github.com/jevansaks/win32metadata/actions/runs/44490723920).
All ten jobs pass. The actual standalone/comparison/packaged WinMD is
`F0244A605C84DB5573A2BB62F55E03D203745382B0D01CE652BDC0E170275C74`;
its complete dump is
`30D9B33163A1529ED9C34B14A2D8779016D7369A1E4AF0529BC7CA6A4110E01E`.
Use this run's actual raw producers and three automatic maps for continuation,
preserving all 21 cold callback corrections. Historical `499D...`, local
CryptXML20 `E59...` and earlier hosted outputs remain separate evidence.

This checkpoint retires **64 whole JSON records (41 enum definitions and 23
callback fixups) and 106 manual emitter rows**. It retains **291 enum records,
four callback selectors and all 436 autoTypes records**. The native CryptXML
status-error bitmask is now header-owned; the actual DWORD field remains UInt32
with its association, and the algorithm-error bit is the native `4`, not
the former JSON `5`. The exact-head hosted gate includes raw 1010-case tooling,
175 SDK-patch, 44 workflow and 54 integrity scope plus actual output qualification.
It does not release another publication, merging, restacking or consumer work.

### Historical transform-flags21 continuation

The bounded next probe retires only `CRYPT_XML_TRANSFORM_FLAGS` from JSON,
defines its unscoped UInt32 flags group in `cryptxml.h` and associates the native
DWORD `CRYPT_XML_TRANSFORM_INFO.dwFlags`. The SDK query-string flag is `4`, not
the former JSON `3`. Native x86/x64/ARM64 C and C++ controls preserve the complete
record's size, offsets, field width and independent bits.

One actual owner refresh and complete emission from the accepted hosted
materialization produce WinMD `32523FCE...` and dump `7922EFE1...`.
The complete unmasked API difference is exactly that native-value correction
and enum-projected-field to UInt32-plus-association change. Their exact two-block
inverse reconstructs the complete accepted `30D9...` dump. Every raw producer
change is accounted separately and all three cold pointer maps are unchanged.
No new production reader fix or legacy fallback is required.

The original focused report preserves three passes and six native fixture
include-path failures. A fixture-local `/I` correction exposes the already
staged SAL dependency without changing declarations or assertions. The corrected
nine cases plus six existing native controls pass; the six new ABI cases retain
twelve COFFs in six byte-identical pairs. The separate actual-candidate/current-
asset integrity run passes 54 cases and is not rerun after this test-only repair.
All original execution inputs and restoration evidence remain retained.

The native/scientific cohort is independently accepted. The approved
algorithm-error documentation correction is applied without rerunning that
science; original frozen evidence is preserved. Transform-only totals are **65 whole
JSON retirements / 106 emitter rows / 290 enums**, distinct from publication.
The continuation now uses large coherent batches, bounded semantic/source
checks and progress reports rather than a separate one-enum publication gate.
Staging, commit and push still require the next substantial scope report/review.

### Large result-policy batch: separately attributable local checkpoints

The selected family is **151 result-policy emitter rows: 52 exports and 99 COM
selectors**. The first internal checkpoint moved 52 exports into 17 directly
consumed native headers. The next settled slice adds 55 IDL-backed and ten
shipped-method policies, using 13 authoritative IDLs and 12 regenerated headers.
All 35 selected SDK patches (13 pre-MIDL and 22 post-MIDL) replay from the original
SDK inputs to the authored sources.

Together these slices introduce **117 native policies and retire 119 RSP rows**:
116 effective old-policy replacements, one corrected `IDXGIFactory::EnumAdapters`
selector, one redundant inherited `IMoniker::IsDirty` row and one absent
`IDXGIDecodeSwapChainPartner::PresentBuffer` row. Correcting `DXGIFactory` activates
an ineffective selector; the absent partner is retired, not recreated or counted
as a transfer. Result-policy rows are **151 -> 32** and total member-remap rows
**1592 -> 1473**. These units count RSP rows, not whole JSON records.

Fresh scraping of 22 actual producers and full emission produce local candidate
`360738F6...` and complete dump `F8AFFB39...`, retaining 35,385 types. Relative to
the separately qualified 52-export checkpoint, the complete difference is exactly
64 legacy result-attribute removals and 65 `PreserveSig` additions, with all 65
native method identities checked. Signatures, parameter/SAL facts, namespace
placement, LastError and DLL selection are unchanged. This is intentional policy
transport to native result preservation, not custom-attribute byte equivalence.

The bounded engineering fixes are qualified after preserving their original
failures: MIDL carriers must follow completed interfaces and use qualified method
names; IUnknown's fallback carrier must exclude its hand-written overloaded
branch. A declaration annotation also exposed a real first-parameter MIDL retval
reader defect on `IADsPropertyList::Next`. Starting FunctionDecl parameter-token
inspection at the native declarator preserves the genuine `[retval][out]` fact;
callback typedef/field ranges are unchanged. The current result/carrier/transform
controls pass 70 cases, existing native retval controls pass six, six real SDK
families pass, and this actual candidate passes all 54 integrity cases with the
six current authoritative assets. Previous runtime assets and root WinMD are
restored. The earlier integrity failure used a stale runtime delegate allowlist;
its missing RPC row was already present in the committed source asset.

The broader combined tooling/SDK run retains **1117 passes and five failures
among 1122 cases**. Three explicit-availability MIDL fixtures lacked the helper;
two old SAL-only native-byte expectations omitted the newly qualified
Audioclient/axextend/UrlMon result carriers. Fixture repairs retain full byte,
SAL, encoding and newline assertions, add only those exact expected edits, and
select the actual authored Read prototype rather than the first unrelated
carrier. All five original failures pass in a separate six-case run, whose
sixth case is an unchanged Imaging control. The original report is not rewritten
or called an all-passed run. The additional metadata-utility and scraper suites
pass 17 and 58 cases; the disjoint coverage is 1197 cases with every observed
failure resolved separately. Production output is unchanged by these test-only
repairs; ordinary exact-new-head CI remains required after publication release.

One retained RSP dependency is maintained rather than counted as a migration:
including the helper shifts d2d1.h's anonymous enum from line 89 to 90, so its
existing positional remap must follow that line. A regression checks the actual
native enum location. No enum JSON fallback or output mask is added.

The separate **18-header / 90-method / 43-interface / 121-Optional-addition** SAL
refresh is now approved and qualified as its own saved checkpoint against the
settled result plus 905-route candidate: WinMD `4FF5A015...`, full API
`E6025FC8...`. Its complete delta is exactly 121 Optional facts, four Out-to-InOut
changes and SetItemChoices InOut-to-In plus CountParamIndex=1, on the intended
90 methods/43 interfaces. The sole historical inventory-label correction is
SetData's actual IOleCache owner, not IDataObject; its signature pair is unchanged.
All 54 actual-candidate integrity identities are closed by the original 53
passes plus one corrected scratch-log-backed rerun, not one fresh all-green
54-case report. Six native C/C++ COFF pairs across all three architectures are
identical for the three changed direction/count methods on two owners.
The reviewed 98-source proposal, its `360738F6...`/`F8AFFB39...` outputs and all
18 before-header copies remain preserved. Its 32 result policies are completed
in the following separate result-only slice. This regeneration retires no sidecar rows and is
neither result-row progress nor a reader blocker.
NCRYPT provider/key `AlsoUsableFor` annotations remain as the user decided.

The final result-only checkpoint moves the **32 remaining policies into 17
authoritative IDLs and 17 owning pre-MIDL patches**. Their actual include closure
regenerates **19 headers from 54 converted inputs**, not 17 direct headers alone:
`PropIdl.h` and `strmif.h` also derive from included changed IDLs. All 19 MIDL
roots pass and all 17 original-SDK patch replays match the authored input bytes.

Fresh 15-partition scraping and complete production-order emission yield WinMD
`D76C03B59E8AD319F790C23A98622D88AA280548D1EB7DE34D3F4E5A1B924079`
and complete API
`7FA8EA90214795C9C29C575A1016653A5D98250342477204DB40BFC7302523C1`,
retaining all 35,385 types. Against accepted SAL dump `E6025FC8...`, the complete
delta is exactly **32 CanReturnMultipleSuccessValues removals plus 32 PreserveSig
additions**, on those exact 32 methods, with no additional SAL, parameter,
namespace, signature or field changes. Actual final-candidate integrity passes
54/54 using current assets and its real scratch logs. This slice changes result
rows **32 -> 0** and member-remap rows **1473 -> 1441**.

The original scrape failed six incomplete-owner carriers: five `IXmlReader`
methods and `IMILBitmapEffectPrimitiveImpl::IsDirty`. Interface-local completion
is insufficient inside a MIDL library, which hoists these quotes before generated
interfaces. Moving only these six carriers after their complete enclosing
libraries fixes actual scraping; no reader change or RSP fallback is needed.
`WbemCli.Idl`'s saved authored input also now preserves the original SDK's CRLF;
its earlier LF copy already matched normalized content and converted identically.
Both original preparation failures and their corrections remain retained.

The first private emission passed integrity but its temporary settings override
changed response-file order, relocating nine existing attributes relative to
documentation. The corrected override retains the exact production order and
reuses the same fresh producers. Its complete diff needs no order normalization
or known-difference mask. Original output, failed exact-diff checker and 54-pass
report remain separate; native production was not rerun for this private ordering
correction.

Across the full selected family, **151 RSP rows retire and 149 native policies
are added**: 148 effective replacements plus the one corrected DXGIFactory
selector. The inherited and absent rows are not successful header transfers.
Result-policy rows are **151 -> 0** and total member-remap rows **1592 -> 1441**.
The original reviewed 98-source proposal, SAL refresh and final 32-result
checkpoint retain separate source inventories and complete output comparisons.

Combined unpublished totals are **65 whole JSON retirements / 257 manual
emitter rows / 290 enums**, where 257 is the historical 106 plus all 151 result
RSP retirements. Published totals remain **64 / 106 / 291**. The separately
qualified 905-route cleanup below preserved its immediately preceding complete API.
The unchanged 98-source proposal has passed normal substantial source/semantic
review. Publication preparation still requires fresh actual branch/ref/stack
preflight and its own ordinary new-head CI/output qualification. Separate SAL
and remaining-result checkpoints retain their own scope and inventories; no
merge, restack, base or consumer change is released.

### Redundant namespace routes: separate qualified local slice

Only the reviewed 905 redundant/inert routes are removed: **3164 -> 2259** active
rows. The removal is 543 enums, 75 structs, 99 imports, two callbacks, 21 prewritten
constants, 151 unconditionally non-emitting empty-import methods and 14 absent
names. All 2141 active public-placement routes, 111 unresolved constant routes
and seven wildcards remain. Comments and retained row order are unchanged.

The researcher's accepted-parent comparison is not used as a proxy for this
evolving candidate. Complete fresh emission from the immediately preceding
qualified result producers yields the identical `360738F6...` WinMD and
`F8AFFB39...` complete dump, including all 35,385 types. Its already run 54-case
actual-candidate integrity therefore covers these same bytes; no reference
regeneration or test rerun is needed. This cleanup retires namespace routes,
not another 905 annotations or JSON/emitter records, and introduces no public
namespace, SAL or result-policy change.

## Historical major checkpoint: migrations through mixer19

The following checkpoint descriptions preserve their then-current counts,
qualification state and outputs. The current continuation baseline is the
CryptXML20 hosted output above, not an earlier incremental or hosted artifact.

This checkpoint publishes the complete, independently reviewed continuation
through `MIXERLINE_COMPONENTTYPE`, above `7723abbadcb334feb2cb831c3f8533c54026d12e`.
It retires **63 whole JSON records (40 enum definitions and 23 callback fixups)
and 106 manual emitter rows** beyond that published checkpoint. No later local
cohort is included. The branch, PR base and complete native stack remain unchanged;
this is not a request to merge them.

| Accepted checkpoint inventory | Before continuation | Through mixer19 |
|---|---:|---:|
| Enum JSON records, including additional-use/CLR records | 332 | 292 |
| Function-pointer fixup records | 27 | 4 |
| autoTypes records | 436 | 436 |

These are complete record retirements, not counts of successful probes,
annotation atoms or emitted APIs. The four remaining callback selectors are
`PTHREAD_START_ROUTINE`, `INTERNET_STATUS_CALLBACK`, `PBMCALLBACKFN` and
`LPFNADDPROPSHEETPAGE`. Contextual `NCRYPT_KEY_HANDLE` ownership, the nine CLR
exceptions and unqualified external-consumer changes remain separate boundaries.
The older mixed-unit RSP tables and TSV below are historical measurements; they
are not recomputed by subtracting JSON records or callback counts.

**Headers, not mistaken sidecars, are authoritative.** Complete unmasked
comparisons retain source-proven constant additions and native value/storage
corrections. Examples include `WCTP_OPEN_ALL_FLAGS=1`, the four genuine MODEM
settings values and four PANOSE position constants. The latter remain native
globals, not members of font-value enums: `PAN_WEIGHT_INDEX`,
`PAN_CONTRAST_INDEX`, `PAN_MIDLINE_INDEX` and `PAN_XHEIGHT_INDEX` are offsets
2, 4, 8 and 9 in the ten-byte PANOSE record. The original incorrect PANOSE trial
is preserved and unaccepted; only its separately corrected output is included.
The original certificate-selection output with foreign callback reductions is
likewise preserved and excluded in favor of its corrected owner-scoped output.

Unlike the initial experiment, this checkpoint includes bounded reader/emitter
fixes within the existing contract: native callback inference and owner scoping,
annotation/import preservation, and associations on defining anonymous storage
fields without copying them onto synthetic promoted/ref-property carriers.
Actual SDK declarations, whole-record layouts, inactive physical declarations
and all producing architectures are qualified; no generated C# is edited.
Original fixture/setup, scientific and private-accounting failures remain
distinct from their separately named repairs.

The final independently accepted local candidate is
`499DD082A01F344A230C94FA7E88621B353552C992226E4C9E3BBE2A87F36971`;
its complete dump is
`B861CC410DE0179F5F4933DBE663F9915FB91AAA06E60D055C3FF5DA5601B884`.
Mixer19 preserves the complete 35,385-entry qualified/duplicate-ordinal identity
inventory and changes only its two native DWORD field associations relative
to corrected certificate-selection. Its original 9 focused and 54 actual-candidate
integrity cases pass. Owner qualification `4FC7CC12...` and independent review
`45172943...` bind the full 1,904-file generated inventory, three actual Audio
architecture traversals and complete selected SDK patch replay.

The first fresh publication gate retained four failures among 998 tooling
cases and one among 175 SDK-patch cases. Native C/C++ controls on x86, x64 and
ARM64 confirm the retval fixture's authored `__stdcall` field: the existing
emitter maps it to Winapi on every Windows target, whereas the old assertion
expected Cdecl on 64-bit targets. The other failure is stale context in a
test-only Uxtheme comment-proof patch after the accepted theme group migration.
The repairs change that expectation and proof context, not production output;
all other assertions remain. Separate corrected qualification is required.
Measured complete suite times of 23m03s and 22m29s justify increasing only those
two CI job budgets from 20 to 40 minutes. No case is disabled, and the historical
test-level timeout is unchanged.

Publication additionally requires fresh complete tooling, SDK-patch and workflow
controls on these exact accepted sources, followed by its **own ordinary
exact-head hosted pipeline**, including actual emitted output and integrity.
The green ten-job parent
[run 43825144303](https://github.com/jevansaks/win32metadata/actions/runs/43825144303)
qualifies `7723abba`, not this new checkpoint. The original unexplained
`Fixture.Apply` timeout is retained; later successful executions do not erase it.
CI-only maintenance may fix failing checks, but does not authorize review changes,
conflict resolution, external-consumer edits, stack mutation or merging.

The published through-mixer19 head's first ordinary
[run 44441448903](https://github.com/jevansaks/win32metadata/actions/runs/44441448903)
exposes a real consumer-definition dependency in all three KernelStreaming
targets and eight common-architecture consumers: commdlg.h references `COMMON_DLG_ERRORS` without
including cderr.h. The narrow repair adds that owning include only under the
metadata-Clang guard, with the corresponding original-SDK patch and an
actual-prologue regression on all three targets. The earlier sliced fixture
manually supplied the missing header and did not cover this dependency.
No native declaration, enum value, sidecar inventory or reader validation changes.
Refreshing all nine failed owners plus DlgBox produces the exact accepted
mixer19 WinMD and complete API dump above. The full 1,904-producer inventory
retains every declaration body; 16 companion files only refresh their preambles
to the already-qualified Audio preambles.
The original run remains separate from the repair's fresh qualification and
next exact-head hosted gate.

### Independently accepted cold hosted output and continuation baseline

The repair is published as `ebea529f73124343994ab8a848798cf3c67b212f`.
Its own ordinary [run 44455942988](https://github.com/jevansaks/win32metadata/actions/runs/44455942988)
completes all ten jobs successfully. Actual checkout merge `7a4f8354` has the
exact published source tree; no later CryptXML work is included. Both standalone
WinMD artifacts and the actual SDK NuGet package contain
`E244CF6D3ABDC96D472C7B2AE0A3CBB7BCE9AB5EF0DCFBED01FDCF70E651624C`;
the complete hosted dump is
`6F64104F8CB438EB7770F6B6DA192DA05E7A83342765539829F910BC0DF49CA0`.
These are distinct from the historical local `499D...` / `B861...` outputs.

Cold generation discovers 21 native function-type aliases omitted by all 17
inherited local automatic maps. Their 22 formal parameter occurrences across
14 methods now project as delegates, not pointers to delegates; native function
typedefs and their one-pointer consumers establish the correct depth. The
delegate declarations themselves are unchanged. The entire API difference is
limited to those complete method lines, including redundant Out removal and
mechanical unsafe removal. Native callback, actual-report, binary and complete
hosted-output qualification are now independently accepted.

Complete binary accounting also separates the direct local emission's default
assembly version `1.0.0.0` from hosted `71.0.170.31311`, its deterministic content
identity and resulting layout effects. No unexplained binary region remains in
the closed, independently accepted packet. Both actual 1,001-case tooling runs,
175 SDK cases, 54 integrity cases and 44 workflow cases pass; raw report identities
and the exact checkout-dependent theory-display substitutions remain retained.

Continuation uses the actual cold artifacts in workflow order x64, x86,
then ARM64. Their exact final selection
contains 2,187 files, including 986 raw C# producers and all three automatic
pointer maps. Do not mix in the stale 17-map cache or old modified C#; the old
1,904-file inventory includes a different raw-plus-modified execution surface.
Preserve every historical local and CryptXML proof. This does not release a
later publication, change the 292/4/436 published sidecar counts or permit merging.

## Preserved earlier checkpoints

**Earlier locally qualified migration checkpoint:**
[SNMP translation mode](#snmp-translation-mode), above `32629854`.
The actual local WinMD is `46E5A144...`; the fresh complete dump remains
`1F4F3839...`, with zero unmasked differences against the actual hosted parent.
Fresh complete 792+151 tooling/SDK cases and 54 actual-candidate integrity
cases pass. This continuation still requires its own ordinary exact-head
hosted gate; rejected earlier trials remain separate.

**Earlier hosted-qualified migration checkpoint:**
[SNMP status](#snmp-status),
`3262985403a5c4c308545726ec41b60d06d3ad8a`, above `cdc4b56c`.
Ordinary [run 43803176424](https://github.com/jevansaks/win32metadata/actions/runs/43803176424)
attempt 1 passes all ten jobs. Both original actual production artifacts are
`133F0EA1...`; their independently fresh complete dump is `1F4F3839...`,
and unmasked comparison against actual local `A6E3CDC5...` is zero.
Original standalone 768+175 and the distinct dependent-build 768+the same
175 preserve the exact local 943 identities and all required controls.
Eight original archives, ten logs and synthetic checkout bindings are
independently qualified under release `95C26F5C...`. Main Snmp carrier-only
equality is true with zero locator changes; all raw-file equality remains
false. The original object-only JSON inverse remains false, with a separate
exact full-record-line inverse. These are preserved evidence scopes, not
reader fixes or qualification inherited by the translation continuation.

**Prior hosted-qualified migration checkpoint:**
[Process DEP flags](#process-dep-flags),
`cdc4b56cbbd5eb71bf2eabca191d1c625146f618`, above `6cc18b8d`.
Ordinary [run 43569638942](https://github.com/jevansaks/win32metadata/actions/runs/43569638942)
attempt 1 passes all ten jobs. Both original actual production artifacts are
`BA215FA9...`; their independently fresh complete dump is `1F4F3839...`,
and unmasked comparison against actual local `71031816...` is zero.
Original standalone 768+175 and the distinct dependent-build 768+the same
175 preserve the exact local 943 identities and all required controls.
Eight original archives, ten logs and synthetic checkout bindings are
independently qualified under release `C25E4D0E...`. The retained emitter-only
NONE=0 and original eighteen locator shifts per physical producer remain
separate from native migration coverage and unchanged actual output.

**Prior hosted-qualified migration checkpoint:**
[HTTP initialization flags](#http-initialization-flags),
`6cc18b8d3dd94b5673ff3f6b094300f98c363d37`, above `e4fb35f9`.
Ordinary [run 43552560586](https://github.com/jevansaks/win32metadata/actions/runs/43552560586)
attempt 1 passes all ten jobs. Both original actual production artifacts are
`B223F11B...`; their independently fresh complete dump is `1F4F3839...`,
and unmasked comparison against actual local `9AB39D0E...` is zero.
Original standalone 768+175 and the distinct dependent-build 768+the same
175 both preserve the exact local 943 identities and all required controls.
Eight original archives, ten logs and synthetic checkout bindings are
independently qualified under release `0979A65F...`. Owner inspection uses
`511F`; independent inspection uses `E154`, not the same invocation.

**Prior hosted-qualified migration checkpoint:**
[WinUSB policies](#winusb-policies),
`e4fb35f93945797cd9cfd26a818a9b7d6ca0be4a`, above `15eed3ca`.
Ordinary [run 43536791650](https://github.com/jevansaks/win32metadata/actions/runs/43536791650)
attempt 1 passes all ten jobs. Both original actual production artifacts are
`848417E5...`; their fresh complete dump is `1F4F3839...`, and unmasked
comparison against actual local `56530D0B...` is zero. Original standalone
768+175 and the separate dependent-build 768+the same 175 both match the
exact local 943 identities. All eight original archives, ten original logs,
checkout bindings and complete test inventories are independently qualified.

**Prior hosted-qualified migration checkpoint:**
[VERIFIER_ENUM_RESOURCE_FLAGS](#verifier-resource-flags),
`15eed3cac412e47df2c6d387dbf690bcd413707b`, above `c7f54054`.
Ordinary [run 43518019743](https://github.com/jevansaks/win32metadata/actions/runs/43518019743)
attempt 1 passes all ten jobs. Both original actual production artifacts are
`400E8C77...`; their fresh complete dump is `1F4F3839...`, and unmasked
comparison against actual local `5EA5C4F0...` is zero. Original standalone
768+175 and the separate dependent-build 768+the same 175 both match the
exact local 943 identities. Original archives, checkouts, logs and all full
test reports are independently qualified; this is not inherited coverage.

**Prior hosted-qualified migration checkpoint:**
[NCRYPT_OPERATION](#cng-operation-group),
`c7f5405440ab3d07b9e92013b3c03dea8274a2ad`, above `0ce41004`.
Ordinary [run 43479214809](https://github.com/jevansaks/win32metadata/actions/runs/43479214809)
attempt 1 passes all ten jobs. Both original actual production artifacts are
`79DF3940...`; their fresh complete dump is `1F4F3839...`, and unmasked
comparison against actual local `F4ED7568...` is zero. Original standalone
768+175 and the distinct later dependent-build 768+the same 175 both match
the exact local 943 identities. The fresh dependent-build tooling reports
are separate executions, not copies of the standalone reports.

**Prior hosted-qualified migration checkpoint:**
[13 native-owner SDK groups](#native-owner-sdk-groups),
`0ce4100429765677993d5b06bf132e84d00dbe32`, above `728bf2c3`.
Its actual local WinMD is `ACB37EF4...` and hosted WinMD is `3A69DC26...`.
Ordinary [run 43438187413](https://github.com/jevansaks/win32metadata/actions/runs/43438187413)
attempt 2 passes all ten jobs; original reports, checkout trees and both
actual hosted binaries are independently inspected. Attempt 1's changed-files
HTTP 500/precondition failure remains preserved, not called generation
qualification. Only its explicitly authorized failed-jobs retry was used.

**Earlier hosted-qualified migration checkpoint:**
[26 further shipped SDK groups](#further-shipped-sdk-groups),
`728bf2c3a40ebb2f6de5511f7be82b9950656027`, above `fbd7a530`.
Its actual local WinMD is `5FB6EA33...` and hosted WinMD is `F1553FC9...`.
Ordinary [run 43413701369](https://github.com/jevansaks/win32metadata/actions/runs/43413701369)
passes all ten jobs; original reports, checkout trees and both actual hosted
binaries are independently inspected. Full raw output remains `1F4F3839...`.

**Earlier hosted-qualified migration checkpoint:**
[32 core SDK groups](#core-sdk-groups), `fbd7a53064adde9f80ae39e7bf3e75abbb159b5b`,
above the unchanged clean CI repair. Its actual local WinMD is `8DA7BE1C...`
and hosted WinMD is `A5099083...`. The fresh complete dump remains
`1F4F3839...` and unmasked actual-binary comparisons are zero. Ordinary
[run 43385556841](https://github.com/jevansaks/win32metadata/actions/runs/43385556841)
passes all ten jobs; original reports and both actual binaries are inspected.

**Earlier clean repair checkpoint:** [clean CI repair](#clean-ci-repair)
`d3a0f2beaa189529b61c76808efd55eb7ac21a7a`, following
the [27 DRT DLL overrides](#drt-import-overrides), 23 file/memory/PE groups
and previous 562 groups above `85444f25`.
The broader qualification also restores BOOL's legacy storage after exposing
bitfield backing-type changes; COLORREF's native selection remains.
Its actual hosted WinMD is `8FC4AA51...`; the complete 35,379-type dump is
`1F4F3839...`, byte-identical to accepted structural checkpoint 6d44.
Earlier authorized fictitious-handle/AssociatedEnum changes remain completely
accounted for relative to the original parent; no arbitrary API loss is
accepted. The dated quantities later in this document describe preserved
historical checkpoints, not the current totals.

**The earlier `350e73c0` clean CI failed.** Run 43338802835 passed all three
architecture scrapes but failed production emission, tooling tests and SDK
controls. Its build job produced no WinMD. The preserved local `6751041E...`
candidate and raw-dump equality do not qualify that clean hosted generation.
The [CI repair](#clean-ci-repair) is qualified by ordinary exact-head
[run 43359091013](https://github.com/jevansaks/win32metadata/actions/runs/43359091013):
all ten jobs succeed and the actual hosted WinMD is downloaded and inspected.
The repair restores one complete DEVPROPTYPE definition, not an entire JSON
corpus. Its fresh complete local WinMD is `5148224F...`, with the same full
`1F4F3839...` dump, unmasked comparison zero and 54/54 integrity. The following
tables describe the historical SNMP translation continuation inputs. The
continuation does not inherit hosted qualification from its parent: its own
ordinary run must independently produce and qualify the actual WinMD. Remaining inputs
are not blanket claims of failed migration.

| Inventory / units | Recovery | Current local | Net retired |
|---|---:|---:|---:|
| Original parameter attribute atoms | 770 | 361 | 409 |
| All RSP value rows | 146,789 | 134,675 | 12,114 |
| Allowed documentation URL rows | 90,502 | 90,502 | 0 (outside backlog) |
| Other RSP rows, mixed configuration/API units | 56,287 | 44,173 | 12,114 |
| Emitter `memberRemap` rows | 2,295 | 1,592 | 703 |
| LastError rows | 3,362 | 468 | 2,894 |
| Availability rows | 17,070 | 7,883 | 9,187 |
| Enum JSON records, mixed definitions/additional uses | 1,070 | 332 | 738 |
| autoTypes records | 444 | 436 | 8 |
| Function-pointer fixup records | 27 | 27 | 0 |

| Remaining category | Measured local quantity | Examination state |
|---|---:|---|
| Definition-bearing enum records | 308 | 663 whole definitions / 5,973 emitted native members / 1,393 listed SDK-native use sites remain migrated after complete restorations. The latest SNMP translation group adds four public associations and three real native members, including TRANSLATED=0. The accepted SNMP status group and its six associations remain exact. The preceding DEP group's existing RSP-only zero remains unmigrated and uncounted as a native member. The preceding 13-group cohort's 31 native sites remain 25 public associations plus six unchanged non-emitting native entrypoints. Previously recorded 13 inactive use selectors and 19 non-emitting legacy member selectors remain separate. Rejected outputs and restored closures are not coverage. |
| Additional-use enum records / selector rows | 23 / 55 | Exact retained FILE/REG/SNMP/process, STGM, COM/MIDL and Cloud closures; observed boundaries are in [PROBLEMS.md](PROBLEMS.md). |
| Genuine CLR flags request | 1 record | Native enum use override already redundant/retired; flags effect still unqualified. |
| Native type/storage/ownership inputs | 436 records | 424 legacy-storage / 12 native selections; genuine types remain. COLORREF storage and its redundant NativeTypedef flag are retired, not its record. BOOL/BOOLEAN and six DiagnosticDataQuery selections/producer closures remain restored; thirteen contextual cleanup records are separate boundaries, not all 436 records. |
| Parameter atoms | 361 | Individually inventoried; nine CLR selectors explicitly excepted. Two actual font/theme association controls isolate storage-policy conflicts on all three targets; this does not establish failure of all related selectors. |
| DLL mappings | 26,376 scan-derived rows; 373 explicit overrides | The explicit rows are 358 manual + 14 partition + 1 global. Twenty-seven shipped-DRT overrides moved into headers; all 145 peer mappings remain pending retained-header ownership qualification. Import scanning remains the specified default. |
| Other RSP operational/API rows | Exact file/option TSV | Parser/global/routing configuration is separate from semantic retirement; do not remove it to inflate counts. |

**Allowed external metadata:** the user explicitly permits all 90,502
documentation URL mappings to remain in `documentationMappings.rsp` for now.
They are separate from the annotation-retirement backlog and are not migrated
or removed here. No such exemption was granted to DLL mappings or other API
metadata; their unchanged state in these bounded cohorts is not an allowance.
The 44,173 non-documentation rows are not 44,173 semantic annotations:
26,376 are the checked-in scan-derived library table, 1,950 are parser/reference
configuration, and 15,847 are mixed API/policy/parser-review rows, including
3,159 namespace rows. The last category is neither distinct facts nor disjoint
from the parameter-atom inventory. The specification makes import scanning
the default; scan-derived rows are not 26,376 per-function header overrides.

The user redirected this experiment from broad sidecar retirement to a working
generation anchor. The diagnostic experiment remains in commit
`88991baf654ff0d89855a7005873addd92a76859`; its findings are not withdrawn.

The recovery restores the complete qualified parent **generation input set**
from `60188deb6ed2c22b14a5df028897b3a941a5d2aa`, without reverting tooling,
rewriting history, or changing lower stack layers. This conservative batch keeps
only the already-qualified parent header pilots. **No additional broad-migration
header coverage is claimed.** All 737 broad patches and their sidecar retirements
are deferred until they can be enabled in small batches that each emit.

## SNMP translation mode

The independently locally accepted continuation retires **one complete
SNMP_API_TRANSLATE_MODE definition, three real native members and four
SDK-native sites**. SNMPAPI_TRANSLATED=0, SNMPAPI_UNTRANSLATED_V1=1 and
SNMPAPI_UNTRANSLATED_V2=2 retain actual UInt32/nonflags storage. The scalar
SnmpSetTranslateMode parameter and the SnmpGetTranslateMode, SnmpStartup
and SnmpStartupEx pointers preserve their complete imports, documentation,
availability, existing IN/OUT/[In]/[In][Out] and uint returns. All six
accepted SNMP_STATUS carriers, its declaration and the overlapping startup
retransmit parameters remain exact, as do six whole unselected public
blocks, including PFNSNMPSTARTUPEX and SnmpListenEx's uint lStatus.
Neither smiUINT32 branch nor SNMPAPI_STATUS is globally remapped.

Only existing shipped WinSnmp.h, its existing post-MIDL patch, the whole
JSON/use record and one namespace bridge change generation inputs.
Frozen source `66B73883...` remains **260 logical / 238 physical files**.
The original **354-target SDK replay**, unchanged **403 raw / 407 prepared**
MIDL ownership, all 2342 headers and 644 route files are bound. Snmp alone
includes and explicitly traverses the owner; no other include-only route,
emitter RSP change, new fallback or tooling workaround is introduced.

The original focused and whole productions each retain **three physical
Snmp producers, nine raw files and twelve association observations**, with
no common reuse. Main Snmp.cs carrier-only equality is **true**, with zero
changed NativeTypeName locators and an identical whole ConstantsScraper
prefix. All raw-file equality is **false**: native int 0/1/2 constants and
the UInt32/nonflags header enum appear, while the whole JSON enum retires.
The complete inventory is **1886 paths = 1873 byte-exact + thirteen
classified changes**, including root/emitter-transformed files. Raw diffs
are preserved without normalization. The planned full-record-line JSON
inverse is exact; the preceding status cohort's object-only false and
separate full-line true remain unchanged historical observations.

Actual candidate
`46E5A144EECB3A2065621304FC8EB3503EDBC536D80E6D816696401D8750E076`
freshly dumps through unchanged owner `511F` to complete `1F4F3839...`;
wholly unmasked actual 133F-to-46E5 comparison is zero. Independent `E154`
freshly verifies that same complete output, all three enum members, four
whole selected blocks, six whole unselected blocks and absence of selected
public Apis constants. Writer14/tools93 remain unchanged.

Genuinely new original sequential **792/792 + 151/151**, followed by
**54/54 against actual46E5**, preserve exact disjoint local/hosted943,
distinct IDs/times, all18/24/separate12+12/108/3/3/6 controls and only the
original A6E3-to-46E5 integrity copy. Three original private inspection
failures remain preserved with separate corrections: an initially direct
parent-test receipt selector needed its existing local-join hop; the
post-actual54 guard rejected its stale parent-bin binding after the tests
passed; the original join similarly compared a historical pre-copy bin
observation with the current bin. Only the exact authorized mutable bin
transition uses the original wrapper's before/after hashes and times.
Every other preservation binding is rehashed. No test, copy, replay,
source production or candidate was repeated or changed for these checks.

Original join `41037D2B...` and independent publication release
`8716DC50...` bind source/producers `E1167243...`, original tests
`0713D841...`, fresh actual output `279FB39D...` and full guard
`57E8FE39...`. Raw observations are **15.36s focused; 13m41.80s whole
headers/constants; 4m34.80s emission**, without a causal claim or extra
benchmark. All historical timing increases, fallbacks, biometric import
failure/restoration and withdrawn unattempted RSP proposal remain preserved.
This publication does not inherit hosted qualification: its own original
ordinary exact-head output/full-test gate and independent immutable
publication review remain mandatory. No next cohort is selected.

## SNMP status

The independently locally accepted continuation retires **one complete
SNMP_STATUS definition, two native members and six SDK-native sites**.
SNMPAPI_ON=1 and SNMPAPI_OFF=0 are both real shipped macros, with actual
UInt32 storage and no Flags attribute. The six public associations are
SnmpListen.lStatus, SnmpSetRetransmitMode.nRetransmitMode,
SnmpRegister.state, and the nRetransmitMode pointers in SnmpGetRetransmitMode,
SnmpStartup and SnmpStartupEx: **three scalar / three pointer, six public /
zero absent**. Existing IN/OUT tokens, actual [In]/[In][Out], uint returns
through SNMPAPI_STATUS, all other parameters, imports, documentation and
availability remain exact. SnmpListenEx's uint lStatus, the complete
PFNSNMPSTARTUPEX delegate and both translation APIs/record are unchanged.
There is no global return-alias remap or new fallback.

Only actual shipped um/WinSnmp.h, its existing post-MIDL patch, the whole
JSON/use record and one namespace bridge change generation inputs.
Snmp is the sole direct include and explicit traversal, with no other
include-only partition. All 2342 native headers and 644 route files remain
bound. Frozen source `A862AB17...` has **260 logical / 238 physical files**;
the original **354-target SDK replay** recovers every live header under
unchanged 403 raw / 407 prepared MIDL ownership. WinSnmp is not a generated
MIDL output. The entire emitter RSP remains unchanged.

Focused and whole production retain three physical Snmp producers, nine
raw producer files and eighteen association observations, with no common
reuse. **Main Snmp.cs carrier-only equality is true, with zero changed
NativeTypeName locators; all raw-file equality is false.** Each native
headerConstants file gains exactly int OFF=0/ON=1, headerEnums gains the
UInt32/nonflags group, and the old generated JSON enum is retired.
Complete inventory covers **1886 C# paths: 1873 byte-exact / thirteen
classified changes**, including four root/emitter-transformed paths.
The initial 582 first-level inventory remains explicitly partial.
Original raw diffs are preserved without normalization. Actual output,
not an assumed suppression rule, proves no selected member constants leak
into public Apis.

Actual candidate
`A6E3CDC595D38CB74325BD7636A4694C5412BA71D44931E6DADC09811DFF49E9`
freshly dumps to complete `1F4F3839...`; wholly unmasked actual BA21-to-A6E3
comparison is zero, including both enum members, all six whole selected
blocks and four unselected public blocks. Unchanged writer14/tools93 remain
bound; owner inspection is `511F`, distinct from independent `E154`.
New original sequential **792/792 + 151/151**, then **54/54 against actual
A6E3**, preserve exact disjoint local/hosted 943 identities, distinct IDs
and times, all18/24/separate108/3/3/6 controls, and only the original
7103-to-A6E3 integrity copy.

Original join `E7871760...` and independent publication release
`967674F3...` bind independent source `3C1C3C55...`, actual output
`D390C61F...`, original tests `A8B6333A...` and full guard `6C43BF31...`.
The original virtual object-only JSON span remains strictly unequal;
the exact full-record-line inverse additionally removes only its two
leading spaces and trailing CRLF. Original private marker, constant-file
and inventory-checker failures/corrections are preserved, not source fixes.
The coordinator's original `72FFC9FB...` guard selector and separate
correction preserve immutable-parent hashes for two paths absent from the
DEP manifest; they do not imply those paths were in that manifest.

Raw observations are **14.45s focused; 13m33.78s whole headers/constants;
4m32.96s emission**, without causal attribution or an extra benchmark.
All earlier rejected snapshots, original139 artifacts, nine complete
fallbacks, biometric import failure/restoration and withdrawn unattempted
RSP proposal remain preserved. No tooling/helper/reader/fixture/CI change
is made. Reports describe local acceptance only: this head still needs
independent immutable publication review and its own ordinary hosted
actual-output/full-test qualification before another cohort.

## Process DEP flags

The independently locally accepted continuation retires **one complete
PROCESS_DEP_FLAGS definition, two native members and one SDK-native site**:
SetProcessDEPPolicy.dwFlags. PROCESS_DEP_ENABLE=1 and
PROCESS_DEP_DISABLE_ATL_THUNK_EMULATION=2 remain native DWORD / actual
UInt32/Flags. The whole setter and unselected GetProcessDEPPolicy getter
retain their signatures, KERNEL32.dll imports, LastError, availability and
documentation. Actual output has **one public association / zero absent
sites**. Its complete three-member public enum retains the existing
**PROCESS_DEP_NONE=0 emitter-only addition**: the entire emitter.settings.rsp
is byte-exact, there is no shipped NONE macro, and this zero is neither
migrated native coverage nor a newly restored fallback. Remaining JSON is
334 records: 310 named definitions, 23 additional-use records and one genuine
CLR flags request.

The actual directly shipped owner is um/WinBase.h. WinProg is its sole
explicit traversal; **25 total direct includes already include WinProg**,
leaving **24 other include-only partitions**, not 25 others. Original plan
`A9C89769...` and separate correction `705E4F3A...` are both preserved.
All 2342 header bindings, 26 route bindings, native roots and alias/backing
closure remain pinned. Only WinBase.h, its existing post-MIDL patch, the
whole JSON/use record and one namespace bridge change generation inputs.
Both old/new patches recover their exact header bytes from the shipped SDK;
the original full **354-target replay** is retained with unchanged
403 raw-SDK / 407 prepared-header ownership. WinBase is not a generated
MIDL owner and no removed surface is restored.

Frozen source is **258 logical / 236 physical files**. Focused and whole
production observe all three physical x86/x64/ARM64 WinProg producers,
with zero reused-common producers, both complete native members and the
setter carrier. All 25 include routes are bound in whole output.
**Strict carrier-only producer equality remains false:** exactly eighteen
NativeTypeName locators per physical WinProg producer shift five source
lines, preserving native line/column text. Every other body byte and the
whole ConstantsScraper prefix match the parent. Original raw diffs and
producers remain unnormalized. The unchanged final writer omits those
attributes; fourteen writer inputs and 93 installed tools/tests match the
accepted immutable parent. This is not a reader correction.

Actual candidate
`7103181637DB068A25FCD921D6F945F4FDE1B5299146EC7BDE366AD2A5287A3A`
freshly dumps to complete raw `1F4F3839...`; the original completely unmasked
actual B223-to-7103 comparison is zero. Owner inspection is `511F`;
independent fresh inspection is `E154`. Genuinely new sequential
**792/792 + 151/151**, followed by **54/54 against actual 7103**, preserve
the exact disjoint accepted local/hosted 943 identities, distinct IDs/times,
all 18 comparer, 24 DirectX/Media Foundation, separate 108 native no-op,
three SERVICE, three producer replay and six native ABI controls.
The only integrity copy is original 9AB3-to-7103 under unchanged 04DC/545A.
Joined local evidence `9BE0E313...` and independent publication release
`EF9B36E7...` bind source/producers `E614FF50...`, fresh actual output
`003C94B8...`, original complete tests `085A7C41...` and live guard
`F9146D17...`. The initial independent path-separator checker `D0D0595A...`
is preserved; its corrected inspection changes no production source.

Raw local observations are **31.38s focused; 13m40.47s whole
headers/constants; 4m41.23s emission**, without causal attribution or an
extra reference/benchmark run. All original 139 artifacts, HTTP archives,
logs/tests/output, nine complete fallbacks, biometric import rejection and
complete restoration, withdrawn unattempted RSP idea and historical
snapshots remain frozen. No tooling, fixture, helper, reader or CI change
is made. Its original exact-head ordinary run 43569638942 attempt 1 is
subsequently independently qualified under release `C25E4D0E...`: all ten
jobs pass, both actual BA215FA9 artifacts freshly dump to full1F4F3839,
and unmasked 7103-to-BA21 comparison is zero. Original standalone768+175
and distinct dependent-build768+the same175 retain exact943/all controls,
with eight full archives, ten logs and synthetic checkout bindings.
Original raw hosted x86 1247.69s / emission 319.67s remain archived alongside
earlier increases, without causal attribution. Owner511F is not independentE154.

## HTTP initialization flags

The independently locally accepted continuation retires **one complete
HTTP_INITIALIZE definition, two members and two SDK-native sites**:
HttpInitialize.Flags and HttpTerminate.Flags. CONFIG remains 2 and SERVER
remains 1, with UInt32 storage and Flags. HTTP_DEMAND_CBT remains a separate
unchanged constant with value 4. Both entire public signatures preserve
the native ULONG parameters, HTTPAPI_VERSION by value, uint returns,
HTTPAPI.dll/PreserveSig contracts, availability, documentation and optional
In/Out/Reserved pointer facts. Actual output has **two public associations /
zero absent sites**. Remaining JSON is 335 records: 311 named definitions,
23 additional-use records and one genuine CLR flags request.

HttpServer directly includes and traverses shipped um/http.h, which owns both
real macro operands and whole prototypes. The pinned 2342-header alias and
collision scan remains owner evidence; independent immutable-parent review
does not claim to reenumerate it. The group declaration stays inside the
existing Desktop/XP/extern-C gates. A complete raw inverse preserves every
prior annotation and unrelated header byte. Only http.h, its existing
post-MIDL patch, the complete JSON/use record and one namespace bridge change
generation input. All **354 consumed targets** replay to exact live bytes,
with unchanged 403 raw-SDK / 407 prepared-header ownership. No generated owner
is recreated; the namespace bridge is routing configuration.

Frozen source has **239 entries / 217 physical files**. Focused and complete
production verify UInt32/Flags, both values and six reused-common target
observations of the two native sites. **Strict producer equality after only
the selected carrier removal is false.** The original diff `7185449E...` and
checker `5BE50B47...` remain preserved: exactly eight NativeTypeName locators
at original lines 1313, 1319, 1330, 1341, 1352, 1363, 1370 and 2529 shift by
five lines, with identical native line/column text. Every other scraper-body
byte and the full ConstantsScraper prefix match the parent. There is no
source revision, generated-source normalization or API mask.

The unchanged writer's AddCustomAttributes deliberately omits
NativeTypeNameAttribute; the cleaner preserves it earlier. Actual writer
source is raw-parent-exact `06030F83...`; all fourteen emitter project inputs
and 93 installed tool/test files are pinned before emission and remain
unchanged. The initial private pin checker `459C...` assumed a filtered Git
hash equaled the raw blob; that failure and explicit checkout line-ending
bindings are retained, not repaired by changing source.

Actual candidate
`9AB39D0E45BD3E82D90273E807657E281ECDD1E0CDE0E3A335B9E98E82F4C1F3`
freshly dumps to complete raw `1F4F3839...`; completely unmasked comparison
against independently archived actual parent `848417E5...` is zero.
Genuinely new sequential **792/792 + 151/151**, followed by **54/54 against
actual 9AB3**, preserve the exact disjoint local/hosted 943 identities and
all 18 comparer, 24 DirectX/Media Foundation, separate 108 native no-op,
three SERVICE, three producer replay and six producer ABI controls. Original
IDs/times/wrappers, unchanged 04DC/545A and the sole justified 5653-to-9AB3
integrity copy are bound. Independent local acceptance/release is
`A5949DA5...`; joined local evidence is `8F626159...`. This is not a reader
correction or inherited hosted qualification. Its original exact-head
ordinary run 43552560586 attempt 1 is now independently hosted-qualified:
both actual B223F11B artifacts retain full 1F4F3839, unmasked 9AB3-to-B223
comparison zero and both complete original 943 inventories. Release
0979A65F separately accepts those original output/test/checkout bindings.

Raw local observations are **20.19s focused; 13m45.41s whole
headers/constants; 4m47.93s emission**, without causal attribution, extra
benchmarking or reference generation. All nine complete fallbacks, corrected
initial backing-constant seed account, original ten/eight rejections,
restored biometric import repro and withdrawn unattempted Documentation RSP
proposal remain unchanged. cryptxml value-policy observations remain deferred
and FONT_CHARSET unattempted.

## WinUSB policies

The independently locally accepted continuation retires **two complete
WINUSB_PIPE_POLICY / WINUSB_POWER_POLICY definitions, eleven members and four
SDK-native sites**: PolicyType on WinUsb_GetPipePolicy, WinUsb_SetPipePolicy,
WinUsb_GetPowerPolicy and WinUsb_SetPowerPolicy. Both enums remain UInt32 and
**not Flags**; these are policy identifiers, not bitmasks. All four entire
public signatures, native ULONG/SAL, return, handle, buffer/length contracts,
WINUSB.dll imports, LastError, availability and function documentation remain
unchanged. Actual output has **four public associations / zero absent sites**.
At this checkpoint, remaining JSON is 336 records: 312 named definitions, 23 additional-use
records and one genuine CLR flags request.

Buses directly includes and traverses both shared/winusbio.h and um/winusb.h.
The former owns all eleven real macro roots; the latter owns the four scalar
association sites. The pinned 2342-header closure has no dependent non-member
aliases or same-name native group collision. Two enum declarations stay
inside the existing Desktop/NTDDI_WINXP gates. Complete raw-byte inverses
recover both parent headers, preserving all prior annotations, BOM and
unrelated bytes. Only those two headers, their authoritative post-MIDL
patches, the two entire JSON/use records and two namespace bridges change
generation input. The existing wildcard admits the new winusbio patch:
all **354 consumed targets** replay to exact live bytes, with unchanged
403 raw-SDK / 407 prepared-header ownership. No generated owner is recreated.
Namespace bridges are routing configuration, not retired semantic facts.

Frozen source has **235 entries / 213 physical files**. Focused and complete
production verify both complete UInt32/nonflags value sets and four native
sites. Twelve target observations reuse the common producer; they are not
twelve physical sites. Exact removal of only the four selected aggregate
CppAttributeList prefixes and NativeAnnotations preserves every other Buses
producer body byte. The full ConstantsScraper prefix equals the parent;
focused output has no such prefix. The original private separate-attribute
checker assumption is preserved, not treated as a reader defect. No generated
source is edited and no final API difference is masked.

Actual candidate
`56530D0B2E68424DE110F86BD606A06963B70FD84ACF46CD02F031DA207D8196`
freshly dumps to complete `1F4F3839...`; unmasked comparison against actual
hosted parent `400E8C77...` is zero. Genuinely new sequential **792/792 +
151/151**, followed by **54/54 against actual 5653**, preserve the exact
disjoint local/hosted 943 identities and all 18 comparer, 24 DirectX/Media
Foundation, separate 108 native no-op, three SERVICE, three producer replay
and six producer ABI controls. Unchanged 04DC/545A assemblies, original
reports, accepted local 5EA5/both hosted 400E references and historical
rejections are hash-bound. Independent final local acceptance/release is
`892B5433...`; joined local evidence is `45626E0A...`. Its exact e4fb35
ordinary run 43536791650 subsequently independently qualifies both actual
8484 artifacts, complete output and both original 943 inventories; final
hosted acceptance/release is `989438B4...`.

Raw local observations are **14.42s focused; 13m50.01s whole
headers/constants; 5m00.26s emission**, without causal attribution, extra
benchmarking or reference generation. All nine complete fallbacks, corrected
initial backing-constant seed account, original ten/eight rejections and the
restored biometric import repro remain unchanged. The biometric Documentation
RSP proposal stays withdrawn and unattempted; no tooling fix is claimed.
cryptxml value-policy observations remain deferred and FONT_CHARSET unattempted.

## Verifier resource flags

The bounded continuation retires **one complete VERIFIER_ENUM_RESOURCE_FLAGS
definition / two emitted members / one SDK-native site**, the actual public
VerifierEnumerateResource.Flags association. Its UInt32 storage and Flags
policy remain unchanged: DONT_RESOLVE_TRACES is 2 and SUSPEND is 1. The native
ULONG parameter, return, ResourceType association, callback, context and
verifier.dll import remain unchanged. Only avrfsdk.h, its authoritative
post-MIDL patch, the complete JSON record and one namespace bridge change
generation input. The bridge is routing configuration, not a retired fact.
At this checkpoint, the remaining 338 JSON records are 314 named definitions, 23 additional-use
records and one genuine CLR flags request.

ApplicationVerifier actually includes and traverses avrfsdk.h; FileHistory
includes it without traversing it and does not produce this enum. The pinned
2342-header macro closure contains precisely the two real operands and no
dependent non-member aliases. The native byte inverse recovers the complete
parent header, preserving BOM and every unrelated byte. All 353 consumed
post-MIDL patches replay to exact live bytes. Fresh enumeration distinguishes
403 raw-SDK ownership rows from the unchanged 407 prepared-header rows;
the four inherited prepared-only owners are not recreated. Neither inventory
identifies avrfsdk.h as a generated header. An initial private wrong-root
407 expectation is preserved, not called a native rejection.

The frozen source has 230 entries / 208 physical files. Focused and complete
production output verify both members, UInt32/Flags and all three target
storage observations of the one native declaration. Every other scraper
producer body byte equals the parent after removing only the selected
CppAttributeList/NativeAnnotation pair. The exact ConstantsScraper prefix
distinguishes header-only focused output from the later full output; the
original strict cross-stage comparison and unmasked raw diff remain preserved.
No generated source is edited and no final API difference is masked.

Actual candidate
`5EA5C4F0532DC60C0144302C223B68BD2AEF42CCCE4A2F790E9D3F549383B600`
freshly dumps to the complete `1F4F3839...`; comparison against actual hosted
parent `79DF3940...` is unmasked zero. The complete enum and whole public
signature match, with **one public association / zero absent sites**.
Genuinely new sequential **792/792 + 151/151**, followed by **54/54 against
actual 5EA5**, preserve the exact disjoint local/hosted 943 identities and
all 18 comparer, 24 DirectX/Media Foundation, separate 108 native no-op,
three SERVICE, three producer replay and six producer ABI controls.
Source, unchanged 04DC/545A assemblies, actual binaries and original reports
are hash-bound before/after. Independent local acceptance is `C2EF82B0...`;
joined local evidence is `C6DCB9C7...`. Its own ordinary exact-head
[run 43518019743](https://github.com/jevansaks/win32metadata/actions/runs/43518019743)
attempt 1 subsequently passes all ten jobs. Both actual hosted artifacts are
`400E8C77...`; fresh full dump `1F4F3839...`, unmasked local-to-hosted comparison
zero and both distinct standalone/dependent-build full-test inventories are
independently accepted. This qualification does not qualify the next head.

Raw local observations are **31.36s focused; 13m32.50s whole
headers/constants; 4m51.49s emission**. Concurrent tests and differing runner
conditions preclude causal performance claims; no benchmark or reference
regeneration is performed.

### Preserved biometric import rejection

The preceding WINBIO_SETTING_SOURCE / WINBIO_POOL trial is not coverage.
Both native groups, six member values and five native associations pass
focused generation, but complete emission fails with four CS0246 diagnostics
at SecBitomet.headerEnums.modified.cs lines 122/127: existing Documentation
mappings require the missing Foundation.Metadata import. The header-enum
writer receives only `using System;`; the cleaner transfers the attributes
without adding that namespace, whereas legacy JSON enum output receives
ConstantsScraper's metadata import. This is managed source/import integration,
not native typedef, value or storage rejection. No biometric WinMD exists.

Its original frozen sequential 792+151 passes are preserved separately and
cannot qualify a missing output or the changed verifier source. Both complete
definition/use/namespace/native-header/patch closures are restored to exact
c7f540 bytes, retaining all preexisting WinBio annotations. The proposed
two-row Documentation RSP qualification was never attempted and is withdrawn;
the remap decoder does not establish support for dotted attribute names.
documentationMappings.rsp remains unchanged. Preserve this real documented
enum repro for a separately authorized minimal import fix and regression.
All nine earlier complete fallbacks and original ten/eight rejections remain;
cryptxml value-policy observations remain deferred and FONT_CHARSET unattempted.

## CNG operation group

The bounded continuation retires **one complete NCRYPT_OPERATION definition /
five emitted members / two SDK-native sites**, both actual public associations:
NCryptEnumAlgorithms.dwAlgOperations and NCryptAlgorithmName.dwAlgOperations.
Its flags and UInt32 storage are unchanged. Only ncrypt.h, its authoritative
post-MIDL patch, the complete JSON retirement and one namespace bridge change
generation input. The bridge is routing configuration, not a retired fact.
At that checkpoint, the remaining 339 JSON records are 315 named definitions, 23 additional-use
records and one genuine CLR flags request.

The original ten-group trial rejects TRUST_TYPE_DCE and
TRUST_ATTRIBUTE_FILTER_SIDS: their native definitions are guarded by
`_WIN32_WINNT < 0x0502`, not visible in the actual modern translation units.
Both complete trust definition/use/routing closures are restored. An earlier
missing-INCLUDE failure is local Visual Studio setup, not that native-input
rejection. A private patch serializer also miscounts NTSecAPI's four preserved
form-feed bytes as lines; LF-only splitting corrects the authoring mechanism.
The actual header and patch are restored to exact parent raw bytes.

The remaining eight groups pass focused generation but their actual full
`33217838...` candidate is rejected: the complete raw diff contains only
eleven added `int` globals through seven dependent alias closures. All eight
groups' 50 members and twelve native sites remain unchanged in that rejected output.
The original eight-group 792-case pass is preserved but cannot qualify either
that API change or the final changed source; no eight-group 151 was run.

ConstantsScraper initially seeds writtenConstants from valid generated Apis
fields via ScraperUtils.GetConstants **before loading remaining JSON**.
The actual generated header backing constants already provide the typed roots
for these aliases; they need not first enter through the later
!updatedEnum/AddConstantInteger path. The emission predicate also includes
nativeTypeName and headerEnumMemberNames alternatives. Typed non-member aliases
survive the cleaner's constituent-only removal. This corrects the preserved
original private root account; it extends the constant-alias/global ownership
boundary, not eleven unrelated reader defects.

Seven complete BCRYPT_OPERATION, BCRYPT_FLAGS,
OPEN_THREAD_WAIT_CHAIN_SESSION_FLAGS, WER_SUBMIT_FLAGS, INTERNET_ACCESS_TYPE,
CERT_SELECT_CRITERIA_TYPE and INTERNET_STATE closures are restored. Together
with the two trust groups, all **nine complete fallbacks** remain; six restored
header/patch pairs equal the accepted parent exactly. No suppressions, numeric
substitutions, API masks or reader changes are introduced.
NCRYPT_RNG_OPERATION is a BCRYPT_OPERATION-dependent alias, not one of the
five NCRYPT_OPERATION members.
The two cryptxml value-policy observations remain deferred, not generated
rejection trials; FONT_CHARSET remains unattempted.

The final source freeze contains 224 entries / 202 physical files and retains
the unchanged `04DCFDA3...` test assembly. All 353 actual patch targets replay
against 407 Header-bearing ownership rows. Focused and complete production
generation verify all five members/UInt32/flags and both native selectors:
six target observations reuse one common generated file, not six declarations.
The actual 24,174,592-byte candidate is
`F4ED7568DD1EFD5978F96A2A8D86629DAB45D72C80ABAFA64C55A703BEC1AFAC`.
Its fresh complete 35,379-type dump is `1F4F3839...`; comparison against actual
hosted `3A69DC26...` is unmasked zero, and both full public signatures match.

Entirely new original **792/792 plus 151/151**, followed sequentially by
**54/54 against actual F4ED**, pass with no skips. Their exact disjoint 943
identities match the parent, including 18 comparer, DirectX12+MediaFoundation12,
three SERVICE, three producer replay and six producer ABI cases. All 108
no-op cases across nine matrices also remain included and parent-equal.
The original private checker that confused this broad 108-case inventory with
the required 24-case subset is preserved; only that private counter is
corrected, with no production assertion, test source or DLL change and no test rerun.

Raw generation is **15m49.38s headers/constants + 5m02.80s emission =
20m52.18s**. These local runs overlap the tooling execution and are uncontrolled
observations, not improvement measurements. Its later ordinary exact-c7f540
run 43479214809 attempt 1 independently qualifies all ten jobs, both actual
79DF production artifacts, full original reports, checkouts and stage logs.
All original ZIP digests and producer upload IDs are retained. The standalone
and distinct dependent-build tooling executions are qualified separately.
All previous fallbacks and original ten/nine/eight frozen inputs remain intact.

## Native-owner SDK groups

The continuation retires **13 complete definitions / 56 emitted members /
31 listed SDK-native use sites**, with 31 physical native association carriers.
Twelve shipped headers and their twelve authoritative post-MIDL patches
change. All 22 actual owner main/settings routes remain parent-exact. The
only RSP delta is 13 namespace bridges, not retired annotation facts. The
340 remaining enum records at that checkpoint are 316 definitions, 23 additional-use records
and one CLR flags request; native type/storage, parameter and DLL inputs
remain unchanged.

The original 16-group traversal exposes two boundaries for TXFS_MINIVERSION:
the real Fs consumer has native `PUSHORT` versus the legacy UInt32 group,
and other consumer translation units cannot see the definition in txfw32.h.
Restoring that complete definition/use/routing closure exposes
SNMP_ERROR_STATUS's native signed `AsnInteger32*`/`AsnInteger*` versus legacy
UInt32 storage. Restoring it then exposes SNMP_GENERICTRAP's signed-pointer
conflict in an independent Snmp traversal. All three complete closures are
restored; MgmtAPI.h and txfw32.h plus their patches equal the parent exactly.
Original 16/15/14 source freezes and diagnostics remain preserved. These
extend existing storage/visibility classes, not three unrelated reader bugs
or a claim that the remaining SNMP group is unsupported.

The final 13-group focused and full traversals contain all 56 exact emitted
members/storage sets and all 31 native associations on each target: 93 target
checks, not 93 different native declarations. All twelve raw byte/BOM chains,
twelve complete native-source inverse chains and 353 actual SDK patch replays
pass. No native parameter storage, reader, helper, converter or CI change is
made.

Only **25 of the 31 native sites are public WinMD associations**. The other
six are SnmpExtensionQueryEx, NPFMXGetPermHelp, NPFMXEditPerm, NPPropertyDialog,
NPGetPropertyText and NPDirectoryNotify. All six have actual generated
empty-module imports; the unchanged cleaner drops them before enum handling.
They are absent in both complete parent/candidate dumps, not lost APIs.
The first analysis checker incorrectly assumed every native selector emitted;
it is preserved, and corrected accounting requires exact full-output equality
while explicitly recording the six unchanged absences.

Fresh headers/constants and production emission produce the actual
24,174,592-byte candidate
`ACB37EF494348B2BC19714A51F74A8B108D7285CFAB956D3D90BEEE47889FB71`.
Its fresh complete 35,379-type dump is exactly `1F4F3839...`; comparison against
actual hosted parent `F1553FC9...` reports zero unknown differences with no
known-difference masks. Original integrity passes 54/54 against this actual
candidate; the binary remains unchanged through fixture maintenance.

The first complete tooling invocation ends **789 passed / three failed**:
all three HandleProducer SDK replay cases slice the newly annotated LocalAlloc
prototype without its real LOCAL_ALLOC_FLAGS dependency in minwinbase.h.
The fixture now replays and byte-compares that actual header, supplies its
actual LMEM operands/group declaration, and asserts the exact enum type handle
with UInt32 storage instead of the obsolete bare-primitive expectation.
Every ownership, native-byte, raw ABI and paired legacy byte-equality assertion
remains. This is a fixture dependency correction, not a production/API fix.

The new compiled test DLL `04DCFDA3...` passes the original three cases first,
then complete **792/792 plus fresh 151/151** in distinct results/deployment
roots. Their disjoint identities exactly equal the original 943-case scope,
including 18 comparer, 24 native code/data/linkage and three SERVICE controls.
All three repaired producer cases and six producer native-ABI cases pass.
The original failed 792, original `F163F39D...` assembly/151 and targeted three
remain separate; no 789-plus-three stitching or old-DLL 151 substitution.
The closed freeze has 218 entries / 196 physical files: all original 217
inputs remain exact, with the formerly unlisted fixture source added.

Raw generation is **16m28.62s headers/constants + 5m06.00s emission =
21m34.62s** at eight workers. These are required-run observations, not matched
benchmarks. Its own ordinary exact-head hosted gate is subsequently qualified
below; these local timings do not establish the hosted runtime's cause.
The six earlier complete fallbacks, DEVPROPTYPE, KERB and both font-subset
boundaries remain intact. None of the 316 remaining definitions is labeled
unsupported merely because it has not yet been qualified.

Ordinary exact-`0ce410` run 43438187413 attempt 1 fails before SDK generation:
the changed-files API returns HTTP 500/truncated JSON and dependent
preconditions fail. One explicitly authorized failed-jobs-only attempt 2
then passes all ten jobs. Actual hosted binaries both hash to
`3A69DC262DB0C8C385A8C741CC92F6C09CB6B620E09FA8BB7854C89B9B0683F8`;
fresh complete output remains `1F4F3839...`, unmasked actual ACB3 comparison
zero. Standalone Tooling/Workflow 768/17/52 executions are carried from
attempt 1, while dependent build 131964900337 genuinely runs fresh 768/17/52
executions as well as SDK/integrity work. Both original sets are separately
qualified, not described as copied reports or a second retry. Original
768+175 identities match exact 943, with actual 54 integrity.

Required hosted x86 generation is **27m20.26s**, and emission **6m04.61s**:
**50.78s (+16.18%) above 728bf** and **97.18s (+36.34%) above the clean
repair** for emission. Preserve these observed increases on the next required
run without causal attribution, extra benchmarks or CI tuning.

## Further shipped SDK groups

The next continuation retires **26 complete definitions / 153 emitted members /
37 listed active uses**, with 37 physical native association carriers.
Eighteen actual shipped headers and their authoritative post-MIDL patches
change; RichOle.h gains a patch selected by the unchanged recipe wildcard.
The only RSP delta is 26 namespace-routing bridges, not retired annotation
facts. That checkpoint's 353 enum records are 329 definitions, 23 additional-use
records and one CLR flags request. Native type/storage, parameter-atom and
DLL inventories are unchanged. Nineteen non-emitting legacy member selectors
are removed separately, not counted as emitted-member migration coverage.

The original 28-group probe rejects CREATE_FONT_PACKAGE_SUBSET_PLATFORM.
Restoring only its complete closure exposes the same exact-storage conflict
for CREATE_FONT_PACKAGE_SUBSET_ENCODING. Both legacy emitted enums are
signed `short`, but the actual native CreateFontPackage parameters are
`CONST unsigned short`. Both complete JSON/use/routing closures and exact
parent fontsub.h header/patch bytes are restored. Native parameter storage,
public enum storage and storage validation are not changed.

The first 26-group full output emits `4E7E18B4...` but is rejected: five
DbgHelp enum groups, their 29 members and eight associations disappear,
with the members added as globals. The annotations were authored on
duplicate DbgHelp.h declarations, while Debug actually includes and
traverses ImageHlp.h. The exact rejected source, binary and full unmasked
diff remain preserved. A zero-exit owner scrape was insufficient: actual
generated output contained only 21 of the 26 groups.

The correction restores the parent DbgHelp header/patch and places the five
definitions and eight uses on the actual ImageHlp owner. All 26 exact
member/storage sets now appear in both focused and full generated output;
all eight corrected association sites are checked on x86, x64 and ARM64.
All 18 raw byte/BOM chains, 18 complete native-source inverse chains and
353 consumed SDK patch replays pass. Production readers, helper, converter,
CI and both Debug route files remain unchanged.

Fresh empty-cache headers/constants and production emission produce the
actual 24,174,592-byte candidate
`5FB6EA33ECE006A10024E8E5208EF452199F9F319431AD5B841210332DC96919`.
Its fresh complete 35,379-type dump is exactly `1F4F3839...`; unmasked
comparison against actual hosted parent `A5099083...` is zero. The original
integrity suite passes 54/54 against this actual candidate.

Final tooling/SDK qualification uses two disjoint original reports:
**792/792 in a separate isolated results directory, plus 151/151 SDK cases**.
Their exact identity multiset matches the prior complete 943-case suite,
including 18 comparer controls and all 24 native code/data/linkage cases.
All 177 frozen input entries (167 distinct physical files), the compiled
test DLL and both actual candidate copies remain unchanged.

The first simultaneous, shared-results-root 792-case invocation is not
accepted: it ends 765 passed / 27 DirectoryNotFoundException failures while
copying SupportedOSScopeTests artifacts to one missing deployment directory.
The first failed case starts 2.32s after the companion 151-case run ends.
Concurrent deployment cleanup is plausible, not directly logged or proved.
Three identical failed cases pass in a separate diagnostic results root,
but are excluded from acceptance; the complete unchanged 792-case selector
then passes in its own root in 22m58.80s. No test assertion or source is
changed, and no 765-plus-27 stitched recovery is claimed.

Raw MSBuild generation takes **16m21.38s headers/constants + 4m54.16s emission
= 21m15.54s** at eight workers; separate command wrappers total 21m16.40s.
These are observed required-run timings, not matched benchmarks. Keep the
preceding hosted x86/emission increases visible on the next required run.
The six earlier complete fallbacks, DEVPROPTYPE and KERB boundaries remain
intact. This local qualification does not replace the new exact-head hosted
CI and actual-output gate.

Ordinary exact-`728bf` run 43413701369 subsequently succeeds in all ten jobs.
Both original 24,174,592-byte hosted binaries hash to
`F1553FC94373B426F52A2D04707B0051D95D18D686451A41B14323C8200476F4`.
Fresh complete output equals `1F4F3839...`; actual hosted/local comparison is
unmasked zero. Original 768/175/54/17/52 reports pass and match the exact
local 943 identities, retaining all 18 comparer, 24 native and three SERVICE
controls. Checkout trees, frozen source/base and actual binaries are
independently qualified before starting the next cohort.

Required hosted x86 generation is **26m53.29s**, and emission **5m13.83s**.
Emission remains **46.40s (+17.35%) above the clean repair's 4m27.43s**.
Keep that observed increase visible on subsequent required runs without
extra benchmarks, timeout/concurrency changes or causal attribution.

## Core SDK groups

The continuation retires **32 complete definitions / 507 emitted members /
159 listed active uses**, represented by 162 physical native association
carriers. Thirty actual shipped-header owners and their authoritative
post-MIDL patches change; all 97 examined header byte/BOM chains are preserved.
The only RSP delta is 32 namespace-routing bridges, not 32 retired annotation
facts. Those checkpoint inputs contain 379 enum records: 355 definitions,
23 additional-use records and one CLR flags request. Native type/storage,
parameter-atom and DLL inventories are unchanged.

The initial 38-group traversal exposes a real definition dependency:
evntprov.h's callback association needs the actual EVENT_CONTROL_CODE_*
operands and definition in evntrace.h. A `WIN32METADATA && __clang__`-only
include closes that dependency without changing ordinary native includes or
the callback's ULONG storage. The actual Parcon owner repro passes.
The corrected traversal then reaches generated-attribute import failures for
ENUM_SERVICE_TYPE, SERVICE_ERROR, SERVICE_START_TYPE and REG_NOTIFY_FILTER,
and unresolved OF_* aliases after LZOPENFILE_STYLE retirement. All five
complete definition/use/routing closures are restored. The rejected source
and generated consumers remain preserved; its passing 943-case diagnostic
is not a successful production WinMD.

The resulting 33-group candidate emits `218BFFF8...`, but its fresh complete
raw dump and unmasked actual-parent comparison add precisely one global:
`System.Power.Apis.POWER_PLATFORM_ROLE_VERSION = 2`. The real native macro
also names the group; its two emitted enum members are unchanged. Its complete
original definition/use/routing closure is restored too. The rejected binary,
complete raw diff and passing 943-case diagnostic remain separate evidence.
No unexpected addition is accepted or masked.

The final 32-group empty-cache headers/constants and production emission
succeed. The actual 24,174,592-byte candidate hashes to
`8DA7BE1C5FA94B593D12360CC3238A7C93FA0CCAEF56051E8F87EE009B9F2226`.
Its freshly generated complete 35,379-type dump is exactly `1F4F3839...`;
unmasked comparison against the downloaded `8FC4AA51...` hosted parent is
zero, and the original integrity suite passes 54/54 against this actual
candidate. All 352 native SDK patch replays match the consumed header bytes.

All **943 final tooling/SDK cases** pass against 133 frozen input hashes and
one unchanged compiled test DLL: two disjoint runs cover 792 cases
(768 tooling plus all 24 native code/data/linkage cases) and the remaining
151 SDK cases. Their combined case multiset exactly matches the complete
project suite, including all 18 comparer regressions. These are final-source
results, distinct from either rejected trial's diagnostic. The sole fixture
maintenance removes the obsolete SERVICE JSON-presence precondition, not
the member/value/storage, global sentinel or redundant-sidecar byte checks.

Required full-generation time is **16m22.46s headers/constants +
4m54.40s emission = 21m16.86s** at eight workers. This is an observed
33.05s (+2.7%) above the qualified repair's 20m43.81s. Two disjoint test
processes ran concurrently here; the earlier repair had different concurrent
test load. Keep the modest increase visible, without attributing it solely
to annotation count or changing generation concurrency/timeouts. Discarded
uninitialized/header-only local invocations are retained as command-setup
diagnostics, not additional migration defects or accepted generation timings.

Production readers, helper, converter and CI remain unchanged. The accepted
DEVPROPTYPE fallback and KERB visibility boundary are intact. The six restored
closures above are demonstrated failures; the separate unattempted backlog
is not labeled unsupported.

Ordinary exact-head run 43385556841 subsequently succeeds in all ten jobs.
Both original 24,174,592-byte hosted binaries hash to
`A5099083DE54B84B143C19D29172DB627AB299E1A47EDC9ACC37C37AE9D328F6`.
A fresh complete dump equals `1F4F3839...`, including the original hosted
dump; unmasked comparison against the actual local candidate is zero.
Original 768/175/54/17/52 reports pass, and the hosted 943 tooling/SDK
identities match the local disjoint union. All 18 comparer controls,
24 native matrix cases and three SERVICE controls are retained. The next
cohort starts only after this independent exact-head qualification.

Compared with the preceding required hosted repair run, x86 raw MSBuild
generation increases by 41.93s (+1.9%), while raw emission increases by
50.97s (+19.1%), from 4m27.43s to 5m18.40s. Whole command-step deltas are
separately +58s and +73s; they are not the raw generation/emission times.
Keep the emission increase visible in subsequent required runs without
claiming a controlled annotation-count attribution or adding benchmark loops.

## Clean CI repair

The exact hosted generated artifacts are retained separately for x64, x86
and ARM64 and merged in the workflow's actual x64/x86/ARM64 order. Unchanged
production emission reproduces the hosted `Unknown or malformed owned
annotation 'Win32Metadata.Enum(DEVPROP_TYPEMOD_ARRAY, ...)'` failure.
The clean sources contain one leaked definition annotation, on
`DeviceQuery.cs`'s `DEVPROPERTY.Type` field. The `DEVPROPTYPE` header group
redeclares the genuine native typedef; its definition metadata reaches a
transitive consumer rather than remaining a definition-only fact.

The complete 30-member definition is restored to its original JSON record;
its listed-use array is empty, not proof of no implicit native consumers.
The native header is restored byte-for-byte to the pinned SDK, its now-empty
patch is removed, and its added namespace bridge is retired. No generated
C#/RSP, owned-annotation parser or production reader is changed. Fresh
empty-cache complete traversal/emission succeeds. The actual `5148224F...`
candidate preserves every declaration in the complete `1F4F3839...` dump,
passes unmasked comparison against the real `350e` local candidate and
passes 54/54 integrity tests. All 351 remaining native patches replay to
the exact checked-in header bytes. These local checks preceded, and did not
substitute for, the subsequent hosted qualification.

The required all-architecture scrape/constants stage takes 15m48.61s and
emission 4m55.20s, totaling 20m43.81s. This is 1m11.80s (+6.1%) above the
earlier fresh-full91 observation; focused test/compile work ran concurrently.
That is an upward observed cost to monitor, not a matched-run annotation-only
attribution. No extra benchmark generation or timeout change was introduced.

The six tooling failures are incomplete sliced SDK fixtures, not a reason to
retain obsolete projection structure. The COM fixture now includes the real
EMBDHLP definition dependency and checks the twelve COM contracts on both
legacy and current inputs. Its cross-era whole-WinMD comparison is removed:
the independently migrated enum metadata is intentional. Current header-only
versus matching legacy COM overrides still has exact byte equality.
The mapped-view negative control uses the pinned native SDK declaration so
an unrelated FILE_MAP association does not obscure the const-pointee cleanup
decision. Core COM MIDL replay now receives the canonical helper included by
its actual patched IDL.

The first corrected targeted run is 25/31: those six tooling cases, Core COM
MIDL and all twelve Media Foundation native cases pass locally. Six DirectX
C++ raw-object checks still fail. Their retained objects have equal actual
section payloads, flags, relocations and symbol bindings, but differing physical
section/table order. A same-input triple compile is byte-identical.
The replacement test-only assertion checks code/data/linkage equivalence:
all payload bytes, flags, sizes, symbol bindings, resolved relocations,
COMDAT selection/association and contribution order for initialization/TLS,
non-COMDAT and unknown section kinds. Both 32-bit auxiliary checksums and
every section-indexed 64-bit `.chks64` entry remain exact after index resolution;
no checksum or native difference is discarded. Unknown auxiliary records fail.
Actual non-associative COMDAT key bindings and first section-definition records
are preserved; valid symbol-bundle permutation is not arbitrary alias/key
reordering. Mutation cases guard real changes, selection keys and ordered
initializers.

Complete local validation passes 941/941 (766 tooling and all 175 SDK cases).
After the final COMDAT-key review, the revised 18 comparer controls and all
24 affected native architecture/language/include-order cases pass 42/42 against
an unchanged source snapshot. These are separate recorded runs, not a claim
that a 943-case combined local run was performed. The subsequent ordinary
exact-`d3a0` hosted run passes all 768 tooling and 175 SDK cases together,
including the revised 18 comparer controls and all 24 native matrix cases.
Its separate metadata utilities, scraper and WinMD integrity suites pass
17/17, 52/52 and 54/54. All ten jobs, packaging and sample builds succeed.

Both actual hosted WinMD artifacts hash to
`8FC4AA51E002194C4749963ED7D338FA89D1F36C8F98A8157066271E16657E54`
(24,174,592 bytes). A fresh dump from that downloaded binary equals the
complete `1F4F3839...` output, not merely the uploaded dump; unmasked comparison
against the actual local `5148224F...` repair finds no differences.
The workflow's synthetic merge has exactly the published head's source tree,
and its synthetic base has exactly the frozen parent's tree. All lower stack
heads/bases/refs and stack ordering remain unchanged. This closes the CI pause.

Hosted x86 scrape/constants takes 36m06.54s at four processors; hosted emission
takes 4m27.43s. These are separate from the local eight-worker, all-architecture
timings above. Comparable ordinary x86 generation *step* wall times, including
preparation, are 38m37s at `350e` and 38m03s at `d3a0`; there is no observed
increase across that repair. The architecture/runners and stage scopes differ,
so these numbers do not establish annotation-only attribution or a controlled
comparison against the earlier local recovery.

The separate 44/43/42/41/39-group reduction trials and rejected sources are
preserved outside the checkout. The checkout was returned to the published
checkpoint before CI repair. Their provisional retirements were not counted;
the later qualified subset is itemized separately above.
Their pointer-valued operand, typedef redeclaration, anonymous-field carrier
and owning-definition visibility findings are in [PROBLEMS.md](PROBLEMS.md).

## DRT import overrides

The 172-row peer/DRT preflight finds no scanned-library fallback for any
selected function. The accepted subset moves **27 exact mappings** into
the actual shipped drt.h declarations: sixteen drt.dll, nine drtprov.dll
and two drttransport.dll. All prototypes, existing SAL/availability facts
and DLL spellings remain unchanged; the production scraper carries each
native ImportLibrary annotation. libMappingsManual.rsp drops exactly those
27 rows, from 385 to 358. The 26,376 scan-derived rows remain untouched.

The other **145 P2P/P2PGRAPH mappings are retained**, not declared unsupported
by the reader. p2p.h is absent from the pinned SDK and has no current IDL or
AdditionalHeaders owner. SDK preparation explicitly restores this deprecated
header from origin/main after resetting the generated-header directory;
editing only this branch's regenerated header would therefore lose the
annotations. The authoring attempt stopped before any writes when its SDK
origin was missing. No fake 28000 patch, older-SDK copy or preparation-tool
change was introduced. A separately qualified compatibility-header source
and provenance decision is needed before claiming that retirement.

The required two-owner P2p/Identity refresh takes 1m06.06s and emission
4m47.96s. The actual candidate is byte-identical to the accepted file/PE
candidate (`6751041E...`), not just comparer-equivalent: the unmasked parent
comparison is zero and complete raw output remains `1F4F3839...`.
Integrity passes 54/54 and import controls 38/38; all 352 SDK patches replay
exactly and the changed native header preserves its parent byte chain.
Enum, autoTypes, fixup and original parameter-atom counts do not change.

## File, memory and PE subdivision

The 24-group trial first exposed a real definition dependency:
WinInet/WinProg see the InternetCrackUrl association, but not its
WIN_HTTP_CREATE_URL_FLAGS definition in winhttp.h. A metadata-Clang-only
include of the actual owning winhttp.h at WinInet's declaration boundary
resolves the parse on all targets without copied constants or new helper
syntax. Ordinary SDK compilation does not gain that include. The resulting
whole-union output, not merely that successful parse, qualifies the dependency.

The next emission exposed a distinct problem: relocating architecture-split
IMAGE_OPTIONAL_HEADER_MAGIC into Backup.headerEnums.modified.cs leaves
SupportedArchitecture without its metadata namespace import (CS0246).
The native IMAGE_NT_OPTIONAL_HDR_MAGIC operand is 267 on x86 and 523 on
x64/ARM64; the complete definition/use closure remains restored. Neither
the missing import nor architecture-specific output is hidden or patched
in generated files.

The accepted **23 groups / 307 members / 84 active selectors** remove
23 JSON records and add 23 namespace routing rows. Five selectors have
alternate native declarations/inline forms, so the exact source contains
**89 association carriers**, not 89 distinct API uses. Each alternate
prototype is checked against its unchanged parent after removing only the
new association annotations. The old SetNamedPipeHandleState::dwPipeMode
selector is absent from both native declaration and baseline argument;
its removal is one inactive selector, not migrated API coverage.
Cumulative retirement above 85444 is **585 definitions / 5,260 members /
1,146 active uses**, with thirteen inactive selectors separate.

The actual WinMD is
`6751041E87BE494E6FBD84962368F185A8EAB27490A2AA3A7E272E6C46DA2A86`
(24,174,592 bytes). The unmasked comparison against actual b482 is zero;
the complete 35,379-type dump remains exact `1F4F3839...`. Integrity passes
54/54, all 352 SDK patches replay exactly, and all 78 loaded native owners
preserve BOMs/non-ASCII byte chains.

Import-library controls initially report 37 pass / 1 failure: the historical
whole-header delta assertion observes unrelated accepted HtmlHelp enum
annotations. Only that historical control's header and manual-RSP inputs
now use the preserved recovery fixture; all assertions and the separate
current-header complete-owner emission controls remain. The corrected
suite passes 38/38. A concurrent test-build copy-lock failure is separately
retained; the successful run builds only the changed test project after
integrity exits, without rebuilding unchanged dependencies.

## Security and system subdivision

Of 102 preflighted groups, MENU_ITEM_FLAGS was deferred before source writes
because its OLEVERB field requires an owning-IDL closure. The actual 101-group
trial found an unavailable CONFIGFLAG_NETBOOT_CARD operand and RASENTRYA/W
macro-expanded field-carrier expressions. The configuration-flags closure
is restored; using the SDK's actual injected tagRASENTRYA/W record names
corrects the carrier input without changing the reader.

The remaining 100 groups parsed across 65 owner/consumer partitions, but
ENUM_PROCESS_MODULES_EX_FLAGS and its four LIST_MODULES_* members were
duplicated across PsApi1/PsApi2 at emission. Restoring that complete closure
allowed a 99-group output, whose full comparison then exposed:

- Four additional dependent globals, including NCRYPT_RNG_OPERATION.
- Five lost MODIFIERKEYS_FLAGS interface associations/nominal typings. These
  qualified method selectors are active IDL uses, not inactive free functions.
- Two CryptXML native values differing from their legacy JSON values.
- Ten integer bitfield backing fields changing to the genuine BOOL wrapper.

Seven enum closures and BOOL's original `int` / `NativeTypedef: true` selection
were restored. A fresh 65-partition evaluation of the resulting 92 groups
removed every difference except NCRYPT_RNG_OPERATION. Its native definition is
an alias of BCRYPT_RNG_OPERATION, so the complete BCRYPT_OPERATION closure
also remains restored alongside NCRYPT_OPERATION. No added global is masked.

The accepted **91 groups / 511 members / 179 active uses** remove exactly
91 JSON records and add 91 namespace routing rows. There are zero inactive
selectors in this cohort. Cumulative additional definition retirement above
85444 is **562 groups / 4,953 members / 1,062 active uses**, with twelve earlier
inactive selectors still separate. The RSP count rises by 91 routing rows;
these are configuration, not new semantic annotations or a retirement claim.

The actual WinMD is
`4E3243C8E09F01732AAC577C080A0DC370A2D07CB620A153DD11B31DE21FA70C`
(24,174,592 bytes). Its unmasked comparison against the actual 2f099 output
reports no differences, and its complete raw declaration dump is the same
`1F4F38395D602095972A5095C4A25EF6C117BE5E1D716DAB5C3108BE6AC589BA`.
Integrity passes 54/54 and native SDK controls pass 23/23. All 352 selected
post-MIDL patches replay to the exact consumed headers; 60 loaded native
owners preserve their parent byte chain, BOMs and non-ASCII lines.

The final dependency subdivision reuses the completed 92-group raw cache:
all other native sources differ only in nonsemantic include-guard labels.
Foundation, Identity and Security.Cryptography are refreshed for the restored
BCrypt closure, followed by fresh production emission and full comparison.
No generated RSP is edited, nor is a partial or failed candidate accepted.

Focused controls additionally reproduce BOOL's MENUBARINFO bitfield backing
change on all three targets (six successful scrapes). Actual CreateFontW
and GetThemeInt native controls pass on all three targets; their associated
byte FONT_CHARSET and unsigned THEME_PROPERTY_SYMBOL_ID variants each reject
storage conflicts on all three targets. Only those two exact parameter
selectors are individually reproduced; all production parameter facts remain.
The current contract requires associated storage to match its group.

### Generation cost qualification

The retained full recovery run took 12m32.63s, versus 14m46.57s scraping plus
4m45.44s emission (19m32.01s) for the later fresh complete 91-group run:
an observed **6m59.38s / 55.7% increase**. These are not controlled matched
runs and do not establish attribution to annotation processing. The recorded
command/concurrency/cache context remains evidence, not a new benchmark:
the recovery used MaxDegreeOfParallelism 8 on 32 processors. The shared-RPC
filtered cycle took 6m10.90s, C-header64 took 6m45.59s, and this final
three-partition dependency refresh/emission took 1m06.55s + 4m43.83s.
Filtered refreshes are not comparable to full generation. Broad-generation
cost remains a qualification concern; no timeout, concurrency or tooling
change is used to conceal it.

| Retained evaluation | Scope / cache | Scrape/constants | Emission | Total |
|---|---|---:|---:|---:|
| Recovery | Complete all-architecture, empty output | Combined pipeline | Included | 12m32.63s |
| Earlier fresh full91 | Complete all-architecture, empty output | 14m46.57s | 4m45.44s | 19m32.01s |
| Security/system92 subdivision | 65 owner/consumer partitions, existing raw cache | 5m12.93s | 4m53.90s | 10m06.83s |
| Accepted security/system91 | 3 dependent partitions, qualified 92 raw cache | 1m06.55s | 4m43.83s | 5m50.38s |
| Accepted file/memory/PE23 | 17 owner/consumer partitions, accepted security/system91 raw cache | 2m25.07s | 4m55.34s | 7m20.41s |
| Accepted DRT27 import overrides | P2p/Identity, accepted file/PE23 raw cache | 1m06.06s | 4m47.96s | 5m54.02s |

These are retained required evaluations, not a separate benchmark loop.
Future accepted checkpoints retain both stage times and scope/cache context;
an upward trend in comparable runs needs attention even while the user
accepts the current observed cost.

## Shared RPC and security subdivision

The actual 13-group shared-header trial parsed, but could not emit:
FACILITY_CODE retirement exposed CS0229/CS0119 ambiguity/type-expression
errors for FACILITY_OPC and other FACILITY_* references in dependent HRESULT
constants. The failed source and compiler log remain preserved; no WinMD or
equivalence is claimed for that union. The full FACILITY_CODE closure,
157 members, and its original winerror.h/recipe state are restored.

The other twelve groups now own 84 members and 41 active associations in
shared/rpcdce.h and shared/sspi.h: RPC QoS capabilities/identity, HTTP
flags/authentication target, binding-handle options, security credentials,
export-context/package options, and ISC/ASC request/high flags. All twelve
JSON records are deleted, with twelve namespace routing rows added; routing
rows are not retired annotations. There are no inactive selectors in this
cohort. Cumulative additional definition retirement above 85444 is now
471 groups / 4,442 members / 883 active uses, with twelve earlier inactive
selectors still counted separately.

Production scraping/emission, the unmasked parent comparison and the entire
35,379-type raw dump preserve all API facts. The actual candidate is
`FF7172753D5A07B6BEC7CA6C6695F0B4B17C12A0BC7CAEB0350E3146808D5F24`;
integrity passes 54/54. All 348 selected post-MIDL patches replay to the
exact consumed headers; both changed owners preserve their original BOM
and non-ASCII lines. No production tooling changes or generated-RSP edits
are used.

## Native primitive storage subdivision

The three-selection BOOL/BOOLEAN/COLORREF trial emitted, but its complete
unmasked comparison changed two genuine callback types from `Byte*` to
`BOOLEAN*`: `CrediUnmarshalandDecodeStringFn.Invoke::IsFailureFatal` and
`PKSEC_DEREFERENCE_LIST_ENTRY.Invoke::Delete`. This is direct native-alias
propagation, not evidence that BOOLEAN is fictitious, nor the earlier global
callback aggregation failure. BOOLEAN's original byte storage and
`NativeTypedef: true` remain restored.

The then-retained two-selection union replaces BOOL's `int` and COLORREF's
`uint` storage with `native`, removing only their redundant `NativeTypedef`
flags. Actual native declarations still produce both genuine types. No
autoTypes record, parameter atom or RSP row is removed by this cohort.
Production emission and its unmasked parent comparison preserve the entire
35,379-type declaration dump byte-for-byte (`1F4F3839...`); the actual new
WinMD is `CE20171725434A9B37CBDE44A3982860CCFA2D9A26F66965E065860459F9D56C`.
Integrity passes 54/54. All 23 native SDK controls pass after binding the
eleven-selection control to its preserved fc60 input; its assertions remain
unchanged. The earlier failed control runs are retained, not counted as passes.

This was a bounded four-partition qualification. The later security/system
refresh exposes BOOL bitfield backing-type changes outside that coverage;
the current accepted union restores BOOL, retaining only COLORREF from
this two-selection trial. The historical checkpoint and its evidence remain.

## Retained sidecars

These are the counts retained by this conservative working set, **not measured
minimums**:

| JSON input | Qualified parent | Red experiment | Recovery |
|---|---:|---:|---:|
| `autoTypes.json` | 444 | 8 | 444 |
| `enums.json` items | 1,070 | 0 | 1,070 |
| `functionPointerFixups.json` | 27 | 27 | 27 |

All 69 parent manual C# inputs are retained. Across 332 RSP files, the recovery
retains all **146,789** parent non-comment value records, including 90,502
documentation mappings and 26,376 import-library mappings/configuration rows;
these are not 146,789 semantic annotations. The red experiment retained 35,900
total RSP rows; its 3,320 explicitly inventoried bridges were only a subset.
Relative to the red experiment, 110,913 records are
restored and 24 experiment-only records are removed. A value record is one
nonempty value under its option section, not necessarily one distinct API fact.

| RSP file | Retained records | Restored relative to red |
|---|---:|---:|
| `documentationMappings.rsp` | 90,502 | 90,502 |
| `libMappings.rsp` | 26,376 | 0 |
| `supportedOS.rsp` | 17,070 | 13,935 |
| `WithSetLastError.rsp` | 3,362 | 3,362 |
| `emitter.settings.rsp` | 2,503 | 2,065 |
| `ConstantsScraper.settings.rsp` | 614 | 465 |
| `libMappingsManual.rsp` | 385 | 382 |
| `scraper.settings.rsp` | 720 | 66 |

[recovery-sidecar-counts.tsv](recovery-sidecar-counts.tsv) provides the complete
parent/red/recovery retained, restored, and removed counts **by file and option**.
The enabled [patch list](recovery-enabled-patches.txt) contains the unchanged
parent's 37 post-MIDL and 23 selected pre-MIDL patches. The generation subtree is
exactly parent tree `95ee9dc0c79ba9b191f8080d458b788a9b2ea366`.

The operand-ordering failures cannot be repaired by RSP metadata alone; the broad
incompatible header additions are therefore disabled with the rest of the broad
input batch, not accepted through weaker parsing. Generic GDI policy, missing
owned facts, legacy comment transport, and native-MIDL gaps remain follow-up
work. No known-difference masks, skipped assertions, parser relaxations, or
timeout increases are introduced.

Three repros that previously read enabled experimental headers now read frozen
source snippets in `FullHeaderMigrationExperimentFixtures.h`. Their exact
non-whitespace source tokens were checked against the preserved experiment
commit. All semantic assertions remain; changing production input policy no
longer removes the repro's input.

## Newly generated output and API comparison

The existing production `ScrapeHeaders` / `ScrapeConstants` / `EmitWinmd`
pipeline succeeded on all architectures in **12 minutes 32.63 seconds**, with
zero errors and eight warnings. It used a new empty `ObjDir`; no stale generated
sources or parent WinMD were substituted for this output.

| Output | Identity |
|---|---|
| Local run | `working-recovery`, 2026-11-10 18:43:40Z through 18:56:14Z |
| New WinMD | `Windows.Win32.winmd`, 24,177,152 bytes |
| New WinMD SHA-256 | `18996DF3292B4035F3A0512882985BA5A1A69703346E767A97DE23125A6C35E9` |
| Qualified parent reused, not rebuilt | ordinary run `42133942944`, attempt 1 |
| Parent WinMD SHA-256 | `78B3D19EEB7793FB953F2FEFAEE029081520466452F6DA83747674C14A6DE3A2` |
| Both complete API dump SHA-256 values | `C18E31F0C0BFF9FEC72477DD4D539766806E4B282A2ADD1C285E5555F99C4D36` |
| Measured API declaration differences | **0** |

`WinmdUtils compare` exits zero with no known-difference file. The complete
sorted API dumps are byte-identical with both files named `Windows.Win32.winmd`;
no declaration filtering or text normalization is used. Comparing a differently
named copy initially showed only the dump's source-filename comment. The new
binary is not byte-identical to the qualified parent, and is not represented
as such.

The output is retained in the producing session's
`files\working-recovery\Windows.Win32.winmd`, with `production.log`,
`production.binlog`, generated sources, TRX files, and unmasked comparison
outputs. A copy of the **new** output is also at workspace
`bin\Windows.Win32.winmd` for existing integrity tests.

The production command was:

```powershell
. scripts\CommonUtils.ps1
Install-VsDevShell
dotnet build generation\WinSDK -c Release -t:EmitWinmd --no-restore -p:ScanArch=crossarch -p:ObjDir=<new-output>\obj -p:OutputWinmd=<new-output>\Windows.Win32.winmd -p:MaxProcessors=8
```

The build warnings describe existing cross-partition remap visibility and
partitions with no cross-architecture differences. They were not hidden or
"fixed" by restoring unsupported enum/handle annotations. This is a conservative
working anchor, not proof that the broad header migration has become compatible.

## Selected checks

| Suite | Passed | Failed | Skipped |
|---|---:|---:|---:|
| `MetadataUtils.Tests` | 17 | 0 | 0 |
| `Win32MetadataScraperTests` | 52 | 0 | 0 |
| `ClangSharpSourceToWinmdTests`, existing non-SDK selector | 702 | 0 | 0 |
| `Windows.Win32.Tests`, against the new output | 54 | 0 | 0 |

All eleven migration repros/controls remain in the passing emitter suite.
The existing non-SDK selector is
`FullyQualifiedName!~ClangSharpSourceToWinmdTests.SdkPatchTests`; the separate SDK
patch-validation suite was not rerun. This reports local production generation
and local test results, not a recovery CI result. The failed automatic run
`42691434230` belongs to the preserved red experiment at `88991baf`, not this
working input set.

## Incremental reduction: first parameter checkpoint

The user subsequently authorized measured retirement above the working recovery
`a9a5406f7a52b144094d2d6c9972907bdaa2540d`. The recovery quantities above remain
the historical conservative anchor, not the current reduction target.

The first accepted parameter batch removes **395 atomic parameter facts** and
**332 complete value rows** from `emitter.settings.rsp` (2,503 to 2,171 rows).
Across all parameter remaps, 770 attribute atoms become **375**, and 694
attribute-bearing rows become 362. A bracket containing two attributes counts
as two atoms, not one. Enum associations, cleanup policy, and negative fidelity
overrides are included in those 375 remaining atoms; they are not all SAL gaps.
Documentation, library mappings, and parser configuration are unchanged.

| Native parameter family | Anchor atoms | Removed | Retained |
|---|---:|---:|---:|
| `ContainsInteriorPointers` | 116 | 116 | 0 |
| `Const` | 93 | 92 | 1 |
| `Optional` | 82 | 53 | 29 |
| `In` | 67 | 57 | 10 |
| `ComOutPtr` | 61 | 11 | 50 |
| `Reserved` | 33 | 16 | 17 |
| `Out` | 26 | 19 | 7 |
| `Retained` | 17 | 17 | 0 |
| `NativeArrayInfo` | 15 | 1 | 14 |
| `RetVal` | 14 | 13 | 1 |
| `MemorySize` | 2 | 0 | 2 |
| **Subtotal** | **526** | **395** | **131** |

The nine accepted CLR exception selectors retain ten atoms within that subtotal.
The other 244 remaining parameter atoms are enum associations, ownership/freeing
policy, negative overrides, and two conditional-return facts. No entire parameter
file is retained as an unexplained exception.

Changes use native SAL, native const input types, and the current
`ContainsInteriorPointers`, `Retained`, and retval contracts. DXGI retval changes
are authored in three pre-MIDL IDLs and carried through actual MIDL outputs.
No reader, helper, converter, or CI changes are part of this batch.

The whole-category deletion trial emitted but lost API facts and was rejected.
Owner/fact-closed subdivision then rejected native Reserved/Optional changes
that also changed direction or optionality, retaining their exact old remaps.
Whole-owner WMI and TSF regeneration re-exposed unrelated native `[unique]`
optionality; those two owners were backed out rather than accepting unrelated
API changes. A TSF `_Out_opt_` input also displaced its existing array extent;
it was not accepted as a successful optionality migration.

Actual cross-architecture scraping/emission, followed by refreshing the four
changed rollback partitions and re-emitting the complete union, succeeded.
The new output at `files\sidecar-reduction\parameter-accepted\Windows.Win32.winmd`
has SHA-256
`18996DF3292B4035F3A0512882985BA5A1A69703346E767A97DE23125A6C35E9`.
The existing complete, unmasked comparer exits zero; the entire declaration dump
is byte-identical to `C18E31F0C0BFF9FEC72477DD4D539766806E4B282A2ADD1C285E5555F99C4D36`.
This is a newly emitted checkpoint, not a copied reference. It is not a claim
that all parameter metadata has moved, nor a mathematical minimum. Further
one-for-one batches and enum/handle trials follow above this checkpoint.

## Accepted parameter and function-prefix reduction

The next accepted union removes **407 of 770 parameter attribute atoms**,
leaving **363**. Twelve additional `ComOutPtr` transports survive subdivision:
seven in four independently clean native-IDL owners and five in directly
consumed declarations. Regenerating the other COM owners changed unrelated
`[unique]` optionality or lost existing `ComOutPtr`/direction/Optional facts;
those complete owner closures were restored, not counted as migrated.

| Response-file input | Recovery rows | Accepted retained | Removed |
|---|---:|---:|---:|
| `emitter.settings.rsp`, all options | 2,503 | 2,159 | 344 |
| `WithSetLastError.rsp` | 3,362 | 468 | 2,894 |
| `supportedOS.rsp` | 17,070 | 7,883 | 9,187 |
| **All RSP value rows** | **146,789** | **134,364** | **12,425** |

Documentation (90,502), automatic library mappings/configuration (26,376),
manual library mappings, and parser/global configuration are unchanged.
The [per-file/option inventory](reduced-sidecar-counts.tsv) and
[individual retained parameter facts](retained-parameter-facts.tsv) distinguish
the nine CLR exception selectors, explicit negative overrides, enum
associations, cleanup/lifetime contracts, and unsuccessful positive-annotation
input trials. There are 119 remaining positive parameter atoms, including the
ten CLR atoms, and 244 other parameter atoms; these are not 363 independent
reader defects.

The prefix trial initially retired 2,935 LastError and 9,749 availability rows.
Native prefixes were relocated before complete declarations, export/SAL
prefixes, and complete preprocessor continuations. Original BOM positions and
legacy bytes were preserved. Seven owner closures then required 391 availability
rows restored: incomplete overload sets, inline/unprojected functions, and a
flattened alias had no independently projected target. A shared `WSARecvEx`
prefix had to precede its deprecation attribute and return-type conditional.

The first emitting prefix union was **rejected** after the complete comparer
reported 73 discrepancies. PSAPI/K32, CM/CMP, and DDQuery/GdiEntry macro aliases
received unintended facts; other functions lost facts; a Direct2D enum became
loose constants. Exact failing facts and the conservative alias/Direct2D owner
closures were backed out. The Direct2D mechanism is not established by this
experiment and is not reported as a demonstrated reader bug. No unexpected API
change was accepted or masked.

After refreshing the 14 affected production partitions (1 minute 17.85 seconds)
and emitting the **complete** existing generated union (4 minutes 47.05 seconds),
the unmasked comparison exits zero. The newly emitted
`files\sidecar-reduction\prefix-accepted\Windows.Win32.winmd` is 24,177,152 bytes,
SHA-256 `18996DF3292B4035F3A0512882985BA5A1A69703346E767A97DE23125A6C35E9`;
its complete declaration dump remains
`C18E31F0C0BFF9FEC72477DD4D539766806E4B282A2ADD1C285E5555F99C4D36`.
The original full production and rejected comparison are retained alongside it.
This is the working boundary before bounded enum/handle trials, not a fresh
reference build or a claim that the remaining sidecars are minimal.

Historical whole-corpus/whole-header assertions now read the reachable frozen
recovery inputs. The assertions themselves remain intact; live semantic,
patch-replay, and native ABI checks still exercise current input. The printing
ABI fixture explicitly models the current `LPCWSTR` pointee constness rather
than hardcoding its former mutable spelling.

## Final accepted enum/handle union

The bounded native-enum cohort attempted 34 definitions. Five complete groups
were restored after native-input, emitter, or API failures; two further
type/name closures were deferred before attempting native generation. The
accepted union moves **29 definitions with 274 members** into ten owned headers,
using the current unscoped enum/flags contracts. It removes those exact JSON
definitions and adds **29 namespace bridges**, not 29 additional API facts.

The eight new native selections are `BCRYPT_HANDLE`, `BCRYPT_ALG_HANDLE`,
`BCRYPT_KEY_HANDLE`, `BCRYPT_HASH_HANDLE`, `BCRYPT_SECRET_HANDLE`,
`NCRYPT_PROV_HANDLE`, `NCRYPT_HASH_HANDLE`, and `NCRYPT_SECRET_HANDLE`.
Eight legacy storage fields, eight `NativeTypedef` fields, and five
`AlsoUsableFor` fields are replaced by native storage/identity/associations.
The association marker precedes the complete typedef, as in the qualified
existing native-key pilot; the first attempted after-`typedef` placement was
an input-authoring error and was corrected, not classified as a reader defect.
All explicit selection/identity records, cleanup, and invalid-value policy
remain. Five explicit namespace fields preserve the original alias owners.

| Input/fact category | Recovery | Final retained | Removed or replaced |
|---|---:|---:|---:|
| Parameter attribute atoms | 770 | 363 | 407 |
| Positive parameter atoms within that total | 526 | 119 | 407 |
| `emitter.settings.rsp`, all value rows | 2,503 | 2,159 | 344 |
| `WithSetLastError.rsp`, `--with-setlasterror` | 3,362 | 468 | 2,894 |
| `supportedOS.rsp`, `--with-attribute` | 17,070 | 7,883 | 9,187 |
| `requiredNamespacesForNames.rsp`, `--requiredNamespaceForName` | 2,462 | 2,491 | **29 added bridges** |
| **All RSP value rows** | **146,789** | **134,393** | **12,396 net removed** |
| `enums.json` definitions | 1,070 | 1,041 | 29 definitions / 274 members |
| `autoTypes.json` records | 444 | 444 | No record retirement |
| Legacy storage fields within `autoTypes.json` | 441 | 433 | 8 native replacements |
| Native selections within `autoTypes.json` | 3 | 11 | **8 selections added** |
| `NativeTypedef` fields within `autoTypes.json` | 418 | 410 | 8 native replacements |
| `AlsoUsableFor` fields within `autoTypes.json` | 15 | 10 | 5 native replacements |
| `CloseApi` / `InvalidHandleValues` fields | 153 / 231 | 153 / 231 | 0 |
| `functionPointerFixups.json` records | 27 | 27 | 0 |

These mixed units must not be summed as a semantic-fact count. The current
[file/option inventory](reduced-sidecar-counts.tsv) covers every RSP file, and
the [retained parameter inventory](retained-parameter-facts.tsv) labels all 363
remaining atoms individually. Documentation (90,502), automatic library
mappings/configuration (26,376), manual mappings, parser/global configuration,
and 69 manual C# inputs are unchanged. The final recipe selects **339 post-MIDL
and 28 pre-MIDL patches**, a precise set of parameter/prefix/enum/alias changes,
not blanket re-enablement of the original 737-patch experiment.

### Actual production and complete API accounting

The fresh complete cross-architecture 31-enum/eight-alias production run
`enum-handle-final-31` emitted in **17m32.75s**, but was **rejected**: two
`verrsrc.h` groups disappeared and five members became loose constants.
Restoring only those two groups and their native owner, refreshing production
`Fs` plus the constants stage (**59.52s**), and emitting the complete generated
union (**4m53.61s**) produced the accepted 29-group/eight-alias output.
The rest of the fresh production sources were retained; no reference rebuild,
parent-output substitution, or successful-compilation-only acceptance occurred.

| Final output | Identity |
|---|---|
| Actual new WinMD | `files\sidecar-reduction\enum-handle-accepted\Windows.Win32.winmd` |
| Size | 24,177,152 bytes |
| SHA-256 | `3A228811B533CCB03A965AFBB77B55380C784943FDD7A5CD7E43FB0087B09F4E` |
| Reused qualified parent | `78B3D19EEB7793FB953F2FEFAEE029081520466452F6DA83747674C14A6DE3A2` |
| Complete final declaration dump SHA-256 | `CD5C0E0EF48C1784D5C6ADAFE8BCF8BE6FDB3F69D7CB779BFF65E712E1A96FCC` |
| Unmasked comparer against that exact parent | Exit **0**, no unknown differences |

The complete dump is **not byte-identical** to C18. Its exhaustive raw diff has
exactly five hunks: `AlsoUsableFor` moves after `InvalidHandleValue` and
`NativeTypedef` on `BCRYPT_ALG_HANDLE`, `BCRYPT_HASH_HANDLE`,
`BCRYPT_KEY_HANDLE`, `BCRYPT_SECRET_HANDLE`, and `NCRYPT_PROV_HANDLE`.
Native transport changes attribute emission order; the same five association
values and all other declaration text remain. No type, member, signature,
storage, namespace, or attribute fact changes. The raw diff is retained as
`enum-handle-accepted-api.diff`; no sorting/normalization, filters, or known-diff
mask was used to force equality. Parameter/prefix-only checkpoints remain
byte-identical to C18.

All **339/339** selected post-MIDL patches replay through the unchanged strict
production patcher to byte-exact current headers. The final binary-safe audit
preserves raw non-ASCII byte sequences and introduces no replacement bytes in
335 changed native owners. Fresh utility, scraper, and new-output integrity
runs pass **17, 52, and 54** cases, respectively.

The complete existing non-SDK emitter run initially passed 689 and failed 13
of 702 cases. Its failures were historical snapshots, incomplete live replay
selection, and SDK/PCH pilot controls coupled to migrating dependencies.
After making the controls self-contained and including the actual heap patch
in live replay, a 24-case affected run passed 18 and failed six; the final six
SDK/PCH cases then all passed on x86/x64/ARM64. Every original failing case has
an actual successful corrected rerun. This is coverage across full and targeted
runs, **not a claim of a subsequent single green 702-case run**.
The scope control retains the five frozen reviewed handle-header facts, real
SDK-package dependencies, the current real helper, complete byte equality, and
every scope/leakage assertion. Other current-input production/ABI/replay tests
remain live. No assertion was removed, weakened, or skipped.

The logs, binlogs, generated sources, TRX files, full raw dumps/diff, rejected
trials, and exact API accounting are retained in the producing session's
`files\sidecar-reduction`. The new accepted output is also copied to workspace
`bin\Windows.Win32.winmd`. Tooling/helper/converter/CI trees and all lower stack
layers remain unchanged. The separate full SDK-validation job was not rerun;
its original budget/cost limitation remains unresolved, without a timeout raise.

## Residual boundaries and narrow next steps

These are input/policy boundaries unless a self-contained current-reader repro
establishes otherwise. Compilation is not evidence that a replacement preserved
the API; unsuccessful native-input trials retain their exact sidecar facts.

| Boundary | Demonstrated evidence | Narrow follow-up |
|---|---|---|
| Parameter direction, Reserved and optionality | Native Reserved implies Optional; some input annotations also added In. Whole WMI/TSF and several COM owners re-exposed unrelated native unique-pointer facts. | Author fact-closed native IDL/header changes, retaining unrelated projection overrides; compare complete method/owner contracts before changing SAL/converter behavior. |
| Remaining parameter facts | 363 atoms remain: 119 positive atoms (ten in the nine accepted CLR exception selectors), 117 enum bindings, 56 negative overrides, 69 cleanup/lifetime facts, and two conditional-return facts. | Use the individual retained-fact inventory and its baseline/native-trial arguments. Definition-only enum or handle identity migration does not replace use-site enum binding or cleanup policy. Additional CLR callbacks are not silently included in the nine-selector exception. |
| Macro-renamed exports and prefix target closure | Native PSAPI/K32, CM/CMP and DDQuery/GdiEntry declarations changed which projected export received the fact. Inline/flattened targets and incomplete overload sets rejected annotation binding. | Add focused export-name/overload/use-site controls to the relevant prefix reader layer before retiring those precise restored rows; distinguish projection policy from stale annotation placement. |
| Direct2D enum-shape discrepancy | The rejected prefix union lost one enum and surfaced its eight members as loose constants. Restoring the conservative Direct2D input closure recovered complete equality. | Isolate the responsible native input before attributing it to a reader or expanding a lower layer. |
| Native enum operands | `SETUP_DI_DEVICE_CONFIGURATION_FLAGS` needs absent `CONFIGFLAG_NETBOOT_CARD`; evaluating SDK `WTS_SECURITY_CURRENT_USER_ACCESS` fails because its expression lacks OR operators. | Keep these two complete legacy groups until authoritative native operands are established. Do not invent a native value or resurrect a removed SDK surface to make generation green. |
| Native enum type/name closure | `DEVPROPTYPE` already has native typedef/storage/self-cast coupling; `CFE_UNDERLINE` collides with a public macro. | Qualify those complete type/use-site closures separately rather than accepting arbitrary storage, namespace or member loss. |
| Native enum/constants integration | Native `FACILITY_CODE` parses, but composed HRESULT constants reach emission with conflicting `Apis.FACILITY_*` type/value aliases (`CS0229`/`CS0119`, 1,062 repeated diagnostics). | Keep this exact JSON group; isolate the enum/constant composition boundary in a small fixture before changing the producer/emitter layer. These are not 1,062 independent bugs. |
| Version-resource enum projection | The first emitting bounded cohort lost `VS_FIXEDFILEINFO_FILE_TYPE` and `VS_FIXEDFILEINFO_FILE_SUBTYPE`; five subtype values appeared as loose constants. | Both exact groups and their `verrsrc.h` owner are restored. Isolate traversal/constant ownership before assigning a reader cause; the other 29 groups remain accepted. |
| Genuine handles versus ownership | Eight compiler-backed alias selections can replace eight storage and eight NativeTypedef fields plus five association fields. Explicit native selection, cleanup and invalid-value policy remain separate. | Expand genuine-alias cohorts with exact ABI/API controls; do not infer generic GDI cleanup or pointer-sentinel enum policy from native typedef identity. |
| Native-MIDL and validation coverage | The preserved original current-converter returned-pointer/outer-extent repros remain. Unique and split-line QueryStatus controls still distinguish non-reproducing concerns. | Use those current converter method pairs for narrow fixes, not the old source migration script. Full SDK-validation cost remains unestablished; no assertion skip or job-budget increase is justified by this experiment. |

This is a measured working reduction, not a mathematical-minimum claim.
Unattempted enum/handle closures are not classified as unsupported readers.
Documentation, library mappings, global/parser configuration, and the 69 manual
generation inputs remain separate from semantic annotation retirement.

## Producer ownership and enum use-site migration

This bounded batch follows the user's clarification that fictitious handle
removal and enum-to-`AssociatedEnum` use-site changes are intended API changes,
not reasons to reject a migration. It builds above the preserved working
`fc60db128ac08f4009737debc40cd4515e4a837a` checkpoint. Production readers,
helper, native-MIDL converter, CI, and all lower stack layers are unchanged.

### Exact retired facts and native replacements

`avrt.h` now owns the complete two-record projection-only handle closure:

| Retired synthetic type | Native producer replacement |
|---|---|
| `AVRT_TASK_HANDLE` | Four `AvSetMm[Max]ThreadCharacteristicsA/W` returns carry `_Win32_RAIIFree_(AvRevertMmThreadCharacteristics, 0)`. |
| `AVRT_THREAD_ORDERING_GROUP_HANDLE` | Three `AvRtCreateThreadOrderingGroup[ExA/ExW]::Context` outputs carry `_Win32_RAIIFree_(AvRtDeleteThreadOrderingGroup, 0)`; `AvRtJoinThreadOrderingGroup::Context` carries `_Win32_RAIIFree_(AvRtLeaveThreadOrderingGroup, 0)`. |

Both legacy records explicitly had `NativeTypedef: false`. Their two
`autoTypes.json` records and all 14 corresponding emitter `memberRemap` rows
are removed. The APIs use their genuine native `HANDLE`/`HANDLE*` types instead.
Borrowers and cleanup functions acquire no producer-site ownership metadata.
The real `AVRT_PRIORITY` enum remains enum-typed. The global genuine `HANDLE`
record and its legacy policy are not retired by this local closure.

The Join output deliberately no longer inherits the synthetic type's incorrect
Delete policy: [Leave consumes a Join context](https://learn.microsoft.com/en-us/windows/win32/api/avrt/nf-avrt-avrtleavethreadorderinggroup);
[Delete consumes a parent-created group](https://learn.microsoft.com/en-us/windows/win32/api/avrt/nf-avrt-avrtdeletethreadorderinggroup).
[Task handles use Revert](https://learn.microsoft.com/en-us/windows/win32/api/avrt/nf-avrt-avsetmmthreadcharacteristicsw).
The native patch moves the three complete existing cleanup declarations,
including SAL, LastError, availability and partition guards, before producers
so typed operands resolve. It introduces no shadow prototypes or typedefs.
Invalid value zero is retained from the exact retired records.

`PathCch.h` now places `_Win32_AssociatedEnum_(PATHCCH_OPTIONS)` on `dwFlags`
in `PathCchCanonicalizeEx`, `PathCchCombineEx`, `PathCchAppendEx`,
`PathAllocCombine`, and `PathAllocCanonicalize`. The corresponding
`enums.json` binding-only record and its five uses are removed. These native
parameters are `ULONG`; the output now correctly carries `uint` plus
`AssociatedEnum("PATHCCH_OPTIONS")`, rather than the old forced enum type.
The genuine `PATHCCH_OPTIONS` definition and all eight members remain.
This is **not a thirtieth migrated enum definition**.

| Retained input | Preserved `fc60` | Current |
|---|---:|---:|
| Total RSP value rows | 134,393 | 134,379 |
| Emitter `memberRemap` rows | 1,951 | 1,937 |
| `autoTypes.json` records | 444 | 442 |
| `enums.json` records | 1,041 | 1,040 |
| `functionPointerFixups.json` records | 27 | 27 |
| Remaining parameter attribute atoms | 363 | 363 |

The full file/option inventory remains
[reduced-sidecar-counts.tsv](reduced-sidecar-counts.tsv). Cumulatively,
12,410 of the original 146,789 RSP value rows are removed; 407 of 770 parameter
attribute atoms are retired. This phase removes type remaps and JSON uses,
not additional parameter-attribute RSP atoms. It preserves all earlier
29-definition/274-member and eight genuine-alias migrations. The retained
autoTypes fields include 431 legacy storage entries, 11 native selections,
410 `NativeTypedef` fields, ten associations, 151 cleanup fields and
229 invalid-value fields. These are conservative retained facts, not a
minimum or a claim that the remaining records are unsupported.

### Actual production output and complete API accounting

The full cross-architecture `Threading` and `Shell` production partitions and
constants refreshed in **1m20.22s**. Complete union emission then succeeded in
**4m51.58s**, reusing the preserved checkpoint's other generated partitions,
not its WinMD. No full reference build or hosted CI rerun was performed.

| Actual new output | Identity |
|---|---|
| WinMD | `files\sidecar-reduction\structural-candidate\Windows.Win32.winmd` |
| Size | 24,177,152 bytes |
| SHA-256 | `A7A81FE6B1AE95E1F08AE6BD1D504F4FDC456502A432179EFED76D548A0FFFFF` |
| Complete raw declaration dump SHA-256 | `7F64C4FA510A84E2C4A2F807552931B2301A9FE0604CA794BB901977087E73D4` |
| Actual unmasked comparer against `fc60` and qualified parent | Exit **-1**, reflecting the intended structural differences |

The complete raw diff contains exactly two removed synthetic type blocks,
14 AVRT signature substitutions, eight producer ownership/invalid-value
groups, five PATHCCH native-storage/association changes, and declaration-order
movement of the three cleanup methods. Exact before/after blocks for all
19 changed methods are checked against these source facts; removing those
individually checked blocks and the exact two retired types leaves all
remaining declaration text equal. There are **zero unmatched changes**.
Against the original qualified parent, the previously recorded five harmless
`AlsoUsableFor` attribute-order changes also remain. Direction, extents,
optionality, pointer depth, native enum definitions, imports, LastError,
availability, and documentation otherwise remain unchanged.

The original unmasked comparer results and full dumps/diff are retained.
`structural-api-accounting.json` records exact old/new blocks and native
owners; this accounting does not change the comparer exit, filter APIs,
introduce a known-difference file, or relax acceptance for unmatched loss.

All **174** directly related ownership/enum controls pass, including the
12 new x86/x64/ARM64 semantic and C/C++ ABI cases. All **54** integrity cases
pass against the actual new output copied to `bin\Windows.Win32.winmd`.
All **339/339** selected post-MIDL patches replay strictly to byte-exact
current headers, and the binary-safe audit preserves non-ASCII bytes in
335 changed native owners. Recipe selections remain 339 post-MIDL and
28 pre-MIDL patches; only the two owning post-MIDL assets changed here.

No new reader blocker was demonstrated by this bounded batch. Its initial
new-fixture failures came from reading the unannotated SDK package rather
than the current production header and from missing ABI-only include/SAL
setup; those fixture inputs were corrected without weakening assertions.
The complete production parse, semantic controls and exact API accounting
then passed. The earlier residual input/reader boundaries remain; unattempted
handle/enum closures are not reclassified as failures. Future cohorts should
continue separating genuine native identity from producer ownership and
genuine enum definitions from native-integer use-site associations.

## HTTP, filtering, printer and signed-enum cohorts

These cohorts build above preserved
`5e7a63a0831bc565896e9150df238b6f895d9fa3`, not a regenerated reference.
They retire projection-only records/use-site overrides rather than merely
changing genuine native alias storage fields.

### Three exact native handle closures

| Retired record | Native owner and producer | Retired emitter remaps |
|---|---|---:|
| `HTTP_REQUEST_QUEUE_HANDLE` | `http.h`: `HttpCreateRequestQueue::RequestQueueHandle` carries `_Win32_RAIIFree_(HttpCloseRequestQueue, 0)` on native `PHANDLE`. | 2 |
| `FWPM_ENGINE_HANDLE` | `fwpmu.h`: `FwpmEngineOpen0::engineHandle` carries `_Win32_RAIIFree_Handle_(FwpmEngineClose0)` on native `HANDLE*`. | 185 |
| `FINDPRINTERCHANGENOTIFICATION_HANDLE` | `winspool.h`: `FindFirstPrinterChangeNotification` carries `_Win32_RAIIFree_Handle_(FindClosePrinterChangeNotification)` on its native `HANDLE` return. | 3 |

All three records explicitly had `NativeTypedef: false`, but that flag alone
was not the classification: the actual owned declarations use `HANDLE` or
`PHANDLE`, not these synthetic names. All 185 engine selectors were checked
against their native `HANDLE engineHandle` declarations in the same header.
Cleanup functions retain their exact native signatures and existing SAL;
the complete declarations move before producers for operand visibility.
No new one-argument shim, shadow declaration or typedef is introduced.
The exact retired invalid-value policies remain at producers: HTTP zero;
engine and printer notification minus one and zero.

There are **190 removed remap rows but 189 live signature sites**.
`FwpmConnectionSubscriptionsGet0::engineHandle` is an inactive legacy selector:
its native declaration exists, but no method is emitted in either preserved
5e7 or the new candidate, and neither current import mapping file contains it.
Removing this dangling row is not claimed as migrated API coverage or a newly
lost API. Full accounting explicitly requires it to remain absent in both
outputs; its broader projection/export cause is not repaired here.

Legacy `HttpCreateHttpHandle` is a distinct control: the native header specifies
`CloseHandle`, not `HttpCloseRequestQueue`. It receives no newly authored
ownership metadata from the request-queue cohort. The genuine global `HANDLE`
policy and the still-retained `PRINTER_HANDLE` closure are unchanged.

### Five signed native-integer enum bindings

The four `MsiConfigureProduct[Ex]A/W::iInstallLevel` sites in `Msi.h` now carry
`_Win32_AssociatedEnum_(INSTALLLEVEL)` on native `int`. `CommCtrl.h` places
`_Win32_AssociatedEnum_(_LI_METRIC)` on `LoadIconMetric::lims`, also native
`int`. The exact two JSON binding-only records and five uses are deleted.
Output parameters are now `int` plus `AssociatedEnum`, not forced enum types.
The real three-member `INSTALLLEVEL`, two-member `_LI_METRIC`, and genuine
enum-typed `INSTALLSTATE eInstallState` parameters remain unchanged.
No additional enum definition is counted as retired.

| Retained input | Preserved 5e7 | Current |
|---|---:|---:|
| All RSP value rows | 134,379 | 134,189 |
| Emitter value rows / `memberRemap` rows | 2,145 / 1,937 | 1,955 / 1,747 |
| `autoTypes.json` records | 442 | 439 |
| `enums.json` records | 1,040 | 1,038 |
| `functionPointerFixups.json` records | 27 | 27 |
| Parameter atoms retired / retained | 407 / 363 | 407 / 363 |

Cumulatively, **12,600** original RSP value rows are removed net. The current
total includes the **90,502 allowed documentation mappings**; the other
43,687 retained RSP rows are not granted an exemption by that allowance.
File/option counts remain in the existing TSV. Retained autoTypes fields are
428 legacy storage entries, 11 native selections, 410 `NativeTypedef` fields,
ten associations, 148 cleanup fields and 226 invalid-value fields.
There are still 29 migrated definitions/274 members, eight genuine alias
selections, and now three deleted enum-binding JSON records/ten native
integer associations across the two structural checkpoints.

### Accepted new output

Complete cross-architecture `HttpServer`, `WindowsFilteringPlatform`,
`Printing`, `Controls` and `Setup` partitions plus constants refreshed in
**1m34.80s**, then the complete union emitted in **5m05.67s**, preserving the
checkpoint's other generated partitions. Six existing remap warnings and one
cross-architecture warning remain; there were no production errors.

| Actual new output | Identity |
|---|---|
| WinMD | `files\sidecar-reduction\next-structural-candidate\Windows.Win32.winmd` |
| Size | 24,176,640 bytes |
| SHA-256 | `122409C9D5CA95F1B791ED6A0846CBA25CDA1D178524F49A2F0B5FF610487EA7` |
| Complete raw declaration dump SHA-256 | `A4714E01E62224F5F1F0B3A3F25C19AE99B0279DA130E7E377388C69B430F8E8` |
| Actual unmasked comparisons against 5e7 and qualified original parent | Exit **-1**, reflecting intended structural changes |

Exact source-bound reconciliation checks all **194 changed method blocks**:
189 active native-handle substitutions, three producer ownership/invalid-value
groups, and five enum-use associations. The three removed synthetic type
blocks and ordering changes of three moved cleanup declarations are also
accounted for. All remaining declaration text is identical to 5e7:
**zero unmatched changes**. The first structural cohort's intended differences
and original five attribute-order-only moves also remain against the original
parent. No signature direction, extent, optionality, pointer depth, native
enum, import, availability, LastError or documentation changes are masked.

The full raw diff and unmasked comparer logs remain intact alongside
`next-structural-api-accounting.json`, which records every exact old/new block
and the one inactive selector. There is no known-difference file or comparer
normalization. Compilation alone was not acceptance.

All **189** directly related ownership/enum controls pass, including the
15 new cross-target semantic, C/C++ ABI and contextual-cleanup cases. The
three contextual cases were also rerun with actual diagnostics retained in
TRX. All **54** integrity cases pass against the actual new output copied to
`bin\Windows.Win32.winmd`. All **339/339** selected post-MIDL patches replay
strictly to byte-exact current headers; the binary-safe audit preserves native
bytes in 335 changed owners. Recipe selections remain 339 post-MIDL and
28 pre-MIDL patches; only five owning patch assets change in this batch.

### Concrete retained boundary: cleanup needs an engine context

The 13 remaining WFP/IPsec/IKE enumeration records are not blindly retired
with the engine record. Their exact native cleanup functions each require
**two** handles: the engine and the enumeration resource. For example:

```c
DWORD WINAPI FwpmFilterDestroyEnumHandle0(
    _In_ HANDLE engineHandle,
    _Inout_ HANDLE enumHandle);
```

The current accepted producer contract deliberately requires one declared
cleanup function accepting exactly the produced resource. A self-contained
current-header repro annotates `FwpmFilterCreateEnumHandle0::enumHandle`
with that real two-argument cleanup. The unannotated native control parses;
the annotated x86/x64/ARM64 cases all reject with:

```text
RAIIFree cleanup must resolve to one declared non-member, non-variadic native function accepting exactly the produced resource type.
```

The repro is
`HandleProducerSdkTests.FilteringEnumerationCleanup_RequiresEngineContextBeyondOneArgumentContract`;
actual diagnostics are in `next-contextual-cleanup-diagnostic.trx`.
`next-contextual-cleanup-records.json` binds all 13 retained records to their
two-handle native declarations. This is a demonstrated contract/context
boundary, not 13 independent reader regressions. Keep those exact sidecars
until contextual cleanup and engine-lifetime capture have defined semantics;
do not invent one-argument wrappers or discard the engine argument.

`NativeTypedef: false` is not a blanket fictitious-handle test:
the current SDK actually declares `typedef ULONG64 PROCESSTRACE_HANDLE`
in `shared\evntrace.h`. That genuine native identity remains. Other unattempted
records, including printer handles, trace IDs/streams and memory views, are
not classified as unsupported readers by this batch. The remaining earlier
parameter, enum-operand, constants integration and native-MIDL boundaries
remain in their preserved sections. No production reader/helper/converter/CI,
lower stack layer, stack metadata, timeout or test assertion was weakened.

## Printer, trace-ID and native COM enum continuation

This working checkpoint builds above preserved
`60f6fba3c29178eb481e832478f31d5681882a47`. It is another measured reduction,
not an approximate-minimum claim or the end of the remaining enum work.

The actual native printer declarations use `HANDLE`/`LPHANDLE`, not
`PRINTER_HANDLE`. Its record and 124 remaps are retired. `OpenPrinterA`,
`OpenPrinter2A/W` and `AddPrinterA/W` gain producer-site
`_Win32_RAIIFree_Handle_(ClosePrinter)`; existing `OpenPrinterW` ownership
remains. The complete native `ClosePrinter` declaration, including LastError,
moves before the first producer. Its old metadata-only forward declaration
and the two qualified-pilot raw-void projection overrides are removed.
Borrowed printer-queue getters acquire no ownership.

`CONTROLTRACE_HANDLE` and `RELOGSTREAM_HANDLE` were unused projection-only
shells: each appeared only in its own baseline type declaration. Their 20
remaps were also inactive. Current native SDK declarations instead use
`CONTROLTRACE_ID` and `RELOGSTREAM_ID`; these IDs do not acquire invented
cleanup ownership. The genuine native `PROCESSTRACE_HANDLE` remains.

Of the 146 retired handle/pilot rows, 106 match actual baseline parameter
or return facts; 40 selectors are inactive, including the 20 ETW rows.
Native declaration presence alone was not counted as emitted API coverage.
One additional duplicate WPC enum type-remap row is retired.

Twenty-six actual native-integer enum sites now carry `AssociatedEnum`:
17 rich-edit `tomConstants` uses, three disc-recorder uses, two authorization
uses, two parental-control uses, one `IPointerInactive` use, and one
`IBrowserService` use. Their real native enums remain. Sixteen complete
binding-only JSON records are deleted; the mixed Shell record retains its
three still-unmigrated selectors. All native direction, retval, pointer-depth
and other metadata are preserved, including the rich-edit returned pointers.

Eighteen dormant Ntms binding records/27 absent methods and the nonexistent
`STATSTG::grfStatFlag` selector are separately retired as inactive facts.
Real Ntms enums, their existing flags, and actual STATSTG fields remain
unchanged. In particular, two dormant `flags: true` requests did not produce
baseline flags and are not converted into new flag attributes.

| Retained input | Preserved 60f6 | This checkpoint |
|---|---:|---:|
| All RSP value rows | 134,189 | 134,042 |
| Emitter value rows / `memberRemap` rows | 1,955 / 1,747 | 1,808 / 1,600 |
| `autoTypes.json` records | 439 | 436 |
| `enums.json` records | 1,038 | 1,003 |
| `functionPointerFixups.json` records | 27 | 27 |
| Original parameter atoms retired / retained | 407 / 363 | 409 / 361 |

This is 147 fewer RSP rows, three fewer autoTypes records and 35 fewer enum
records than 60f6. The 90,502 allowed documentation mappings remain outside
the retirement backlog. The 26,376 automatic and 385 manual library mappings
remain separately inventoried, not granted the documentation exemption.

### Actual output and exhaustive accounting

The affected complete production partitions were refreshed, including the
transitive parental-control owner. A fresh complete union emitted in
**4m59.76s** to `files\sidecar-reduction\remaining-structural-candidate`.
Other qualified generated partitions were reused; no reference WinMD was
rebuilt or substituted.

| Output | Identity |
|---|---|
| WinMD SHA-256 | `3B60F59CAE171450AE766B57CF74EC7A8BD6C798431B3DEB8C3567C4FB350B1E` |
| Size | 24,176,640 bytes |
| Complete declaration dump SHA-256 | `1F4F38395D602095972A5095C4A25EF6C117BE5E1D716DAB5C3108BE6AC589BA` |
| Dumped types | 35,379 |
| Unmasked comparisons against 60f6 and original parent | Both exit -1, intentionally structural |

Exact source-bound reconciliation checks all **131 changed method blocks**
and the three removed synthetic types. It permits only the native HANDLE
substitutions, five new producer contracts, and 26 native-integer enum
associations. The complete remaining declaration text is identical:
**zero unmatched changes**. Raw comparer logs/diffs and every exact old/new
block remain in `remaining-structural-api-accounting.json` and adjacent
session evidence. No known-difference mask is used.

The original related run passed 147 and failed three of 150 controls. A
six-case corrected retry passed and covered each original failing name after
making the existing six-row legacy replay control read its frozen recovery
inputs, rather than expecting retired rows in the current production corpus.
This is corrected coverage across runs, not a subsequent single green
150-case run. All six original raw-signature assertions and header/legacy
equivalence checks remain. The actual-output
test now explicitly expects native `HANDLE*`/`HANDLE` for OpenPrinterW and
ClosePrinter; its ownership and remaining raw-void checks are unchanged.
All 54 actual-output integrity cases pass. All **343/343** selected post-MIDL
patches replay to byte-exact current headers; all eight newly changed native
owners preserve their non-ASCII bytes. There are still 28 pre-MIDL selections.

### Concrete retained boundaries and next closed groups

The 13 contextual WFP/IPsec/IKE records remain. The memory-view record also
remains: native `MapViewOfFile` produces `void*`, while `UnmapViewOfFile`
accepts `const void*`. All three current-target controls reject that exact
canonical-type mismatch under the current cleanup contract. Remote-process
unmapping additionally needs process context. No const-erasing signature,
wrong cleanup, or one-argument wrapper was introduced.

Four Cloudapi policy-field bindings remain. In C++,
`DEFINE_USHORT_ENUM` creates small wrapper **structs**, not integer aliases.
Correctly placed field carriers are rejected with `AssociatedEnum requires
integer or native enum storage, optionally through pointers.` The actual
macro/declarations reproduce this on x86/x64/ARM64. Changing wrapper storage
or teaching the reader a wrapper-flattening policy is a separate decision.

All seven candidate IDL owners compile through the unchanged converter and
native MIDL. The ocidl closure is accepted. Six others remain deferred after
native controls, without the enum annotations, already changed unrelated
existing SAL: ComAdmin/ExDisp lose `_Out_retval_`; oaidl/OleIdl alter unique
pointer optionality; WbemCli adds optional/inout pointer SAL; Wmcontainer
adds returned extents/direction SAL. These are owning-input/regeneration
boundaries, not 32 independent enum-reader bugs. Their original sidecars and
the actual native/control outputs remain. No unrelated change was accepted
merely because it came from MIDL.

The next prepared, not-yet-accepted cohort contains nine manual constant
groups plus `SNMP_PDU_TYPE`: 138 members and 59 unique uses. It includes their
exact manual definitions, JSON bindings and 28 nominal RSP overrides.
It is not counted as retired here. The other retained STGM/CLR and earlier
parameter facts remain individually inventoried; unattempted groups are not
called unsupported.

## Subdivided native constant-group continuation

The ten-group trial described above was actually run, then subdivided rather
than accepted on compilation alone. The working subset above preserved
`6d44e305c27a9186b90f34598eb05900da0328fe` transports six complete groups:
`ETO_OPTIONS`, `RGN_COMBINE_MODE`, `DIB_USAGE`,
`DEFINE_DOS_DEVICE_FLAGS`, `DI_FLAGS`, and `REG_SAM_FLAGS`.

Their **42 members and 26 unique uses** now come from seven exact native
header owners. Six manual enum definitions, eight JSON definition/binding
records, and eight duplicate REG_SAM emitter remaps are removed. Six namespace
bridges preserve the existing public owners; these are routing metadata, not
six new semantic facts. Documentation mappings are untouched and remain
explicitly allowed outside headers.

| Retained input | Preserved 6d44 | This working subset |
|---|---:|---:|
| All RSP value rows | 134,042 | 134,040 |
| Emitter rows / `memberRemap` | 1,808 / 1,600 | 1,800 / 1,592 |
| Namespace-owner rows | 2,491 | 2,497 |
| `enums.json` records | 1,003 | 995 |
| `autoTypes.json` records | 436 | 436 |
| `functionPointerFixups.json` records | 27 | 27 |
| Original parameter atoms retired / retained | 409 / 361 | 409 / 361 |

This is **12,749 net RSP rows fewer than recovery**, not 12,749 migrated
parameter facts. The 90,502 allowed documentation records and 26,376 automatic
plus 385 manual library mappings remain separately inventoried. The latter
are not exempted by the documentation allowance. The file/option and
individual-parameter inventories remain the authoritative mixed-unit counts.

### Actual accepted output

The actual traversal owners were refreshed, not inferred from projected
namespaces: WinBase declarations require `WinProg`, and WinUser declarations
require `MenuRc`. A complete generated-source union was copied to fresh
emission intermediates, excluding only nested emitter `obj` directories.
No qualified source or parent output was substituted. Production emission
completed in **4m43.64s**.

| Output | Identity |
|---|---|
| Actual new WinMD | `files\sidecar-reduction\manual-group-six-candidate\Windows.Win32.winmd` |
| SHA-256 | `BD4281F64397B9DC842154DAC19848BC4C7046354227CCA6C4D0B0A55942A12A` |
| Complete dump SHA-256 | `1F4F38395D602095972A5095C4A25EF6C117BE5E1D716DAB5C3108BE6AC589BA` |
| Dumped types | 35,379 |
| Unmasked comparer against accepted 6d44 | Exit **0** |
| Complete raw declaration accounting | **Byte-identical**, zero unmatched changes |

Thus every previous intended handle/AssociatedEnum change remains, and this
additional whole-group transport changes no API facts. The actual new binary
is also in workspace `bin\Windows.Win32.winmd`. All **153 related controls**
pass in one new run, including three new real-SDK SNMP storage controls; all
**54 actual-output integrity cases** pass. All **343/343 post-MIDL patches**
replay through the unchanged strict production patcher to byte-exact current
headers. Seven native owners and four manual source owners preserve their
non-ASCII bytes and BOMs. There remain 28 pre-MIDL selections.

### Exact failed closures retained

| Retained closure | Observed trial and narrow boundary |
|---|---|
| `SNMP_PDU_TYPE` | The old JSON emits UInt32 storage; actual `smiINT`/`smiLPINT` PDU parameters are signed. Int32 group storage changes the old enum. UInt32 storage is rejected on all three current targets with `AssociatedEnum storage conflicts with enum group 'SNMP_PDU_TYPE'.` The new focused fixture reproduces both outcomes from actual SDK tokens. Retain the complete closure pending a storage-policy decision. |
| `PROCESS_CREATION_FLAGS` | After correcting traversal owners, the seven-group union fails emission: a Debug.Extensions constant cannot resolve `CREATE_UNICODE_ENVIRONMENT` (`CS0103`). Retain this complete definition/use closure; qualify dependent-constant integration before changing tooling. |
| `FILE_FLAGS_AND_ATTRIBUTES`, `REG_VALUE_TYPE` | The rejected initial ten-group output surfaced additional dependent/global constants, including `FILE_ATTRIBUTE_DEDICATED` and `REGSTR_*_TYPE` aliases. Both complete closures remain restored. Their individual causality is not yet isolated; these are not independently proved reader defects. |

The first ten-group output also contained two unrelated Identity callback
signature differences. They are absent from this accepted subset's complete
byte-identical dump. Restoring four closures and using fresh intermediates
changed more than one variable, so no cache or individual-group root cause is
claimed. The native Base-only control did not explain Identity behavior.
No callback remap, signature workaround, known-diff mask, or assertion
weakening was introduced.

Original named carriers on free functions were a mechanical input mistake:
those helpers require native instance methods. Supported inline parameter
annotations replaced them before acceptance; this is not counted as a new
reader bug. Original rejected outputs, complete logs/dumps, current-target
fixtures, strict patch receipts, and `manual-group-six-api-accounting.json`
remain in session evidence. Reader/helper/converter/CI and all lower layers
are unchanged. STGM and the residual CLR record remain for the next exact
owner/use-site subdivision, not classified globally as unsupported.

## Structured-storage subdivision and final native-enum control

The six-group working source is preserved at
`67e02a702cf454986b13300341d5332d1e7da905`. Work continued beyond that
checkpoint through an actual STGM production trial, not only a proposed
cohort. All rejected inputs and diagnostics are retained in
`files\sidecar-reduction\stgm-rejected-inputs` and the adjacent logs.

The STGM trial transported 18 actual SDK constants and 13 unique uses:
six free APIs in `coml2api.h`, five methods in `ObjIdl.Idl`, the STATSTG
field in `ObjIdlbase.Idl`, and one method in `mmdeviceapi.idl`.
The three unannotated native-MIDL controls compile, and all 498 existing
instance-method contracts remain textually unchanged after adding their
carriers and regenerating those owners. The remaining
`IFunctionInstance::OpenPropertyStore::dwStgAccess` use was kept as one exact
legacy RSP remap during the trial, not represented as migrated coverage.
Its untouched `functiondiscoveryapi.idl` control already changes 18 of 31
methods, including returned-pointer retval SAL and unique-pointer
optionality. This is another owning-input/current-converter regeneration
boundary, not 18 independent enum-reader failures.

An initial partial legacy STGM definition conflicted with the complete
header definition; that was corrected as an input-authoring mistake.
The corrected scrape/constants stage then passed in **1m18.71s**.
Actual production emission failed after **3m10.66s** with `CS0246` for
`DocumentationAttribute`/`Documentation`: the relocated
`Com.StructuredStorage.headerEnums.modified.cs` does not import
`Windows.Win32.Foundation.Metadata`, while the unchanged, explicitly
allowed documentation mapping adds:

```text
STGM=[Documentation("https://learn.microsoft.com/windows/win32/Stg/stgm-constants")]
```

Qualifying the same attribute with `global::` was not a supported
workaround: that attempt decoded to `[global]` and failed after
**3m15.08s**. No production global using, dropped documentation fact,
reader repair, or assertion weakening was introduced. All 14 trial files
were saved and completely restored to the accepted six-group inputs.
**No STGM WinMD was emitted, no STGM JSON retirement remains enabled, and
the one-row trial fallback is not part of the working state.**

`StructuredStorageGroup_DocumentationSidecarNeedsMetadataNamespaceImport`
is a self-contained, three-target real-SDK repro: the 18-member UInt32
group emits without the remap, while adding the exact documentation
remap must report CS0246. Its first fixture configuration accidentally
installed a SAL-fixture-only global metadata using, masking the actual
production failure; that fixture setup was corrected, not the assertion.
The corrected three cases pass, followed by a single complete related
run of **156 passed, zero failed, zero skipped**. This does not rewrite
the historical 147/3 result and six-case retry from the earlier checkpoint.

The final CLR control removes only the redundant JSON use selector
`ICLRHostProtectionManager::SetProtectedCategories::categories`.
The native declaration already takes the genuine `EApiCategories` enum;
its native type is preserved, not converted to integer AssociatedEnum
storage. The separate `flags: true` record remains pending qualification;
it is neither silently discarded nor added to the nine CLR exceptions.
This is one fewer legacy use selector, not another retired enum definition.
The CLR owner and constants were freshly regenerated in **1m12.66s**,
then a fresh complete production union emitted in **4m46.66s**. Only
accepted six-group generated sources supplied the unchanged partitions;
no rejected STGM source, qualified output binary, or rebuilt reference
was substituted.

| Final output | Identity |
|---|---|
| Actual new WinMD | `files\sidecar-reduction\manual-group-final-candidate\Windows.Win32.winmd` |
| Size / SHA-256 | 24,176,640 bytes / `BD4281F64397B9DC842154DAC19848BC4C7046354227CCA6C4D0B0A55942A12A` |
| Complete dump / types | `1F4F38395D602095972A5095C4A25EF6C117BE5E1D716DAB5C3108BE6AC589BA` / 35,379 |
| Unmasked comparer against accepted 6d44 | Exit **0** |
| Complete raw declaration accounting | **Byte-identical**, zero unmatched changes |
| Unmasked original-parent comparison | Exit **-1**, preserving only previously accounted structural changes |

The deterministic new binary is byte-identical to the six-group output,
confirming that the deleted native-enum override was redundant. It is
also installed at workspace `bin\Windows.Win32.winmd`. The actual final
output passes all **54/54 integrity cases**; the complete related suite
above passed **156/156**. The previously accepted strict **343/343**
post-MIDL replay still binds the unchanged native headers and patches.
Reader/helper/converter/CI, the 28 pre-MIDL selections, genuine native
types, and all 90,502 allowed documentation mappings remain unchanged.
`manual-group-final-api-accounting.json`, full dumps, unmasked logs,
production logs, and original TRX retain the exact evidence.

The current 995 enum records are not 995 independently demonstrated
reader gaps. Of these, 971 have explicit members and/or auto-population
definitions. The other 24 are 23 additional-use records with 55 selector
rows, plus the retained CLR flags request. Those 55 rows belong to the
specific retained FILE/REG/SNMP/process, STGM, COM/MIDL and Cloud policy
closures documented here; definition-bearing records have not all been
independently subdivided. This remains a measured working reduction,
**not a mathematical minimum or a blanket unsupported-inventory claim**.

The narrow next fixes are to preserve the metadata-attribute namespace
when rewriting header enum sources, qualify the actual native-MIDL
regeneration differences before retiring those owner closures, resolve
SNMP storage intent, and isolate dependent-constant integration for the
four restored groups. Documentation URL rows remain allowed; no such
allowance is inferred for DLL mappings or other API metadata.

## Continued direct-header definitions

The renewed keep-going pass starts above preserved `85444f25`; publication is
a recovery checkpoint, not a reason to stop the next plausible cohort.
The first new accepted batch transports **25 complete definition/use closures,
216 members and 44 unique native uses**:

| Owning header | Groups | Native uses |
|---|---:|---:|
| `wincred.h` | 4 credential groups | 16 |
| `verrsrc.h` / `winver.h` | 9 version/resource groups | 14 |
| `Xinput.h` | 10 controller/battery groups | 10 |
| `commdlg.h` | 2 dialog groups | 4 |

All 25 JSON records are deleted, not replaced by binding-only records. Each
parameter, return or field binding has its exact current native carrier.
Existing implicit sequential members are included, and the old synthetic
`XINPUT_FLAG_ALL = 0` member is now a header constant. No inactive selector
or new inferred use is counted. Twenty-five namespace-owner bridges retain
the public owners: consequently total RSP rows increase by 25 even as 25
semantic JSON definitions and all their use records retire. The routing rows
are explicitly not counted as new API annotations or a retirement failure.

The actual Credentials, Fs, Xinput and DlgBox traversal owners were refreshed.
Corrected production scrape/constants passed in **1m15.78s**, and complete
emission passed in **4m42.56s**:

| Accepted artifact | Identity |
|---|---|
| Actual new WinMD | `files\sidecar-reduction\direct-25-candidate\Windows.Win32.winmd` |
| Size / SHA-256 | 24,176,640 bytes / `A6FA0F41422F4F75BDACE30F3CA93721EDC72B4DBEF4194B31EED63930CDAC3D` |
| Complete dump / types | `1F4F38395D602095972A5095C4A25EF6C117BE5E1D716DAB5C3108BE6AC589BA` / 35,379 |
| Unmasked comparer / complete raw accounting | Exit **0** against 85444; entire dump byte-identical, zero unmatched changes |

Actual-output integrity passes **54/54**. Strict production replay passes
**345/345** selected post-MIDL patches, including the two new Xinput/verrsrc
patches; all five changed native owners retain non-ASCII bytes and BOMs.
The 28 pre-MIDL selections, reader/helper/converter/CI, existing assertions,
90,502 allowed documentation mappings and previous authorized structural
changes are unchanged. Exact inputs, original rejected parse log, corrected
production logs, dump, unmasked comparison, byte audit and TRX remain in
`files\sidecar-reduction\direct-25-*`.

The initial parse failures came from a mechanical dump-extraction error:
sequential enum members without explicit `=` were omitted, producing three
empty group declarations. Correcting all implicit members fixed the input;
these are not reader failures. The next 28 cfgmgr32/SetupAPI groups were then
actually tried and subdivided as follows, rather than revisiting the known
STGM/SNMP/MIDL boundaries.

## Device and setup dependency subdivision

The 28-group trial compiled and emitted, but its unmasked comparison reported
seven unwanted global constants: five `CM_LOCATE_DEVINST_*` aliases and
`NDW_INSTALLFLAG_NEEDREBOOT` / `NDW_INSTALLFLAG_NEEDRESTART`. Restoring
`CM_LOCATE_DEVNODE_FLAGS` and `SETUP_DI_DEVICE_INSTALL_FLAGS` removed those
additions, but the next actual 26-group output added
`DI_REMOVEDEVICE_GLOBAL` / `DI_REMOVEDEVICE_CONFIGSPECIFIC` to the restored
install-flags enum and failed the duplicate-member integrity assertion.
Restoring the linked `SETUP_DI_REMOVE_DEVICE_SCOPE` closure as well produces
the accepted **25 groups, 361 members and 71 active native uses**. All three
failed definition/use closures remain intact in JSON; no additions are masked.

Nine deleted legacy selectors are inactive configuration, not migrated API
coverage: four lowercase `sp_file_copy_params_*` / `filepaths_*` field
selectors, four nonexistent `CM_Get_Device_Interface_Size*` methods, and
`CM_Reenumerate_DevNodeEx`. Their exact names are absent from both native owners
and the complete baseline dump. In particular, no association was invented for
the differently named, uppercase native structures.

The exact DevInst traversal owner was regenerated. Final scrape/constants
passes in **1m02.33s**, complete emission in **4m45.56s**:

| Accepted artifact | Identity |
|---|---|
| Actual new WinMD | `files\sidecar-reduction\direct-device-25-candidate\Windows.Win32.winmd` |
| Size / SHA-256 | 24,176,640 bytes / `6B8BD99F51ABC2431FD800A9870D855A12A674F3CE17C44B75A9CAEFA989E624` |
| Complete dump / types | `1F4F38395D602095972A5095C4A25EF6C117BE5E1D716DAB5C3108BE6AC589BA` / 35,379 |
| Unmasked comparer / complete raw accounting | Exit **0** against ae0ff; entire dump byte-identical, zero unmatched changes |

Actual-output integrity passes **54/54**, strict patch replay **345/345**.
Both native headers retain their original BOMs, non-ASCII bytes and non-ASCII
lines. Twenty-five additional JSON records retire, with 25 namespace routing
rows added; no parameter atoms or autoTypes records are counted as retired.
The complete inputs, each rejected output and diagnostic, final unmasked
comparison, full dump, byte audit and TRX remain in
`files\sidecar-reduction\direct-{28,26,device-25}-*`.

Two local command/cache mistakes produced incomplete or duplicated generated
sources before the final clean-cache run. Those logs are retained separately;
they are execution errors, not SDK reader defects or accepted outputs.
The next 71 WinUser/GDI/OLE-dialog/common-control groups were then evaluated,
not counted as accepted from preflight alone.

## UI, GDI, OLE and common-control continuation

The next accepted union retires **71 complete JSON definition/use records,
1,021 members and 156 active native bindings**:

| Owning header | Definition groups |
|---|---:|
| `WinUser.h` | 27 |
| `wingdi.h` | 13 |
| `OleDlg.h` | 9 |
| `CommCtrl.h` | 22 |

Two other old bindings, `DrawFrameControl::param2` and `::param3`, are
inactive selectors: actual native and baseline parameter names are `uType`
and `uState`, without those associations. They are deleted as inactive
configuration; no new association is silently added to the actual parameters.
Display-configuration bindings cross from wingdi constants to their actual
WinUser declaration owner within this same tested closure.

An initial authoring error placed four return carriers after `WINUSERAPI`.
The existing reader correctly rejected them with `must precede the native
declaration type`; moving the carriers before the complete declarations fixed
the input without a reader change. Macro-continuation calls and stale selectors
are distinguished from declarations in the session-only input authoring step.
These are not new unsupported-contract claims.

All four actual MenuRc/Gdi/ComOle/Controls owners scrape successfully in
**1m15.30s**; complete production emission passes in **4m29.13s**:

| Accepted artifact | Identity |
|---|---|
| Actual new WinMD | `files\sidecar-reduction\direct-ui-71-candidate\Windows.Win32.winmd` |
| Size / SHA-256 | 24,176,640 bytes / `243E725BE3D7D77D4447271B4B28154F37CE220B7F3E1F537B724A62637B0E5E` |
| Complete dump / types | `1F4F38395D602095972A5095C4A25EF6C117BE5E1D716DAB5C3108BE6AC589BA` / 35,379 |
| Unmasked comparer / complete raw accounting | Exit **0** against 45a3; entire dump byte-identical, zero unmatched changes |

Actual-output integrity passes **54/54**, strict patch replay **345/345**.
All four native owners preserve their BOMs, non-ASCII bytes and non-ASCII
lines. Seventy-one namespace bridges preserve existing public owners and are
counted as routing additions, not hidden from RSP totals. Original parameter
atoms, autoTypes, fixups, DLL mappings and allowed documentation remain
unchanged in this cohort. Exact source facts, rejected/corrected diagnostics,
full raw accounting and TRX remain in `files\sidecar-reduction\direct-ui-71-*`.

The renewed pass has now retired 121 complete groups across three accepted
cohorts: 1,598 members and 271 active native uses, plus 11 explicitly inactive
legacy selectors. There are still 850 definition-bearing records, not a
blanket unsupported/minimum boundary. Preflight found another 195
explicit-member groups with native macro operands and local owner closures;
their 1,428 members / 349 listed selectors are preparation, not accepted
coverage. The six-genuine-handle DiagnosticDataQuery producer/storage cohort
was then actually evaluated and restored as below; all 436 autoTypes records
remain.

## Diagnostic native-handle subdivision

The six `HDIAGNOSTIC_*` aliases are genuine native `DECLARE_HANDLE`
declarations, not projection-only handle types. Selecting native storage and
moving their six exact cleanup/sentinel groups to producing output parameters
first fails on the actual native alias shape: DiagnosticDataQuery.h:8 reports
`Unsupported native typedef pointer shape; expected void or an incomplete
opaque record`. The SDK macro supplies a complete dummy record pointer.
All six storage/NativeTypedef selections were restored before the independent
producer-only retry; no reader or native declaration was weakened.

The producer-only retry scrapes in **59.80s**, emits in **4m35.54s**, and its
actual output passes integrity **54/54** and patch replay **345/345**.
Nevertheless it is **not accepted**: the unmasked comparison contains the
six intended type-to-producer cleanup/invalid-value moves plus eight unrelated
callback direction/pointer-depth changes in two Identity callback types.
Those are outside the allowed ownership transformation.

| Rejected artifact | Identity |
|---|---|
| WinMD / bytes | `D6F06CB05FD675EAD8AE380C7F34BEBEAF5C9D5A3CFC8041108F0717849C43D2` / 24,176,640 |
| Complete dump / types | `275AF494981D68042367BE0FAFFE6A91BBBBBF84FB6BE8623C53A5D3F50A3693` / 35,379 |
| Unmasked comparer | Exit -1; no filters or known-difference file |

After restoring the complete closure, an untouched-header production scrape
passes in **1m12.04s** and produces the exact same changed
`emitter.autoFnPtr.crossarch.generated.rsp` as the ownership retry. Its SHA-256
is `5E92BA3DBECCAE39E3F2052F45F3370E5D25EBC87472BEDB4C7DF55DAB6FE93F`;
the accepted prior response file was `B5196056...`. This isolates an
intermediate global function-pointer-reduction aggregation dependency during
filtered refresh, not a proved producer-reader defect. No full control
emission or speculative aggregation repair was performed.

All three trial inputs are restored, workspace output is again accepted
`243E725B...`, and no JSON field, parameter fact or native type retirement is
counted from this trial. Exact native-selection diagnostics, both attempted
input sets, rejected output/dump, unmasked comparison and untouched control
response-file accounting remain under
`files\sidecar-reduction\diagnostic-native-{six,control}-*`.
The next 195 explicit-member enum groups remain available for independent
subdivision rather than stopping on this boundary.

## Explicit-member native-owner subdivision

The next 195-group trial was actually applied, parsed, subdivided and emitted;
it was not accepted from preflight or compilation alone. The accepted subset
retires **183 complete definition/use records, 1,328 members and 317 active
native uses**, with no inactive selectors counted in this cohort:

| Owning header | Definition groups |
|---|---:|
| `WinUser.h` | 64 |
| `CommCtrl.h` | 31 |
| `wingdi.h` | 31 |
| `winnt.h` | 24 |
| `WinBase.h` | 21 |
| `commdlg.h` | 5 |
| `SetupAPI.h` | 3 |
| `wincred.h` | 3 |
| `cfgmgr32.h` | 1 |

Two straightforward authoring corrections preserve genuine native canonical
aliases: `LCSCSTYPE` uses its declared `LONG` backing and `EXECUTION_STATE`
uses `DWORD`. Primitive `int` / `unsigned int` spellings conflicted with those
existing typedef declarations; the actual corrected three-target parse passes.
No native declaration or reader policy changes.

Twelve complete definition/use closures remain restored:

| Restored closure | Actual boundary |
|---|---|
| `GET_CLASS_LONG_INDEX`, `WINDOW_LONG_PTR_INDEX`, `RTL_VIRTUAL_UNWIND_HANDLER_TYPE` | Listed operands are not available on every architecture (`GCL_HBRBACKGROUND`, `GWL_HINSTANCE`, `UNW_FLAG_CHAININFO`). |
| `GET_GUI_RESOURCES_FLAGS` | Historical `GR_GLOBAL` is a pointer-valued HANDLE sentinel, not an ordinary integer enum operand. |
| `IS_TEXT_UNICODE_RESULT` | Legacy UInt32 group conflicts with native `IsTextUnicode`'s `LPINT` result storage. |
| `MENU_ITEM_STATE`, `SET_BOUNDS_RECT_FLAGS`, `MODIFY_WORLD_TRANSFORM_MODE`, `HDC_MAP_MODE` | The emitted 190-group trial adds fourteen dependent global aliases: eight `IMFS_*`, `DCB_DIRTY`, two `MWT_*`, and three `MM_*`. |
| `QUEUE_STATUS_FLAGS`, `PEEK_MESSAGE_REMOVE_TYPE` | SDK-evaluated `QS_INPUT`, `QS_ALLINPUT`, `QS_ALLEVENTS` and dependent `PM_QS_INPUT` differ from legacy JSON values. Those value changes are not silently accepted as association migration. |
| `POWER_REQUEST_CONTEXT_FLAGS` | The 184-group output loses the association on `REASON_CONTEXT.Flags`; a carrier in WinBase reaches an alias/use, not the actual definition in `minwinbase.h`. The precise owner correction is queued, not classified as an unsupported reader. |

Refreshing only the initial eight partitions also lost associations on
`VerSetConditionMask` and both `STARTUPINFO*.dwFlags` fields. Refreshing their
actual SystemInformation/Threading consumers restores all three facts.
Only `REASON_CONTEXT.Flags` remains unmatched in the rejected 184-group output;
restoring its exact closure yields complete equality. Neither cached consumer
loss nor unwanted globals are accepted or masked.

The final ten-owner scrape passes in **1m51.70s**, production emission in
**4m43.46s**:

| Accepted artifact | Identity |
|---|---|
| Actual new WinMD | `files\sidecar-reduction\explicit-183-candidate\Windows.Win32.winmd` |
| Size / SHA-256 | 24,175,616 bytes / `F12B23AA08FE7ED00EC414F307B1C2C4DB1AF76E4C4839423D1ED875026BCAC3` |
| Complete dump / types | `1F4F38395D602095972A5095C4A25EF6C117BE5E1D716DAB5C3108BE6AC589BA` / 35,379 |
| Unmasked comparer / complete raw accounting | Exit **0** against 491b; entire dump byte-identical, zero unmatched changes |

Actual-output integrity passes **54/54**, strict production patch replay
**345/345**, and all nine native byte/BOM audits pass. A patch filename-casing
authoring error was caught and corrected by strict replay, not bypassed.
The 182 new namespace routing rows are included in the RSP total: 134,343,
of which 90,502 allowed documentation rows remain separate. Parameter atoms
remain 409 retired / 361 retained; autoTypes and fixups are unchanged.

Since 85444, the four accepted cohorts retire **304 complete definitions,
2,926 members and 588 active native uses**, plus eleven separately inventoried
inactive selectors from earlier cohorts. Exact rejected inputs/diagnostics,
two emitted rejected candidates, accepted output, raw dumps/comparisons,
byte audit, patch replay and integrity TRX remain in
`files\sidecar-reduction\explicit-{195,191,190,184,183}-*`.
The next 94 shipped-header groups (718 members / 134 listed uses) are
preflighted; they are not yet migrated coverage.

## Fresh full-union 91-group checkpoint

The next 95-group trial (94 new groups plus the retained
`POWER_REQUEST_CONTEXT_FLAGS` owner retry) was subdivided to **91 accepted
definitions, 664 members and 130 active uses**. No inactive selector is counted.
The exact 91 JSON records are deleted; 91 explicit namespace routing rows are
added and included in the mixed RSP totals, not hidden as semantic retirement.

| Owning header | Definition groups |
|---|---:|
| `wincrypt.h` | 41 |
| `Richedit.h` | 11 |
| `winioctl.h` | 9 |
| `winsvc.h`, authored `mssign.h` | 6 each |
| `shellapi.h`, `newdev.h` | 5 each |
| `WinSock2.h` | 4 |
| `winreg.h` | 2 |
| `winhttp.h`, `winnt.h` | 1 each |

Four complete closures remain restored:

| Restored closure | Actual observed boundary |
|---|---|
| `SERVICE_NOTIFY` | The projection-only group name collides with the genuine native SERVICE_NOTIFYA/W struct typedef and its UNICODE alias. |
| `WTS_SECURITY_FLAGS` | Native WTS_SECURITY_CURRENT_USER_ACCESS has a missing `|` between continuation-line operands; evaluating that operand fails parsing. |
| `MIXERLINE_COMPONENTTYPE` | The emitted 93-group trial loses the entire group and two field associations, adding its 20 members as globals. Its traversal/definition-owner closure is not qualified. |
| `CERT_SELECT_CRITERIA_TYPE` | The same emitted trial adds the dependent CERT_SELECT_LAST global. |

`CFE_UNDERLINE` is accepted after narrow input hygiene: save its existing native
macro, undefine it only around the synthetic group typedef, and restore it
immediately. Its CFU_* operands and original native macro remain unchanged.
`REASON_CONTEXT.Flags` is accepted with an inline association on the actual
DWORD field in `minwinbase.h`; the earlier out-of-line carrier trials were
not accepted as evidence of unsupported reader behavior.

The signing input is the existing authored
`generation\WinSDK\AdditionalHeaders\mssign.h`, not a current NuGet SDK header.
That source and its consumed copy are byte-identical. An initially attempted
SDK-style patch failed strict replay and was removed; no preparation code or
patch-validation bypass was introduced.

This checkpoint uses a **new empty ObjDir and a complete production scrape**,
not copied generated sources or a rebuilt reference. Scraping takes
**14m46.57s**, emission **4m45.44s**. All three target architectures are scraped.

| Accepted artifact | Identity |
|---|---|
| Actual new WinMD | `files\sidecar-reduction\native-91-full-candidate\Windows.Win32.winmd` |
| Size / SHA-256 | 24,175,616 bytes / `F9D4F1E7ACB0A6D5BE18FE1A99B85C8D6C56B9E939EAAA4291557A467AFA9B0E` |
| Complete dump / types | `1F4F38395D602095972A5095C4A25EF6C117BE5E1D716DAB5C3108BE6AC589BA` / 35,379 |
| Unmasked comparer / complete raw accounting | Exit **0** against aed87853; entire raw dump byte-identical, zero unmatched changes |

The complete source union also preserves all eight Identity callback facts
that changed in the rejected filtered refresh. No generated reduction RSP was
edited. This qualifies the current union, not the separately restored
DiagnosticDataQuery producer trial or a speculative aggregation repair.

The crash interrupted the first integrity run after startup; it has no terminal
result and is not counted. The resumed bounded run passes **54/54**, with no
skips. Strict SDK patch replay passes **347/347**, the direct signing source
copy matches exactly, and all 18 loaded native-input byte/BOM audits pass.
Git-blob versus checkout comparison accounts explicitly for CRLF only;
non-ASCII bytes and lines are unchanged.

Since 85444, the five accepted cohorts retire **395 complete definitions,
3,590 members and 718 active uses**, plus eleven separately inventoried earlier
inactive selectors. Current totals are **600 enum JSON records** (576
definitions, 23 additional-use records / 55 selectors, one separate CLR flags
request), **436 autoTypes**, **27 fixups**, and **134,434 RSP rows** including
90,502 allowed documentation rows. Original parameter atoms remain
409 retired / 361 retained.

Exact rejected inputs, native diagnostics, 93-group output, fresh accepted
output/dump, unmasked comparison, replay, byte audit and resumed integrity TRX
remain under `files\sidecar-reduction\native-{95,93,91}-*`. The next 72 native
C-header groups (834 members / 141 listed uses) are preflighted only;
publication is a working checkpoint, not completion of the continuing reduction.

## Network, security and IME subdivision

The next preflight found 72 groups; the two already-restored setup closures
were excluded rather than re-tested. The actual new **70-group** trial was
subdivided to **64 whole definitions, 768 members and 124 active uses**:

| Owning header | Accepted groups |
|---|---:|
| `imm.h`, `NTSecAPI.h`, `WinTrust.h` | 9 each |
| `WinInet.h` | 8 |
| `ddeml.h` | 6 |
| `LMaccess.h` | 5 |
| `LMShare.h`, `WinNls.h`, `LMServer.h`, `OleAuto.h` | 3 each |
| `Shlwapi.h` | 2 |
| `vssym32.h`, `winsafer.h`, `Ole2.h`, `WinDNS.h` | 1 each |

All 64 JSON records are deleted and 64 namespace routing rows are added.
One exact old selector, `Msv1_0SubAuthenticationFilter::UserFlags`, has no
matching method/parameter in the native owner or complete baseline dump.
It is separately retired as inactive, not counted among the 124 active uses.
Six IME selectors use generated `paramN` names for genuinely unnamed native
DWORD/UINT parameters. Their zero-based ordinal, native declaration shape and
baseline group binding are checked before adding the inline annotation;
native signatures and emitted parameter names remain unchanged.

| Restored closure | Actual observed boundary |
|---|---|
| `VARCMP` | Native STDAPI/HRESULT return storage conflicts with the legacy UInt32 group at OleAuto.h:831. |
| `TRUSTED_DOMAIN_TRUST_TYPE`, `TRUSTED_DOMAIN_TRUST_ATTRIBUTES` | The parse cannot resolve native operands TRUST_TYPE_DCE and TRUST_ATTRIBUTE_FILTER_SIDS in the selected current SDK input. |
| `INTERNET_ACCESS_TYPE`, `INTERNET_STATE` | The emitted 67-group trial adds three old access aliases and three state aliases as global constants. |
| `SHARE_INFO_PERMISSIONS` | Native ACCESS_ALL evaluates to 127, while the legacy public group member is 32768. This value update is not silently accepted as annotation transport. |

The rejected 67-group output also lost three filesystem groups and the
AppLocker group. Refreshing their actual `Fs` and `Security.AppLocker`
owners preserves all four groups, use-site associations and global ownership.
No reader fix or output mask is needed. The 64-group union refreshes Identity
as well, and preserves every earlier callback fact.

The actual 16-partition scrape passes in **1m54.18s**, production emission in
**4m51.41s**, starting from the accepted complete source cache:

| Accepted artifact | Identity |
|---|---|
| New WinMD | `files\sidecar-reduction\native-c-64-candidate\Windows.Win32.winmd` |
| Size / SHA-256 | 24,175,104 bytes / `67F41F57593F44264A0022CF93332CAC3E2FA457F846C1BFD12044AF74F9B7F6` |
| Complete dump / types | `1F4F38395D602095972A5095C4A25EF6C117BE5E1D716DAB5C3108BE6AC589BA` / 35,379 |
| Unmasked comparer / complete raw accounting | Exit **0** against c991; whole dump byte-identical, zero unmatched changes |

Actual-output integrity passes **54/54**, strict production SDK patch replay
**348/348**, and all 15 native-header byte/BOM audits pass. Exact 70/67 rejected
inputs, diagnostics/output, the accepted output, raw dumps/comparisons,
audits and TRX remain in `files\sidecar-reduction\native-c-{70,67,64}-*`.

The six accepted cohorts since 85444 now retire **459 complete definitions,
4,358 members and 842 active uses**, plus twelve separately inventoried
inactive selectors. Current enum JSON is **536 records**: 512 definitions,
23 additional-use records / 55 selectors, and one separate CLR flags request.
RSP totals are **134,498**, including the unchanged 90,502 allowed documentation
rows. autoTypes 436, fixups 27 and original parameter atoms 361 remain unchanged.
Further shared-header and security/system owners remain plausible; this is
another working checkpoint, not a minimum or a stopping boundary.
