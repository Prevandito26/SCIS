using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace App.Data.Domain.DTS {
    public class MemoryPostedFile : HttpPostedFileBase {
        //private readonly Stream _stream;
        //private readonly string _contentType;
        //private readonly string _fileName;

        //public MemoryPostedFile(Stream stream, string contentType, string fileName) {
        //    _stream = stream;
        //    _contentType = contentType;
        //    _fileName = fileName;
        //}

        //public override int ContentLength => (int)_stream.Length;
        //public override string FileName => _fileName;
        //public override Stream InputStream => _stream;
        //public override string ContentType => _contentType;
        //public override void SaveAs(string filename) {
        //    using (var fileStream = File.Create(filename)) {
        //        _stream.Seek(0, SeekOrigin.Begin);
        //        _stream.CopyTo(fileStream);
        //    }
        //}

        private readonly byte[] _fileBytes;
        private readonly string _contentType;
        private readonly string _fileName;

        public MemoryPostedFile(byte[] fileBytes, string contentType, string fileName) {
            _fileBytes = fileBytes;
            _contentType = contentType;
            _fileName = fileName;
        }

        public override int ContentLength => _fileBytes.Length;
        public override string ContentType => _contentType;
        public override string FileName => _fileName;
        public override Stream InputStream => new MemoryStream(_fileBytes);
        public override void SaveAs(string filename) {
            
        }
    }
}
