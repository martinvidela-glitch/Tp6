// See https://aka.ms/new-console-template for more information
Console.WriteLine("Ingrese su Fecha de nacimiento en el formato dd/MM/yyyy");
DateTime Nacimiento = DateTime.Parse(Console.ReadLine());
if (DateTime.Now.Month < Nacimiento.Month ||
   (DateTime.Now.Month == Nacimiento.Month && DateTime.Now.Day < Nacimiento.Day))
{
    Console.WriteLine("Usted todavia no cumplio anos y su edad es " + (DateTime.Now.Year - Nacimiento.Year - 1) );
}
else
{
    Console.WriteLine("Usted ya cumplio anos y su edad es " + (DateTime.Now.Year - Nacimiento.Year));
}
