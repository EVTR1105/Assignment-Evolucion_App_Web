using Dapper;
using HandlebarsDotNet;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;


public class Youtubers
{
    public int YoutubersId { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public string Logo { get; set; }
    public string enlace { get; set; }
    

    public void GenerarhtmlYoutubers()
    {
        var connectionstring = "Server=DESKTOP-MR0R9EF\\SQLDEVELOPER;Database=TDI_2;Trusted_Connection=True;TrustServerCertificate=True;";
        var connection = new SqlConnection(connectionstring);
        var youtubers = connection.Query<Youtubers>("select * from Youtubers");
        var templateContent = File.ReadAllText("Templates\\Youtubers.html");
        var template = Handlebars.Compile(templateContent);
        var htmlcontent = template(new { Youtubers = youtubers });

        var outputPath = Path.Combine("Websites", "Youtubers.html");
        File.WriteAllText("Websites\\Youtubers.json", htmlcontent);
        File.WriteAllText(outputPath, htmlcontent);

    }
}


