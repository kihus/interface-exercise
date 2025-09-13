using IExercise.Services;

namespace IExercise.Entities
{
	internal class PaypalService : IOnlinePaymentService
	{
		public double Interest(double amount, int months)
		{
			return amount + (amount * 0.1 * months);
		}

		public double PaymentFee(double amount)
		{
			return amount + (amount * 0.2);
		}
	}
}
