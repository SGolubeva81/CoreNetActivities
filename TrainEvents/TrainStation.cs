namespace CSharp.Activity.Events
{
    public class TrainStation
    {
        public event EventHandler<ArrivalEventArgs> Arrival;

        protected void OnArrival(ArrivalEventArgs e)
        {
            if (Arrival is not null) Arrival(this, e);
        }

        public void AnnounceArrival(int train, ArrivalStatus arrivalStatus, DateTime arrivalTime)
        {
            ArrivalEventArgs args = new ArrivalEventArgs(train, arrivalStatus, arrivalTime);

            OnArrival(args);
        }
    }
}