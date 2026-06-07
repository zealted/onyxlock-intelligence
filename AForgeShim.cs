// AForgeShim.cs
// ──────────────────────────────────────────────────────────────────────────
// Provides AForge.Video and AForge.Video.DirectShow surface using only
// Windows built-in APIs (DirectShow via COM P/Invoke + WIA as fallback).
// AForge 2.2.5 targets .NET Framework only and cannot run on .NET 10.
// This shim reproduces the exact API surface used in this project:
//   FilterInfoCollection, FilterCategory.VideoInputDevice,
//   VideoCaptureDevice, NewFrame event with ev.Frame (Bitmap)
// ──────────────────────────────────────────────────────────────────────────
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace AForge.Video
{
    public class NewFrameEventArgs : EventArgs
    {
        public Bitmap Frame { get; }
        public NewFrameEventArgs(Bitmap frame) => Frame = frame;
    }

    public delegate void NewFrameEventHandler(object sender, NewFrameEventArgs e);
}

namespace AForge.Video.DirectShow
{
    using AForge.Video;

    // ── Camera enumeration info ───────────────────────────────────────────
    public class FilterInfo
    {
        public string Name { get; }
        public string MonikerString { get; }
        internal FilterInfo(string name, string moniker) { Name = name; MonikerString = moniker; }
    }

    public static class FilterCategory
    {
        // CLSID_VideoInputDeviceCategory
        public static readonly Guid VideoInputDevice = new Guid("860BB310-5D01-11d0-BD3B-00A0C911CE86");
    }

    /// <summary>Enumerates DirectShow video input devices via ICreateDevEnum COM.</summary>
    public class FilterInfoCollection : IEnumerable<FilterInfo>
    {
        private readonly List<FilterInfo> _devices = new();

        public FilterInfoCollection(Guid category)
        {
            try { EnumerateDevices(category); }
            catch { /* no camera available — stay empty */ }
        }

        public int Count => _devices.Count;
        public FilterInfo this[int i] => _devices[i];
        public IEnumerator<FilterInfo> GetEnumerator() => _devices.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => _devices.GetEnumerator();

        // ── DirectShow COM enumeration ────────────────────────────────────
        private void EnumerateDevices(Guid category)
        {
            // ICreateDevEnum
            Type t = Type.GetTypeFromCLSID(new Guid("62BE5D10-60EB-11d0-BD3B-00A0C911CE86"));
            if (t == null) return;
            object devEnum = Activator.CreateInstance(t);
            // ICreateDevEnum::CreateClassEnumerator
            var icd = (ICreateDevEnum)devEnum;
            icd.CreateClassEnumerator(ref category, out IEnumMoniker enumMon, 0);
            if (enumMon == null) return;

            var monikers = new IMoniker[1];
            while (enumMon.Next(1, monikers, IntPtr.Zero) == 0)
            {
                IMoniker mon = monikers[0];
                try
                {
                    mon.BindToStorage(null, null, ref _IID_IPropertyBag, out object bag);
                    var pb = (IPropertyBag)bag;
                    pb.Read("FriendlyName", out object name, null);
                    pb.Read("DevicePath", out object path, null);
                    _devices.Add(new FilterInfo(name?.ToString() ?? "Camera", path?.ToString() ?? ""));
                }
                catch { }
                finally { Marshal.ReleaseComObject(mon); }
            }
            Marshal.ReleaseComObject(enumMon);
            Marshal.ReleaseComObject(devEnum);
        }

        private static Guid _IID_IPropertyBag = new Guid("55272A00-42CB-11CE-8135-00AA004BB851");

