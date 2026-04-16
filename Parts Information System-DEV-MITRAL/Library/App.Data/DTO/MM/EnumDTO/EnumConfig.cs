using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM.EnumDTO
{
    public enum EnumConfig
    {
       BadRequest= 400,
       ErrorServer =  500,
       Forbidden=301
      
    }

    public class TypeMM
    {
        public int Id { get; set; }
        public string Tipe { get; set; }
    }
    public class ClassConfig
    {
        public string UrlProd = ConfigurationManager.AppSettings["UrlProd"];
        public string GetUrlApproverView()
        {
            var Data = ConfigurationManager.AppSettings["UrlApproverView"];

            return Data;
        }
        public string GetUrlRequestNonTrading()
        {
            var Data = UrlProd + "/EMM/MMREQUESTnonTrading";

            return Data;
        }
        public string GetUrlCompletedList()
        {
            var Data = UrlProd + "/EMM/MMCompletedList";

            return Data;
        }
        public List<TypeMM> TipeMM()
        {
            var Data = new List<TypeMM>
            {
                                new TypeMM{Id=0, Tipe="*"},
                new TypeMM{Id=1, Tipe="Non Trading"},
            new TypeMM { Id=2,Tipe = "Trading" },
            new TypeMM{Id=3, Tipe="Deletion Non Trading"},
            new TypeMM { Id=4,Tipe = "UnDeletion Non Trading" },
            new TypeMM{Id=5, Tipe="Modify Non Trading"},
            new TypeMM { Id=6,Tipe = "Deletion SAP" },
            new TypeMM{Id=7, Tipe="UnDeletion SAP"},
            new TypeMM { Id=8,Tipe = "Extend SAP" }
            };
            return Data.OrderBy(x=>x.Id).ToList();
           
           
        }
        public bool IsTrue()
        {
            return true;
        }
        public bool IsFalse()
        {
            return false;
        }
        public string OK()
        {
            return "OK";
        }
        public string Error()
        {
            return "Error";
        }

    }
}
