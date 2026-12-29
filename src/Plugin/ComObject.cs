using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace LyricsEditor
{
    /// <summary>
    /// Calls a COM object by name. C#'s "dynamic" does this too, but it looks up the type of every
    /// new object, and Media Center makes a new object for every track. That took 1 to 2 ms a track.
    /// This looks up each name once, and also keeps count of the time that the calls take.
    /// </summary>
    public sealed class ComObject
    {
        private const ushort MethodOrGet = 1 | 2, PropertyPut = 4;
        private const int PutArgument = -3, ExceptionOccurred = unchecked((int)0x80020009);
        private static readonly int VariantSize = IntPtr.Size == 8 ? 24 : 16;
        private static readonly Dictionary<string, int> Ids = new Dictionary<string, int>();
        private static Guid none = Guid.Empty;

        private readonly IDispatch target;
        private readonly string kind;

        /// <param name="kind">Objects of the same kind have the same members</param>
        public ComObject(object target, string kind)
        {
            this.target = (IDispatch)target;
            this.kind = kind;
        }

        public object Call(string name, params object[] arguments) { return Invoke(name, MethodOrGet, arguments); }
        public void Put(string name, object value) { Invoke(name, PropertyPut, new[] { value }); }
        public ComObject Get(string resultKind, string name, params object[] arguments) { return new ComObject(Call(name, arguments), resultKind); }
        public string Text(string name, params object[] arguments) { return Call(name, arguments) as string ?? ""; }
        public int Number(string name, params object[] arguments) { return Convert.ToInt32(Call(name, arguments)); }

        #region How long the calls take

        private static long time, slowest;
        private static int calls;
        private static string slowestName;

        private static void CountTime(string name, long ticks)
        {
            calls++;
            time += ticks;
            if (ticks > slowest)
            {
                slowest = ticks;
                slowestName = name;
            }
        }

        public static void StartCounting()
        {
            time = slowest = 0;
            calls = 0;
            slowestName = null;
        }

        /// <summary>What has been counted, for the log.</summary>
        public static string Counted
        {
            get
            {
                if (calls == 0)
                    return "none of it in Media Center";
                double perMillisecond = Stopwatch.Frequency / 1000.0;
                return string.Format("{0:0} ms of it in {1} calls to Media Center, the slowest {2} with {3:0} ms", time / perMillisecond, calls, slowestName, slowest / perMillisecond);
            }
        }

        #endregion

        private int IdOf(string name)
        {
            string key = kind + "." + name;
            int id;
            if (Ids.TryGetValue(key, out id))
                return id;
            int[] found = new int[1];
            Marshal.ThrowExceptionForHR(target.GetIDsOfNames(ref none, new[] { name }, 1, 0, found));
            return Ids[key] = found[0];
        }

        private object Invoke(string name, ushort how, object[] arguments)
        {
            int id = IdOf(name), count = arguments.Length;
            //The arguments, last one first, then the result
            IntPtr memory = Marshal.AllocCoTaskMem(VariantSize * (count + 1)), result = memory + VariantSize * count;
            IntPtr putArgument = IntPtr.Zero;
            for (int i = 0; i <= count; i++)
                VariantInit(memory + VariantSize * i);
            try
            {
                for (int i = 0; i < count; i++)
                    Marshal.GetNativeVariantForObject(arguments[count - 1 - i], memory + VariantSize * i);
                DISPPARAMS parameters = new DISPPARAMS { cArgs = count, rgvarg = memory };
                if (how == PropertyPut)
                {
                    putArgument = Marshal.AllocCoTaskMem(4);
                    Marshal.WriteInt32(putArgument, PutArgument);
                    parameters.cNamedArgs = 1;
                    parameters.rgdispidNamedArgs = putArgument;
                }

                EXCEPINFO error;
                uint wrong;
                long before = Stopwatch.GetTimestamp();
                int code = target.Invoke(id, ref none, 0, how, ref parameters, how == PropertyPut ? IntPtr.Zero : result, out error, out wrong);
                CountTime(name, Stopwatch.GetTimestamp() - before);
                if (code == ExceptionOccurred)
                    throw new COMException(string.IsNullOrEmpty(error.bstrDescription) ? "Media Center couldn't do " + name + "." : error.bstrDescription, error.scode);
                Marshal.ThrowExceptionForHR(code);
                return how == PropertyPut ? null : Marshal.GetObjectForNativeVariant(result);
            }
            finally
            {
                for (int i = 0; i <= count; i++)
                    VariantClear(memory + VariantSize * i);
                Marshal.FreeCoTaskMem(memory);
                Marshal.FreeCoTaskMem(putArgument);
            }
        }

        [DllImport("oleaut32.dll")] private static extern void VariantInit(IntPtr variant);
        [DllImport("oleaut32.dll")] private static extern int VariantClear(IntPtr variant);

        [StructLayout(LayoutKind.Sequential)]
        private struct DISPPARAMS { public IntPtr rgvarg, rgdispidNamedArgs; public int cArgs, cNamedArgs; }

        [StructLayout(LayoutKind.Sequential)]
        private struct EXCEPINFO
        {
            public ushort wCode, wReserved;
            [MarshalAs(UnmanagedType.BStr)] public string bstrSource, bstrDescription, bstrHelpFile;
            public int dwHelpContext;
            public IntPtr pvReserved, pfnDeferredFillIn;
            public int scode;
        }

        [ComImport, Guid("00020400-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IDispatch
        {
            [PreserveSig] int GetTypeInfoCount(out uint count);
            [PreserveSig] int GetTypeInfo(uint index, int locale, out IntPtr info);
            [PreserveSig] int GetIDsOfNames(ref Guid reserved, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] names, uint count, int locale, [Out, MarshalAs(UnmanagedType.LPArray)] int[] ids);
            [PreserveSig] int Invoke(int id, ref Guid reserved, int locale, ushort how, ref DISPPARAMS parameters, IntPtr result, out EXCEPINFO error, out uint wrongArgument);
        }
    }
}
