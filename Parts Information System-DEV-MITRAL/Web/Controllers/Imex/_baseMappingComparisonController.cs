using App.Web.App_Start;
using System.Web.Mvc;
using System.Web.Mvc.Filters;

namespace App.Web.Controllers.Imex
{
    [RoutePrefix("mappingcomparison")]
    [Route("{action}")]
    public partial class MappingComparisonController : App.Framework.Mvc.BaseController
    {
        // GET: _baseMappingComparison
        public ActionResult Index()
        {
            return View();
        }
        public FileResult DownloadToExcel(string guid)
        {
            return Session[guid] as FileResult;
        }
    }
}