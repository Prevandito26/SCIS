using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.Domain.MM;
using App.Data.DTO;
using App.Data.DTO.EMP;
using App.Data.DTO.MM;
using App.Data.DTO.SM;


namespace App.Data.Domain.ESM
{
    public class GeneralResponses : Data.Domain.MM.GeneralResponses
    {

    }

    public class GeneralContent : Data.Domain.MM.GeneralContent
    {
        public List<SMReportView> ListReportView { get; set; }
        public List<SMRequestHeaderViewDTO> ListSMHeaderView { get; set; }
        public List<T362> ListT362View { get; set; }
        public List<DTO.SM.VCGLDTO> VCGLView { get; set; }
        public SMRequestHeaderViewDTO DataSMHeaderView { get; set; }
        public SMRequestDetailDTO SMDetail { get; set; }
        public SMRequestDetail DataSMRequestDetail { get; set; }
        public List<SplitEmailDisposisi> ListDisposisiSourcing { get; set; }
        public ResponseMail MailNotification { get; set; }
        public SMDashboardReportDTO DataDashboard { get; set; }
        public List<SMRequestTrend> ListSMReqTrend { get; set; }
        public List<SMDeletionNonRequestDTO> ListSMDeletionNonRequestDTO { get;set; }
        public SMDeletionNonRequestDTO DetailSMDeletionNonRequestDTO { get; set; }
        public SMViewSAPModifyLogDTO DataSMSAPModify { get; set; }
        public AvailabilitySMDTO SMNonRequest { get; set; }
        public List<T023LongDesc> ListT023LongDesc { get; set; }

        public class ResponseMail
        {
            public string Message { get; set; }
            public bool Error { get; set; }
        }


    }
}
