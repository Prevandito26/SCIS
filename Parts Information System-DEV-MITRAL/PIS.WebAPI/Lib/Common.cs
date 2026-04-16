using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace PIS.WebAPI.Lib
{
	public class Common
	{
		static public string GetCustomContentType(string fileName)
		{
			if (string.IsNullOrWhiteSpace(fileName))
				return "application/octet-stream";

			var extension = Path.GetExtension(fileName)?.ToLowerInvariant();

			switch (extension)
			{
				case ".png": return "image/png";
				case ".jpg":
				case ".jpeg": return "image/jpeg";
				case ".gif": return "image/gif";
				case ".webp": return "image/webp";
				case ".bmp": return "image/bmp";
				case ".svg": return "image/svg+xml";

				case ".pdf": return "application/pdf";

				case ".xls": return "application/vnd.ms-excel";
				case ".xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
				case ".csv": return "text/csv";

				case ".txt": return "text/plain";
				case ".text": return "text/plain";
				case ".html":
				case ".htm": return "text/html";
				case ".xml": return "application/xml";
				case ".json": return "application/json";

				default: return "application/octet-stream";
			}
		}
	}
}