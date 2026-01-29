using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace kt3aspmvc.Controllers
{
    public class TestController : Controller
    {
        public async Task Text()
        {
            Response.ContentType = "text/plain";
            await Response.WriteAsync("hello world!");
        }

        public async Task Html()
        {
            Response.ContentType = "text/html";
            await Response.WriteAsync("<p>HTML HTML HTML</p>");
        }

        public async Task Json()
        {
            Response.ContentType = "application/json";
            var data = new { name = "mishechkalitvin", age = 26 };
            await Response.WriteAsJsonAsync(data);
        }

        public async Task File()
        {
            Response.ContentType = "text/plain";
            string filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "test.txt");
            await Response.SendFileAsync(filepath);
        }

        public async Task Status()
        {
            Response.StatusCode = 404;
            Response.ContentType = "text/plain";
            await Response.WriteAsync("404 (not fpound)");
        }

        public async Task Cookie()
        {
            Response.Cookies.Append("user", "answer");
            Response.ContentType = "text/plain";
            await Response.WriteAsync("cookie 'user' and 'answer'");
        }
    }
}