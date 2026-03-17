List<Alumno> alumnos = new List<Alumno>();
Console.WriteLine("ingrese cuantos alumnos desesea ingresar");
int N =int.Parse(Console.ReadLine());

for(int i = 0; i < N; i++)
{
    Alumno a = new Alumno();
    Console.WriteLine("ingrese su nombre"); a.Nombre = Console.ReadLine();
    Console.WriteLine("ingrese nota 1"); a.Nota1=double.Parse(Console.ReadLine());
    Console.WriteLine("ingrese nota 2"); a.Nota2 = double.Parse(Console.ReadLine());
    Console.WriteLine("ingrese nota 3"); a.Nota3 = double.Parse(Console.ReadLine());
    alumnos.Add(a);

}
double sumaPromedios = 0;
Alumno mejor = alumnos[0];
Console.WriteLine("\n ALUMNOS");
foreach (Alumno e in alumnos)
{
    e.MostrarDatos();
    sumaPromedios += e.CalcularPromedio();
    if (e.CalcularPromedio() > mejor.CalcularPromedio()) { mejor = e; }
}
Console.WriteLine($"\nPromedio general del grupo: {sumaPromedios / alumnos.Count:F2}");
Console.WriteLine("Mejor estudiante:");
mejor.MostrarDatos();

class Alumno
{
    public string Nombre;
    public double Nota1;
    public double Nota2;
    public double Nota3;

    public double CalcularPromedio()
    {
        return (Nota1 + Nota2 + Nota3) / 3;
    }
    public string ObtenerEstado()
    {
        if (CalcularPromedio() >= 61) return "Aprobado";
        else return "Reprobado";
    }

    public void MostrarDatos()
    {
        Console.WriteLine($"Nombre: {Nombre} - Promedio: {CalcularPromedio():F2} - Estado: {ObtenerEstado()}");
    }
}

