using System;
using System.Collections.Generic;

namespace htel
{
    // CHANGE 2: Reservation class
    class Reservation
    {
        public string Name { get; set; }
        public int Nights { get; set; }
        public string RoomService { get; set; }
        public double Cost { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\t\t\tWelcome to sydney hotel -Booking System");

            // CHANGE 3: Use a List instead of a fixed array
            List<Reservation> reservations = new List<Reservation>();

            while (true)
            {
                Console.WriteLine("Enter Customer Name:");
                string Name = Console.ReadLine();

                Console.WriteLine("Enter Number of night:");
                int NumberOfnight = 0;

                while (true)
                {
                    Console.Write("Enter Number of night: ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out NumberOfnight) &&
                        NumberOfnight >= 1 && NumberOfnight <= 20)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a number from 1 to 20.");
                    }
                }

                Console.WriteLine("Enter yes/no to indicate whether you want room service:");
                string roomService = Console.ReadLine();

                // CHANGE 1: Calculate cost using a function
                double cost = CalculateCost(NumberOfnight, roomService);

                // CHANGE 2 + 3: Create and add Reservation to List
                Reservation reservation = new Reservation
                {
                    Name = Name,
                    Nights = NumberOfnight,
                    RoomService = roomService,
                    Cost = cost
                };

                reservations.Add(reservation);

                Console.WriteLine("Total price for " + Name + " is $" + cost);

                Console.WriteLine("________________________________________");
                Console.WriteLine("Press q to exit Or press any other key to continue:");

                string choice = Console.ReadLine();

                if (choice == "q" || choice == "Q")
                {
                    break;
                }

                Console.WriteLine("________________________________________");
            }

            // Display reservation summary
            Console.WriteLine("\t\t\tSummary of reservation");
            Console.WriteLine("Name\t\t\tNumber of room\t\tRoom service\t\tCharge");

            foreach (Reservation r in reservations)
            {
                Console.WriteLine(
                    r.Name + "\t\t\t" +
                    r.Nights + "\t\t\t" +
                    r.RoomService + "\t\t" +
                    r.Cost);
            }

            // Check highest spending
            double largest = reservations[0].Cost;
            int ind = 0;

            for (int j = 1; j < reservations.Count; j++)
            {
                if (largest < reservations[j].Cost)
                {
                    largest = reservations[j].Cost;
                    ind = j;
                }
            }

            Console.WriteLine(
                "Customer spending the most is " +
                reservations[ind].Name + " $" +
                reservations[ind].Cost);

            // Check least spending
            double min = reservations[0].Cost;
            int ind2 = 0;

            for (int j = 1; j < reservations.Count; j++)
            {
                if (min > reservations[j].Cost)
                {
                    min = reservations[j].Cost;
                    ind2 = j;
                }
            }

            Console.WriteLine(
                "Customer spending the least is " +
                reservations[ind2].Name + " $" +
                reservations[ind2].Cost);
        }

        // CHANGE 1: Function
        static double CalculateCost(int numberOfNights, string roomService)
        {
            double cost;

            if (numberOfNights >= 1 && numberOfNights <= 3)
            {
                cost = numberOfNights * 100;
            }
            else if (numberOfNights >= 4 && numberOfNights <= 10)
            {
                cost = numberOfNights * 80.5;
            }
            else
            {
                cost = numberOfNights * 75.3;
            }

            if (roomService.ToLower() == "yes")
            {
                cost = cost + (cost * 0.10);
            }

            return cost;
        }
    }
}
