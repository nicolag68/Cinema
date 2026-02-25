public class Sala
{
    private List<Posto> posti;
    private string nome;
    private int capienza;
    private int nCorridoi;
    private List<string> addetti;

    public Sala()
    {
        this.posti = new List<Posto>();
        this.nome = "";
        this.capienza = 0;
        this.nCorridoi = 0;
        this.addetti = new List<string>();
    }

    public Sala(string nome, int capienza, int nCorridoi)
    {
        this.posti = new List<Posto>();
        this.nome = nome;
        this.capienza = capienza;
        this.nCorridoi = nCorridoi;
        this.addetti = new List<string>();
    }

    public void AggiungiPosto(Posto posto)
    {
        posti.Add(posto);
    }

    public void AggiungiAddetto(string addetto)
    {
        addetti.Add(addetto);
    }

    public int SaleOccupate()
    {
        return posti.Count(p => p.ToString().Contains("Occupato"));
    }
    public int SaleVuote()
    {
        return posti.Count(p => p.ToString().Contains("Libero"));
    }

    

    public override string ToString()
    {
        return $"Nome: {nome}, Capienza: {capienza}, Posti: {string.Join(", ", posti)} Numero Corridoi: {nCorridoi}, Addetti: {string.Join(", ", addetti)}";
    }
}