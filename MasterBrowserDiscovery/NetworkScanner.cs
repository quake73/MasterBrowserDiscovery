using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace MasterBrowserDiscovery
{
    public record ScanResult(string Host, string Ip, bool IsMaster, string? GroupName);

    internal static class NetworkScanner
    {
        private static readonly Regex MasterRegex = new("__MSBROWSE__", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex GroupRegex = new("^(?<group>\\S+)\\s+<00>\\s+GROUP", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Multiline);

        public static async Task<List<ScanResult>> ScanRangeAsync(
            IPAddress startIp,
            IPAddress endIp,
            IProgress<ScanResult>? resultProgress = null,
            IProgress<int>? processedCountProgress = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(startIp);
            ArgumentNullException.ThrowIfNull(endIp);

            if (startIp.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork || endIp.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
                throw new ArgumentException("Only IPv4 addresses are supported.");

            uint start = IpToUint(startIp);
            uint end = IpToUint(endIp);
            if (start > end)
                throw new ArgumentException("Start IP must be less than or equal to End IP.");

            const uint maxRange = 65536;
            var totalCount = end - start + 1;
            if (totalCount > maxRange)
                throw new ArgumentException($"IP range too large. Limit to {maxRange} addresses.");

            var results = new List<ScanResult>();

            var addresses = Enumerable.Range(0, (int)totalCount)
                .Select(i => UintToIp(start + (uint)i))
                .ToList();

            using var semaphore = new SemaphoreSlim(1000);
            var processed = 0;

            var tasks = addresses.Select(async addr =>
            {
                await semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
                try
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    using var ping = new Ping();
                    try
                    {
                        var reply = await ping.SendPingAsync(addr, 1000).ConfigureAwait(false);
                        if (reply.Status != IPStatus.Success)
                            return;
                    }
                    catch
                    {
                        return;
                    }

                    var ipString = addr.ToString();
                    var hostString = ipString;
                    try
                    {
                        var host = (await Dns.GetHostEntryAsync(addr)).HostName;
                        hostString = host;
                    }
                    catch
                    {
                        // ignore
                    }

                    var nbt = await RunNbStatAsync(addr.ToString(), cancellationToken).ConfigureAwait(false);
                    var isMaster = nbt is not null && MasterRegex.IsMatch(nbt);
                    string? groupName = null;
                    if (nbt is not null)
                    {
                        var m = GroupRegex.Match(nbt);
                        if (m.Success)
                            groupName = m.Groups["group"].Value;
                    }

                    var scanResult = new ScanResult(hostString, ipString, isMaster, groupName);
                    lock (results)
                    {
                        results.Add(scanResult);
                    }

                    resultProgress?.Report(scanResult);
                }
                finally
                {
                    var done = System.Threading.Interlocked.Increment(ref processed);
                    processedCountProgress?.Report(done);
                    semaphore.Release();
                }
            }).ToList();

            await Task.WhenAll(tasks).ConfigureAwait(false);

            return results.OrderBy(r => r.Host).ToList();
        }

        private static uint IpToUint(IPAddress ip)
        {
            var bytes = ip.GetAddressBytes();
            return ((uint)bytes[0] << 24) | ((uint)bytes[1] << 16) | ((uint)bytes[2] << 8) | bytes[3];
        }

        private static IPAddress UintToIp(uint val)
        {
            var b = new byte[4];
            b[0] = (byte)((val >> 24) & 0xFF);
            b[1] = (byte)((val >> 16) & 0xFF);
            b[2] = (byte)((val >> 8) & 0xFF);
            b[3] = (byte)(val & 0xFF);
            return new IPAddress(b);
        }

        private static Task<string?> RunNbStatAsync(string ipOrHost, CancellationToken cancellationToken)
        {
            return Task.Run(() =>
            {
                try
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = "nbtstat",
                        Arguments = $"-a {ipOrHost}",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };

                    using var p = Process.Start(psi);
                    if (p is null)
                        return null;

                    var output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(3000);
                    return output;
                }
                catch
                {
                    return null;
                }
            }, cancellationToken);
        }
    }
}
