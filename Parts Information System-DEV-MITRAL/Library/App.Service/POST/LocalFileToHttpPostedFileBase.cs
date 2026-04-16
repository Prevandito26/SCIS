using System.IO;
using System.Web;

namespace App.Service.POST
{

    public class LocalFileToHttpPostedFileBase : HttpPostedFileBase
    {
        private readonly Stream _stream;
        private readonly string _fileName;
        private readonly string _contentType;

        public LocalFileToHttpPostedFileBase(string filePath)
        {
            _stream = File.OpenRead(filePath);
            _fileName = Path.GetFileName(filePath);
            _contentType = MimeMapping.GetMimeMapping(filePath);
        }

        public override int ContentLength => (int)_stream.Length;
        public override string FileName => _fileName;
        public override Stream InputStream => _stream;
        public override string ContentType => _contentType;
    }

}
