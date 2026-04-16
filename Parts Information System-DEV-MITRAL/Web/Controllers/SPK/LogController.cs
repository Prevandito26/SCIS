using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using App.Web.App_Start;
using ICSharpCode.SharpZipLib.Zip;

namespace App.Web.Controllers.SPK
{
    [RoutePrefix("SPK/Log")]
    public class LogController : App.Framework.Mvc.BaseController
    {
        public class LogFileViewModel
        {
            public string FileName { get; set; }
            public long Size { get; set; }
            public DateTime LastWriteTime { get; set; }
        }

        private string GetLogRoot()
        {
            var appRoot = Server.MapPath("~/") ?? AppDomain.CurrentDomain.BaseDirectory;
            var logDir = Path.Combine(appRoot, "Log");
            if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);
            return logDir;
        }

        private IEnumerable<LogFileViewModel> GetLogFiles()
        {
            var root = GetLogRoot();
            if (!Directory.Exists(root)) return Enumerable.Empty<LogFileViewModel>();

            return Directory.GetFiles(root)
                .Select(f => new LogFileViewModel
                {
                    FileName = Path.GetFileName(f),
                    Size = new FileInfo(f).Length,
                    LastWriteTime = System.IO.File.GetLastWriteTime(f)
                })
                .OrderByDescending(x => x.LastWriteTime);
        }

        [HttpGet, Route("Download")]
        public ActionResult Index()
        {
            var model = GetLogFiles().ToList();
            return View("~/Views/SPK/TrApproverLog.cshtml", model);
        }

        [HttpPost, Route("Download")]
        [ValidateAntiForgeryToken]
        public ActionResult DownloadSelected(string[] selectedFiles)
        {
            if (selectedFiles == null || selectedFiles.Length == 0)
                return RedirectToAction("Index");

            var root = GetLogRoot();

            var safeNames = selectedFiles
                .Select(Path.GetFileName)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (safeNames.Count == 1)
            {
                var name = safeNames[0];
                var full = Path.Combine(root, name);
                if (!System.IO.File.Exists(full)) return HttpNotFound();

                var mime = "application/octet-stream";
                try { mime = System.Web.MimeMapping.GetMimeMapping(name); } catch { }

                return File(full, mime, name);
            }

            // ZIP multiple files using SharpZipLib
            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipOutputStream(ms))
                {
                    zip.SetLevel(9);

                    foreach (var name in safeNames)
                    {
                        var path = Path.Combine(root, name);
                        if (!System.IO.File.Exists(path)) continue;

                        var entry = new ZipEntry(name)
                        {
                            DateTime = DateTime.Now
                        };

                        zip.PutNextEntry(entry);

                        var bytes = System.IO.File.ReadAllBytes(path);
                        zip.Write(bytes, 0, bytes.Length);
                        zip.CloseEntry();
                    }

                    zip.Finish();
                }

                var finalZip = ms.ToArray();
                var fileZipName = "Logs_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".zip";

                return File(finalZip, "application/zip", fileZipName);
            }
        }
    }
}
