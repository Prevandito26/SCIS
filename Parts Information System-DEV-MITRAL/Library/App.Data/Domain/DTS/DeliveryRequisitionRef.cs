using System;
using System.Collections.Generic;
using System.Web;

namespace App.Data.Domain
{
    public class DeliveryRequisitionRef
    {
        public long ID { get; set; }
        public string RefType { get; set; }
        public string KeyCustom { get; set; }
        public string Origin { get; set; }
        public string RefNoType { get; set; }
        public string RefNo { get; set; }
        public string RefNoDateString { get; set; }
        public string ReqID { get; set; }
        public string Sales1ID { get; set; }
        public string Sales2ID { get; set; }
        public string ReqName { get; set; }
        public string ReqHp { get; set; }
        public string Sales1Name { get; set; }
        public string Sales1Hp { get; set; }
        public string Sales2Name { get; set; }
        public string Sales2Hp { get; set; }
        public string SalesEmailAdditional { get; set; }
        public string CustID { get; set; }
        public string CustName { get; set; }
        public string CustAddress { get; set; }
        public string Kecamatan { get; set; }
        public string Kabupaten { get; set; }
        public string Province { get; set; }
        public string ProvinsiId { get; set; }
        public string KabupatenId { get; set; }
        public string KecamatanId { get; set; }
        public string PicName { get; set; }
        public string PicEmail { get; set; }
        public string PicHP { get; set; }
        public string PicName2 { get; set; }
        public string PicEmail2 { get; set; }
        public string PicHp2 { get; set; }
        public string TermOfDelivery { get; set; }
        public string SupportingOfDelivery { get; set; }
        public string RejectNote { get; set; }
        public string Incoterm { get; set; }
        public string NewCustID { get; set; }
        public string NewCustName { get; set; }
        public string NewCustAddress { get; set; }
        public string NewPicName { get; set; }
        public string NewPicHP { get; set; }

        public DateTime? ExpectedTimeLoading { get; set; }
        public DateTime? ExpectedTimeArrival { get; set; }
        public DateTime? ActualTimeDeparture { get; set; }
        public DateTime? ActualTimeArrival { get; set; }

        public string Unit { get; set; }
        public string Transportation { get; set; }
        public string ModaTransport { get; set; }
        public string VendorName { get; set; }
        public bool PenaltyLateness { get; set; }
        public string SoNo { get; set; }
        public DateTime? SoDate { get; set; }
        public string DoNo { get; set; }
        public DateTime? OdDate { get; set; }
        public string DINo { get; set; }
        public DateTime? DIDate { get; set; }
        public string DIDateSAP { get; set; }
        public string STONo { get; set; }
        public DateTime? STODate { get; set; }
        public string STRNo { get; set; }
        public DateTime? STRDate { get; set; }
        public string Status { get; set; }
        public string Referrence { get; set; }
        public string SupportingDocument { get; set; }
        public string SupportingDocument1 { get; set; }
        public string SupportingDocument2 { get; set; }
        public string SupportingDocument3 { get; set; }
        public string SupportingDocument4 { get; set; }
        public string SupportingDocument5 { get; set; }
        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public string UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }

        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string Batch { get; set; }
        public int Checked { get; set; }
        public int Selectable { get; set; }

