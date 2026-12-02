using System.Data;
using System.Drawing;
using System.Net.Mime;
using System.Reflection.Emit;
using System.Text;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", (HttpContext context) =>
{

    var username = context.Request.Form["username"];
    var password = context.Request.Form["password"];

    if (username == "frank" && password == "password")
    {
var html = @$"
<! doctype html>
<html>
<head><title>miniHTML</title></head>
<body>
<h1>Simple Framework</h1>
<br/>
Welcome to our simple framework(
</body>
</html>";
        WriteHtml(context, html);
    }
    else
    {



    }

        
    

    


    //WriteHtml(context, html);
});

app.Run();

void WriteHtml(HttpContext context, string html)
{
    context.Response.ContentType= MediaTypeNames.Text.Html;
    context.Response.ContentLength= Encoding.UTF8.GetByteCount(html);
    context.Response.WriteAsync(html);
}
