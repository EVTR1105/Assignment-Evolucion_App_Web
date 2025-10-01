using Dapper;
using HandlebarsDotNet;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;




public class Anime
{
    public int AnimeId { get; set; }
    public string caratula { get; set; }
    public string Descripcion { get; set; }
    public string Inframes { get; set; }

    public void generarhtmlanime()
    {
        var connectionstring = ("Server=DESKTOP-MR0R9EF\\SQLDEVELOPER;Database=TDI_2;Trusted_Connection=True;TrustServerCertificate=True;");
        var connection = new SqlConnection(connectionstring);
        var animes = connection.Query<Anime>("select * from Anime");
        var templateContent = File.ReadAllText("Templates\\Anime.html");
        var template = Handlebars.Compile(templateContent);
        var htmlcontent = template(new
        {
            animes = animes,
        });

        File.WriteAllText("Websites\\Anime.html", htmlcontent);
        File.WriteAllText("Websites\\Anime.json", htmlcontent);





    }
}