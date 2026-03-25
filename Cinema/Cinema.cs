public class Cinema
{
    private string nome;
    private List<Sala> sale;

    public Cinema(string nome)
    {
        this.nome = nome;
        this.sale = new List<Sala>();
    }

    public void AggiungiSala(Sala sala)
    {
        sale.Add(sala);
    }

    public List<Sala> GetSale()
    {
        return sale;
    }
    public int saleOccupate()
    {
        int countOccupate = 0;
        foreach (var sala in sale)
        {
            if (sala.PostiOccupati() >= 10) countOccupate++;
        }
        return countOccupate;
    }
    public int saleVuote()
    {
        int countLibere = 0;
        foreach (var sala in sale)
        {
            if (sala.PostiOccupati() < 10) countLibere++;
        }
        return countLibere;
    }

    public override string ToString()
    {
        string stringaSale = string.Join("\n", sale);
        return $"Cinema: {nome}\n\nSale:\n{stringaSale}\n\nSale Occupate: {saleOccupate()}\nSale Libere: {saleVuote()}";
    }
}