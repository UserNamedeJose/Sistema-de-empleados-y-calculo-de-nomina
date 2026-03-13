using System;
using System.Security.Cryptography.X509Certificates;

public class Empleado
{
    public string Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Departamento { get; set; }
    public int Salario { get; set; }
    public string TipoEmpleado { get; set; }
    public int horastrabajadas { get; set; }

    public Empleado()
	{}
	
}
