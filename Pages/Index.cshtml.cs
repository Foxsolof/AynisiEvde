using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AynısıEvde.Pages
{
    public class IndexModel : BaseButtonedPageModel
    {
        public string username { get; set; } = "";
        public List<string> videotitles { get; set; } = new();
        public List<string> videolinks { get; set; } = new();

        public void OnGet()
        {
            videotitles = new List<string>
            {
                "günün çorbası",
                "günün ana yemeği",
                "günün aperatifi",
                "günün tatlısı"
            };

            videolinks = new List<string>
            {
                "https://www.youtube.com/embed/_TQEHoEgXvg",
                "https://www.youtube.com/embed/4QpSC_noYzk",
                "https://www.youtube.com/embed/OJpOEkOS-Mk",
                "https://www.youtube.com/embed/ybBAq2BnBX0"
            };

            if (User.Identity?.IsAuthenticated == true)
            {
                username = User.Identity.Name ?? "misafir";
            }
            else
            {
                username = "misafir";
            }
        }
    }
}