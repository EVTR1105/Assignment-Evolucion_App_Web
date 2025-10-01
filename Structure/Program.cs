using System.Diagnostics;

var sobremi = new SobreMI();
sobremi.GenerarhtmlSobreMI();

var Youtubers = new Youtubers();
Youtubers.GenerarhtmlYoutubers();

var pasatiempo = new pasatiempos();
pasatiempo.Generarhtmlpasatiempo();

var enlace = new Enlace();
enlace.Generarhtmlenlace();

var contacto = new Contacto();
contacto.Generarhtmlcontacto();

var anime = new Anime();
anime.generarhtmlanime();

var outputPath = Path.Combine("Websites", "SobreMI.html");


var fullPath = Path.GetFullPath(outputPath);


Process.Start(new ProcessStartInfo()
{
    FileName = fullPath,
    UseShellExecute = true
});