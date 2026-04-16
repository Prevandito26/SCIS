using App.Data;
using App.Data.Domain.PR;
using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.PR
{
    public class APService :PRContext
    {
        public GeneralContentPR GetAddressPoint(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                var query = PRAddressPoints.AsQueryable();
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(es => es.ADDRNUMBER.Contains(searchQuery) || es.MC_NAME1.Contains(searchQuery));
                }
                var orderedQuery = query.OrderBy(es => es.ADDRNUMBER);
                var paginatedData = orderedQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(es => new AddressPointDTO
                    {
                        Id = es.Id,
                        COUNTRY = es.COUNTRY,
                        REGION = es.REGION,
                        SORT1 = es.SORT1,
                        SORT2 = es.SORT2,
                        MC_NAME1 = es.MC_NAME1,
                        MC_CITY1 = es.MC_CITY1,
                        MC_STREET = es.MC_STREET,
                        ADDR_GROUP = es.ADDR_GROUP,
                        ADDRNUMBER = es.ADDRNUMBER,
                        NAME1 = es.NAME1,
                        CITY1 = es.CITY1,
                        STREET = es.STREET,
                        PERS_ADDR = es.PERS_ADDR,
                    })
                    .ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListAddressPoint = paginatedData
                };

                return Return;
            } catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListAddressPoint = null
                };

                return Return;
            }
        }

        public GeneralContentPR GetAddressPointSelectOption(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                var query = PRAddressPoints.AsQueryable();
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(es => es.ADDRNUMBER.Contains(searchQuery) || es.MC_NAME1.Contains(searchQuery));
                }
                var orderedQuery = query.OrderBy(es => es.ADDRNUMBER);
                var paginatedData = orderedQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(es => new SelectOptionPrDTO
                    {
                        id = es.ADDRNUMBER,
                        text = es.MC_NAME1,
                    })
                    .ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSelectOption = paginatedData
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
