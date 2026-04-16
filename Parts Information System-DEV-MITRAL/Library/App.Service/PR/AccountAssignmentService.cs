using App.Data;
using App.Data.Domain;
using App.Data.Domain.PR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.DTO;
using App.Data.DTO.PR;

namespace App.Service.PR
{
    public class AccountAssignmentService :PRContext
    {
        public GeneralContentPR GetAccountAssignment()
        {
            try
            {
                var Data = PRAccountAssignment.Select(es => new AccountAssignmentDTO
                {
                    Id=es.Id,
                    Prefix=es.Prefix,
                    Descriptions=es.Descriptions
                }).ToList();
                var Return = new GeneralContentPR()
                {
                    Error=false,
                    Message="OK",
                    ListAccountAssignment = Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListAccountAssignment = null
                };
                return Return;
            }
        }
    }
}
