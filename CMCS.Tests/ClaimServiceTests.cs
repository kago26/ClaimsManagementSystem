using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TestLcs
{
    [TestClass]
    public class SimpleClaimTests
    {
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

            public bool ValidateHours(decimal hours)
            {
                return hours >= 1 && hours <= 40;
            }
        }

        private ClaimService service = new ClaimService();

        [TestMethod]
        public void Test_PdfFile_IsValid()
        {
            bool result = service.ValidateFileType("test.pdf");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Test_ExeFile_IsInvalid()
        {
            bool result = service.ValidateFileType("virus.exe");
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_SmallFile_IsValid()
        {
            bool result = service.ValidateFileSize(1024000); // 1MB
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Test_LargeFile_IsInvalid()
        {
            bool result = service.ValidateFileSize(10 * 1024 * 1024); // 10MB
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_NormalHours_AreValid()
        {
            bool result = service.ValidateHours(25);
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Test_ZeroHours_AreInvalid()
        {
            bool result = service.ValidateHours(0);
            Assert.IsFalse(result);
        }
    }
}