using App.Data;
using App.Data.Domain.ESM;
using App.Data.DTO.MM;
using App.Data.DTO.SM;
using NPOI.OpenXmlFormats.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace App.Service.ESM
{
    public class SMMasterService : SMContext
    {

        public GeneralContent GetServiceGroup()
        {
            List<T023DTO> DataResult = new List<T023DTO> ();
            try
            {
                var Data = T023.Select(es => new T023DTO
                {
                    Id = es.Id,
                    MATKL = es.MATKL,
                    Description = es.Description,
                    Category = es.Category
                }).AsQueryable().Where(es => es.Category == "Non Trading" || es.Category == "Trading").ToList();

                var dataSM = SMWorkflowConfig.ToList();
                foreach (var item in Data)
                {
                    foreach (var item2 in dataSM)
                    {
                        if(item.MATKL == item2.MaterialGroup)
                        {
                            DataResult.Add(new T023DTO
                            {
                                Id = item.Id,
                                MATKL = item.MATKL,
                                Description = item.Description,
                                Category = item.Category
                            });
                        }
                    }
                    
                }

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListT023 = DataResult
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message

                };
                return Return;
            }
        }

        public GeneralContent GetVCGL()
        {
            List<VCGLDTO> DataRes = new List<VCGLDTO>();
            try
            {
                var GetData = VCGL.Select(es => new VCGLDTO
                {
                    Id = es.Id,
                    BKLAS = es.BKLAS,
                    SAKNR = es.SAKNR
                }
                ).Where(es => es.BKLAS.Contains("Z4") || es.BKLAS.Equals("Z517")).ToList();

                var GetDataList = T025T.Select(es => new VCGLDTO
                {
                    Id = es.Id,
                    BKLAS = es.BKLAS,
                    BKBEZ = es.BKBEZ
                }
                ).Where(es => es.BKLAS.Contains("Z4") || es.BKLAS.Equals("Z517")).ToList();

                foreach (var item in GetData)
                {
                    foreach (var item1 in GetDataList)
                    {
                        if (item.BKLAS == item1.BKLAS)
                        {
                            DataRes.Add(new VCGLDTO
                            {
                                Id = item1.Id,
                                BKLAS = item1.BKLAS,
                                SAKNR = item.SAKNR,
                                BKBEZ = item1.BKBEZ
                            });
                        }

                    }


                }
               
                DataRes = DataRes.GroupBy(p => p.BKLAS)
                                           .Select(g => g.First())
                                           .ToList();
                
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    VCGLView = DataRes

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent LoadServiceGroupLongDesc()
        {
            List<T023LongDesc> DataResult = new List<T023LongDesc>();
            try
            {
                var result = (from a in T023
                             join b in SMWorkflowConfig on a.MATKL equals b.MaterialGroup into ab
                             from subb in ab.DefaultIfEmpty()
                             select new
                             {
                                 MATKL = a.MATKL,
                                 Description = a.Description,
                                 Category = a.Category,
                                 CEG = subb.CEG,
                                 SourcingLead = subb.SourcingLead,
                                 BuyerSCCP = subb.BuyerSCCP,
                                 ValuationClass = subb.ValuationClass
                             }).ToList();

                foreach (var a in result)
                {
                    T023LongDesc t023ld = new T023LongDesc()
                    {
                        MATKL = a.MATKL,
                        Description = a.Description,
                        Category = a.Category,
                        CEG = a.CEG,
                        SourcingLead = a.SourcingLead,
                        BuyerSCCP = a.BuyerSCCP,
                        ValuationClass = a.ValuationClass
                    };
                    DataResult.Add(t023ld);
                }

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListT023LongDesc = DataResult
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message

                };
                return Return;
            }
        }
    }
}
