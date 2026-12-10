using System;
using System.Runtime.InteropServices;

using Windows.Win32.Foundation.Metadata;

namespace Windows.Win32.Graphics.Gdi
{


    public enum OBJ_TYPE
    {
        OBJ_PEN = 1,
        OBJ_BRUSH = 2,
        OBJ_DC = 3,
        OBJ_METADC = 4,
        OBJ_PAL = 5,
        OBJ_FONT = 6,
        OBJ_BITMAP = 7,
        OBJ_REGION = 8,
        OBJ_METAFILE = 9,
        OBJ_MEMDC = 10,
        OBJ_EXTPEN = 11,
        OBJ_ENHMETADC = 12,
        OBJ_ENHMETAFILE = 13,
        OBJ_COLORSPACE = 14
    }

    
    [NativeTypeName("struct tagMONITORINFOEXA : tagMONITORINFO")]
    [NativeInheritance("tagMONITORINFO")]
    public unsafe partial struct MONITORINFOEXA
    {
        public MONITORINFO monitorInfo;

        [NativeTypeName("CHAR [32]")]
        public fixed sbyte szDevice[32];
    }

    [NativeTypeName("struct tagMONITORINFOEXW : tagMONITORINFO")]
    [NativeInheritance("tagMONITORINFO")]
    public unsafe partial struct MONITORINFOEXW
    {
        public MONITORINFO monitorInfo;

        [NativeTypeName("WCHAR [32]")]
        public fixed ushort szDevice[32];
    }

    public static unsafe partial class Apis
    {
        // We need to add this manually because in baseRemap.rsp we are fixing GetObjectA to go back to GetObject.
        // Otherwise lots of other COM functions that are defined as GetObject turn into GetObjectA
        [DllImport("GDI32.dll", ExactSpelling = true)]
        public static extern int GetObjectA([NativeTypeName("HANDLE")][CppAttributeList("Name=SAL_name; p1=\"_In_\"; p2=\"\"; p3=\"2\"^Name=SAL_begin^Name=SAL_pre^Name=SAL_notref^Name=SAL_null; p1=__no^Name=SAL_valid^Name=SAL_deref^Name=SAL_access; p1=0x1^Name=SAL_end")] IntPtr h, [CppAttributeList("Name=SAL_name; p1=\"_In_\"; p2=\"\"; p3=\"2\"^Name=SAL_begin^Name=SAL_pre^Name=SAL_notref^Name=SAL_null; p1=__no^Name=SAL_valid^Name=SAL_deref^Name=SAL_access; p1=0x1^Name=SAL_end")] int c, [NativeTypeName("LPVOID")][CppAttributeList("Name=SAL_name; p1=\"_Out_writes_bytes_opt_\"; p2=\"\"; p3=\"2\"^Name=SAL_begin^Name=SAL_name; p1=\"_Pre_opt_bytecap_\"; p2=\"\"; p3=\"1.1\"^Name=SAL_pre^Name=SAL_notref^Name=SAL_null; p1=__maybe^Name=SAL_writableTo; p1=byteCount(c)^Name=SAL_end^Name=SAL_post^Name=SAL_valid")] void* pv);
    }
}
