using App.Data.Domain;
using App.Data.DTO.IW;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace App.Service.InvoiceWarehouse
{
    public class EmailAutomationHelper : IEmailAutomationHelper
    {
        private readonly InvoiceWarehouseContext _context;

        public EmailAutomationHelper(InvoiceWarehouseContext context)
        {
            _context = context;
        }

        public List<EmailAutomationDTO> GetList()
        {
            var datas = _context.EmailAutomations.Where(x => x.IsActive).ToList();
            var mapper = Mapper.Map<List<EmailAutomationDTO>>(datas);
            return mapper;
        }

        public EmailAutomationDTO GetById(int id)
        {
            var datas = _context.EmailAutomations.FirstOrDefault(x => x.ID == id);
            var mapper = Mapper.Map<EmailAutomationDTO>(datas);
            return mapper;
        }

        public bool Update(EmailAutomationDTO param)
        {
            try
            {
                var data = _context.EmailAutomations.FirstOrDefault(x => x.ID == param.ID);
                if (data == null) return false;
                data.Name = param?.Name;
                data.Subject = param?.Subject;
                data.Body = param?.Body;
                data.RepeatAt = param?.RepeatAt ?? 0;
                data.UpdatedBy = param?.UpdatedBy;
                data.UpdatedDate = DateTime.Now;
                _context.SaveChanges();
                return true;
            }catch (Exception)
            {
                return false;
            }
        }
    }
}