using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1Shotgun
{
     class Game
    {
        private Player human;
        private Player computer;
        private Random rnd = new Random();
        private bool isRunning = true;

        public Game()
        {
            human = new Player("Du");
            computer = new Player("Datorn");
        }

        public void Start()
        {
            Console.WriteLine("Välkommen till spelet Shotgun!");
            while (isRunning)
            {
                PlayRound();
            }
        }

        private void PlayRound()
        {
            Console.WriteLine($"\n{human.Name} skott: {human.Ammo} | {computer.Name} skott: {computer.Ammo}");
            Action humanAction = GetHumanAction();
            Action computerAction = GetComputerAction();

            Console.WriteLine($"{human.Name} väljer: {humanAction}");
            Console.WriteLine($"{computer.Name} väljer: {computerAction}");

            ResolveRound(humanAction, computerAction);
        }

        private Action GetHumanAction()
        {
            Console.WriteLine("Välj: [1] Skjuta, [2] Ladda, [3] Blocka, [4] Shotgun");
            string input = Console.ReadLine();

            return input switch
            {
                "1" when human.Ammo > 0 => Action.Skjuta,
                "2" => Action.Ladda,
                "3" => Action.Blocka,
                "4" when human.Ammo >= 3 => Action.Shotgun,
                _ => GetHumanAction()
            };
        }

        private Action GetComputerAction()
        {
            // Enkel AI – slump
            int choice = rnd.Next(0, 3); // 0=skjuta, 1=ladda, 2=blocka
            if (choice == 0 && computer.Ammo > 0) return Action.Skjuta;
            if (choice == 0 && computer.Ammo == 0) return Action.Ladda;
            if (choice == 1) return Action.Ladda;
            return Action.Blocka;
        }

        private void ResolveRound(Action humanAction, Action computerAction)
        {
            if (humanAction == Action.Ladda) human.AddAmmo();
            if (computerAction == Action.Ladda) computer.AddAmmo();

            if (humanAction == Action.Skjuta) human.UseAmmo();
            if (computerAction == Action.Skjuta) computer.UseAmmo();

            // Shotgun = instant win
            if (humanAction == Action.Shotgun)
            {
                Console.WriteLine("Du använder SHOTGUN och vinner!");
                AskReplay();
                return;
            }
            if (computerAction == Action.Shotgun)
            {
                Console.WriteLine("Datorn använder SHOTGUN och vinner!");
                AskReplay();
                return;
            }

            // Vanliga regler
            if (humanAction == Action.Skjuta && computerAction == Action.Ladda)
            {
                Console.WriteLine("Du skjuter datorn och vinner!");
                AskReplay();
            }
            else if (computerAction == Action.Skjuta && humanAction == Action.Ladda)
            {
                Console.WriteLine("Datorn skjuter dig och vinner!");
                AskReplay();
            }
            else if (humanAction == Action.Skjuta && computerAction == Action.Blocka)
            {
                Console.WriteLine("Du förlorar ett skott men datorn blockar.");
            }
            else if (computerAction == Action.Skjuta && humanAction == Action.Blocka)
            {
                Console.WriteLine("Datorn skjuter men du blockar.");
            }
            else if (humanAction == Action.Skjuta && computerAction == Action.Skjuta)
            {
                Console.WriteLine("Båda skjuter! Båda förlorar ett skott.");
            }
            else
            {
                Console.WriteLine("Ingenting avgörande händer.");
            }
        }

        private void AskReplay()
        {
            Console.WriteLine("Vill du spela igen? (j/n)");
            string input = Console.ReadLine()?.ToLower();
            if (input == "j")
            {
                human.Reset();
                computer.Reset();
            }
            else
            {
                isRunning = false;
                Console.WriteLine("Tack för att du spelade!");
            }
        }
    }
}



