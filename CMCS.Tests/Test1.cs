using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace CMCS.Tests
{
    [TestClass]
    public class Test1
    {
        // Simple service class for testing claims
        public class ClaimService
        {
            public bool ValidateFileType(string fileName)
            {
                string[] allowedTypes = { ".pdf", ".docx", ".jpg", ".png" };
                var extension = System.IO.Path.GetExtension(fileName).ToLower();
                return allowedTypes.Contains(extension);
            }

            public bool ValidateFileSize(long fileSize)
            {
                return fileSize <= 5 * 1024 * 1024; // 5MB max
            }

            public bool ValidateHoursWorked(decimal hours)
            {
                return hours >= 1 && hours <= 40;
            }

            public bool VerifyClaim(string fileName, decimal hoursWorked)
            {
                return ValidateFileType(fileName) && ValidateHoursWorked(hoursWorked);
            }

            public bool ApproveClaim(bool isVerified, bool isApproved, string rejectionReason)
            {
                if (!isVerified) return false;
                if (!isApproved && string.IsNullOrEmpty(rejectionReason)) return false;
                return true;
            }
        }

        private ClaimService _service = new ClaimService();

        // LECTURER TESTS - File validation
        [TestMethod]
        public void Lecturer_ValidPdfFile_ShouldPass()
        {
            bool result = _service.ValidateFileType("document.pdf");
            Assert.IsTrue(result, "PDF files should be allowed");
        }

        [TestMethod]
        public void Lecturer_InvalidExeFile_ShouldFail()
        {
            bool result = _service.ValidateFileType("virus.exe");
            Assert.IsFalse(result, "EXE files should be rejected");
        }

        [TestMethod]
        public void Lecturer_ValidFileSize_ShouldPass()
        {
            bool result = _service.ValidateFileSize(1024000); // 1MB
            Assert.IsTrue(result, "Files under 5MB should be allowed");
        }

        [TestMethod]
        public void Lecturer_FileTooLarge_ShouldFail()
        {
            bool result = _service.ValidateFileSize(10 * 1024 * 1024); // 10MB
            Assert.IsFalse(result, "Files over 5MB should be rejected");
        }

        [TestMethod]
        public void Lecturer_ValidHours_ShouldPass()
        {
            bool result = _service.ValidateHoursWorked(25);
            Assert.IsTrue(result, "Hours between 1-40 should be valid");
        }

        [TestMethod]
        public void Lecturer_ZeroHours_ShouldFail()
        {
            bool result = _service.ValidateHoursWorked(0);
            Assert.IsFalse(result, "Zero hours should be invalid");
        }

        [TestMethod]
        public void Lecturer_ExcessiveHours_ShouldFail()
        {
            bool result = _service.ValidateHoursWorked(50);
            Assert.IsFalse(result, "Hours over 40 should be invalid");
        }

        // COORDINATOR TESTS - Verification
        [TestMethod]
        public void Coordinator_ValidClaim_ShouldVerify()
        {
            bool result = _service.VerifyClaim("document.pdf", 25);
            Assert.IsTrue(result, "Valid claims should be verified");
        }

        [TestMethod]
        public void Coordinator_InvalidFileType_ShouldNotVerify()
        {
            bool result = _service.VerifyClaim("script.exe", 25);
            Assert.IsFalse(result, "Invalid file types should not be verified");
        }

        [TestMethod]
        public void Coordinator_InvalidHours_ShouldNotVerify()
        {
            bool result = _service.VerifyClaim("document.pdf", 0);
            Assert.IsFalse(result, "Invalid hours should not be verified");
        }

        // MANAGER TESTS - Approval
        [TestMethod]
        public void Manager_ApproveVerifiedClaim_ShouldSucceed()
        {
            bool result = _service.ApproveClaim(true, true, "");
            Assert.IsTrue(result, "Manager should approve verified claims");
        }

        [TestMethod]
        public void Manager_ApproveUnverifiedClaim_ShouldFail()
        {
            bool result = _service.ApproveClaim(false, true, "");
            Assert.IsFalse(result, "Manager cannot approve unverified claims");
        }

        [TestMethod]
        public void Manager_RejectWithReason_ShouldSucceed()
        {
            bool result = _service.ApproveClaim(true, false, "Budget constraints");
            Assert.IsTrue(result, "Manager should reject with valid reason");
        }

        [TestMethod]
        public void Manager_RejectWithoutReason_ShouldFail()
        {
            bool result = _service.ApproveClaim(true, false, "");
            Assert.IsFalse(result, "Manager must provide reason for rejection");
        }
    }
}