using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;
namespace BezanBebinApi.DAL.Model.BaseModels;

public interface IEntity
{
}

public class BaseModelSql
{
    public string? UserId { get; set; }
    public bool IsDeleted { get; set; }
    public string? CreatedBy { get; set; }
    //public DateTime CreatedOn { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    //public DateTime? ModifiedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }
    //public DateTime? DeleteAt { get; set; }
    public DateTime? DeleteAt { get; set; }
    public bool IsActive { get; set; }
	public bool IsAvailable { get; set; } = true;

}

public abstract class BaseModelSql<TKey> : BaseModelSql, IEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [JsonProperty(PropertyName = "Id")]
    [Key]
    public TKey Id { get; set; }
}


public abstract class BaseEntityWithGuid : BaseModelSql<Guid>
{}