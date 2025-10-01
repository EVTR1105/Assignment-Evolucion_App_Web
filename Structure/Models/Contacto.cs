using Dapper;
using HandlebarsDotNet;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;


public class Contacto
{


    public void Generarhtmlcontacto()
    {

        var templateContent = File.ReadAllText("Templates\\Contacto.html");
        var template = Handlebars.Compile(templateContent);
        var htmlcontent = template(new { });

        var outputPath = Path.Combine("Websites", "Contacto.html");

        File.WriteAllText(outputPath, htmlcontent);



    }
}


