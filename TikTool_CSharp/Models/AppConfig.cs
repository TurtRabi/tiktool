using System;

namespace TikTool_CSharp.Models
{
    public class AppConfig
    {
        public string LastUrl { get; set; } = string.Empty;
        public string LastService { get; set; } = "Views";
        public DateTime LastUsed { get; set; } = DateTime.Now;
    }
}
