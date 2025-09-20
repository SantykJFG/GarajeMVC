namespace GarajeMVC.Models
{
    public class Auto
    {
        public int numeroAuto { get; set; }
        public string marca { get; set; }
        public string placa { get; set; }

        public Auto(int p_numeroAuto, string p_marca, string p_placa)
        {
            numeroAuto = p_numeroAuto;
            marca = p_marca;
            placa = p_placa;
        }
    }
}