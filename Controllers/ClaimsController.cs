using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ClaimsManagementSystem.Models;
using ClaimsManagementSystem.Services;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace ClaimsManagementSystem.Controllers
{
    [Authorize]
    public class ClaimsController : Controller
    {
        private readonly IClaimService _claimService;
        private readonly IWebHostEnvironment _environment;

        public ClaimsController(IClaimService claimService, IWebHostEnvironment environment)
        {
            _claimService = claimService;
            _environment = environment;
        }

        // GET: Claims/Submit - For lecturers to submit claims
        [Authorize(Roles = UserRole.Lecturer)]
        public IActionResult Submit()
        {
            return View();
        }

        // POST: Claims/Submit
        [HttpPost]
        [Authorize(Roles = UserRole.Lecturer)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(ClaimRequest claim, IFormFile? supportingDocument)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var userName = User.Identity?.Name;

                    if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userName))
                    {
                        return Challenge(); // This will redirect to login if the user is not authenticated properly
                    }

                    claim.LecturerId = userId;
                    claim.LecturerName = userName;

                    await _claimService.CreateClaimAsync(claim, supportingDocument);

                    TempData["SuccessMessage"] = "Claim submitted successfully!";
                    return RedirectToAction(nameof(MyClaims));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(claim);
        }

        // GET: Claims/MyClaims - For lecturers to view their claims
        [Authorize(Roles = UserRole.Lecturer)]
        public async Task<IActionResult> MyClaims()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var claims = await _claimService.GetClaimsByUserAsync(userId);
            return View(claims);
        }

        // GET: Claims/Review - For coordinators and managers to review claims
        [Authorize(Roles = $"{UserRole.Coordinator},{UserRole.Manager}")]
        public async Task<IActionResult> Review()
        {
            var claims = await _claimService.GetClaimsAsync();
            return View(claims);
        }

        // POST: Claims/Approve/{id}
        [HttpPost]
        [Authorize(Roles = $"{UserRole.Coordinator},{UserRole.Manager}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var processedBy = User.Identity?.Name ?? "Unknown User";
            var result = await _claimService.UpdateClaimStatusAsync(id, ClaimStatus.Approved, processedBy);

            if (result == null)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Claim approved successfully!";
            return RedirectToAction(nameof(Review));
        }

        // POST: Claims/Reject/{id}
        [HttpPost]
        [Authorize(Roles = $"{UserRole.Coordinator},{UserRole.Manager}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string? rejectionReason)
        {
            var processedBy = User.Identity?.Name ?? "Unknown User";
            var result = await _claimService.UpdateClaimStatusAsync(id, ClaimStatus.Rejected, processedBy, rejectionReason);

            if (result == null)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Claim rejected successfully!";
            return RedirectToAction(nameof(Review));
        }

        // GET: Claims/Download/{id}
        public async Task<IActionResult> Download(int id)
        {
            var claim = await _claimService.GetClaimByIdAsync(id);
            if (claim == null || string.IsNullOrEmpty(claim.DocumentPath))
            {
                return NotFound();
            }

            var filePath = Path.Combine(_environment.WebRootPath, claim.DocumentPath.TrimStart('/'));
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;

            var contentType = GetContentType(filePath);
            var fileName = claim.OriginalFileName ?? "document";

            return File(memory, contentType, fileName);
        }

        private static string GetContentType(string path)
        {
            var types = new Dictionary<string, string>
            {
                { ".pdf", "application/pdf" },
                { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
                { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" }
            };
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return types.ContainsKey(ext) ? types[ext] : "application/octet-stream";
        }
    }
}