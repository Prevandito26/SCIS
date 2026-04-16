using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.EMCS
{
    public class SP_FastTrack
    {
        public string dano {  get; set; }
        public DateTime tracking_date { get; set; }
        public string tracking_status_desc { get; set; }
        public string tracking_station { get; set; }
    }
}