        public long ItemId { get; set; }
        public string RefNoStatus { get; set; }
        public DateTime? RefNoDate { get; set; }
        public decimal? UnitDimWeight { get; set; }
        public decimal? UnitDimWidth { get; set; }
        public decimal? UnitDimLength { get; set; }
        public decimal? UnitDimHeight { get; set; }
        public decimal? UnitDimVol { get; set; }
        public bool? SendEmailToCkb { get; set; }
        public bool? ReRouted { get; set; }
        public bool? SendEmailToCakung { get; set; }
        public bool? SendEmailToSumatera { get; set; }
        public bool? SendEmailToBalikPapan { get; set; }
        public bool? SendEmailToMakasar { get; set; }
        public bool? SendEmailToSurabaya { get; set; }
        public bool? SendEmailToBanjarMasin { get; set; }
        public bool? SendEmailToPalembang { get; set; }
        public bool? SendEmailToPekanBaru { get; set; }
        public bool? SendEmailToCkbAllArea { get; set; }
        public bool? SendEmailToCKBCakung { get; set; }
        public bool? SendEmailToCkbSurabaya { get; set; }
        public bool? SendEmailToCkbMakassar { get; set; }
        public bool? SendEmailToCkbCakungStandartKit { get; set; }
        public bool? SendEmailToCkbBalikpapan { get; set; }
        public bool? SendEmailToCkbBanjarmasin { get; set; }
        public bool? SendEmailToCkbPontianak { get; set; }
        public bool? SendEmailToCkbSumatera { get; set; }
        public bool? SendEmailToCileungsi { get; set; }
        public bool? SendEmailToServiceTUPalembang { get; set; }
        public bool? SendEmailToServiceTUPekanBaru { get; set; }
        public bool? SendEmailToServiceTUJambi { get; set; }
        public bool? SendEmailToServiceTUBengkulu { get; set; }
        public bool? SendEmailToServiceTUTanjungEnim { get; set; }
        public bool? SendEmailToServiceTUMedan { get; set; }
        public bool? SendEmailToServiceTUPadang { get; set; }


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

        public bool? SendEmailToServiceTUPontianak { get; set; }
        public bool? SendEmailToServiceTUBatulicin { get; set; }
        public bool? SendEmailToServiceTUBatuKajang { get; set; }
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
        public string ActivityTracking { get; set; }
        public string StatusTracking { get; set; }
        public bool? ForceComplete { get; set; }
        public bool? IsDemob { get; set; }
        public string formType { get; set; } = "I";

        public string SIONumber { get; set; }
        public string OperatorID { get; set; }
        public string OperatorName { get; set; }
        public string OperatorHp { get; set; }
        public DateTime? SIODate { get; set; }

        public List<DeliveryRequisitionUnit> detailUnits { get; set; }
        public List<DeliveryRequisitionAttachmentRef> deliveryRequisitionAttachmentRef { get; set; }
        public DateTime? ExpectedTimeDeparture { get; set; }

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
        public string Ddp { get; set; }
        public string ShipmentRoute { get; set; }
        public string OtherRecipients { get; set; }
        public string OtherRecipientsComplete { get; set; }
        public string ApprovalNotes { get; set; }
        public string VesselText { get; set; }
        public int? BranchManager_ID { get; set; }

