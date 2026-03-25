public class Sala
{
    private string nome;
    private List<Posto> posti;  
    private int capienza;
    private int nCorridoi;
    private List<string> addetti;

    public Sala(string nome, int capienza, int nCorridoi)
    {
        this.nome = nome;
        this.capienza = capienza;
        this.nCorridoi = nCorridoi;
        this.posti = new List<Posto>();
        this.addetti = new List<string>();
    }

    public int GetCapienza()
    {
        return capienza;
    }

    public void AggiungiPosto(Posto posto)
    {
        if (posti.Count < capienza)
        {
            posti.Add(posto);
        }
    }

    public int PostiOccupati()
    {
        int countOccupati = 0;
        foreach (var posto in posti)
        {
            if (posto.GetStato() == Posto.Stato.occupato) countOccupati++;
        }
        return countOccupati;
    }

    public void AggiungiAddetto(string addetto)
    {
        addetti.Add(addetto);
    }

    public override string ToString()
    {
    string stringaPosti = string.Join("\n       ", posti);
    string stringaAddetti = string.Join("\n         ", addetti);

    return $"Sala: {nome}, Capienza: {capienza}, Numero Corridoi: {nCorridoi}\n\n" +
           $"Posti: {stringaPosti}\n\n" +
           $"Addetti: {stringaAddetti}\n";
    }
}