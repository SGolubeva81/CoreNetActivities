namespace CSharp.Activity.Events
{
    internal class Program
    {
        static void ArrivalHandler(object sender, ArrivalEventArgs args)
        {
            Console.WriteLine($"Train {args.TrainNumber} " + $"status: {args.ArrivalStatus}, " + $"arrival time: {args.ArrivalTime}");
        }

        static void SecondArrivalHandler(object sender, ArrivalEventArgs args)
        {
            Console.WriteLine($"Second handler: Train {args.TrainNumber} " + $"has status {args.ArrivalStatus}.");
        }

        static void Main(string[] args)
        {
            TrainStation station = new TrainStation();

            station.Arrival += ArrivalHandler;
            station.Arrival += SecondArrivalHandler;

            Random random = new Random();

            int trainNumber = random.Next(1, 100);

            ArrivalStatus status = (ArrivalStatus)random.Next(0, 3);

            station.AnnounceArrival(trainNumber, status, DateTime.Now);

            Console.ReadLine();
        }
    }
}