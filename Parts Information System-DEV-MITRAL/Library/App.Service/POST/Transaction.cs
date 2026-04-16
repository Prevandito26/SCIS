using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using App.Domain;
using System.Data.SqlClient;
using App.Data.Domain.POST;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using App.Data;
// start zenitlaena 2601212259
using App.Data.DTO.POST;
// end zenitlaena 260121229

namespace App.Service.POST
{
    public static class Transaction
    {
        public const string CacheName = "App.POST.PO";

        public readonly static ICacheManager CacheManager = new MemoryCacheManager();

        #region Transaction
        public static async Task<long> UpdateRequest(TrRequest request)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@RequestID", request.ID));
                parameterList.Add(new SqlParameter("@FlowProcessStatusID", request.FlowProcessStatusID));
                parameterList.Add(new SqlParameter("@Comment", request.Comment ?? ""));
                parameterList.Add(new SqlParameter("@UserStamp", SiteConfiguration.UserName ?? ""));
                parameterList.Add(new SqlParameter("@Flowtype", ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = await db.DbContext.Database.SqlQuery<long>(@"exec [dbo].[SP_CreateRequestNumber]@RequestID,@FlowProcessStatusID,@Comment,@UserStamp,@Flowtype", parameters).FirstOrDefaultAsync();
                return data;
            }
        }
        public static async Task<long> UpdateRequestPrePayment(TrRequest request)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@RequestID", request.ID));
                parameterList.Add(new SqlParameter("@FlowProcessStatusID", request.FlowProcessStatusID));
                parameterList.Add(new SqlParameter("@Comment", request.Comment ?? ""));
                parameterList.Add(new SqlParameter("@UserStamp", SiteConfiguration.UserName ?? ""));
                parameterList.Add(new SqlParameter("@Flowtype", ""));
                parameterList.Add(new SqlParameter("@PrePayment", request.Prepayment));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = await db.DbContext.Database.SqlQuery<long>(@"exec [dbo].[SP_CreateRequestNumberPrePayment]@RequestID,@FlowProcessStatusID,@Comment,@UserStamp,@Flowtype,@PrePayment", parameters).FirstOrDefaultAsync();
                return data;
            }
        }

        // start zenitlaena 2601212249
        public static string GetBASTPathById(long id)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                var attachment = db.DbContext.Set<TrRequestAttachment>()
                    .Where(x => x.ID == id && x.CodeAttachment == "BAST" && x.IsActive)
                    .Select(x => x.Path)
                    .FirstOrDefault();

                if (string.IsNullOrEmpty(attachment))
                    throw new Exception("File BAST tidak ditemukan atau path kosong.");

                if (!File.Exists(attachment))
                    throw new Exception($"File fisik tidak ditemukan di server. Path dicari: {attachment}");

                return attachment;
            }
        }
        // end zenitlaena 2601212249

        // start zenitlaena 2601212249
        public static List<BASTFileDTO> GetBASTFilesByItemId(long idItem)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                return db.DbContext.Set<TrRequestAttachment>()
                    .Where(x => x.ItemID == idItem && x.CodeAttachment == "BAST" && x.IsActive)
                    .Select(x => new BASTFileDTO
                    {
                        ID = x.ID,
                        FileName = x.FileName,
                        Path = x.Path,
                        UploadedDate = x.UploadedDate
                    })
                    .ToList();
            }
        }
        // end zenitlaena 2601212249

        public static int SendEmail(string type, int idRequest, string idItem)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Type", type ?? ""));
                parameterList.Add(new SqlParameter("@ID", idRequest));
                parameterList.Add(new SqlParameter("@IDItem", idItem));
                SqlParameter[] parameters = parameterList.ToArray();
                //var data = 1;
                var data = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SendingEmail] @Type,@ID,@IDItem", parameters).FirstOrDefault();
                return data;
            }
        }

        public static async Task<int> SendEmail(string type, int idRequest, string idItem, POSTContext db)
        {
            db.Database.CommandTimeout = 600;
            var parameterList = new List<SqlParameter>();
            parameterList.Add(new SqlParameter("@Type", type ?? ""));
            parameterList.Add(new SqlParameter("@ID", idRequest));
            parameterList.Add(new SqlParameter("@IDItem", idItem));
            var parameters = parameterList.ToArray();
            //var data = 1;
            var data = await db.Database
                .SqlQuery<int>(@"exec [dbo].[SendingEmail] @Type,@ID,@IDItem", parameters).FirstOrDefaultAsync();
            return data;
        }

        public static int RejectPO(int id)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@id", id));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_RejectPO_Insert] @id", parameters).FirstOrDefault();
                return data;
            }
        }

        public static CountPODashboard GetDataDashboard()
        {
            var userLogin = SiteConfiguration.UserName;
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@User", userLogin ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<CountPODashboard>(@"exec [dbo].[SP_CountPODashboard_LIST]
                    @User
                    ", parameters).FirstOrDefault();
                return data;
            }
        }

        public static string SaveLogUser(string user, string role, string usertype, string aspxauth)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@role", role ?? ""));
                parameterList.Add(new SqlParameter("@usertype", usertype ?? ""));
                parameterList.Add(new SqlParameter("@aspxauth", aspxauth ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_InputLogUser]
                    @user,@role,@usertype,@aspxauth
                    ", parameters).FirstOrDefault();
                return data;
            }
        }
        public static string SaveLogUserViewer(string user, string role, string usertype, string aspxauth)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@role", role ?? ""));
                parameterList.Add(new SqlParameter("@usertype", usertype ?? ""));
                parameterList.Add(new SqlParameter("@aspxauth", aspxauth ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_InputLogUserViewer]
                    @user,@role,@usertype,@aspxauth
                    ", parameters).FirstOrDefault();
                return data;
            }
        }
        public static string SaveLogVendor(string user, string role, int IdRequest, string usertype, string aspxauth)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@role", role ?? ""));
                parameterList.Add(new SqlParameter("@IdRequest", IdRequest));
                parameterList.Add(new SqlParameter("@usertype", usertype ?? ""));
                parameterList.Add(new SqlParameter("@aspxauth", aspxauth ?? ""));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_InputLogVendor]
                    @user,@role,@IdRequest,@usertype,@aspxauth
                    ", parameters).FirstOrDefault();
                return data;
            }
        }
        public static string UpdateItem(UpdateTrItem item)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@id", item.id ?? ""));
                parameterList.Add(new SqlParameter("@status", (object)item.status ?? DBNull.Value));
                parameterList.Add(new SqlParameter("@eta", (object)item.eta ?? DBNull.Value));
                parameterList.Add(new SqlParameter("@ata", (object)item.ata ?? DBNull.Value));
                parameterList.Add(new SqlParameter("@etd", (object)item.etd ?? DBNull.Value));
                parameterList.Add(new SqlParameter("@atd", (object)item.atd ?? DBNull.Value));
                parameterList.Add(new SqlParameter("@applyFor", item.applyFor ?? ""));
                parameterList.Add(new SqlParameter("@notes", item.notes ?? ""));
                parameterList.Add(new SqlParameter("@position", item.position ?? ""));
                parameterList.Add(new SqlParameter("@QtyPartial", item.QtyPartial ?? ""));
                parameterList.Add(new SqlParameter("@QtyPartial_Id", item.QtyPartialId ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_TrItem_UPDATE]
                	@id		  
                  , @status  
                  , @eta	  
                  , @ata	 
                  , @etd	  
                  , @atd	
                  , @applyFor 
                  , @notes	
                  ,@position
                  ,@QtyPartial
                  ,@QtyPartial_Id
                ", parameters).FirstOrDefault();

                return data;
            }
        }

        public static string UpdateItemNotes(UpdateTrItem item)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@id", item.id ?? ""));
                parameterList.Add(new SqlParameter("@applyFor", item.applyFor ?? ""));
                parameterList.Add(new SqlParameter("@notes", item.notes ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_TrItemNotes_UPDATE]
                	@id		  
                  , @applyFor 
                  , @notes	  
                ", parameters).FirstOrDefault();

                return data;
            }
        }

        public static Int64 UpdateHardCopy(UpdateInvoiceHardCopy hardcopy)
        {
            var userLogin = SiteConfiguration.UserName;
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@requesid", hardcopy.requestId));
                parameterList.Add(new SqlParameter("@attachmentid", hardcopy.attachmentId));
                parameterList.Add(new SqlParameter("@submissiontype", hardcopy.submissiontype));
                parameterList.Add(new SqlParameter("@submissiondate", hardcopy.submissionDate));
                parameterList.Add(new SqlParameter("@receiptnameornumber", hardcopy.receiptnameornumber));
                parameterList.Add(new SqlParameter("@createby", userLogin));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<Int64>(@"exec [dbo].[SP_InvoiceHardcopy_UPDATE]
                	@requesid		  
                  , @attachmentid 
                  , @submissiontype
                  , @submissiondate
                  , @receiptnameornumber
                  , @createby
                ", parameters).FirstOrDefault();

                return data;
            }
        }

        public static int UpdateInvoice(int id, string suratketerangan)
        {

            using (var db = new Data.POSTContext())
            {

                var data = (from p in db.TrPO where p.IdRequest == id select p).FirstOrDefault();
                if (data != null)
                {
                    data.suratketerangantidakpotongpajak = suratketerangan;
                    db.SaveChanges();
                }
            }
            return 1;
        }
        public static string UpadateItemQtyPartial(string idItem, string qtyPartial)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@id", idItem));
                parameterList.Add(new SqlParameter("@qtyPartial", qtyPartial ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_TrItemPartialQty_UPDATE]
                	@id		  
                  , @qtyPartial 
                ", parameters).FirstOrDefault();

                return data;
            }
        }

        public static AttachmentTrItem CountRequestAttachmentByType(ParamAttachTrItem item)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@id", item.id));
                parameterList.Add(new SqlParameter("@Type", item.type ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<AttachmentTrItem>(@"exec [dbo].[SP_CountRequestAttachmentByType_GET]
                	@id		  
                  , @Type  
                ", parameters).FirstOrDefault();

                return data;
            }
        }

        public static int UpdateShipment(int requestId, string shipment)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@RequestId", requestId));
                parameterList.Add(new SqlParameter("@Shipment", shipment));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_UpdateShipmentPO_UPDATE]
                	@RequestId		  
                  , @Shipment	  
                ", parameters).FirstOrDefault();

                return data;
            }
        }

        #endregion
        #region Count 
        public static int TaskByUser(string user, int requestId)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@RequestId", requestId));
                parameterList.Add(new SqlParameter("@User", user ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_TaskByUser_COUNT]
                	@RequestId		  
                	,@User		  
                ", parameters).FirstOrDefault();

                return data;
            }
        }

        #endregion
        #region DataSAP
        public static List<ItemGR> GetDataGRByPO(string poNo, string itemId)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@PoNo", poNo ?? ""));
                //parameterList.Add(new SqlParameter("@POItem", itemId ?? ""));
                parameterList.Add(new SqlParameter("@POItem", itemId ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<ItemGR>(@"exec [dbo].[SP_SAPDataGRByPO_GET]
                	@PoNo		  
                	,@POItem		  
                ", parameters).ToList();

                return data;
            }
        }

        public static ValidateClosePO ValidateClosePO(int id)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@id", id));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<ValidateClosePO>(@"exec [dbo].[SP_ValidateClosePO]
                	@id
                ", parameters).FirstOrDefault();

                return data;
            }
        }

        public static List<ItemInvoice> GetDataInvoiceByPO(string poNo, string itemId)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@PoNo", poNo ?? ""));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<ItemInvoice>(@"exec [dbo].[SP_SAPDataClearingInvoiceByPO_GET]
                	@PoNo		                  			  
                ", parameters).ToList();

                return data;
            }
        }
        #endregion

        #region E-GR
        public static List<ItemEGR> GetDataEGR(string poNumber = null, string idItem = null)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;

                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@PoNo", poNumber ?? ""));
                parameterList.Add(new SqlParameter("@IdItem", idItem ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                //var data = db.DbContext.Database.SqlQuery<ItemGR>(@"exec [dbo].[SP_SAPDataGRByPO_GET]
                var data = db.DbContext.Database.SqlQuery<ItemEGR>(@"exec [dbo].[SP_SAPDataEGRByPO_GET]
                	@PoNo
                    ,@IdItem
                ", parameters).ToList();

                return data;
            }
        }
        #endregion

        #region Attachment

        public static int UpdateItemMappingUploadInvoice(int idItem, int attachmentId, bool selected, int requestId)
        {
            var model = new MappingUploadItem();
            var userLogin = SiteConfiguration.UserName;
            //Itemmapping ItemMap = new Itemmapping();
            using (var db = new Data.POSTContext())
            {
                if (selected)
                {
                    var dataitem = (from r in db.MappingUploadItem
                                    join p in db.TrRequestAttachment on r.AttachmentID equals p.ID
                                    where p.RequestID == requestId && p.ItemID == idItem && p.CodeAttachment == "BAST"
                                    select new Itemmapping
                                    {
                                        itemId = r.ItemID,
                                        AttachmentId = p.ID
                                    }).AsQueryable().ToList();


                    foreach (var n in dataitem)
                    {
                        model.AttachmentID = attachmentId;
                        model.ItemID = idItem;
                        model.CreatedDate = DateTime.Now;
                        model.CreatedBy = userLogin;
                        db.MappingUploadItem.Add(model);
                        db.SaveChanges();
                    }
                }
                else
                {
                    var data = (from p in db.MappingUploadItem where p.ItemID == idItem && p.AttachmentID == attachmentId select p).FirstOrDefault();
                    db.MappingUploadItem.Remove(data);
                    db.SaveChanges();
                }
            }
            return 1;
        }


        public static int UpdateItemMappingUpload(int idItem, int attachmentId, bool selected)
        {
            var model = new MappingUploadItem();
            var userLogin = SiteConfiguration.UserName;
            using (var db = new Data.POSTContext())
            {
                if (selected)
                {
                    var data = (from p in db.MappingUploadItem where p.ItemID == idItem && p.AttachmentID == attachmentId select p).FirstOrDefault();
                    if (data == null)
                    {
                        model.AttachmentID = attachmentId;
                        model.ItemID = idItem;
                        model.CreatedDate = DateTime.Now;
                        model.CreatedBy = userLogin;
                        db.MappingUploadItem.Add(model);
                        db.SaveChanges();
                    }
                }
                else
                {
                    var data = (from p in db.MappingUploadItem where p.ItemID == idItem && p.AttachmentID == attachmentId select p).FirstOrDefault();
                    if (data != null)
                    {
                        db.MappingUploadItem.Remove(data);
                        db.SaveChanges();
                    }
                }

                var dataAttachment = (from p in db.TrRequestAttachment where p.ID == idItem select p).FirstOrDefault();

                if (dataAttachment != null)
                {
                    Console.WriteLine($"Insert tr pr result: {dataAttachment.MilestoneId}");
                    var dataMilestone = (from p in db.TrPoMilestone where p.Id == dataAttachment.MilestoneId select p).FirstOrDefault();
                    if (dataMilestone != null)
                    {
                        dataMilestone.MilestoneStatus = 3;
                        db.SaveChanges();
                    }
                }


            }
            return 1;
        }

        public static int UpdateMilestoneOnTrReqAttachment(long id, int? milestoneId)
        {
            using (var db = new Data.POSTContext())
            {
                var data = db.TrRequestAttachment.Where(x => x.ID == id).FirstOrDefault();
                data.MilestoneId = milestoneId;
                db.SaveChanges();
            }

            return 1;
        }

        public static int UpdateItemDocType(int idItem, int attachmentId, string dataselected)
        {
            using (var db = new Data.POSTContext())
            {
                var data = (from p in db.TrRequestAttachment where p.ID == attachmentId select p).FirstOrDefault();
                data.DocType = dataselected;
                db.SaveChanges();
            }
            return 1;
        }

        public static int UpdateItemPartialForBast(int idItem, int attachmentId, string dataselected)
        {
            using (var db = new Data.POSTContext())
            {
                var data = (from p in db.TrRequestAttachment where p.ID == attachmentId select p).FirstOrDefault();
                data.QtyPartial = dataselected;
                db.SaveChanges();
            }
            return 1;
        }


        public static int RejectAttachment(int attachmentId, bool reject, string rejectnote)
        {
            using (var db = new Data.POSTContext())
            {
                var data = (from p in db.TrRequestAttachment where p.ID == attachmentId select p).FirstOrDefault();
                data.IsRejected = reject;
                data.IsApprove = false;
                data.rejectnote = rejectnote;
                data.UploadedDate = DateTime.Now;
                db.SaveChanges();
                SendEmail("RejectInvoice", Convert.ToInt32(data.RequestID), data.ItemID.ToString());
            }
            return 1;
        }

        public static int ApproveAttachment(int attachmentId, bool approve, string role, string note, string userID)
        {

            using (var db = new Data.POSTContext())
            {
                var data = (from p in db.TrRequestAttachment where p.ID == attachmentId select p).FirstOrDefault();
                data.IsRejected = false;

                data.ApproveDateFinance = DateTime.Now;
                if (role == "Administrator,POSTFINANCE" || role == "Administrator,POSTFINANCEBRANCH")
                {
                    data.IsApprove = approve;
                    data.Notes += " Finance : " + note;
                    data.ApproverInvoice = userID;
                }
                else if (role == "Administrator,POSTTAX")
                {
                    data.IsApproveTax = approve;
                    data.Notes += " TAX : " + note;
                }

                db.SaveChanges();
            }
            return 1;
        }

        public static int UpdateAttachItemProgressPercent(string progress, int attachmentId, string type)
        {
            using (var db = new Data.POSTContext())
            {
                var data = (from p in db.TrRequestAttachment where p.ID == attachmentId select p).FirstOrDefault();
                if (data != null)
                {
                    data.Progress = progress;
                    db.SaveChanges();
                }


                if (type == "BAST")
                {
                    var dataItem = (from p in db.MappingUploadItem where p.AttachmentID == attachmentId select p).ToList();
                    foreach (var p in dataItem)
                    {
                        using (var dbs = new Data.RepositoryFactory(new Data.POSTContext()))
                        {
                            dbs.DbContext.Database.CommandTimeout = 600;
                            List<SqlParameter> parameterList = new List<SqlParameter>();
                            parameterList.Add(new SqlParameter("@id", p.ItemID.ToString() ?? ""));
                            parameterList.Add(new SqlParameter("@applyFor", "ITEM"));
                            parameterList.Add(new SqlParameter("@position", progress));
                            SqlParameter[] parameters = parameterList.ToArray();

                            var datas = dbs.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_TrItemPosition_UPDATE]
                	        @id		  
                	        ,@applyFor		  
                	        ,@position		  
                        ", parameters).ToList();
                            Console.Write(datas.Count);
                        }
                    }
                }
            }
            return 1;
        }

        public static long SaveFileAttachmentRequest(int requestId, string fileNameOri, HttpPostedFileBase file, string codeAttachment)
        {
            var model = new TrRequestAttachment();
            var path = Global.GetParameterByName("PATH_ATTACHMENT");
            var subfolder = "";
            var userLogin = SiteConfiguration.UserName;
            var fileName = fileNameOri;
            var FileNameKOFAX = "";
            var PO_Number = "";
            var blnalreadyfile = false;
            var blnexistfilename = false;
            var BusinessArea = "";
            var CreateBySAP = "";
            var ItemID = 0;
            int FlowProcessID = 0;
            int FlowProcessStatusID = 0;
            var Approved = false;
            string pathKOFAX = "";
            string destination = "";
            // requestid yang dipassing dari frontend adalah iditem PO, harus dicek kembali untuk get requestId PO
            var DataItem = PO.GetItemListById(requestId);

            requestId = (int)DataItem.Request_Id;
            ItemID = (int)DataItem.Item_Id;
            destination = DataItem.Destination;

            PO_Number = DataItem.Po_Number;
            CreateBySAP = DataItem.CreateBySAP;
            // Check Exist FileName di DB berdasarkan FileName dan RequestId 
            blnexistfilename = Global.checkalreadyfilename(fileName, requestId);
            if (blnexistfilename == false)
            {
                using (var db = new Data.POSTContext())
                {

                    if (codeAttachment == "BAST" || codeAttachment == "INVOICE")
                    {

                        if (codeAttachment == "BAST")
                        {
                            Approved = true;
                            FlowProcessID = 1665;
                            FlowProcessStatusID = 2938;

                        }
                        else if (codeAttachment == "INVOICE")
                        {
                            FlowProcessID = 1667;
                            //FlowProcessStatusID = 3217;

                        }
                    }

                    model.RequestID = requestId;
                    model.ItemID = ItemID;

                    model.FileName = fileName;
                    model.FileNameOri = Path.GetFileName(fileNameOri);
                    model.CodeAttachment = codeAttachment;
                    model.IsActive = true;
                    model.UploadedDate = DateTime.Now;
                    model.UploadedBy = userLogin;
                    model.Name = "";
                    model.Progress = "";
                    model.IsApprove = Approved;
                    model.IsApproveTax = false;
                    model.IsRejected = false;
                    model.FlowID = 1072;
                    model.FlowProcessID = FlowProcessID;
                    model.FlowProcessStatusID = FlowProcessStatusID;

                    if (codeAttachment == "BAST")
                    {
                        model.IsSendKOFAX = false;
                    }
                    // Create Folder
                    path = Global.CreateShareFolderRequest(path, model.UploadedDate, model.RequestID);

                    // Create SubFolder
                    subfolder = Global.CreateShareSubFolderRequest(path, model.UploadedDate, model.RequestID, codeAttachment);

                    // SAve Folder to Server
                    Global.SaveFileToShareFolderRequest(subfolder, fileName, file);
                    model.Path = subfolder + fileName;
                    pathKOFAX = model.Path;
                    // Checkfile
                    blnalreadyfile = Global.checkalreadyfile(subfolder, fileName, file);
                    if (blnalreadyfile)
                    {

                        db.TrRequestAttachment.Add(model);
                        db.SaveChanges();

                        if (codeAttachment == "INVOICE")
                        {
                            var poGroup = GetPurchasingGroupOrder(PO_Number);
                            bool IsKOFAXVendor = poGroup.InvoiceSendTo == "1Z02" || !String.IsNullOrEmpty(poGroup.InvoiceSendTo);
                            FileNameKOFAX = poGroup.BussinesArea + "_" + poGroup.PONumber + "_" + model.ID + "_" + fileNameOri + "";
                            // if (PlantCodePO =="1Z02")
                            // {
                            //     IsKOFAXVendor = true;
                            //     BusinessArea = GetBusinnessAreaKOFAX(PlantCodePO);
                            //     FileNameKOFAX = BusinessArea + "_" + PO_Number + "_" + model.ID + "_" + fileNameOri + "";
                            // }
                            // else
                            // {
                            //     var PlantCodeKOFAX = CheckKOFAXCreateBySAP(CreateBySAP, destination);
                            //     if (PlantCodeKOFAX != "" && PlantCodeKOFAX != null)
                            //     {
                            //         IsKOFAXVendor = true;
                            //     }

                            //     BusinessArea = GetBusinnessAreaKOFAX(PlantCodeKOFAX);
                            //     FileNameKOFAX = BusinessArea + "_" + PO_Number + "_" + model.ID + "_" + fileNameOri + "";
                            // }


                            if (IsKOFAXVendor)
                            {
                                //SEND TO SHARE FOLDER KOFAX    
                                //Format FileNameKOFAX = BusinessArea + "_" + PO_Number + "_" + IdAttachment + "_" + FileNameOri ".pdf";                              

                                Global.UploadFiletoShareFolderKOFAX(file, pathKOFAX, FileNameKOFAX, fileName, model.ID);
                                model.IsSendKOFAX = true;
                                model.FileNameKOFAX = FileNameKOFAX;
                            }
                            else
                            {
                                model.IsSendKOFAX = false;
                                model.FileNameKOFAX = "";
                            }
                            model.IsApprove = false;
                        }
                        db.SaveChanges();

                        UpdateItemMappingUpload(ItemID, (int)model.ID, true);
                        return model.ID;
                    }
                    else
                    {
                        throw new ArgumentException("File Not Exist");
                        //return 0;
                    }
                }
            }
            else
            {
                throw new ArgumentException("FileName Already Exist");
            }

        }


        // Adhoc Service
        public static long SendKOFAXAttachment()
        {
            List<KOFAXSendAttachmentTEMP> listAttachments = GetKofaxAttachmentTEMP();
            foreach (var item in listAttachments)
            {
                int requestId = Convert.ToInt32(item.RequestID);
                var rootPath = Global.GetParameterByName("PATH_ATTACHMENT");
                var codeAttachment = item.CodeAttachment;
                var fileNameOri = item.FileNameOri;
                var path = Global.CreateShareFolderRequest(rootPath, item.UploadedDate, item.RequestID);
                var subfolder = Global.CreateShareSubFolderRequest(path, item.UploadedDate, item.RequestID, codeAttachment);
                var file = new LocalFileToHttpPostedFileBase(subfolder + fileNameOri);
                var userLogin = SiteConfiguration.UserName;
                var fileName = fileNameOri;
                var FileNameKOFAX = "";
                var PO_Number = "";
                var blnalreadyfile = false;
                var blnexistfilename = false;
                var BusinessArea = "";
                var CreateBySAP = "";
                var ItemID = 0;
                int FlowProcessID = 0;
                int FlowProcessStatusID = 0;
                var Approved = false;
                string pathKOFAX = "";
                string destination = "";

                var DataItem = PO.GetItemListById(requestId);

                //requestId = (int)DataItem.Request_Id;
                requestId = (int)item.RequestID;
                ItemID = (int)item.ItemID;
                //destination = DataItem.Destination;

                PO_Number = item.PO_Number;
                //CreateBySAP = DataItem.CreateBySAP;
                // Check Exist FileName di DB berdasarkan FileName dan RequestId 
                blnexistfilename = Global.checkalreadyfilename(fileName, requestId);

                //blnexistfilename = false;
                if (blnexistfilename == true)
                {
                    using (var db = new Data.POSTContext())
                    {

                        if (codeAttachment == "BAST" || codeAttachment == "INVOICE")
                        {

                            if (codeAttachment == "BAST")
                            {
                                Approved = true;
                                FlowProcessID = 1665;
                                FlowProcessStatusID = 2938;

                            }
                            else if (codeAttachment == "INVOICE")
                            {
                                FlowProcessID = 1667;
                                //FlowProcessStatusID = 3217;

                            }
                        }
                        var model = db.TrRequestAttachment.FirstOrDefault(x => x.ID == item.ID);
                        model.RequestID = requestId;
                        model.ItemID = ItemID;

                        model.FileName = item.FileName;
                        model.FileNameOri = Path.GetFileName(fileNameOri);
                        model.CodeAttachment = item.CodeAttachment;
                        model.IsActive = item.IsActive;
                        model.UploadedDate = item.UploadedDate;
                        model.UploadedBy = item.UploadedBy;
                        model.Name = item.Name;
                        model.Progress = item.Progress;
                        model.IsApprove = item.IsApprove;
                        model.IsApproveTax = item.IsApproveTax;
                        model.IsRejected = item.IsRejected;
                        model.FlowID = 1072;
                        model.FlowProcessID = item.FlowProcessID;
                        model.FlowProcessStatusID = item.FlowProcessStatusID;

                        if (codeAttachment == "BAST")
                        {
                            model.IsSendKOFAX = false;
                        }

                        // SAve Folder to Server
                        //Global.SaveFileToShareFolderRequest(subfolder, fileName, file);
                        model.Path = subfolder + fileName;
                        pathKOFAX = model.Path;
                        // Checkfile
                        blnalreadyfile = Global.checkalreadyfile(subfolder, fileName, file);
                        if (blnalreadyfile)
                        {
                            if (codeAttachment == "INVOICE")
                            {
                                var poGroup = GetPurchasingGroupOrder(PO_Number);
                                bool IsKOFAXVendor = poGroup.InvoiceSendTo == "1Z02" || !String.IsNullOrEmpty(poGroup.InvoiceSendTo);
                                FileNameKOFAX = poGroup.BussinesArea + "_" + poGroup.PONumber + "_" + model.ID + "_" + fileNameOri + "";
                                // if (PlantCodePO =="1Z02")
                                // {
                                //     IsKOFAXVendor = true;
                                //     BusinessArea = GetBusinnessAreaKOFAX(PlantCodePO);
                                //     FileNameKOFAX = BusinessArea + "_" + PO_Number + "_" + model.ID + "_" + fileNameOri + "";
                                // }
                                // else
                                // {
                                //     var PlantCodeKOFAX = CheckKOFAXCreateBySAP(CreateBySAP, destination);
                                //     if (PlantCodeKOFAX != "" && PlantCodeKOFAX != null)
                                //     {
                                //         IsKOFAXVendor = true;
                                //     }

                                //     BusinessArea = GetBusinnessAreaKOFAX(PlantCodeKOFAX);
                                //     FileNameKOFAX = BusinessArea + "_" + PO_Number + "_" + model.ID + "_" + fileNameOri + "";
                                // }


                                if (IsKOFAXVendor)
                                {
                                    //SEND TO SHARE FOLDER KOFAX    
                                    //Format FileNameKOFAX = BusinessArea + "_" + PO_Number + "_" + IdAttachment + "_" + FileNameOri ".pdf";                              

                                    Global.UploadFiletoShareFolderKOFAX(file, pathKOFAX, FileNameKOFAX, fileName, model.ID);
                                    model.IsSendKOFAX = true;
                                    model.FileNameKOFAX = FileNameKOFAX;
                                }
                                else
                                {
                                    model.IsSendKOFAX = true;
                                    model.FileNameKOFAX = "";
                                }
                                model.IsApprove = item.IsApprove;
                            }
                            db.SaveChanges();

                            UpdateItemMappingUpload(ItemID, (int)model.ID, true);
                        }
                        else
                        {
                            throw new ArgumentException("File Not Exist");
                        }
                    }
                }
                else
                {
                    throw new ArgumentException("FileName Already Exist");
                }

            }
            return 0;
        }

        public static KofaxFinanceEmail GetPurchasingGroupOrder(string poNumber)
        {
            KofaxFinanceEmail PlantCodeKOFAX;
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@PoNumber", poNumber));

                SqlParameter[] parameters = parameterList.ToArray();

                PlantCodeKOFAX = db.DbContext.Database.SqlQuery<KofaxFinanceEmail>(
                    @"exec [dbo].[SP_GetPurchasingGroupOrder] @PoNumber",
                    parameters
                ).FirstOrDefault();

            }
            return PlantCodeKOFAX;
        }

        public static List<KOFAXSendAttachmentTEMP> GetKofaxAttachmentTEMP()
        {
            List<KOFAXSendAttachmentTEMP> result;
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                result = db.DbContext.Database.SqlQuery<KOFAXSendAttachmentTEMP>(
                    @"exec [dbo].[SP_GetAllAttachmentKOFAX]"
                ).ToList();

            }
            return result;
        }

        public static string CheckKOFAXCreateBySAPHO(string CreateBySAP)
        {
            string PlantCodeKOFAX = "";
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@CreateBySAP", CreateBySAP));

                SqlParameter[] parameters = parameterList.ToArray();


                PlantCodeKOFAX = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_CheckKOFAXCreateBySAP]
                	@CreateBySAP		  
                ", parameters).FirstOrDefault();

            }
            return PlantCodeKOFAX;
        }
        public static string CheckKOFAXCreateBySAP(string CreateBySAP, string Destination)
        {
            string PlantCodeKOFAX = "";
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@CreateBySAP", CreateBySAP));
                parameterList.Add(new SqlParameter("@Destination", Destination));
                SqlParameter[] parameters = parameterList.ToArray();


                PlantCodeKOFAX = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_CheckKOFAXCreateBySAPDestination]
                	@CreateBySAP, @Destination		  
                ", parameters).FirstOrDefault();

            }
            return PlantCodeKOFAX;
        }
        public static string GetBusinnessAreaKOFAX(string PlantCode)
        {
            string tBusinnessAreaKOFAX = "";
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@PlantCode", PlantCode));
                SqlParameter[] parameters = parameterList.ToArray();


                tBusinnessAreaKOFAX = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_GetBusinnessAreaKOFAX]
                	@PlantCode		  
                ", parameters).FirstOrDefault();

            }
            return tBusinnessAreaKOFAX;
        }
        public static TrRequestAttachment GetDataRequestAttachmentById(int id)
        {
            using (var db = new Data.POSTContext())
            {
                var data = (from p in db.TrRequestAttachment where p.ID == id select p).FirstOrDefault();
                return data;
            }
        }
        public static List<TrRequestAttachment> GetDataRequestAttachmentByRequestId(int requestid)
        {
            List<TrRequestAttachment> DataAttachment = new List<TrRequestAttachment>();
            using (var db = new Data.POSTContext())
            {
                DataAttachment = (from p in db.TrRequestAttachment where p.RequestID == requestid && p.IsRejected == false orderby p.FileNameOri select p).ToList();
                return DataAttachment;
            }
        }
        public static TrRequestAttachment UpdateNameAttachment(int id, string name)
        {
            using (var db = new Data.POSTContext())
            {
                var data = (from p in db.TrRequestAttachment where p.ID == id select p).FirstOrDefault();

                data.Name = name;
                data.UploadedDate = DateTime.Now;
                db.SaveChanges();

                return data;
            }
        }

        public static TrRequestAttachment UpdateAttachmentNotes(int id, string notes)
        {
            using (var db = new Data.POSTContext())
            {
                var data = (from p in db.TrRequestAttachment where p.ID == id select p).FirstOrDefault();
                //data.Notes = notes;
                data.Notes = notes;
                data.UploadedDate = DateTime.Now;
                db.SaveChanges();

                return data;
            }
        }

        public static void DeleteRequestAttachment(int? id)
        {
            using (var db = new Data.POSTContext())
            {
                var data = (from p in db.TrRequestAttachment where p.ID == id select p).FirstOrDefault();
                if (data == null) return;
                data.IsActive = false;
                db.TrRequestAttachment.Remove(data);
                db.SaveChanges();


                var dataMapping = (from p in db.MappingUploadItem where p.AttachmentID == id select p).ToList();
                db.MappingUploadItem.RemoveRange(dataMapping);
                db.SaveChanges();


                var path = Global.GetParameterByName("PATH_ATTACHMENT");
                File.Delete(path + Path.DirectorySeparatorChar + data.RequestID + Path.DirectorySeparatorChar + data.FileName);
            }
        }
        #endregion
        #region Popup
        public static PopUp CheckPopUp(string vendorid)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@vendorid", vendorid));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<PopUp>(@"exec [dbo].[SP_CheckPopUp]
                	@vendorid		  
                ", parameters).FirstOrDefault();

                return data;
            }
        }
        public static PopUp CheckPopUpInvoice(string vendorid, string PoNo)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@vendorid", vendorid));
                parameterList.Add(new SqlParameter("@PoNo", PoNo));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<PopUp>(@"exec [dbo].[SP_CheckPopUpInvoice]
                	@vendorid,@PoNo		  
                ", parameters).FirstOrDefault();

                return data;
            }
        }
        public static PopUp SavePopUpInvoice(string vendorid, Boolean isChecked, string description, string PoNo)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@vendorid", vendorid));
                parameterList.Add(new SqlParameter("@ischecked", isChecked));
                parameterList.Add(new SqlParameter("@description", description));
                parameterList.Add(new SqlParameter("@PoNo", PoNo));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<PopUp>(@"exec [dbo].[SP_UpdatePopUpInvoice_UPDATE]
                	@vendorid,@ischecked,@description,@PoNo
                ", parameters).FirstOrDefault();

                return data;
            }
        }
        public static PopUp SavePopUp(string vendorid, Boolean isChecked, string description)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@vendorid", vendorid));
                parameterList.Add(new SqlParameter("@ischecked", isChecked));
                parameterList.Add(new SqlParameter("@description", description));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<PopUp>(@"exec [dbo].[SP_UpdatePopUp_UPDATE]
                	@vendorid,@ischecked,@description
                ", parameters).FirstOrDefault();

                return data;
            }
        }
        #endregion
    }
}
