// * Creazione di un cinema con più sale, ognuna con posti di diversi tipi e stati
void PopolaSala(Sala sala, int numeroPosti, int postiOccupati, char filaIniziale = 'A')
{
    int postiPerFila = 10;
    for (int i = 0; i < numeroPosti; i++)
    {
        char fila = (char)(filaIniziale + (i / postiPerFila));
        int numero = (i % postiPerFila) + 1;
        Posto.Tipo tipo = Posto.Tipo.NORMAL;
        Posto.Stato stato = (i < postiOccupati) ? Posto.Stato.occupato : Posto.Stato.libero;

        // alterniamo qualche tipo per varietà
        if (i % 7 == 0) tipo = Posto.Tipo.VIP;
        else if (i % 5 == 0) tipo = Posto.Tipo.PREMIUM;

        Posto p = new Posto(fila, numero, tipo, stato);
        sala.AggiungiPosto(p);
    }
}
// * Creazione di un cinema con più sale, ognuna con posti di diversi tipi e stati
Sala sala1 = new Sala("Sala 1", 30, 3);
Sala sala2 = new Sala("Sala 2", 25, 4);
Sala sala3 = new Sala("Sala 3", 20, 2);

// * Popoliamo le sale con posti, alcuni occupati e altri liberi
PopolaSala(sala1, 20, 5, 'A');
PopolaSala(sala2, 22, 8, 'C');
PopolaSala(sala3, 20, 2, 'E');

// * Aggiungiamo addetti alle sale
sala1.AggiungiAddetto("Giovanni Bianchi");
sala1.AggiungiAddetto("Mario Rossi");

sala2.AggiungiAddetto("Anna Verdi");
sala2.AggiungiAddetto("Luca Bianchi");

sala3.AggiungiAddetto("Carla Neri");

// * Creazione del cinema e aggiunta delle sale
Cinema cinema = new Cinema("Cinema Centrale");
cinema.AggiungiSala(sala1);
cinema.AggiungiSala(sala2);
cinema.AggiungiSala(sala3);

Console.WriteLine(cinema);

// * Verifica del numero di sale occupate e libere
Console.WriteLine($"{sala1.GetCapienza()} capienza - Posti occupati: {sala1.PostiOccupati()}");
Console.WriteLine($"{sala2.GetCapienza()} capienza - Posti occupati: {sala2.PostiOccupati()}");
Console.WriteLine($"{sala3.GetCapienza()} capienza - Posti occupati: {sala3.PostiOccupati()}");