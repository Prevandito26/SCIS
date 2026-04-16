using App.Data;
using App.Data.Domain.MM;
using App.Data.DTO.MM;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.Domain.EMCS;
using System.Configuration;

namespace App.Service.MM
{
    public class SAPService : MMContext
    {
        public GeneralContent SearchT001W(string Query)
        {
            try
            {
                var Data = T001W.Select(es => new T001WDTO
                {
                    Id = es.Id,
                    WERKS = es.WERKS,
                    NAME1 = es.NAME1,
                    STRAS = es.STRAS,
                    ORT01 = es.ORT01
                }).AsQueryable().Where(es => es.WERKS.Contains(Query) || es.NAME1.Contains(Query) || es.STRAS.Contains(Query) || es.ORT01.Contains(Query))
                .ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListT001W = Data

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
                public GeneralContent GetT001W()
        {
            try
            {
                var Data = T001W.Select(es => new T001WDTO
                {
                    Id=es.Id,
                    WERKS=es.WERKS,
                    NAME1=es.NAME1,
                    STRAS=es.STRAS,
                    ORT01=es.ORT01
                }).AsQueryable().Take(300).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListT001W = Data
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
        public GeneralContent GetAcctAssmtGrpMat()
        {
            try
            {
                var Data = AccAssmtGrpMat.Select(es => new AccAssmtGrpMatDTO
                {
                    Id = es.Id,
                  Prefix=es.Prefix,
                  Descriptions=es.Descriptions
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListAcct = Data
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


        public GeneralContent GetCEPC()
        {
            try
            {
                var Data = CEPC.Select(es => new CEPCDTO
                {
                    Id = es.Id,
                   PRCTR=es.PRCTR,
                   MCTXT=es.MCTXT
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListCEPC= Data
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

        public GeneralContent GetESKN()
        {
            try
            {
                var Data = ESKN.Select(es => new ESKNDTO
                {
                    Id = es.Id,
                    SAKTO=es.SAKTO
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListESKN= Data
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
        public GeneralContent GetT024()
        {
            try
            {
                var Data = T024.Select(es => new T024DTO
                {
                    Id = es.Id,
                    EKGRP=es.EKGRP,
                    EKNAM=es.EKNAM
                }).AsQueryable().ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListT024 = Data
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
        public GeneralContent SearchT024(string Query)
        {
            try
            {
                var Data = T024.Select(es => new T024DTO
                {
                    Id = es.Id,
                    EKGRP = es.EKGRP,
                    EKNAM = es.EKNAM
                }).AsQueryable().Where(es=>es.EKGRP.Contains(Query) || es.EKNAM.Contains(Query)).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListT024 = Data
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
        public GeneralContent GetLFA1()
        {
            try
            {
                var Data = LFA1.Select(es => new LFA1DTO
                {
                    Id = es.Id,
                    EMNFR=es.EMNFR
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListLFA1 = Data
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

        public string GetConstring()
        {
            //var connectionString = "Server=tuazvmdb01.tu.tmt.co.id;Database=Proc_PR_MM_SM;User Id=v.sisi;Password=V.SISI12345;";
            var connectionString = ConfigurationManager.ConnectionStrings["MMConnection"];
            return connectionString.ConnectionString;
        }

        public GeneralContent GeTMARASP()
        {
            try
            {
                var ListData = new List<MARADTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetMara", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;

                    // execute the command
                    using (SqlDataReader rdr =  cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MARADTO();
                            DataResult.Id =Convert.ToInt64(rdr["Id"].ToString());
                            DataResult.MATNR = rdr["MATNR"].ToString();
                            DataResult.MFRPN = rdr["MFRPN"].ToString();
                            DataResult.XCHPF = rdr["XCHPF"].ToString();
                            DataResult.MEINS = rdr["MEINS"].ToString();
                       
                            ListData.Add(DataResult);
                        }
                    }
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        ListMARA = ListData
                    };
                    return Return;
                }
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



        public GeneralContent GetAvailabilityMM(string Description)
        {
            try
            {
                var ListData = new List<AvailabilityMMDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetAvailabilityMaterialMaster", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SqlDescriptions = new SqlParameter("@Descriptions", Description);
                    cmd.Parameters.Add(SqlDescriptions);

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new AvailabilityMMDTO();
                            DataResult.Id = Convert.ToInt64(rdr["Id"].ToString());
                            DataResult.MATNR = rdr["MATNR"].ToString();
                            DataResult.MAKTG = rdr["MAKTG"].ToString();
                            DataResult.MEINS = rdr["MEINS"].ToString();
                            DataResult.WERKS = rdr["WERKS"].ToString();
                            DataResult.LVORM = rdr["Status"].ToString();
                            ListData.Add(DataResult);
                        }
                    }
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Code = 200,
                        Message = "OK",
                        ListAvailabilityMMDTO = ListData.Select(es=>new AvailabilityMMDTO
                        {
                            Id=es.Id,
                            MATNR=es.MATNR,
                            MAKTG=es.MAKTG,
                            MEINS=es.MEINS,
                            WERKS=es.WERKS,
                            LVORM=es.LVORM
                        }).Distinct().ToList()
                    };
                    return Return;
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Code=500,
                    Message = ex.Message
                };
                return Return;

            }
        }

        public GeneralContent GetAvailabilitySM(string Description)
        {
            try
            {
                var ListData = new List<App.Data.DTO.SM.AvailabilitySMDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("SP_GetAvailabilitySM", conn);

                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SqlDescriptions = new SqlParameter("@Descriptions", Description);
                    cmd.Parameters.Add(SqlDescriptions);

                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new App.Data.DTO.SM.AvailabilitySMDTO();
                            DataResult.SAPSMNo = rdr["SAPSMNo"].ToString();
                            DataResult.ReqDesc = rdr["ReqDesc"].ToString();
                            DataResult.UOM = rdr["UOM"].ToString();
                            DataResult.Status = rdr["Status"].ToString();
                            DataResult.ServiceCode = rdr["ServiceCode"].ToString();
                            DataResult.ServiceDesc = rdr["ServiceDesc"].ToString();
                            DataResult.VClassCode = rdr["VClassCode"].ToString();
                            DataResult.VClassDesc = rdr["VClassDesc"].ToString();
                            ListData.Add(DataResult);
                        }
                    }
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Code = 200,
                        Message = "OK",
                        ListAvailabilitySMDTO = ListData.Select(es => new App.Data.DTO.SM.AvailabilitySMDTO
                        {
                                SAPSMNo = es.SAPSMNo,
                                ReqDesc = es.ReqDesc,
                                UOM = es.UOM,
                                Status = es.Status,
                                ServiceCode = es.ServiceCode,
                                ServiceDesc = es.ServiceDesc,
                                VClassCode = es.VClassCode,
                                VClassDesc = es.VClassDesc
                            }
                        ).Distinct().ToList()
                    };
                    return Return;
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Code = 500,
                    Message = ex.Message
                };
                return Return;

            }
        }

        public GeneralContent GetNewAvailabilityMM(string Description)
        {
            try
            {
                var ListData = new List<NewAvailabilityMMDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("SearchMMMaterialNumber", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SqlDescriptions = new SqlParameter("@ParamDescriptions", Description);
                    cmd.Parameters.Add(SqlDescriptions);

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new NewAvailabilityMMDTO();
                            DataResult.Id = Convert.ToInt64(rdr["SCIS_ID"].ToString());
                            DataResult.SAPMMNumber = rdr["SAPMMNumber"].ToString();
                            DataResult.HeaderDescriptions = rdr["HeaderDescriptions"].ToString();
                            DataResult.MaterialGroup = rdr["MaterialGroup"].ToString();
                            DataResult.Deskripsi = rdr["Deskripsi"].ToString();
                            DataResult.MSEHI = rdr["MSEHI"].ToString();
                            DataResult.UOM = rdr["UOM"].ToString();
                            DataResult.LVORM = rdr["MMStatus"].ToString();
                            DataResult.ValuationClass = rdr["ValuationClass"].ToString();
                            DataResult.PlantCode = rdr["PlantCode"].ToString();
                            DataResult.DetailDescriptions= rdr["DetailDescriptions"].ToString();
                            DataResult.JenisRequest = rdr["JenisRequest"].ToString();

                            ListData.Add(DataResult);
                        }
                    }
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Code = 200,
                        Message = "OK",
                        NewListAvailabilityMMDTO =ListData
                    };
                    return Return;
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Code = 500,
                    Message = ex.Message
                };
                return Return;

            }
        }
        public GeneralContent GetSPValuation()
        {
            try
            {
                var ListData = new List<T025TDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetT025TSP", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new T025TDTO();
                            DataResult.Id =Convert.ToInt32(rdr["Id"].ToString());
                            DataResult.BKLAS = rdr["BKLAS"].ToString();
                            DataResult.BKBEZ = rdr["BKBEZ"].ToString();

                            ListData.Add(DataResult);
                        }
                    }
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        ListT025T = ListData
                    };
                    return Return;
                }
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
        public GeneralContent GetT137SP()
        {
            try
            {
                var ListData = new List<T137DTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetT137", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new T137DTO();
                            DataResult.Id = Convert.ToInt64(rdr["Id"].ToString());
                            DataResult.MBRSH = rdr["MBRSH"].ToString();
                          

                            ListData.Add(DataResult);
                        }
                    }
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        ListIndustrySector = ListData
                    };
                    return Return;
                }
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
        public GeneralContent GeTMARA()
        {
            try
            {
                var Data = MARA.AsQueryable().Select(es => new MARADTO
                {
                    Id = es.Id,
                    MATNR=es.MATNR,
                    MFRPN=es.MFRPN,
                    XCHPF=es.XCHPF,
                    MEINS=es.MEINS
                }).Take(5).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMARA = Data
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

        public GeneralContent SearchMARA(string Query)
        {
            try
            {
                var DataQuery = MARA.AsQueryable();

                var Data = MARA.Select(es => new MARADTO
                {
                    Id = es.Id,
                    MATNR = es.MATNR,
                    MFRPN = es.MFRPN,
                    XCHPF = es.XCHPF,
                    MEINS = es.MEINS
                }).Where(es=>es.MATNR.Contains(Query)||es.MFRPN.Contains(Query)||es.XCHPF.Contains(Query)
                || es.MEINS.Contains(Query)).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMARA = Data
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
        public GeneralContent GetMatGroupNonTrading(string ValuationClass)
        {
            try
            {
                if (String.IsNullOrEmpty(ValuationClass))
                {
                    var Data = MMWorkflowConfig.Select(es => new ViewWorkflowMaterialGroupDTO
                    {
                        MaterialGroup = es.MaterialGroup,
                        Descriptions = es.Descriptions,
                        CEG = es.CEG,
                        SourcingLead = es.SourcingLead,
                        BuyerSCCP = es.BuyerSCCP,
                        ValuationClass=es.ValuationClass
                    }


                    ).Where(es => es.ValuationClass == null).ToList();
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        ViewListMatGroup = Data
                    };
                    return Return;
                }
                else
                {
                    var CheckVC = MMWorkflowConfig.Where(es => es.ValuationClass == ValuationClass).Any();
                    if(CheckVC==true)
                    {
                        var Data = MMWorkflowConfig.Select(es => new ViewWorkflowMaterialGroupDTO
                        {
                            MaterialGroup = es.MaterialGroup,
                            Descriptions = es.Descriptions,
                            CEG = es.CEG,
                            SourcingLead = es.SourcingLead,
                            BuyerSCCP = es.BuyerSCCP,
                            ValuationClass = es.ValuationClass
                        }


                 ).Where(es => es.ValuationClass == ValuationClass).ToList();
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK",
                            ViewListMatGroup = Data
                        };
                        return Return;
                    }
                    else
                    {
                        var Data = MMWorkflowConfig.Select(es => new ViewWorkflowMaterialGroupDTO
                        {
                            MaterialGroup = es.MaterialGroup,
                            Descriptions = es.Descriptions,
                            CEG = es.CEG,
                            SourcingLead = es.SourcingLead,
                            BuyerSCCP = es.BuyerSCCP,
                            ValuationClass = es.ValuationClass
                        }


                        ).Where(es => es.ValuationClass == null).ToList();
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK",
                            ViewListMatGroup = Data
                        };
                        return Return;

                    }

                }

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

                public GeneralContent GeTT023NonTrading()
        {
            try
            {
                var Data = T023.Select(es => new T023DTO
                {
                    Id = es.Id,
                    MATKL = es.MATKL,
                    Description = es.Description,
                    Category = es.Category
                }).AsQueryable().Where(es=>es.Category=="Non Trading" || es.Category=="Trading").ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListT023 = Data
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
        public GeneralContent GeTT023Trading()
        {
            try
            {
                var Data = T023.Select(es => new T023DTO
                {
                    Id = es.Id,
                   MATKL=es.MATKL,
                   Description=es.Description,
                   Category=es.Category
                }).AsQueryable().Where(es=>es.Category=="Trading").ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListT023 = Data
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
            public GeneralContent GetT006()
        {
            try
            {
                var Data = T006.Select(es => new T006DTO
                {
                    Id = es.Id,
                   MSEHI=es.MSEHI,
                   TEXT=es.TEXT
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListT006 = Data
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
