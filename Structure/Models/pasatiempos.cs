using Dapper;
using HandlebarsDotNet;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;


public class pasatiempos
{
    public int PasatiempoId { get; set; }
    public string Descripcion { get; set; }
    public string pasatiempoIMG { get; set; }
   
    public void Generarhtmlpasatiempo()
    {
        var connectionstring = "Server=DESKTOP-MR0R9EF\\SQLDEVELOPER;Database=TDI_2;Trusted_Connection=True;TrustServerCertificate=True;";
        var connection = new SqlConnection(connectionstring);
        var pasatiempo = connection.Query<pasatiempos>("select * from Pasatiempos ");
        var templateContent = File.ReadAllText("Templates\\Pasatiempos.html");
        var template = Handlebars.Compile(templateContent);
        var htmlcontent = template(new { pasatiempos = pasatiempo });

        var outputPath = Path.Combine("Websites", "Pasatiempos.html");
        File.WriteAllText("Websites\\Pasatiempos.json", htmlcontent);
        File.WriteAllText(outputPath, htmlcontent);



    }
}


