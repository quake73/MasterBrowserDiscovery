namespace MasterBrowserDiscovery
{
    public partial class Form1 : Form
    {
        private CancellationTokenSource? _cts;

        public Form1()
        {
            InitializeComponent();
            cmdDiscover.Click += CmdDiscover_Click;
        }

        private async void CmdDiscover_Click(object? sender, EventArgs e)
        {
            // If a scan is already running, treat click as Cancel
            if (_cts is not null)
            {
                _cts.Cancel();
                return;
            }

            // Clear previous errors
            errorProvider1.SetError(textBox1, string.Empty);
            errorProvider1.SetError(textBox2, string.Empty);

            var fromText = textBox1.Text?.Trim() ?? string.Empty;
            var toText = textBox2.Text?.Trim() ?? string.Empty;

            if (!System.Net.IPAddress.TryParse(fromText, out var startIp) || startIp.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            {
                errorProvider1.SetError(textBox1, "Enter a valid IPv4 address");
                return;
            }

            if (!System.Net.IPAddress.TryParse(toText, out var endIp) || endIp.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            {
                errorProvider1.SetError(textBox2, "Enter a valid IPv4 address");
                return;
            }

            // Prepare UI
            cmdDiscover.Text = "Cancel";
            dataGridView1.Rows.Clear();
            progressBar1.Value = 0;
            lblProgress.Text = "Progress: 0/0";

            _cts = new CancellationTokenSource();

            try
            {
                // Calculate total count to set progress maximum (reuse logic from scanner validation)
                uint start = 0, end = 0;
                try
                {
                    start = ConvertIpToUint(startIp);
                    end = ConvertIpToUint(endIp);
                    if (start > end)
                        throw new ArgumentException("Start IP must be less than or equal to End IP.");

                    var total = checked((int)(end - start + 1));
                    if (total <= 0)
                        throw new ArgumentException("IP range is invalid.");

                    progressBar1.Maximum = Math.Min(total, int.MaxValue);
                    lblProgress.Text = $"Progress: 0/{total}";
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show(this, ex.Message, "Invalid range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Disable inputs while scanning
                textBox1.Enabled = false;
                textBox2.Enabled = false;

                var resultProgress = new Progress<ScanResult>(scanResult =>
                {
                    // Called on UI thread
                    dataGridView1.Rows.Add(scanResult.Host, scanResult.IsMaster ? "Yes" : "No");
                });

                var processedProgress = new Progress<int>(processed =>
                {
                    // update progress bar and label
                    if (processed <= progressBar1.Maximum)
                        progressBar1.Value = processed;

                    // Try to display total from existing label text
                    var totalText = lblProgress.Text.Split('/').LastOrDefault() ?? "?";
                    lblProgress.Text = $"Progress: {processed}/{totalText}";
                });

                // Run scan
                var results = await NetworkScanner.ScanRangeAsync(startIp, endIp, resultProgress, processedProgress, _cts.Token);

                // Final UI adjustments
                dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (OperationCanceledException)
            {
                // cancelled by user - ignore
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Invalid range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Error during scan: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cts?.Dispose();
                _cts = null;
                cmdDiscover.Text = "Discover";
                textBox1.Enabled = true;
                textBox2.Enabled = true;
            }
        }

        private static uint ConvertIpToUint(System.Net.IPAddress ip)
        {
            var bytes = ip.GetAddressBytes();
            return ((uint)bytes[0] << 24) | ((uint)bytes[1] << 16) | ((uint)bytes[2] << 8) | bytes[3];
        }


    }
}
