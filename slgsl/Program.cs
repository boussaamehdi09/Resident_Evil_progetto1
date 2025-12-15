namespace Resident_Evil_progetto
{
    internal class Program
    {
        static Random generatoreCasuale = new Random();
        // Mostra lo status del giocatore
        static void MostraStatus(string nome, int puntiVita, int forzaAttacco, double probFuga, int indiceMappaCorrente, string[] mappa, bool bonusAdrenalina)
        {

            string statoAdrenalina = bonusAdrenalina;// devo covertire da bool a string
            Console.WriteLine("\n--- STATUS SOPRAVVIVENTE ---");
            Console.WriteLine($"Personaggio: {nome}");
            Console.WriteLine($"Punti Vita: {puntiVita}");
            Console.WriteLine($"Danno Base: {forzaAttacco}");
            Console.WriteLine($"Probabilità Fuga/Schivata: {probFuga:(%)}");
            Console.WriteLine($"Bonus Velocità (Adrenalina): {statoAdrenalina}");
            Console.WriteLine($"Posizione: {indiceMappaCorrente + 1}/{mappa.Length} ({mappa[indiceMappaCorrente]})");
            Console.WriteLine("----------------------------");
        }


        static int TiraDadi(int indiceMappaCorrente, int lunghezzaMappa, bool bonusAdrenalina)
        {
            // Dado 
            int tiro = generatoreCasuale.Next(1, 4);
            int bonus = 0;
            // bonus 1 Adrenalina scelto da me ( se ti capita il bonus avanzi 2 caselle )
            if (bonusAdrenalina == true)
            {
                bonus = 2;
                Console.WriteLine("L'adrenalina ti dà +2 al tiro!");
            }

            int avanzamento = tiro + bonus;
            Console.WriteLine($"Hai tirato: {tiro} (+{bonus} bonus). Avanzi di {avanzamento} caselle.");
            // indice mappa nuovo
            indiceMappaCorrente = indiceMappaCorrente + avanzamento;

            if (indiceMappaCorrente >= lunghezzaMappa - 1)
            {
                indiceMappaCorrente = lunghezzaMappa - 1;
            }

            Console.WriteLine($"Ti sposti alla posizione {indiceMappaCorrente + 1}+{lunghezzaMappa}.");
            return indiceMappaCorrente;
        }



        static int Combattimento(int puntiVita, int forzaAttacco, double probFuga)
        {
            // Nemici possibili: Zombie, Licker, Cerberus
            string[] nemici = { "Zombie", "Licker", "Cerberus" };
            string nomeNemico = nemici[generatoreCasuale.Next(0, nemici.Length)];

            int vitaMostro = generatoreCasuale.Next(5, 12);
            int dannoNemico = generatoreCasuale.Next(2, 6);

            Console.WriteLine($"- Appare un {nomeNemico} con {vitaMostro} PVita e {dannoNemico} Danno.");

            // prova di fuga
            if (generatoreCasuale.NextDouble() < probFuga)
            {
                Console.WriteLine($" Sei riuscito a eludere il {nomeNemico} e risparmiare risorse!");
                return (puntiVita, forzaAttacco);
            }
            // attacco personaggio
            while (puntiVita > 0 && vitaMostro > 0)
            {

                int tiroGiocatore = generatoreCasuale.Next(1, 3);
                int dannoTotale = tiroGiocatore + forzaAttacco;
                vitaMostro = vitaMostro - dannoTotale;


                Console.WriteLine($" Tu spari! Danno: {dannoTotale}. PVita {nomeNemico} rimanenti: {vitaMostro}");
                // attacco nemico
                if (vitaMostro > 0)
                {



                    if (generatoreCasuale.NextDouble() < probFuga / 2)
                    {
                        Console.WriteLine("Hai schivato l'attacco");
                    }
                    else
                    {
                        puntiVita = puntiVita - dannoNemico;

                        Console.WriteLine($" {nomeNemico} ti colpisce, PVita rimanenti: {puntiVita}");
                    }
                }
            }

            if (puntiVita > 0)
            {
                Console.WriteLine($"Hai sconfitto il {nomeNemico}");
                // bonus 2 +1 di Danno
                if (generatoreCasuale.Next(0, 3) == 0)
                {
                    forzaAttacco = forzaAttacco + 1;
                    Console.WriteLine("Hai trovato un potenziamento arma.");
                }
            }
            else
            {
                Console.WriteLine($"Sei stato sopraffatto dal {nomeNemico}!");
            }

            return (puntiVita, forzaAttacco);
        }

        static void Main()
        {
            // Array delle 20 caselle della mappa 
            string[] mappa = {
            "R.P.D. Ingresso", "Ufficio S.T.A.R.S.", "Corridoio Ovest", "Stanza Sicura (Ovest)",
            "Canile", "Cella Detenzione", "Fogne Livello Sup.", "Magazzino Esterno",
            "Giardino Botanico", "Serra", "Torre Orologio", "Linea Metropolitana",
            "Tunnel Inondati", "Laboratorio B2 (Ingresso)", "Stanza Dati", "Sala Contenimento",
            "Passaggio di Controllo", "Zona Caldaie", "Laboratorio NEST (Base)",
            "Fuga Finale"};// obbiettivo finale è arrivare a fuga finale

            // indice
            int puntiVita = 10;
            int forzaAttacco = 2;
            double probFuga = 0.1;
            int indiceMappaCorrente = 0;
            bool terminaGioco = false;
            bool bonusAdrenalina = false;
            string inputSceltaPersonaggio = "";
            string nomePersonaggio = "Sopravvissuto";
            // descrizione gioco
            Console.WriteLine("\n======================================");
            Console.WriteLine("___ Raccoon City  ___");
            Console.WriteLine("======================================");
            Console.WriteLine("Il tuo obiettivo è raggiungere la Fuga Finale.");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Ogni casella che visiterai contiene un nemico!");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"\nTotale Caselle: {mappa.Length}");
            Console.WriteLine("--------------------------------------");

            // Scelta del personaggio
            Console.WriteLine("\n======================================");
            Console.WriteLine("Scegli il personaggio: ");
            Console.WriteLine("======================================");
            Console.WriteLine(" 1) Leon S. Kennedy ");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine(" 2) Claire Redfield ");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine(" 3) Jill Valentine");
            Console.WriteLine("--------------------------------------");
            inputSceltaPersonaggio = Console.ReadLine();

            if (inputSceltaPersonaggio == "1")
            {
                puntiVita = puntiVita + 5;
                nomePersonaggio = "Leon S. Kennedy";
            }
            else if (inputSceltaPersonaggio == "2")
            {
                probFuga = probFuga + 0.15;
                nomePersonaggio = "Claire Redfield";
            }
            else if (inputSceltaPersonaggio == "3")
            {
                forzaAttacco = forzaAttacco + 2;
                nomePersonaggio = "Jill Valentine";
            }
            else
            {
                nomePersonaggio = "Sopravvissuto Sconosciuto";
            }

            Console.WriteLine($"Hai scelto: {nomePersonaggio}. Vita: {puntiVita}, Danno: {forzaAttacco}, Fuga: {probFuga:(%)}.");


            while (terminaGioco == false)
            {
                MostraStatus(nomePersonaggio, puntiVita, forzaAttacco, probFuga, indiceMappaCorrente, mappa, bonusAdrenalina);
                // scelta del utente( avanzare , mostrare staus , uscire)
                Console.WriteLine("\n======================================");
                Console.WriteLine("Scegli un'azione: ");
                Console.WriteLine("======================================");
                Console.WriteLine(" 1) Tira dado (Avanza) ");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine(" 2) Status ");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine(" 3) Esci");
                Console.WriteLine("--------------------------------------");
                string inputAzionePrincipale = Console.ReadLine();

                if (inputAzionePrincipale == "1")
                {

                    indiceMappaCorrente = TiraDadi(indiceMappaCorrente, mappa.Length, bonusAdrenalina);
                    bonusAdrenalina = false;

                    // Controlla se il giocatore e arrivato alla fine
                    if (indiceMappaCorrente == mappa.Length - 1)
                    {
                        Console.WriteLine("\nSei fuggito prima di incontrare l'ultimo mostro");
                    }
                    else
                    {


                        //  Incontro con il Mostro
                        Console.WriteLine("\n Un nemico infetto blocca il passaggio!");

                        // Il combattimento main
                        (puntiVita, forzaAttacco) = Combattimento(puntiVita, forzaAttacco, probFuga);

                        //  bonus dopo il Combattimento
                        int eventoBonus = generatoreCasuale.Next(0, 3);

                        if (eventoBonus == 0)
                        {
                            bonusAdrenalina = true;
                            Console.WriteLine("Trovata Adrenalina! Prossimo tiro avanzerai più velocemente.");
                        }
                        else if (eventoBonus == 1)
                        {
                            int cura = generatoreCasuale.Next(2, 5);
                            puntiVita = puntiVita + cura;

                            if (puntiVita > 30)
                            {
                                puntiVita = 30;
                            }

                            Console.WriteLine($"Hai trovato una Fiala di Primo Soccorso. Recuperi {cura} PVita. Vita attuale: {puntiVita}.");
                        }
                        else
                        {
                            Console.WriteLine("Trovate solo cartucce usate.");
                        }
                    }
                }
                else if (inputAzionePrincipale == "2")
                {
                    MostraStatus(nomePersonaggio, puntiVita, forzaAttacco, probFuga, indiceMappaCorrente, mappa, bonusAdrenalina);
                }
                else if (inputAzionePrincipale == "3")
                {
                    terminaGioco = true;
                }

                // Sconfitta
                if (puntiVita <= 0)
                {
                    Console.WriteLine("\nSei stato infettato e sconfitto! Game over.");
                    terminaGioco = true;
                }

                // Vittoria
                if (indiceMappaCorrente == mappa.Length - 1)
                {
                    Console.WriteLine(" HAI RAGGIUNTO LA FUGA FINALE. HAI VINTO!!!!!!!!. BRAVO ");
                    terminaGioco = true;
                }
            }

            Console.WriteLine("GIOCO FINITO . boussaa mehdi");
        }
    }
}
