namespace GarajeMVC.Models
{
    public class Garaje
    {
        public int numeroGaraje { get; set; }
        public string descripcion { get; set; }
        public int capacidadespacios { get; set; }
        public int espaciosocupados { get; set; }
        public List<Auto> autos { get; set; }

        public Garaje(int numeroGaraje, string descripcion, int capacidadespacios, int espaciosocupados)
        {
            this.numeroGaraje = numeroGaraje;
            this.descripcion = descripcion;
            this.capacidadespacios = capacidadespacios;
            this.espaciosocupados = espaciosocupados;
            autos = new List<Auto>();
        }

        public void ingresarauto(Auto auto)
        {
            this.autos.Add(auto);
            espaciosocupados++;
        }

        public List<Auto> getAutos()
        {
            return autos;
        }
        public List<Auto> getDescripcion()
        {
            return autos;
        }
    }
}
