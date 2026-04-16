using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.IW
{
    public class AuthLimitRequest
    {
        public List<AuthorizationLimitSettingsDTO> Data { get; set; }
        public string UserId { get; set; }
    }
}
