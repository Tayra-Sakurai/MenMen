// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using Windows.ApplicationModel.Background;
using WinRT;

namespace MenMen.Background
{
    static partial class ComServer
    {
        [LibraryImport("ole32.dll")]
        public static partial int CoRegisterClassObject(
            ref Guid classId,
            [MarshalAs(UnmanagedType.Interface)] IClassFactory objectAsUnknown,
            uint executionContext,
            uint flags,
            out uint registrationToken);

        [LibraryImport("ole32.dll")]
        public static partial int CoRevokeClassObject(uint registrationToken);

        public const uint CLSCTX_LOCAL_SERVER = 4u;
        public const uint REGCLS_MULTIPLEUSE = 1u;

        public const uint S_OK = 0x00000000;
        public const uint CLASS_E_NOAGGREGATION = 0x80040110;
        public const uint E_NOINTERFACE = 0x80004002;

        public const string IID_IUnknown = "00000000-0000-0000-C000-000000000046";
        public const string IID_IClassFactory = "00000001-0000-0000-C000-000000000046";

        [GeneratedComInterface]
        [Guid(IID_IClassFactory)]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        public partial interface IClassFactory
        {
            [PreserveSig]
            uint CreateInstance(nint objectAsUnknown, in Guid interfaceId, out nint objectPointer);

            [PreserveSig]
            uint LockServer([MarshalAs(UnmanagedType.Bool)] bool lockServer);
        }

        [GeneratedComClass]
        internal sealed partial class ProcessingTaskFactory : IClassFactory
        {
            public uint CreateInstance(nint objectAsUnknown, in Guid interfaceId, out nint objectPointer)
            {
                if (objectAsUnknown != nint.Zero)
                {
                    objectPointer = nint.Zero;
                    return CLASS_E_NOAGGREGATION;
                }

                if ((interfaceId != typeof(IBackgroundTask).GUID) && (interfaceId != typeof(ProcessingTask).GUID) && (interfaceId != new Guid(IID_IUnknown)))
                {
                    objectPointer = nint.Zero;
                    return E_NOINTERFACE;
                }

                objectPointer = MarshalInterface<IBackgroundTask>.FromManaged(new ProcessingTask());
                return S_OK;
            }

            public uint LockServer(bool lockServer) => S_OK;
        }
    }
}
