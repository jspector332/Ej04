namespace EJ04.Models;

public class Complejo{
    private Dictionary<int,Cabania> dicCabanias;
    private string foto;
    private string nombre;

    public Complejo(){
        cargaDatosManual();
        this.foto = "complejo.jpg";
        this.nombre = "Macabilandia";
    }

    public void cargaDatosManual(){
        dicCabanias = new Dictionary<int,Cabania>();
        List<string> ambientes1 = new List<string> { "Cocina equipada", "Habitación matrimonial" };
        List<string> ambientes2 = new List<string> { "Parrila exterior", "Baño completo" };
        List<string> ambientes3 = new List<string> { "Buenas vistas", "Jardin con cancha de futbol" };
        List<string> fotos1 = new List<string> { "Cocina.jpg", "Habitacion.jpg" };
        List<string> fotos2 = new List<string> { "Parrila.jpg", "Banio.jpg" };
        List<string> fotos3 = new List<string> { "Vistas.jpg", "Jardin.jpg" };
        dicCabanias.Add(1, new Cabania(1, "Cabaña 5", "Llena de amor", 16, fotos1, ambientes1));
        dicCabanias.Add(2, new Cabania(2, "Cabaña 1", "Bueno para juntadas", 14, fotos2, ambientes2));
        dicCabanias.Add(3, new Cabania(3, "Cabaña 3", "Cabaña para deportistas", 11, fotos3, ambientes3));
    }

    public Dictionary<int, Cabania> devolverCabanias(){
        return dicCabanias;
    }

    public Cabania getCabania(int id){
        if(dicCabanias.ContainsKey(id)){
            return dicCabanias[id];
        }
        else{
            return null;
        }
    }

    public string getFoto(){
        return this.foto;
    }

    public string getNombre(){
        return this.nombre;
    }
}