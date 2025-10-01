using Dapper;
using HandlebarsDotNet;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;


public class Enlace
{
 

    public void Generarhtmlenlace()
    {
 
        var templateContent = File.ReadAllText("Templates\\Enlace.html");
        var template = Handlebars.Compile(templateContent);
        var htmlcontent = template(new {  });

        var outputPath = Path.Combine("Websites", "Enlace.html");

        File.WriteAllText(outputPath, htmlcontent);


    }
}


