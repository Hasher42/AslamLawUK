using System.Diagnostics;
using Aslamlawfirm.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aslamlawfirm.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly PdfService _pdfService;

        public HomeController(ILogger<HomeController> logger, PdfService pdfService)
        {
            _logger = logger;
            _pdfService = pdfService;
        }

        public IActionResult Index()
        {
            return View();
        }
        [Route("about-us")]
        public IActionResult AboutUS()
        {
            return View();
        }
        [Route("contact")]
        public IActionResult Contact()
        {
            return View();
        }
        [Route("practice-area")]
        public IActionResult PracticeArea()
        {
            return View();
        }
        [Route("Attorney")]
        public IActionResult Attorney()
        {
            return View();
        }
        [Route("CaseStudy")]
        public IActionResult CaseStudy()
        {
            return View();
        }
        [Route("CaseStudyDetail")]
        public IActionResult CaseStudyDetail()
        {
            return View();
        }
        [Route("General_Notices")]
        public IActionResult General_Notices()
        {
            return View();
        }
        [HttpGet("our_fee")]
        public IActionResult Our_fee()
        {
            // Get wwwroot absolute path
            var wwwRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var filePath = Path.Combine(wwwRootPath, "OurFees.html");

            if (!System.IO.File.Exists(filePath))
                return NotFound($"File OurFees not found in wwwroot.");

            // Read HTML content
            var htmlContent = System.IO.File.ReadAllText(filePath);

            // Convert HTML to PDF
            var pdfBytes = _pdfService.ConvertHtmlToPdf(htmlContent);

            // Return PDF
            var outputFileName = Path.GetFileNameWithoutExtension("OurFees") + ".pdf";
            return File(pdfBytes, "application/pdf", outputFileName);
        }

        [Route("blogs")]
        public IActionResult Blogs()
        {
            return View();
        }
        [Route("blogsDetail")]
        public IActionResult BlogsDetail()
        {
            return View();
        }
        [Route("Modern_Slavery_Statement")]
        public IActionResult ModernSlaveryStatement()
        {
            return View();
        }
        [Route("Complaints")]
        public IActionResult Complaints()
        {
            return View();
        }
        [Route("Privacy")]
        public IActionResult Privacy()
        {
            return View();
        }
        [Route("Terms_of_Business")]
        public IActionResult Terms_of_Business()
        {
            return View();
        }
        [Route("Leave_to_Enter")]
        public IActionResult Leave_to_Enter()
        {
            return View();
        }
        [Route("Leave_to_Remain")]
        public IActionResult Leave_to_Remain()
        {
            return View();
        }
        [Route("Nationality_Passports")]
        public IActionResult Nationality_Passports()
        {
            return View();
        }
        [Route("Asylum_Human_Rights")]
        public IActionResult Asylum_Human_Rights()
        {
            return View();
        }
        [Route("Bail")]
        public IActionResult Bail()
        {
            return View();
        }
        [Route("Appeals_Reviews")]
        public IActionResult Appeals_Reviews()
        {
            return View();
        }
        [Route("SPONSOR_LICENSES_COMPLIANCE")]
        public IActionResult SPONSOR_LICENSES_COMPLIANCE()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
