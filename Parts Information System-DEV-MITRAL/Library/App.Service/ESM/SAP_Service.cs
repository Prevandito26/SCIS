using App.Data;
using App.Data.Domain.MM;
using App.Data.DTO.MM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.ESM
{
    public class SAP_Service : MMContext
    {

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
                }).ToList();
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
        //public GeneralContent GetAcctAssmtGrpMat()
        //{
        //    try
        //    {
        //        var Data = AccAssmtGrpMat.Select(es => new AccAssmtGrpMatDTO
        //        {
        //            Id = es.Id,
        //          Prefix=es.Prefix,
        //          Descriptions=es.Descriptions
        //        }).ToList();
        //        var Return = new GeneralContent()
        //        {
        //            Error = false,
        //            Message = "OK",
        //            ListAcct = Data
        //        };
        //        return Return;
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContent()
        //        {
        //            Error = true,
        //            Message = ex.Message

        //        };
        //        return Return;
        //    }
        //}


        public GeneralContent GetCEPC()
        {
            try
            {
                var Data = CEPC.Select(es => new CEPCDTO
                {
                    Id = es.Id,
                   PRCTR=es.PRCTR,
                   MCTXT=es.MCTXT
                }).Take(200).ToList();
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

        //public GeneralContent GetESKN()
        //{
        //    try
        //    {
        //        var Data = ESKN.Select(es => new ESKNDTO
        //        {
        //            Id = es.Id,
        //            SAKTO=es.SAKTO
        //        }).Take(200).ToList();
        //        var Return = new GeneralContent()
        //        {
        //            Error = false,
        //            Message = "OK",
        //            ListESKN= Data
        //        };
        //        return Return;
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContent()
        //        {
        //            Error = true,
        //            Message = ex.Message

        //        };
        //        return Return;
        //    }
        //}        //public GeneralContent GetESKN()
        //{
        //    try
        //    {
        //        var Data = ESKN.Select(es => new ESKNDTO
        //        {
        //            Id = es.Id,
        //            SAKTO=es.SAKTO
        //        }).Take(200).ToList();
        //        var Return = new GeneralContent()
        //        {
        //            Error = false,
        //            Message = "OK",
        //            ListESKN= Data
        //        };
        //        return Return;
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContent()
        //        {
        //            Error = true,
        //            Message = ex.Message

        //        };
        //        return Return;
        //    }
        //}
        public GeneralContent GetT024()
        {
            try
            {
                var Data = T024.Select(es => new T024DTO
                {
                    Id = es.Id,
                    EKGRP=es.EKGRP,
                    EKNAM=es.EKNAM
                }).ToList();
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

        public GeneralContent GeTMARA()
        {
            try
            {
                var Data = MARA.Select(es => new MARADTO
                {
                    Id = es.Id,
                    MATNR=es.MATNR,
                    MFRPN=es.MFRPN,
                    XCHPF=es.XCHPF,
                    MEINS=es.MEINS
                }).Take(300).ToList();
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

        //public GeneralContent GeTT023()
        //{
        //    try
        //    {
        //        var Data = T023.Select(es => new T023DTO
        //        {
        //            Id = es.Id,
        //           MATKL=es.MATKL,
        //           Description=es.Description,
        //           Category=es.Category
        //        }).Take(300).ToList();
        //        var Return = new GeneralContent()
        //        {
        //            Error = false,
        //            Message = "OK",
        //            ListT023 = Data
        //        };
        //        return Return;
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContent()
        //        {
        //            Error = true,
        //            Message = ex.Message

        //        };
        //        return Return;
        //    }
        //}
            public GeneralContent GetT006()
        {
            try
            {
                var Data = T006.Select(es => new T006DTO
                {
                    Id = es.Id,
                   MSEHI=es.MSEHI,
                   TEXT =es.TEXT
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
