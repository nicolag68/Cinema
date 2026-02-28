public class Cinema
{
    private List<Sala> sale;
    private string nome;

    public Cinema()
    {
        this.nome = "";
        this.sale = new List<Sala>();
    }

    public Cinema(string nome)
    {
        this.nome = nome;
        this.sale = new List<Sala>();
    }

    public void AggiungiSala(Sala sala)
    {
        sale.Add(sala);
    }

    public List<Sala> SaleOccupate(Sala sala)
    {
        List<Sala> saleOccupate = new List<Sala>();

        foreach (Sala s in sale)
        {
            if (s.PostiOccupati(sala) > 10)
            {
                saleOccupate.Add(s);
            }
        }

        return saleOccupate;
    }

    public List<Sala> SaleVuote(Sala sala)
    {
        List<Sala> salevuote = new List<Sala>();

        foreach (Sala s in sale)
        {
            if (s.PostiOccupati(s) == 0)
            {
                salevuote.Add(s);
            }
        }

        return salevuote;
    }

    public override string ToString()
    {
        return $"Cinema: {nome}, Sale: {string.Join(", ", sale)}";
    }
}