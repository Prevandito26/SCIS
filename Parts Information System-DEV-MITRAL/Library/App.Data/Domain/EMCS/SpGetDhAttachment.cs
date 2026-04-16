namespace App.Data.Domain.EMCS
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class SpGetDhAttachment
    {
        public long Id { get; set; }
        public string GraphicImage { get; set; }
    }
}
