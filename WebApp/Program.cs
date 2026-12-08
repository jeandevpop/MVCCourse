using System.Data;
using System.Drawing;
using System.Net.Mime;
using System.Reflection.Emit;
using System.Text;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;

var builder = WebApplication.CreateBuilder(args);
//dependency injection
builder.Services.AddControllersWithViews();
//builder.Services.AddControllers();
var app = builder.Build();

//adding routing and the controller router
app.UseRouting();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


//app.MapGet("/", (HttpContext context) =>
//{


//    //WriteHtml(context, html);
//});

app.Run();


