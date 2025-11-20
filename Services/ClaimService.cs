using ClaimsManagementSystem.Models;
using ClaimsManagementSystem.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace ClaimsManagementSystem.Services
{
    public class ClaimService : IClaimService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ClaimService(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<List<ClaimRequest>> GetClaimsAsync()
        {
            return await _context.Claims
                .OrderByDescending(c => c.SubmittedDate)
                .ToListAsync();
        }

        public async Task<List<ClaimRequest>> GetClaimsByUserAsync(string userId)
        {
            return await _context.Claims
                .Where(c => c.LecturerId == userId)
                .OrderByDescending(c => c.SubmittedDate)
                .ToListAsync();
        }

        public async Task<ClaimRequest?> GetClaimByIdAsync(int id)
        {
            return await _context.Claims.FindAsync(id);
        }

        public async Task<ClaimRequest> CreateClaimAsync(ClaimRequest claim, IFormFile? document)
        {
            if (document != null && document.Length > 0)
            {
                claim = await HandleDocumentUpload(claim, document);
            }

            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();
            return claim;
        }

        public async Task<ClaimRequest?> UpdateClaimStatusAsync(int claimId, ClaimStatus status, string processedBy, string? rejectionReason = null)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null) return null;

            claim.Status = status;
            claim.ProcessedBy = processedBy;
            claim.ProcessedDate = DateTime.Now;
            claim.RejectionReason = rejectionReason;

            await _context.SaveChangesAsync();
            return claim;
        }

        public async Task<bool> DeleteClaimAsync(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return false;

            // Delete associated document
            if (!string.IsNullOrEmpty(claim.DocumentPath))
            {
                var filePath = Path.Combine(_environment.WebRootPath, claim.DocumentPath.TrimStart('/'));
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }

            _context.Claims.Remove(claim);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<ClaimRequest> HandleDocumentUpload(ClaimRequest claim, IFormFile document)
        {
            // Validate file type
            var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx" };
            var fileExtension = Path.GetExtension(document.FileName).ToLower();

            if (!allowedExtensions.Contains(fileExtension))
            {
                throw new InvalidOperationException("Only PDF, DOCX, and XLSX files are allowed.");
            }

            // Validate file size (5MB limit)
            if (document.Length > 5 * 1024 * 1024)
            {
                throw new InvalidOperationException("File size must be less than 5MB.");
            }

            // Create uploads directory if it doesn't exist
            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            // Generate unique file name
            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(uploadsPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await document.CopyToAsync(stream);
            }

            claim.DocumentPath = $"/uploads/{fileName}";
            claim.OriginalFileName = document.FileName;

            return claim;
        }
    }
}