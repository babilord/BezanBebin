using System.Collections.Generic;

namespace BezanBebinApi.ViewModel.Models.ViewModels.Global;
public class CountryStateResultViewModel
{
	public int Id { get; set; }
	public string Name { get; set; }
	public int? TaxFee { get; set; }

	public virtual ICollection<CountryStateResultViewModel> StateList { get; set; }
}