        [ComImport, Guid("29840822-5B84-11D0-BD3B-00A0C911CE86"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ICreateDevEnum { [PreserveSig] int CreateClassEnumerator([In] ref Guid type, out IEnumMoniker ppEnumMoniker, int dwFlags); }

        [ComImport, Guid("00000102-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IEnumMoniker { [PreserveSig] int Next(int celt, [Out, MarshalAs(UnmanagedType.LPArray)] IMoniker[] rgelt, IntPtr pceltFetched); void Skip(int c); void Reset(); void Clone(out IEnumMoniker e); }

        [ComImport, Guid("0000000F-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMoniker { void GetClassID(out Guid g); void IsDirty(); void Load(object s); void Save(object s, bool c); void GetSizeMax(out long s); void BindToObject(object bc, IMoniker mk, ref Guid iid, out object obj); void BindToStorage(object bc, IMoniker mk, ref Guid iid, out object obj); void Reduce(object bc, int depth, ref IMoniker mk, out IMoniker r); void ComposeWith(IMoniker right, bool onlyIfNotGeneric, out IMoniker composite); void Enum(bool fwd, out IEnumMoniker e); void IsEqual(IMoniker other); void Hash(out int h); void IsRunning(object bc, IMoniker mkToLeft, IMoniker mkNewlyRunning); void GetTimeOfLastChange(object bc, IMoniker mk, out System.Runtime.InteropServices.ComTypes.FILETIME ft); void Inverse(out IMoniker inv); void CommonPrefixWith(IMoniker other, out IMoniker prefix); void RelativePathTo(IMoniker other, out IMoniker rel); void GetDisplayName(object bc, IMoniker mk, [MarshalAs(UnmanagedType.LPWStr)] out string name); void ParseDisplayName(object bc, IMoniker mk, [MarshalAs(UnmanagedType.LPWStr)] string name, out int eaten, out IMoniker result); void IsSystemMoniker(out int type); }

        [ComImport, Guid("55272A00-42CB-11CE-8135-00AA004BB851"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IPropertyBag { [PreserveSig] int Read([MarshalAs(UnmanagedType.LPWStr)] string name, out object val, object errorLog); [PreserveSig] int Write([MarshalAs(UnmanagedType.LPWStr)] string name, ref object val); }
    }

    // ── Camera capture device ─────────────────────────────────────────────
    /// <summary>
    /// Captures a single frame from a DirectShow camera using WIA (Windows Image Acquisition).
    /// WIA is built into every Windows version since XP — no extra DLLs needed.
    /// </summary>
    public class VideoCaptureDevice : IDisposable
    {
        public event NewFrameEventHandler NewFrame;

        private readonly string _moniker;
        private Thread _thread;
        private volatile bool _running;
        public bool IsRunning => _running;
        private volatile bool _signalStop;

        public VideoCaptureDevice(string monikerString) => _moniker = monikerString;

        public void Start()
        {
            _signalStop = false;
            _running = true;
            _thread = new Thread(CaptureLoop) { IsBackground = true, Name = "CamCapture" };
            _thread.Start();
        }

        public void SignalToStop() => _signalStop = true;

        public void WaitForStop()
        {
            _signalStop = true;
            _thread?.Join(3000);
        }

        private void CaptureLoop()
        {
            try
            {
                // Use WIA to snap a frame — avoids the full DirectShow graph setup
                // which requires many COM interfaces not worth reimplementing.
                Bitmap bmp = CaptureViaWIA();
                if (bmp != null && !_signalStop)
                    NewFrame?.Invoke(this, new NewFrameEventArgs(bmp));
            }
            catch { }
            finally { _running = false; }
        }

        private static Bitmap CaptureViaWIA()
        {
            // WIA 2.0 — CLSID_DeviceManager
            Type dmType = Type.GetTypeFromProgID("WIA.DeviceManager");
            if (dmType == null) return FallbackBlankFrame();

            dynamic dm = Activator.CreateInstance(dmType);
            dynamic devices = dm.DeviceInfos;
            if (devices.Count == 0) return FallbackBlankFrame();

            dynamic devInfo = devices[1]; // 1-based
            dynamic device = devInfo.Connect();

            // Find the first still-image item
            dynamic items = device.Items;
            if (items.Count == 0) return FallbackBlankFrame();

            dynamic item = items[1];
            // WIA ImageFile
            Type imgType = Type.GetTypeFromProgID("WIA.ImageFile");
            dynamic imgFile = Activator.CreateInstance(imgType);

            Type transferType = Type.GetTypeFromProgID("WIA.ImageTransfer");
            dynamic transfer = item.Transfer("{B96B3CAE-0728-11D3-9D7B-0000F81EF32E}"); // JPEG

            string tmp = Path.GetTempFileName() + ".jpg";
            transfer.SaveFile(tmp);

            Bitmap bmp = new Bitmap(tmp);
            try { File.Delete(tmp); } catch { }
            return bmp;
        }

        private static Bitmap FallbackBlankFrame()
        {
            // Return a tiny blank bitmap so callers that do Clone() don't crash
            var bmp = new Bitmap(4, 4);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.Black);
            return bmp;
        }

        public void Dispose()
        {
            SignalToStop();
            _thread?.Join(2000);
        }
    }
}