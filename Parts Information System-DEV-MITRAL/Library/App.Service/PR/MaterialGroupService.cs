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
    public class MaterialGroupService :PRContext
    {
        public GeneralContentPR GetMaterialGroup(string search = null)
        {
            try
            {
                var query = PRMaterialGroup.AsQueryable();
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(x => x.MATKL.ToLower().Contains(search.ToLower()));
                }
                var Data = query.Select(es => new MaterialGroupDTO
                {
                    Id=es.Id,
                    MATKL=es.MATKL,
                    DESCRIPTION=es.DESCRIPTION
                }).ToList();
               var Return = new GeneralContentPR()
                {
                    Error=false,
                    Message="OK",
                    ListMaterialGroup = Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListMaterialGroup = null
                };
                return Return;
            }
        }
    }
}
