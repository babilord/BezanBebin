using BezanBebinApi.Core.GlobalService.Contract;

namespace BezanBebinApi.Core.GlobalService;
public class DamageWaiverService : IDamageWaiverService
{
	public decimal CalculateDamageWaiverDailyRate(decimal marketValue)
	{
		/*var dwX = marketValue * (decimal)0.2 / 12;
		var dwY = marketValue * (decimal) 0.2 / 365;
		var damageWaiverDaily = dwX + dwY / 2;*/
		decimal damageWaiverDaily = 0;


		if (marketValue > (decimal)0.01 && marketValue <= (decimal)299.99)
		{
			damageWaiverDaily = (decimal)2.58;
		}
		else if (marketValue >= (decimal)300 && marketValue <= (decimal)749.99)
		{
			damageWaiverDaily = (decimal)6.46;
		}
		else if (marketValue >= (decimal)750 && marketValue <= (decimal)1999.99)
		{
			damageWaiverDaily = (decimal)17.21;
		}
		else
		{
			damageWaiverDaily = (decimal)17.21;
		}

		//var damageWaiver = marketValue switch
		//{
		//    < 60 => 0M,
		//    >= 60 and <= 300 => 2.34M,
		//    > 300 and <= 750 => 5.81M,
		//    > 750 and <= 2000 => 12.91M,
		//    _ => 0M
		//};

		return damageWaiverDaily;
	}
}
