using App.Data;
using App.Data.Domain;
using App.Data.Domain.MM;
using App.Data.Domain.PR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.DTO;
using App.Data.DTO.EMP;

namespace App.Service.EMP
{
    public class EMPService : EmployeeMasterContext
    {
        public GeneralContent GetEmployeeLogon(string Email)
        {
            try
            {
                var Data = EmployeeMaster.Select(es => new EmployeeMasterDTO
                {
                   Employee_Id=es.Employee_Id,
                   //Superior_ID=es.Superior_ID,
                   Employee_Name=es.Employee_Name,
                   Email=es.Email,
                   Branch_Id=es.Branch_Id,
                   Business_Area=es.Business_Area,
                   Business_Area_Desc=es.Business_Area_Desc,
                   SAP_User_ID=es.SAP_User_ID,
                   Department_Id=es.Department_Id,
                   Department_Name=es.Department_Name,
                   Location_Id=es.Location_Id,
                   Location_Name=es.Location_Name,
                   WorkflowRole=es.WorkflowRole
                }).Where(es=>es.Email.TrimStart()==Email.TrimStart()).FirstOrDefault();

                //var GetSuperiorName = EmployeeMaster.Where(es => es.Employee_Id == Data.Superior_ID).FirstOrDefault();
                //Data.SuperiorName = GetSuperiorName.Employee_Name;


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    Employee = Data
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
