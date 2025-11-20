using ClaimsManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ClaimsManagementSystem.Services
{
    public interface IClaimService
    {
        Task<List<ClaimRequest>> GetClaimsAsync();
        Task<List<ClaimRequest>> GetClaimsByUserAsync(string userId);
        Task<ClaimRequest?> GetClaimByIdAsync(int id);
        Task<ClaimRequest> CreateClaimAsync(ClaimRequest claim, IFormFile? document);
        Task<ClaimRequest?> UpdateClaimStatusAsync(int claimId, ClaimStatus status, string processedBy, string? rejectionReason = null);
        Task<bool> DeleteClaimAsync(int id);
    }
}