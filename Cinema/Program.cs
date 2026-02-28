Posto posto1 = new Posto('B', 5, "Standard", "Libero");
Posto posto2 = new Posto('C', 10, "VIP", "Occupato");
// Posto posto3 = new Posto('D', 15, "Standard", "Libero");
// Posto posto4 = new Posto('E', 20, "VIP", "Occupato");
// Posto posto5 = new Posto('F', 25, "Standard", "Libero");
Posto posto6 = new Posto('G', 30, "VIP", "Occupato");
Posto posto7 = new Posto('H', 35, "Standard", "Libero");
// Posto posto8 = new Posto('I', 40, "VIP", "Occupato");
// Posto posto9 = new Posto('J', 45, "Standard", "Libero");
// Posto posto10 = new Posto('K', 50, "VIP", "Occupato");
Posto posto11 = new Posto('L', 55, "Standard", "Libero");
Posto posto12 = new Posto('M', 60, "VIP", "Occupato");
// Posto posto13 = new Posto('N', 65, "Standard", "Libero");
// Posto posto14 = new Posto('O', 70, "VIP", "Occupato");
// Posto posto15 = new Posto('P', 75, "Standard", "Libero");
Posto posto16 = new Posto('Q', 80, "VIP", "Occupato");
Posto posto17 = new Posto('R', 85, "Standard", "Libero");
// Posto posto18 = new Posto('S', 90, "VIP", "Occupato");
// Posto posto19 = new Posto('T', 95, "Standard", "Libero");
// Posto posto20 = new Posto('U', 100, "VIP", "Occupato");

Sala sala1 = new Sala("Sala 1", 100, 4);
Sala sala2 = new Sala("Sala 2", 150, 6);
Sala sala3 = new Sala("Sala 3", 200, 8);
Sala sala4 = new Sala("Sala 4", 250, 10);


sala1.AggiungiPosto(posto1);
sala1.AggiungiPosto(posto2);
// sala1.AggiungiPosto(posto3);
// sala1.AggiungiPosto(posto4);
// sala1.AggiungiPosto(posto5);

sala2.AggiungiPosto(posto6);
sala2.AggiungiPosto(posto7);
// sala2.AggiungiPosto(posto8);
// sala2.AggiungiPosto(posto9);
// sala2.AggiungiPosto(posto10);

sala3.AggiungiPosto(posto11);
sala3.AggiungiPosto(posto12);
// sala3.AggiungiPosto(posto13);
// sala3.AggiungiPosto(posto14);
// sala3.AggiungiPosto(posto15);

sala4.AggiungiPosto(posto16);
sala4.AggiungiPosto(posto17);
// sala4.AggiungiPosto(posto18);
// sala4.AggiungiPosto(posto19);
// sala4.AggiungiPosto(posto20);

sala1.AggiungiAddetto("Mario Rossi");
sala2.AggiungiAddetto("Luigi Bianchi");
sala3.AggiungiAddetto("Giovanni Verdi");
sala4.AggiungiAddetto("Francesca Neri");


Cinema cinema1 = new Cinema("Cinema Paradiso");


Console.WriteLine(cinema1);





