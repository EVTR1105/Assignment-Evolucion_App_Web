using Dapper;
using HandlebarsDotNet;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;


public class SobreMI
{
    public int PersonaId { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public DateTime fecha_nacimiento { get; set; }
    public string Abuelo_paterno { get; set; }
    public string Abuelo_paternoIMG { get; set; }
    public string Abuela_paterna { get; set; }
    public string Abuela_paternaIMG { get; set; }
    public string Abuelo_materno { get; set; }
    public string Abuelo_maternoIMG { get; set; }
    public string Abuela_materna { get; set; }
    public string Abuela_maternaIMG { get; set; }
    public string Mama { get; set; }
    public string MamaIMG { get; set; }
    public string Papa { get; set; }
    public string PapaIMG { get; set; }

    public void GenerarhtmlSobreMI() 
    {
        var connectionstring = "Server=DESKTOP-MR0R9EF\\SQLDEVELOPER;Database=TDI_2;Trusted_Connection=True;TrustServerCertificate=True;";
        var connection = new SqlConnection(connectionstring);
        var Sobremi = connection.Query<SobreMI>("select * from [Sobre Mi]");
        var templateContent = File.ReadAllText("Templates\\SobreMI.html");
        var template = Handlebars.Compile(templateContent);
        var htmlcontent = template(new { SobreMI = Sobremi });

        var outputPath = Path.Combine("Websites", "SobreMI.html");
        File.WriteAllText("Websites\\SobreMI.json", htmlcontent);
        File.WriteAllText(outputPath, htmlcontent);

       
    }
}


