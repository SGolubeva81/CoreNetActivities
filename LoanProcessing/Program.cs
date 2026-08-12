namespace CSharp.Activity.Delegates
{
    internal class Program
    {
        static void Show(LoanApplicant applicant)
        {
            Console.WriteLine($"Applicant credit score: {applicant.CreditScore}");
        }

        static void Main(string[] args)
        {
            LoanSystem loanSystem = new LoanSystem();

            loanSystem.ProcessLoanApplication(Show);

            Console.ReadLine();
        }
    }
}