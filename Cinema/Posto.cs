public class Posto
{

    public enum Tipo { NORMAL, VIP, PREMIUM };
    public enum Stato { libero, occupato };
    private char Fila;
    private int numero;

    private Tipo tipo;
    private Stato stato;

    public Posto(char postoFila, int postoNumero, Tipo postoTipo, Stato postoStato)
    {
        this.Fila = postoFila;
        this.numero = postoNumero;
        this.tipo = postoTipo;
        this.stato = postoStato;
    }

    public Stato GetStato()
    {
        return stato;
    }
    
    public override string ToString()
    {
        return $"Posto: {Fila}{numero}, Tipo: {tipo}, Stato: {stato}";
    }




}