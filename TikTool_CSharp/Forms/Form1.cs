using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using TikTool_CSharp.Services;
using TikTool_CSharp.Models;
using TikTool_CSharp.Helpers;

namespace TikTool_CSharp.Forms
{
    public partial class Form1 : Form
    {
        private ZefoyService? _zefoyService;
        private readonly Progress<string> _progress;
        private CancellationTokenSource? _cts;
        private AppConfig _config = new AppConfig();

        public Form1()
        {
            InitializeComponent();
            _progress = new Progress<string>(UpdateLog);

            // Đăng ký sự kiện
            this.Load += (s, e) => {
                UpdateLog(">>> HỆ THỐNG ĐÃ SẴN SÀNG. Nhấn 'Bắt đầu' để chạy.");

                // Tải cấu hình cũ
                _config = ConfigHelper.LoadConfig();
                txtUrl.Text = _config.LastUrl;
                if (!string.IsNullOrEmpty(_config.LastService))
                {
                    cmbService.SelectedItem = _config.LastService;
                }

                if (cmbService.SelectedIndex == -1 && cmbService.Items.Count > 0) 
                    cmbService.SelectedIndex = 0;
            };

            btnStart.Click += async (s, e) => {
                UpdateLog("Đang kích hoạt nút Bắt đầu...");

                // Lưu lại cấu hình mới ngay khi bấm bắt đầu
                _config.LastUrl = txtUrl.Text;
                _config.LastService = cmbService.SelectedItem?.ToString() ?? "Views";
                ConfigHelper.SaveConfig(_config);

                await StartAutomationAsync();
            };

            // Kích hoạt nút Dừng
            btnStop.Click += (s, e) => StopAutomation();

            btnSubmitCaptcha.Click += async (s, e) => await SubmitCaptchaAsync();
            this.FormClosing += (s, e) => {
                // Lưu cấu hình trước khi thoát
                _config.LastUrl = txtUrl.Text;
                _config.LastService = cmbService.SelectedItem?.ToString() ?? "Views";
                ConfigHelper.SaveConfig(_config);

                _cts?.Cancel();
                _zefoyService?.Dispose();
            };
        }


        private void StopAutomation()
        {
            UpdateLog(">>> ĐANG DỪNG HỆ THỐNG... Vui lòng đợi hết lượt.");
            _cts?.Cancel();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }

        private void UpdateLog(string message)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => UpdateLog(message)));
                return;
            }
            txtLog.AppendText(message + Environment.NewLine);
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
        }

        private async Task StartAutomationAsync()
        {
            btnStart.Enabled = false;
            btnStop.Enabled = true;

            _cts = new CancellationTokenSource();

            try
            {
                if (_zefoyService == null)
                {
                    _zefoyService = new ZefoyService(_progress);
                    await _zefoyService.NavigateToHomeAsync();
                }

                var captchaImg = _zefoyService.GetCaptchaImage();
                if (captchaImg != null)
                {
                    picCaptcha.Image = captchaImg;
                    UpdateLog("Vui lòng nhập Captcha và nhấn 'Xác nhận'.");
                }
                else
                {
                    UpdateLog("Không tìm thấy Captcha hoặc trang web đã vào thẳng.");
                    // Nếu không thấy captcha, thử kiểm tra xem đã vào được chưa
                    if (await _zefoyService.IsCaptchaSolvedAsync())
                    {
                        await ProceedToAutomationLoop();
                    }
                }
            }
            catch (Exception ex)
            {
                UpdateLog($"Lỗi: {ex.Message}");
                btnStart.Enabled = true;
            }
        }

        private async Task SubmitCaptchaAsync()
        {
            if (_zefoyService == null || string.IsNullOrEmpty(txtCaptcha.Text)) return;

            btnSubmitCaptcha.Enabled = false;
            await _zefoyService.SubmitCaptchaAsync(txtCaptcha.Text);

            await Task.Delay(3000);

            if (await _zefoyService.IsCaptchaSolvedAsync())
            {
                UpdateLog(">>> THÀNH CÔNG! Anh đã vào được trang chính.");
                txtCaptcha.Clear();
                picCaptcha.Image = null;
                await ProceedToAutomationLoop();
            }
            else
            {
                UpdateLog(">>> Thất bại: Captcha sai hoặc trang web chưa chuyển. Hãy thử lại!");
                var newCaptchaImg = _zefoyService.GetCaptchaImage();
                if (newCaptchaImg != null) picCaptcha.Image = newCaptchaImg;
                btnSubmitCaptcha.Enabled = true;
            }
        }

        private async Task ProceedToAutomationLoop()
        {
            string selectedService = "Views";
            cmbService.Invoke(new Action(() => selectedService = cmbService.SelectedItem?.ToString() ?? "Views"));
            await RunMainAutomationLoopAsync(selectedService, _cts?.Token ?? CancellationToken.None);
        }

        private async Task RunMainAutomationLoopAsync(string serviceName, CancellationToken ct)
        {
            if (_zefoyService == null) return;

            UpdateLog($">>> KHỞI ĐỘNG VÒNG LẶP TỰ ĐỘNG CHO: {serviceName}...");

            bool serviceSelected = await _zefoyService.SelectServiceAsync(serviceName);
            if (!serviceSelected)
            {
                UpdateLog($"Lỗi: Không thể chọn dịch vụ {serviceName}.");
                btnStart.Invoke(new Action(() => btnStart.Enabled = true));
                return;
            }

            while (!ct.IsCancellationRequested)
            {
                try
                {
                    string url = "";
                    txtUrl.Invoke(new Action(() => url = txtUrl.Text));

                    if (string.IsNullOrEmpty(url))
                    {
                        UpdateLog("Cảnh báo: URL video trống. Đang chờ 10 giây...");
                        await Task.Delay(10000, ct);
                        continue;
                    }

                    int waitSeconds = await _zefoyService.RunAutomationStepAsync(url);

                    if (waitSeconds > 0)
                    {
                        UpdateLog($"Đang nghỉ ngơi trong {waitSeconds} giây...");
                        for (int i = waitSeconds; i > 0; i -= 5)
                        {
                            if (ct.IsCancellationRequested) break;
                            if (i % 30 == 0 || i <= 10) UpdateLog($"Còn {i} giây...");
                            await Task.Delay(Math.Min(5, i) * 1000, ct);
                        }
                    }
                    else
                    {
                        await Task.Delay(5000, ct);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    UpdateLog($"Lỗi vòng lặp: {ex.Message}. Đang tự động Reload sau 20s...");
                    await Task.Delay(20000, ct);
                    await _zefoyService.ReloadPageAsync();
                    await _zefoyService.SelectServiceAsync(serviceName);
                }
            }
            UpdateLog(">>> ĐÃ DỪNG VÒNG LẶP TỰ ĐỘNG.");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
