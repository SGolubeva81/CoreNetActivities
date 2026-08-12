namespace CSharp.Activity.Delegates
{
    public class LoanSystem
    {
        public void ProcessLoanApplication(Action<LoanApplicant> showApplicant)
        {
            LoanApplicant applicant = new LoanApplicant();

            Random random = new Random();

            applicant.CreditScore = random.Next(1, 101);

            showApplicant(applicant);
        }
    }
}