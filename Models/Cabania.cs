namespace EJ04.Models;

public class Cabania{
    private int id;
    private string nombre;
    private string descripcion;
    private int capacidad;
    private List<string> fotos;
    private List<string> ambientes;

    public Cabania(int id, string nombre, string descripcion, int capacidad, List<string> fotos, List<string> ambientes){
        this.id = id;
        this.nombre = nombre;
        this.descripcion = descripcion;
        this.capacidad = capacidad;
        this.fotos = new List<string>(fotos);
        this.ambientes = new List<string>(ambientes);
    }
}