using System;

public class Vehiculo
{
    private int anio;

    public string Marca { get; set; }
    public string Modelo { get; set; }

    public int Anio
    {
        get => anio;
        set
        {
            if (value > 1885 && value <= DateTime.Now.Year)
            {
                anio = value;
            }
            else
            {
                throw new ArgumentException("El año debe ser mayor que 1885.");
            }
        }
    }

    public Vehiculo(string marca, string modelo, int anio)
    {
        this.Marca = marca;
        this.Modelo = modelo;
        this.Anio = anio;
    }
    //MÉTODO PARA MOSTAR INFORMACION DEL VEHÍCULO
     //MÉTODO PARA MOSTRAR INFORMACION DEL VEHÍCULO
    public void MostrarInformacion()
    {
        Console.WriteLine($"Marca: {Marca}, Modelo: {Modelo}, Año: {Anio}");
    }
}
