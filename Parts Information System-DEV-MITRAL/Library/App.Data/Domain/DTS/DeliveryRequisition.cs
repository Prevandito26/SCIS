using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain
{
    [Table("dbo.DeliveryRequisition")]
    public class DeliveryRequisition
    {
        public long ID { get; set; }

        [StringLength(100)] public string KeyCustom { get; set; }

        [StringLength(500)] public string Model { get; set; }

        [StringLength(100)] public string Origin { get; set; }

        [StringLength(500)] public string SerialNumber { get; set; }

        [StringLength(500)] public string Batch { get; set; }

        [StringLength(50)] public string RefNoType { get; set; }

        [StringLength(50)] public string RefNo { get; set; }


        [StringLength(50)] public string ReqID { get; set; }

        [StringLength(255)] public string ReqName { get; set; }

        [StringLength(16)] public string ReqHp { get; set; }

        [StringLength(50)] public string Sales1ID { get; set; }

        [StringLength(255)] public string Sales1Name { get; set; }

        [StringLength(16)] public string Sales1Hp { get; set; }

        [StringLength(50)] public string Sales2ID { get; set; }

        [StringLength(255)] public string Sales2Name { get; set; }

        [StringLength(16)] public string Sales2Hp { get; set; }

        [StringLength(500)] public string SalesEmailAdditional { get; set; }

        [StringLength(50)] public string CustID { get; set; }

        [StringLength(255)] public string CustName { get; set; }

        [StringLength(255)] public string CustAddress { get; set; }

        [StringLength(255)] public string Kecamatan { get; set; }

        [StringLength(255)] public string Kabupaten { get; set; }

        [StringLength(255)] public string Province { get; set; }

        [StringLength(100)] public string PicName { get; set; }

        [StringLength(100)] public string PicEmail { get; set; }

        [StringLength(16)] public string PicHP { get; set; }

        [StringLength(255)] public string PicName2 { get; set; }

        [StringLength(100)] public string PicEmail2 { get; set; }

        [StringLength(16)] public string PicHp2 { get; set; }

        [StringLength(255)] public string TermOfDelivery { get; set; }

        [StringLength(255)] public string SupportingOfDelivery { get; set; }

        [StringLength(255)] public string RejectNote { get; set; }

        [StringLength(255)] public string Incoterm { get; set; }

        public DateTime? ExpectedTimeLoading { get; set; }
        public DateTime? ExpectedTimeArrival { get; set; }
        public DateTime? ActualTimeDeparture { get; set; }
        public DateTime? ActualTimeArrival { get; set; }

        [StringLength(50)] public string Unit { get; set; }

        [StringLength(255)] public string Transportation { get; set; }

        [StringLength(255)] public string ModaTransport { get; set; }

        public bool PenaltyLateness { get; set; }

        [StringLength(50)] public string SoNo { get; set; }

        public DateTime? SoDate { get; set; }

        [StringLength(50)] public string DoNo { get; set; }

        public DateTime? OdDate { get; set; }

        [StringLength(50)] public string DINo { get; set; }

        public DateTime? DIDate { get; set; }
        public string DIDateSAP { get; set; }

        [StringLength(50)] public string STONo { get; set; }

        public DateTime? STODate { get; set; }

        [StringLength(50)] public string STRNo { get; set; }

        public DateTime? STRDate { get; set; }

        [StringLength(50)] public string Status { get; set; }

        [StringLength(50)] public string Referrence { get; set; }

        [StringLength(255)] public string SupportingDocument { get; set; }

        [StringLength(255)] public string SupportingDocument1 { get; set; }

        [StringLength(255)] public string SupportingDocument2 { get; set; }

        [StringLength(255)] public string SupportingDocument3 { get; set; }

        [StringLength(255)] public string SupportingDocument4 { get; set; }

        [StringLength(255)] public string SupportingDocument5 { get; set; }

        public decimal? UnitDimWeight { get; set; }
        public decimal? UnitDimWidth { get; set; }
        public decimal? UnitDimLength { get; set; }
        public decimal? UnitDimHeight { get; set; }
        public decimal? UnitDimVol { get; set; }

        public bool? SendEmailToCkb { get; set; }
        public bool? ReRouted { get; set; }
        public long? PickUpStatusId { get; set; }

        // TU WAREHOUSE
        public bool? SendEmailToCakung { get; set; }
        public bool? SendEmailToBalikPapan { get; set; }
        public bool? SendEmailToMakasar { get; set; }
        public bool? SendEmailToSurabaya { get; set; }

        public bool? SendEmailToBanjarMasin { get; set; }

        //public bool? SendEmailToPalembang { get; set; }
        //public bool? SendEmailToPekanBaru { get; set; }
        public bool? SendEmailToCileungsi { get; set; }

        //CKB
        //public bool? SendEmailToCkbAllArea { get; set; }
        //public bool? SendEmailToCKBCakung { get; set; }
        public bool? SendEmailToCkbSurabaya { get; set; }
        public bool? SendEmailToCkbMakassar { get; set; }
        public bool? SendEmailToCkbCakungStandartKit { get; set; }
        public bool? SendEmailToCkbBalikpapan { get; set; }
        public bool? SendEmailToCkbBanjarmasin { get; set; }
        public bool? SendEmailToCkbPontianak { get; set; }


        //TU SERVICE
        public bool? SendEmailToServiceTUPalembang { get; set; }
        public bool? SendEmailToServiceTUJambi { get; set; }
        public bool? SendEmailToServiceTUBengkulu { get; set; }
        public bool? SendEmailToServiceTUTanjungEnim { get; set; }
        public bool? SendEmailToServiceTUMedan { get; set; }
        public bool? SendEmailToServiceTUPadang { get; set; }
        public bool? SendEmailToServiceTUPekanBaru { get; set; }

        public bool? SendEmailToServiceTUBangkaBelitung { get; set; }
        public bool? SendEmailToServiceTUBandarLampung { get; set; }
        public bool? SendEmailToServiceTUBSD { get; set; }
        public bool? SendEmailToServiceTUSurabaya { get; set; }
        public bool? SendEmailToServiceTUManado { get; set; }
        public bool? SendEmailToServiceTUJayapura { get; set; }

        public bool? SendEmailToServiceTUSamarinda { get; set; }
        public bool? SendEmailToServiceTUBalikpapan { get; set; }
        public bool? SendEmailToServiceTUMakassar { get; set; }
        public bool? SendEmailToServiceTUSemarang { get; set; }


        public bool? SendEmailToServiceTUSangatta { get; set; }
        public bool? SendEmailToServiceTUKendari { get; set; }
        public bool? SendEmailToServiceTUMeulaboh { get; set; }

        public bool? SendEmailToServiceTUAmbon { get; set; }
        public bool? SendEmailToServiceTUGorontalo { get; set; }
        public bool? SendEmailToServiceTUGosowong { get; set; }
        public bool? SendEmailToServiceTUMerauke { get; set; }
        public bool? SendEmailToServiceTUSorong { get; set; }
        public bool? SendEmailToServiceTUKualaKencana { get; set; }
        public bool? SendEmailToServiceTUManokwari { get; set; }
        public bool? SendEmailToServiceTUNabire { get; set; }
        public bool? SendEmailToServiceTUPalu { get; set; }
        public bool? SendEmailToServiceTUSoroako { get; set; }
        public bool? SendEmailToServiceTUTernate { get; set; }
        public bool? SendEmailToServiceTUTimika { get; set; }
        public bool? SendEmailToServiceTUBatuhijau { get; set; }
        public bool? SendEmailToServiceTUDenpasar { get; set; }
        public bool? SendEmailToServiceTUKupang { get; set; }
        public bool? SendEmailToServiceTUMataram { get; set; }
        public bool? SendEmailToServiceTUBengalon { get; set; }
        public bool? SendEmailToServiceTUBontang { get; set; }
        public bool? SendEmailToServiceTULati { get; set; }
        public bool? SendEmailToServiceTUMelak { get; set; }
        public bool? SendEmailToServiceTUSepari { get; set; }
        public bool? SendEmailToServiceTUTarakan { get; set; }
        public bool? SendEmailToServiceTUTjRedeb { get; set; }
        public bool? SendEmailToServiceTUBandaAceh { get; set; }

        public bool? SendEmailToServiceTUBanjarmasin { get; set; }
        public bool? SendEmailToServiceTUBatuKajang { get; set; }
        public bool? SendEmailToServiceTUBatulicin { get; set; }
        public bool? SendEmailToServiceTUPontianak { get; set; }
        public bool? SendEmailToServiceTUMuaraTeweh { get; set; }
        public bool? SendEmailToServiceTUPangkalanBun { get; set; }
        public bool? SendEmailToServiceTURantau { get; set; }
        public bool? SendEmailToServiceTUSatui { get; set; }
        public bool? SendEmailToServiceTUTanjung { get; set; }

        public bool? SendEmailToServiceTULubukLinggau { get; set; }
        public bool? SendEmailToServiceTUPrabumulih { get; set; }
        public bool? SendEmailToServiceTUBandung { get; set; }
        public bool? SendEmailToServiceTUBatam { get; set; }
        public bool? SendEmailToServiceTUCilegon { get; set; }
        public bool? SendEmailToServiceTUCirebon { get; set; }
        public bool? SendEmailToServiceTUKarimun { get; set; }

        public string RequestNotes { get; set; }
        public string SendEmailNotes { get; set; }


        //Field Revised
        //public bool? FieldDestination { get; set; }
        //public bool? FieldSubDistrict { get; set; }
        //public bool? FieldDistrict { get; set; }
        //public bool? FieldProvince { get; set; }
        //public bool? FieldAttachment { get; set; }


        [StringLength(50)] public string ActivityTracking { get; set; }

        [StringLength(50)] public string StatusTracking { get; set; }

        public bool? ForceComplete { get; set; }
        public bool? IsDemob { get; set; }

        [NotMapped] public DateTime? EstTimeDeparture { get; set; }

        [NotMapped] public string SIONumber { get; set; }

        [NotMapped] public string OperatorID { get; set; }

        [NotMapped] public string OperatorName { get; set; }

        [NotMapped] public string OperatorHp { get; set; }
        [NotMapped] public string VesselText { get; set; }

        [StringLength(50)] public string CreateBy { get; set; }

        public DateTime? CreateDate { get; set; }

        [StringLength(50)] public string UpdateBy { get; set; }

        public DateTime? UpdateDate { get; set; }

        public string AreaCoverage { get; set; }
        public string BranchManager { get; set; }
        public string Ppsr { get; set; }
        public string Pssr { get; set; }
        public string Scc { get; set; }
        public string Service { get; set; }
        public string BranchManagerEmail { get; set; }
        public string PpsrEmail { get; set; }
        public string PssrEmail { get; set; }
        public string SccEmail { get; set; }
        public string ServiceEmail { get; set; }
        public string OtherRecipients { get; set; }
        public string OtherRecipientsComplete { get; set; }
        public string ApprovalNotes { get; set; }
        public int? BranchManager_ID { get; set; }

        public bool? SendEmailToSumatera { get; set; }
        public bool? SendEmailToCkbSumatera { get; set; }
    }
}