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
    public class PurchasingGroupService :PRContext
    {
        public GeneralContentPR GetPurchasingGroup()
        {
            try
            {
                var Data = PRPurchasingGroup.Select(es => new PurchasingGroupDTO
                {
                    Id=es.Id,
                    EKGRP=es.EKGRP,
                    EKNAM=es.EKNAM
                }).ToList();
                var Return = new GeneralContentPR()
                {
                    Error=false,
                    Message="OK",
                    ListPurchasingGroup = Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListPurchasingGroup = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetPurchasingGroupSelectOption(int pageNumber = 0, int pageSize = 0, string searchQuery = "")
        {
            try
            {
                var query = PRPurchasingGroup.AsQueryable();
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(es => es.EKNAM.Contains(searchQuery) || es.EKGRP.Contains(searchQuery));
                }
                var Data = query.OrderBy(es => es.EKNAM)
                    .Select(es => new SelectOptionPrDTO
                    {
                        id = es.EKGRP,
                        text = es.EKGRP + " - " + es.EKNAM
                    })
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSelectOption = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListSelectOption = null
                };
                return Return;
            }
        }
    }
}
