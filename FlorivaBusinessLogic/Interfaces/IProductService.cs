using FlorivaDataAccess.Models; using FlorivaBusinessLogic.DTO;
namespace FlorivaBusinessLogic.Interfaces;
public interface IProductService {
 Task<List<Product>> GetProductsAsync(); Task<Product?> GetProductAsync(int id); Task<Product> CreateAsync(ProductRequest request); Task<bool> UpdateAsync(int id,ProductRequest request); Task<bool> DeleteAsync(int id); Task<bool> SetApprovalAsync(int id,FlorivaDataAccess.Enums.ApprovalStatus status);
 Task<Inventory> AdjustStockAsync(int productId,InventoryAdjustRequest request); Task<List<Review>> GetReviewsAsync(); Task<Review> AddReviewAsync(ReviewRequest request); Task<bool> UpdateReviewAsync(int id,ReviewRequest request); Task<bool> DeleteReviewAsync(int id);
}
