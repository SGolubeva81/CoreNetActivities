namespace CSharp.Activity.Events
{
    public class ArrivalEventArgs : EventArgs
    {
        public ArrivalEventArgs(int num, ArrivalStatus status, DateTime time)
        {
            TrainNumber = num;
            ArrivalStatus = status;
            ArrivalTime = time;
        }

        public int TrainNumber { get; private set; }

        public ArrivalStatus ArrivalStatus { get; private set; }

        public DateTime ArrivalTime { get; private set; }
    }
}