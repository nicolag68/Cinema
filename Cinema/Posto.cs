public class Posto
{
    private string fila;
    private int numero;
    private  string tipo;
    private string stato;

    public Posto()
    {
        this.fila = "";
        this.numero = 0;
        this.tipo = "";
        this.stato = "";
    }

    public Posto(string fila, int numero, string tipo, string stato)
    {
        this.fila = fila;
        this.numero = numero;
        this.tipo = tipo;
        this.stato = stato;
    }

    public override string ToString()
    {
        return $"Fila: {fila}, Numero: {numero}, Tipo: {tipo}, Stato: {stato}";
    }
}