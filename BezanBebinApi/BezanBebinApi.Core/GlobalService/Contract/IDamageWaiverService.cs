namespace BezanBebinApi.Core.GlobalService.Contract;
public interface IDamageWaiverService
{
	decimal CalculateDamageWaiverDailyRate(decimal marketValue);
}

