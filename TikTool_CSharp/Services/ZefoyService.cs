using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace TikTool_CSharp.Services
{
    public class ZefoyService : IDisposable
    {
        private IWebDriver? _driver;
        private WebDriverWait? _wait;
        private readonly string _baseUrl = "https://zefoy.com";
        private readonly IProgress<string> _progress;

        public ZefoyService(IProgress<string> progress)
        {
            _progress = progress;
        }

        private void Log(string message) => _progress.Report($"[{DateTime.Now:HH:mm:ss}] {message}");

        public void InitDriver()
        {
            try 
            {
                Log("Đang cấu hình Chrome Options...");
                var options = new ChromeOptions();
                options.AddArgument("--disable-blink-features=AutomationControlled");
                options.AddExcludedArgument("enable-automation");
                options.AddArgument("user-agent=Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
                
                // Vô hiệu hóa yêu cầu Notifications để tránh Alert chặn bot
                options.AddUserProfilePreference("profile.default_content_setting_values.notifications", 2);

                Log("Đang khởi tạo ChromeDriver Service...");
                var service = ChromeDriverService.CreateDefaultService();
                service.HideCommandPromptWindow = true; // Ẩn cái cửa sổ đen của CMD driver đi cho đẹp

                Log("Đang mở trình duyệt Chrome (Vui lòng đợi)...");
                _driver = new ChromeDriver(service, options);
                _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
                
                Log("Trình duyệt đã khởi động thành công.");
            }
            catch (Exception ex)
            {
                Log($"LỖI KHỞI TẠO: {ex.Message}");
                if (ex.InnerException != null) Log($"CHI TIẾT: {ex.InnerException.Message}");
                throw; // Ném lỗi ra ngoài để Form1 bắt được
            }
        }

        public async Task NavigateToHomeAsync()
        {
            if (_driver == null) InitDriver();
            Log("Đang truy cập Zefoy.com...");
            try
            {
                _driver!.Navigate().GoToUrl(_baseUrl);
            }
            catch (Exception ex)
            {
                Log($"Lỗi khi điều hướng: {ex.Message}. Thử lại...");
                _driver!.Navigate().Refresh();
            }
            await Task.Delay(3000); 
        }

        public async Task ReloadPageAsync()
        {
            Log("Đang làm mới trang (Reload)...");
            try
            {
                _driver?.Navigate().Refresh();
                await Task.Delay(3000);
            }
            catch (Exception ex)
            {
                Log($"Lỗi khi Reload: {ex.Message}");
            }
        }

        public Image? GetCaptchaImage()
        {
            try
            {
                // Xử lý Alert nếu có (như yêu cầu bật thông báo)
                try
                {
                    var alert = _driver?.SwitchTo().Alert();
                    Log($"Phát hiện thông báo: {alert?.Text}. Đang tự động tắt...");
                    alert?.Accept();
                }
                catch (NoAlertPresentException) { }

                Log("Đang tìm ảnh Captcha...");
                var captchaElement = _wait?.Until(ExpectedConditions.ElementIsVisible(By.TagName("img")));
                if (captchaElement == null) return null;

                // Chụp ảnh riêng element captcha
                var screenshot = ((ITakesScreenshot)captchaElement).GetScreenshot();
                using var ms = new MemoryStream(screenshot.AsByteArray);
                return Image.FromStream(ms);
            }
            catch (Exception ex)
            {
                Log($"Lỗi lấy ảnh Captcha: {ex.Message}");
                return null;
            }
        }

        private void ClearOverlays()
        {
            try
            {
                var js = (IJavaScriptExecutor)_driver!;
                js.ExecuteScript(@"
                    function cleanup() {
                        // Xóa các thành phần quảng cáo và overlay đặc thù
                        var selectors = [
                            '.modal-backdrop', '.modal', 'iframe', 'ins', 
                            '[id*=""google_ads""]', '[class*=""overlay""]',
                            '#dismiss-button'
                        ];
                        selectors.forEach(s => {
                            document.querySelectorAll(s).forEach(el => el.remove());
                        });
                        
                        // Xóa các div có z-index cao che màn hình
                        document.querySelectorAll('div').forEach(el => {
                            if (parseInt(window.getComputedStyle(el).zIndex) > 100) el.remove();
                        });

                        document.body.style.overflow = 'auto';
                        document.documentElement.style.overflow = 'auto';
                    }
                    cleanup();
                ");
            }
            catch { }
        }

        public async Task SubmitCaptchaAsync(string captchaText)
        {
            try
            {
                Log("Đang thực hiện quy trình gửi cưỡng bức (Brute-force Submit)...");
                ClearOverlays();
                await Task.Delay(300);

                var input = _wait?.Until(ExpectedConditions.ElementExists(By.Id("captchatoken")));
                if (input != null)
                {
                    var js = (IJavaScriptExecutor)_driver!;
                    
                    // Thực hiện gửi bằng JS với MouseEvent và Form Submit
                    js.ExecuteScript(@"
                        var input = arguments[0];
                        var text = arguments[1].toLowerCase(); // Chuyển về chữ thường theo chuẩn Zefoy
                        
                        input.value = text;
                        input.dispatchEvent(new Event('input', { bubbles: true }));
                        input.dispatchEvent(new Event('change', { bubbles: true }));

                        var btn = document.querySelector('.submit-captcha');
                        if (btn) {
                            btn.scrollIntoView(true);
                            // Giả lập cú click chuột thực sự
                            var clickEvt = new MouseEvent('click', {
                                bubbles: true, cancelable: true, view: window
                            });
                            btn.dispatchEvent(clickEvt);
                            
                            // Backup: Nếu click không ăn thì sau 500ms submit form
                            setTimeout(() => {
                                if (document.getElementById('captchatoken')) {
                                    console.log('Click failed, trying form submit...');
                                    input.form.submit();
                                }
                            }, 500);
                        } else {
                            input.form.submit();
                        }
                    ", input, captchaText);

                    Log($"Đã ép gửi Captcha: {captchaText}. Đang kiểm tra phản hồi...");
                }
                else
                {
                    Log("Không tìm thấy ô nhập 'captchatoken'.");
                }
            }
            catch (Exception ex)
            {
                Log($"Lỗi gửi Captcha: {ex.Message}");
            }
        }

        public async Task<bool> SelectServiceAsync(string serviceName)
        {
            try
            {
                Log($"Đang tìm dịch vụ: {serviceName}...");
                ClearOverlays();

                // Bản đồ ánh xạ tên dịch vụ sang Class của nút bấm trên Zefoy
                var serviceMap = new System.Collections.Generic.Dictionary<string, string>
                {
                    { "Followers", "t-followers-button" },
                    { "Hearts", "t-hearts-button" },
                    { "Comments Hearts", "t-chearts-button" },
                    { "Views", "t-views-button" },
                    { "Shares", "t-shares-button" },
                    { "Favorites", "t-favorites-button" },
                    { "Live Stream", "t-livestream-button" },
                    { "Repost", "t-repost-button" }
                };

                if (!serviceMap.TryGetValue(serviceName, out string? className))
                {
                    Log($"Lỗi: Không tìm thấy định nghĩa cho dịch vụ {serviceName}");
                    return false;
                }

                // Tìm nút theo class chính xác
                var buttons = _driver?.FindElements(By.ClassName(className));
                if (buttons == null || buttons.Count == 0)
                {
                    Log($"Lỗi: Không tìm thấy nút có class {className} trên trang web.");
                    return false;
                }

                var btn = buttons[0];
                
                // Kiểm tra xem nút có bị disabled không
                if (btn.GetAttribute("disabled") != null)
                {
                    Log($">>> DỊCH VỤ {serviceName.ToUpper()} HIỆN ĐANG BẢO TRÌ (OFFLINE).");
                    Log("Hãy chọn dịch vụ khác hoặc quay lại sau.");
                    return false;
                }

                Log($"Đã tìm thấy dịch vụ {serviceName}. Đang chọn...");
                ((IJavaScriptExecutor)_driver!).ExecuteScript("arguments[0].scrollIntoView(true);", btn);
                await Task.Delay(500);
                btn.Click();
                return true;
            }
            catch (Exception ex)
            {
                Log($"Lỗi chọn dịch vụ: {ex.Message}");
                return false;
            }
        }

        public async Task<int> RunAutomationStepAsync(string targetUrl)
        {
            try
            {
                ClearOverlays();
                
                // 1. Tìm tất cả các ô nhập URL và chọn cái ĐANG HIỂN THỊ
                Log("Đang tìm ô nhập URL đang hiển thị...");
                var inputs = _driver?.FindElements(By.XPath("//input[@placeholder='Enter Video URL']"));
                IWebElement? visibleInput = null;

                if (inputs != null)
                {
                    foreach (var input in inputs)
                    {
                        if (input.Displayed && input.Enabled)
                        {
                            visibleInput = input;
                            break;
                        }
                    }
                }

                if (visibleInput == null)
                {
                    Log("Không tìm thấy ô nhập URL nào đang hiển thị. Đang thử đợi thêm...");
                    // Thử đợi thêm một chút bằng WebDriverWait nếu chưa thấy
                    visibleInput = _wait?.Until(driver => {
                        var elements = driver.FindElements(By.XPath("//input[@placeholder='Enter Video URL']"));
                        foreach (var el in elements) if (el.Displayed) return el;
                        return null;
                    });
                }

                if (visibleInput == null)
                {
                    Log("Lỗi: Không tìm thấy ô nhập URL video phù hợp.");
                    return 10;
                }

                Log($"Đang dán Link bằng JS và kích hoạt sự kiện: {targetUrl}");
                var js = (IJavaScriptExecutor)_driver!;
                
                // Kích hoạt đủ bộ sự kiện để Zefoy tưởng người dùng đang gõ thật
                js.ExecuteScript(@"
                    var input = arguments[0];
                    input.value = arguments[1];
                    input.focus();
                    ['input', 'change', 'keyup', 'keydown', 'keypress', 'blur'].forEach(evtName => {
                        input.dispatchEvent(new Event(evtName, { bubbles: true }));
                    });
                ", visibleInput, targetUrl);

                await Task.Delay(800);

                // 2. Tìm nút Search tương ứng với ô nhập đó
                Log("Đang tìm nút Search...");
                try 
                {
                    var parent = visibleInput.FindElement(By.XPath("./ancestor::div[contains(@class, 'input-group')]"));
                    var searchBtn = parent.FindElement(By.TagName("button"));
                    
                    Log("Đang mở khóa và nhấn nút Search...");
                    js.ExecuteScript(@"
                        var btn = arguments[0];
                        // Phá khóa nếu nút bị disabled
                        btn.classList.remove('disableButton');
                        btn.classList.remove('disabled');
                        btn.removeAttribute('disabled');
                        
                        btn.scrollIntoView({block: 'center'});
                        var clickEvt = new MouseEvent('click', { bubbles: true, cancelable: true, view: window });
                        btn.dispatchEvent(clickEvt);
                        
                        // Nếu sau 1 giây vẫn chưa thấy biến mất (chưa chạy), thì submit form
                        setTimeout(() => {
                            if (document.contains(btn)) {
                                console.log('Click failed, forcing form submit...');
                                btn.form.submit();
                            }
                        }, 1000);
                    ", searchBtn);
                } 
                catch (Exception btnEx) 
                { 
                    Log($"Lỗi thao tác nút Search ({btnEx.Message}). Thử Submit Form trực tiếp...");
                    js.ExecuteScript("arguments[0].form.submit();", visibleInput);
                }

                await Task.Delay(5000); 
                ClearOverlays();

                string pageSource = _driver?.PageSource ?? "";

                // 2. Kiểm tra Cooldown
                if (pageSource.Contains("Next Heart available in") || pageSource.Contains("Please wait"))
                {
                    var match = System.Text.RegularExpressions.Regex.Match(pageSource, @"(\d+)\s+分\s+(\d+)\s+秒");
                    if (!match.Success) match = System.Text.RegularExpressions.Regex.Match(pageSource, @"(\d+)\s+seconds");
                    
                    int seconds = match.Success ? (match.Groups.Count > 2 ? int.Parse(match.Groups[1].Value) * 60 + int.Parse(match.Groups[2].Value) : int.Parse(match.Groups[1].Value)) : 300;
                    Log($"Hệ thống báo: Cần chờ {seconds} giây nữa.");
                    return seconds;
                }

                // 3. Xử lý riêng cho Comment Hearts
                if (pageSource.Contains("Comments") || pageSource.Contains("Select Comment"))
                {
                    Log("Đã tìm thấy danh sách bình luận. Đang tìm nút thả tim đang hiển thị...");
                    var allHeartBtns = _driver?.FindElements(By.CssSelector(".btn-primary.rounded-0"));
                    IWebElement? visibleHeartBtn = null;
                    
                    foreach(var btn in allHeartBtns ?? new System.Collections.ObjectModel.ReadOnlyCollection<IWebElement>(new System.Collections.Generic.List<IWebElement>())) {
                        if (btn.Displayed && btn.Enabled) {
                            visibleHeartBtn = btn;
                            break;
                        }
                    }

                    if (visibleHeartBtn != null)
                    {
                        Log("Đang thả tim bình luận bằng JS...");
                        js.ExecuteScript(@"
                            arguments[0].scrollIntoView({block: 'center'});
                            var clickEvt = new MouseEvent('click', { bubbles: true, cancelable: true, view: window });
                            arguments[0].dispatchEvent(clickEvt);
                        ", visibleHeartBtn);
                        
                        Log(">>> THÀNH CÔNG! Đã thả tim bình luận.");
                        return 300;
                    }
                }

                // 4. Xử lý cho các dịch vụ khác (Views, Shares...)
                var allSendBtns = _driver?.FindElements(By.CssSelector("button.btn-primary"));
                foreach (var btn in allSendBtns ?? new System.Collections.ObjectModel.ReadOnlyCollection<IWebElement>(new System.Collections.Generic.List<IWebElement>()))
                {
                    if (btn.Displayed && (System.Text.RegularExpressions.Regex.IsMatch(btn.Text, @"^\d+$") || btn.Text.Contains("Send")))
                    {
                        Log($"Đã tìm thấy nút Gửi ({btn.Text}). Đang thực hiện...");
                        js.ExecuteScript(@"
                            arguments[0].scrollIntoView({block: 'center'});
                            var clickEvt = new MouseEvent('click', { bubbles: true, cancelable: true, view: window });
                            arguments[0].dispatchEvent(clickEvt);
                        ", btn);
                        
                        Log(">>> THÀNH CÔNG! Đã thực hiện tương tác.");
                        return 300;
                    }
                }

                Log("Không tìm thấy nút hành động nào. Đang thử lại sau 10 giây...");
                return 10;
            }
            catch (Exception ex)
            {
                Log($"Lỗi quy trình tự động: {ex.Message}");
                return 60;
            }
        }

        public async Task<bool> IsCaptchaSolvedAsync()
        {
            try
            {
                Log("Đang kiểm tra kết quả giải Captcha...");
                await Task.Delay(3000); 

                string pageSource = _driver?.PageSource?.ToLower() ?? "";
                if (pageSource.Contains("success") || string.IsNullOrWhiteSpace(pageSource))
                {
                    Log("Phát hiện trạng thái 'Success'. Đang quay lại trang chủ...");
                    _driver!.Navigate().GoToUrl(_baseUrl);
                    await Task.Delay(3000);
                }

                ClearOverlays();

                var inputs = _driver?.FindElements(By.Id("captchatoken"));
                if (inputs == null || inputs.Count == 0) 
                {
                    var serviceButtons = _driver?.FindElements(By.CssSelector("button.btn-primary"));
                    if (serviceButtons != null && serviceButtons.Count > 0)
                    {
                        Log("Xác nhận: Đã vào được trang chính thành công!");
                        ClearOverlays();
                        return true;
                    }
                }
                
                return false;
            }
            catch (Exception ex)
            {
                Log($"Lỗi kiểm tra kết quả: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            Log("Đang đóng trình duyệt...");
            _driver?.Quit();
            _driver?.Dispose();
        }
    }
}
