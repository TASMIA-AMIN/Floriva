using System.ComponentModel.DataAnnotations;
using FlorivaDataAccess.Enums;
namespace FlorivaBusinessLogic.DTO;
public record CategoryRequest([Required, StringLength(100,MinimumLength=2)] string CategoryName, [StringLength(300)] string? Description);
public record ProductRequest([Range(1,int.MaxValue)] int NurseryId,[Range(1,int.MaxValue)] int CategoryId,[Required,StringLength(150)] string ProductName,[StringLength(500)] string? Description,[Range(typeof(decimal),"0.01","99999999")] decimal Price);
public record InventoryAdjustRequest([Required] TransactionType TransactionType,[Range(-1000000,1000000)] int Quantity,[StringLength(300)] string? Remarks);
public record ReviewRequest([Range(1,int.MaxValue)] int UserId,int? ProductId,int? GardeningServiceId,[Range(1,5)] int Rating,[StringLength(500)] string? Comment);
public record ApprovalRequest([Required] ApprovalStatus Status);
