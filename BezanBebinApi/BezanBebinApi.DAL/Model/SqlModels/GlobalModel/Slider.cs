using BezanBebinApi.DAL.Model.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;

namespace BezanBebinApi.DAL.Model.SqlModels.GlobalModel;

public partial class Slider : BaseModelSql<int>
{
	public string Title { get; set; }
	public string Description { get; set; }
	public int Order { get; set; }
	public string Url { get; set; }
	public SliderType SliderType { get; set; }

	#region Relations

	public int? FileId { get; set; }
	[ForeignKey("FileId")]
	public FileExplorer File { get; set; }

	#endregion
}
