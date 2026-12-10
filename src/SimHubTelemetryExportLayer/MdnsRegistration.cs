using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace SimHubTelemetryExportLayer
{
    internal sealed class MdnsRegistration
    {
        internal const string ServiceType = "_simhub-tel._tcp";
        private const uint RequestPending = 9506;
        private static readonly CompletionCallback Completion = OnCompletion;
        private IntPtr _instance;

        private MdnsRegistration(IntPtr instance) => _instance = instance;

        internal static async Task<MdnsRegistration> RegisterAsync(int port, string path)
        {
            string hostname = Environment.MachineName;
            string registrationId = Guid.NewGuid().ToString("N").Substring(0, 8);
            string instanceName = $"{hostname}-{port.ToString(CultureInfo.InvariantCulture)}-{registrationId}.{ServiceType}.local";
            // Windows supplies the current host addresses on the available interfaces.
            IntPtr instance = DnsServiceConstructInstance(
                instanceName, hostname + ".local", IntPtr.Zero, IntPtr.Zero,
                (ushort)port, 0, 0, 3,
                new[] { "scheme", "path", "version" },
                new[] { "ws", path, "1" });
            if (instance == IntPtr.Zero)
            {
                throw new InvalidOperationException("Windows could not construct a DNS-SD service instance.");
            }

            try
            {
                var registered = await SubmitAsync(instance, register: true).ConfigureAwait(false);
                if (registered == IntPtr.Zero)
                {
                    throw new InvalidOperationException("Windows did not return a registered DNS-SD service instance.");
                }

                if (registered == instance)
                {
                    instance = IntPtr.Zero;
                }
                return new MdnsRegistration(registered);
            }
            finally
            {
                if (instance != IntPtr.Zero)
                {
                    DnsServiceFreeInstance(instance);
                }
            }
        }

        internal async Task UnregisterAsync()
        {
            var instance = Interlocked.Exchange(ref _instance, IntPtr.Zero);
            if (instance == IntPtr.Zero)
            {
                return;
            }

            try
            {
                var result = await SubmitAsync(instance, register: false).ConfigureAwait(false);
                if (result != IntPtr.Zero && result != instance)
                {
                    DnsServiceFreeInstance(result);
                }
            }
            finally
            {
                DnsServiceFreeInstance(instance);
            }
        }

        private static async Task<IntPtr> SubmitAsync(IntPtr instance, bool register)
        {
            var result = new TaskCompletionSource<(uint Status, IntPtr Instance)>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            var context = GCHandle.Alloc(result);
            var request = IntPtr.Zero;
            try
            {
                request = Marshal.AllocHGlobal(Marshal.SizeOf<RegisterRequest>());
                Marshal.StructureToPtr(new RegisterRequest
                {
                    Version = 1,
                    ServiceInstance = instance,
                    Completion = Marshal.GetFunctionPointerForDelegate(Completion),
                    Context = GCHandle.ToIntPtr(context)
                }, request, false);

                uint status = register
                    ? DnsServiceRegister(request, IntPtr.Zero)
                    : DnsServiceDeRegister(request, IntPtr.Zero);
                if (status != RequestPending)
                {
                    throw new Win32Exception((int)status);
                }

                var reply = await result.Task.ConfigureAwait(false);
                if (reply.Status != 0)
                {
                    if (reply.Instance != IntPtr.Zero && reply.Instance != instance)
                    {
                        DnsServiceFreeInstance(reply.Instance);
                    }
                    throw new Win32Exception((int)reply.Status);
                }

                return reply.Instance;
            }
            finally
            {
                Marshal.FreeHGlobal(request);
                context.Free();
            }
        }

        private static void OnCompletion(uint status, IntPtr context, IntPtr instance)
        {
            var result = (TaskCompletionSource<(uint Status, IntPtr Instance)>)GCHandle.FromIntPtr(context).Target;
            result.TrySetResult((status, instance));
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RegisterRequest
        {
            internal uint Version;
            internal uint InterfaceIndex;
            internal IntPtr ServiceInstance;
            internal IntPtr Completion;
            internal IntPtr Context;
            internal IntPtr Credentials;
            internal int UnicastEnabled;
        }

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate void CompletionCallback(uint status, IntPtr context, IntPtr instance);

        [DllImport("dnsapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern IntPtr DnsServiceConstructInstance(
            string instanceName, string hostName, IntPtr ipv4, IntPtr ipv6,
            ushort port, ushort priority, ushort weight, uint propertyCount,
            [In, MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] keys,
            [In, MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] values);

        [DllImport("dnsapi.dll", ExactSpelling = true)]
        private static extern uint DnsServiceRegister(IntPtr request, IntPtr cancel);

        [DllImport("dnsapi.dll", ExactSpelling = true)]
        private static extern uint DnsServiceDeRegister(IntPtr request, IntPtr cancel);

        [DllImport("dnsapi.dll", ExactSpelling = true)]
        private static extern void DnsServiceFreeInstance(IntPtr instance);
    }
}