        public DeliveryRequisition CastToDR()
        {
            var obj = new DeliveryRequisition
            {
                ID = Convert.ToInt64(ID),
                KeyCustom = KeyCustom,
                Model = Model,
                Origin = Origin,
                SerialNumber = SerialNumber,
                Batch = Batch,
                ReqID = ReqID,
                ReqName = ReqName,
                ReqHp = ReqHp,
                CustID = CustID,
                CustName = CustName,
                CustAddress = CustAddress,
                Kecamatan = Kecamatan,
                Kabupaten = Kabupaten,
                Province = Province,
                PicName = PicName,
                PicHP = PicHP,
                PicEmail = PicEmail,
                PicName2 = PicName2,
                PicEmail2 = PicEmail2,
                PicHp2 = PicHp2,
                TermOfDelivery = TermOfDelivery,
                Incoterm = Incoterm,
                SupportingOfDelivery = SupportingOfDelivery,
                Transportation = Transportation,
                ModaTransport = ModaTransport,

                PenaltyLateness = PenaltyLateness,
                ExpectedTimeLoading = ExpectedTimeLoading,
                ExpectedTimeArrival = ExpectedTimeArrival,
                ActualTimeDeparture = ActualTimeDeparture,
                ActualTimeArrival = ActualTimeArrival,
                RejectNote = RejectNote,
                SoNo = SoNo,
                DoNo = DoNo,
                OdDate = OdDate,
                Status = Status,
                Referrence = Referrence,
                CreateBy = CreateBy,
                CreateDate = CreateDate,
                UpdateBy = UpdateBy,
                UpdateDate = UpdateDate,
                Unit = Unit,
                DINo = DINo,
                RefNoType = RefNoType,
                RefNo = RefNo,
                SoDate = SoDate,
                STONo = STONo,
                STODate = STODate,
                DIDate = DIDate,
                DIDateSAP = DIDateSAP,
                STRNo = STRNo,
                SupportingDocument = SupportingDocument,
                SupportingDocument1 = SupportingDocument1,
                SupportingDocument2 = SupportingDocument2,
                SupportingDocument3 = SupportingDocument3,
                SupportingDocument4 = SupportingDocument4,
                SupportingDocument5 = SupportingDocument5,
                Sales1ID = Sales1ID,
                Sales1Name = Sales1Name,
                Sales1Hp = Sales1Hp,
                Sales2ID = Sales2ID,
                Sales2Name = Sales2Name,
                Sales2Hp = Sales2Hp,
                SalesEmailAdditional = SalesEmailAdditional,
                UnitDimWeight = UnitDimWeight,
                UnitDimWidth = UnitDimWidth,
                UnitDimLength = UnitDimLength,
                UnitDimHeight = UnitDimHeight,
                UnitDimVol = UnitDimVol,

                SendEmailToCkb = SendEmailToCkb,
                SendEmailToCakung = SendEmailToCakung,
                SendEmailToBalikPapan = SendEmailToBalikPapan,
                SendEmailToMakasar = SendEmailToMakasar,
                SendEmailToSurabaya = SendEmailToSurabaya,
                SendEmailToBanjarMasin = SendEmailToBanjarMasin,
                SendEmailToCileungsi = SendEmailToCileungsi,
                SendEmailToSumatera = SendEmailToSumatera,
                SendEmailToCkbSurabaya = SendEmailToCkbSurabaya,
                SendEmailToCkbMakassar = SendEmailToCkbMakassar,
                SendEmailToCkbCakungStandartKit = SendEmailToCkbCakungStandartKit,
                SendEmailToCkbBalikpapan = SendEmailToCkbBalikpapan,
                SendEmailToCkbBanjarmasin = SendEmailToCkbBanjarmasin,
                SendEmailToCkbPontianak = SendEmailToCkbPontianak,
                SendEmailToCkbSumatera = SendEmailToCkbSumatera,
                SendEmailToServiceTUPalembang = SendEmailToServiceTUPalembang,

                SendEmailToServiceTUJambi = SendEmailToServiceTUJambi,
                SendEmailToServiceTUBengkulu = SendEmailToServiceTUBengkulu,
                SendEmailToServiceTUTanjungEnim = SendEmailToServiceTUTanjungEnim,
                SendEmailToServiceTUMedan = SendEmailToServiceTUMedan,
                SendEmailToServiceTUPadang = SendEmailToServiceTUPadang,
                SendEmailToServiceTUPekanBaru = SendEmailToServiceTUPekanBaru,
                SendEmailToServiceTUBangkaBelitung = SendEmailToServiceTUBangkaBelitung,
                SendEmailToServiceTUBandarLampung = SendEmailToServiceTUBandarLampung,
                SendEmailToServiceTUBSD = SendEmailToServiceTUBSD,
                SendEmailToServiceTUSurabaya = SendEmailToServiceTUSurabaya,
                SendEmailToServiceTUManado = SendEmailToServiceTUManado,
                SendEmailToServiceTUJayapura = SendEmailToServiceTUJayapura,
                SendEmailToServiceTUSorong = SendEmailToServiceTUSorong,
                SendEmailToServiceTUSamarinda = SendEmailToServiceTUSamarinda,
                SendEmailToServiceTUBalikpapan = SendEmailToServiceTUBalikpapan,
                SendEmailToServiceTUMakassar = SendEmailToServiceTUMakassar,
                SendEmailToServiceTUSemarang = SendEmailToServiceTUSemarang,
                SendEmailToServiceTUPontianak = SendEmailToServiceTUPontianak,

                SendEmailToServiceTUSangatta = SendEmailToServiceTUSangatta,
                SendEmailToServiceTUKendari = SendEmailToServiceTUKendari,
                SendEmailToServiceTUMeulaboh = SendEmailToServiceTUMeulaboh,

                SendEmailToServiceTUAmbon = SendEmailToServiceTUAmbon,
                SendEmailToServiceTUGorontalo = SendEmailToServiceTUGorontalo,
                SendEmailToServiceTUGosowong = SendEmailToServiceTUGosowong,
                SendEmailToServiceTUMerauke = SendEmailToServiceTUMerauke,
                SendEmailToServiceTUKualaKencana = SendEmailToServiceTUKualaKencana,
                SendEmailToServiceTUManokwari = SendEmailToServiceTUManokwari,
                SendEmailToServiceTUNabire = SendEmailToServiceTUNabire,
                SendEmailToServiceTUPalu = SendEmailToServiceTUPalu,
                SendEmailToServiceTUSoroako = SendEmailToServiceTUSoroako,
                SendEmailToServiceTUTernate = SendEmailToServiceTUTernate,
                SendEmailToServiceTUTimika = SendEmailToServiceTUTimika,
                SendEmailToServiceTUBatuhijau = SendEmailToServiceTUBatuhijau,
                SendEmailToServiceTUDenpasar = SendEmailToServiceTUDenpasar,
                SendEmailToServiceTUKupang = SendEmailToServiceTUKupang,
                SendEmailToServiceTUMataram = SendEmailToServiceTUMataram,
                SendEmailToServiceTUBengalon = SendEmailToServiceTUBengalon,
                SendEmailToServiceTUBontang = SendEmailToServiceTUBontang,
                SendEmailToServiceTULati = SendEmailToServiceTULati,
                SendEmailToServiceTUMelak = SendEmailToServiceTUMelak,
                SendEmailToServiceTUSepari = SendEmailToServiceTUSepari,
                SendEmailToServiceTUTarakan = SendEmailToServiceTUTarakan,
                SendEmailToServiceTUTjRedeb = SendEmailToServiceTUTjRedeb,
                SendEmailToServiceTUBandaAceh = SendEmailToServiceTUBandaAceh,
                SendEmailToServiceTUBanjarmasin = SendEmailToServiceTUBanjarmasin,
                SendEmailToServiceTUBatuKajang = SendEmailToServiceTUBatuKajang,
                SendEmailToServiceTUBatulicin = SendEmailToServiceTUBatulicin,
                SendEmailToServiceTUMuaraTeweh = SendEmailToServiceTUMuaraTeweh,
                SendEmailToServiceTUPangkalanBun = SendEmailToServiceTUPangkalanBun,
                SendEmailToServiceTURantau = SendEmailToServiceTURantau,
                SendEmailToServiceTUSatui = SendEmailToServiceTUSatui,
                SendEmailToServiceTUTanjung = SendEmailToServiceTUTanjung,
                SendEmailToServiceTULubukLinggau = SendEmailToServiceTULubukLinggau,
                SendEmailToServiceTUPrabumulih = SendEmailToServiceTUPrabumulih,
                SendEmailToServiceTUBandung = SendEmailToServiceTUBandung,
                SendEmailToServiceTUBatam = SendEmailToServiceTUBatam,
                SendEmailToServiceTUCilegon = SendEmailToServiceTUCilegon,
                SendEmailToServiceTUCirebon = SendEmailToServiceTUCirebon,
                SendEmailToServiceTUKarimun = SendEmailToServiceTUKarimun,


                IsDemob = IsDemob,
                RequestNotes = RequestNotes,
                SendEmailNotes = SendEmailNotes,
                ActivityTracking = ActivityTracking,
                StatusTracking = StatusTracking,
                ForceComplete = ForceComplete,

                AreaCoverage = AreaCoverage,
                BranchManager = BranchManager,
                Ppsr = Ppsr,
                Pssr = Pssr,
                Scc = Scc,
                Service = Service,
                BranchManagerEmail = BranchManagerEmail,
                PpsrEmail = PpsrEmail,
                PssrEmail = PssrEmail,
                SccEmail = SccEmail,
                ServiceEmail = ServiceEmail,
                OtherRecipients = OtherRecipients,
                OtherRecipientsComplete = OtherRecipientsComplete,
                ApprovalNotes = ApprovalNotes,
                VesselText = VesselText,
                BranchManager_ID = BranchManager_ID
            };

            return obj;
        }
    }

    public class DeliveryRequisitionAttachmentRef
    {
        public long? DR_Id { get; set; }
        public HttpPostedFileBase file { get; set; }
        public string DocumentType { get; set; }
        public string DocumentName { get; set; }
        public string FileName { get; set; }
        public string DocumentURL { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string CreatedBy { get; set; }
    }
}