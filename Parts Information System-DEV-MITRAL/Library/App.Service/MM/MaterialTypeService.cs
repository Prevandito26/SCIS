using App.Data;
using App.Data.Domain;
using App.Data.Domain.MM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.DTO;
using App.Data.DTO.MM;

namespace App.Service.MM
{
    public class MaterialTypeService :MMContext
    {
        public GeneralContent GetMaterialTypeNonTrading()
        {
            try
            {
                var Data = MaterialType.Select(es => new MaterialTypeDTO
                {
                    MaterialTypeID = es.MaterialTypeID,
                    Descriptions = es.Descriptions,
                    Jenis=es.Jenis
                }).Where(es=>es.Jenis=="Non Trading").ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMaterial = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message,
                    ListMaterial = null
                };
                return Return;
            }
        }
        public GeneralContent  GetMaterialTypeTrading()
        {
            try
            {
                var Data = MaterialType.Select(es => new MaterialTypeDTO
                {
                    MaterialTypeID=es.MaterialTypeID,
                    Descriptions=es.Descriptions,
                    Jenis=es.Jenis
                }).Where(es=>es.Jenis=="Trading").ToList();
                var Return = new GeneralContent()
                {
                    Error=false,
                    Message="OK",
                    ListMaterial=Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message,
                    ListMaterial = null
                };
                return Return;
            }
        }

        public GeneralContent GetMaterialCategory()
        {
            try
            {
                var Data = MaterialCategory.Select(es => new MaterialCategoryDTO
                {
                    MaterialCategoryID = es.MaterialCategoryID,
                    Descriptions = es.Descriptions
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMaterialCategory = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message,
                    ListMaterialCategory = null
                };
                return Return;
            }
        }

        public GeneralContent GetItemCategoryGroup()
        {
            try
            {
                var Data = MMItemCategoryGroup.Select(es => new MMItemCategoryGroupDTO
                {
                    ID=es.ID,
                    Prefix=es.Prefix,
                    Descriptions=es.Descriptions
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                     ListItemCategoryGroup= Data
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

        public GeneralContent GetMMPlant()
        {
            try
            {
                var Data = MMPlant.Select(es => new MMPlantDTO
                {
                   PlantCode=es.PlantCode,
                   Name1=es.Name1,
                   Name2=es.Name2,
                   HouseNumberandStreet=es.HouseNumberandStreet,
                   PostCode=es.PostCode,
                   City=es.City,
                   CTR=es.CTR,
                   CTRName=es.CTRName,
                   RG=es.RG,
                   Descriptions=es.Descriptions,
                   Addresss=es.Addresss

                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMMPlant = Data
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
