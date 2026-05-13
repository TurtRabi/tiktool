using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using TikTool_CSharp.Services;

namespace TikTool_CSharp.Forms
{
    public partial class Form1 : Form
    {
        private ZefoyService? _zefoyService;
        private readonly Progress<string> _progress;

        public Form1()
        {
            InitializeComponent();
            _progress = new Progress<string>(UpdateLog);
            
            // Đăng ký sự kiện
            this.Load += (s, e) => {
                UpdateLog(">>> HỆ THỐNG ĐÃ SẴN SÀNG. Nhấn 'Bắt đầu' để chạy.");
                if (cmbService.Items.Count > 0) cmbService.SelectedIndex = 0;
            };
            btnStart.Click += async (s, e) => {
                UpdateLog("Đang kích hoạt nút Bắt đầu...");
                await StartAutomationAsync();
            };
            btnSubmitCaptcha.Click += async (s, e) => await SubmitCaptchaAsync();
            this.FormClosing += (s, e) => _zefoyService?.Dispose();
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
            try
            {
                _zefoyService = new ZefoyService(_progress);
                await _zefoyService.NavigateToHomeAsync();
                
                var captchaImg = _zefoyService.GetCaptchaImage();
                if (captchaImg != null)
                {
                    picCaptcha.Image = captchaImg;
                    UpdateLog("Vui lòng nhập Captcha và nhấn 'Xác nhận'.");
                }
                else
                {
                    UpdateLog("Không tìm thấy Captcha hoặc Cloudflare chặn.");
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
                
                string selectedService = "Views";
                cmbService.Invoke(new Action(() => selectedService = cmbService.SelectedItem?.ToString() ?? "Views"));

                // BẮT ĐẦU GIAI ĐOẠN 4: VÒNG LẶP TỰ ĐỘNG
                await RunMainAutomationLoopAsync(selectedService);
            }
            else
            {
                UpdateLog(">>> Thất bại: Captcha sai hoặc trang web chưa chuyển. Hãy thử lại!");
                var newCaptchaImg = _zefoyService.GetCaptchaImage();
                if (newCaptchaImg != null) picCaptcha.Image = newCaptchaImg;
                btnSubmitCaptcha.Enabled = true;
            }
        }

        private async Task RunMainAutomationLoopAsync(string serviceName)
        {
            if (_zefoyService == null) return;

            UpdateLog($">>> KHỞI ĐỘNG VÒNG LẶP TỰ ĐỘNG CHO: {serviceName}...");
            
            // 1. Chọn dịch vụ người dùng yêu cầu
            bool serviceSelected = await _zefoyService.SelectServiceAsync(serviceName);
            if (!serviceSelected)
            {
                UpdateLog($"Lỗi: Không thể chọn dịch vụ {serviceName}. Vòng lặp dừng lại.");
                btnStart.Enabled = true;
                return;
            }

            // 2. Vòng lặp vĩnh cửu
            while (true)
            {
                try
                {
                    string url = "";
                    txtUrl.Invoke(new Action(() => url = txtUrl.Text));

                    if (string.IsNullOrEmpty(url))
                    {
                        UpdateLog("Cảnh báo: URL video trống. Đang chờ 10 giây để anh nhập...");
                        await Task.Delay(10000);
                        continue;
                    }

                    int waitSeconds = await _zefoyService.RunAutomationStepAsync(url);
                    
                    if (waitSeconds > 0)
                    {
                        UpdateLog($"Đang nghỉ ngơi trong {waitSeconds} giây...");
                        // Chia nhỏ thời gian chờ để cập nhật log cho đỡ chán
                        for (int i = waitSeconds; i > 0; i -= 10)
                        {
                            if (i < 10) await Task.Delay(i * 1000);
                            else {
                                UpdateLog($"Còn {i} giây...");
                                await Task.Delay(10000);
                            }
                        }
                        UpdateLog("Hết thời gian chờ. Đang dậy làm việc tiếp...");
                    }
                    else
                    {
                        await Task.Delay(5000);
                    }
                }
                catch (Exception ex)
                {
                    UpdateLog($"Lỗi trong vòng lặp: {ex.Message}. Đang thử lại sau 30 giây...");
                    await Task.Delay(30000);
                }
            }
        }
    }
}
