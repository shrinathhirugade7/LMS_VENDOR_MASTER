using Helper.Data;
using Helper_Master.Common;
using Helper_Master.Interfaces.IPortal;
using Helper_Master.Masters;
using Helper_Master.Interfaces;
using Helper_Master.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Nancy.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Helper.Data.Entities;


namespace Helper_Master.Portal
{
    public class WorkItem : IWorkItem
    {
        private readonly DataDbContext _datacontext;
        private readonly IConfiguration _configuration;

        public WorkItem(DataDbContext datacontext, IConfiguration configuration)
        {
            _datacontext = datacontext;
            _configuration = configuration;
        }

        public List<MAccess> GetUserMenus(string? ADID)
        {


            var allItems = _datacontext.GetUserMenus
                .FromSqlRaw("EXEC P_GETMENUITEMS @AD_ID = {0}", ADID)
                .ToList();

            var lookup = allItems.ToDictionary(x => x.ObjId);
            List<MAccess> rootItems = new List<MAccess>();

            foreach (var item in allItems)
            {
                if (item.ObjParentId == 0)
                {
                    // top-level
                    rootItems.Add(item);
                }
                else if (lookup.ContainsKey(item.ObjParentId))
                {
                    lookup[item.ObjParentId].Children.Add(item);
                }
            }

            return rootItems;


            //return "Success";
        }


        public List<TaskWorkItem> GetPersonalqitem(string adid, DateTime? fromDate, DateTime? toDate, string? invoiceNo, string MasterUrl)
        {

            string apiUrl = _configuration["BaseUrl:Wfe"] + "WFE";
            try
            {
                var inputformytask = new
                {
                    AD_ID = adid,
                    globalMasterUrl = MasterUrl
                };
                string inputJson = (new JavaScriptSerializer()).Serialize(inputformytask);
                HttpClient client = new HttpClient();
                HttpContent inputContent = new StringContent(inputJson, Encoding.UTF8, "application/json");
                HttpResponseMessage responseformytask = client.PostAsync(apiUrl + "/getMyTaskDtlData", inputContent).Result;
                if (!responseformytask.IsSuccessStatusCode)
                {
                    return new List<TaskWorkItem>();
                }
                string jsonResponse = responseformytask.Content.ReadAsStringAsync().Result;
                List<TaskWorkItem> WorkItemList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<TaskWorkItem>>(jsonResponse);
                WorkItemList.ForEach(item => item.EMAILID = CommonFunctions.Decrypt(item.EMAILID));

                if (fromDate.HasValue)
                {
                    WorkItemList = WorkItemList
                        .Where(x => x.ASSIGN_DATE.HasValue &&
                                    x.ASSIGN_DATE.Value.Date >= fromDate.Value.Date)
                        .ToList();
                }

                if (toDate.HasValue)
                {
                    WorkItemList = WorkItemList
                        .Where(x => x.ASSIGN_DATE.HasValue &&
                                    x.ASSIGN_DATE.Value.Date <= toDate.Value.Date)
                        .ToList();
                }

                var invoiceQuery =
                            from i in _datacontext.T_INVOICE_HDRs
                            join v in _datacontext.MVendors
                                on i.VendorId equals v.PkVendorId into vj
                            from v in vj.DefaultIfEmpty()
                            select new
                            {
                                i.ProcessId,
                                i.InstanceId,
                                i.InvoiceNo,
                                i.InvoiceDate,
                                i.PoAmount,
                                i.BasicAmount,
                                i.CgstAmount,
                                i.SgstAmount,
                                i.IgstAmount,
                                i.VendorId,
                                VendorName = v.VendorName
                            };

                            // 🔥 Apply DB filters
                            if (fromDate.HasValue)
                                invoiceQuery = invoiceQuery.Where(i => i.InvoiceDate >= fromDate.Value);

                            if (toDate.HasValue)
                                invoiceQuery = invoiceQuery.Where(i => i.InvoiceDate <= toDate.Value);

                            if (!string.IsNullOrWhiteSpace(invoiceNo))
                                invoiceQuery = invoiceQuery.Where(i => i.InvoiceNo.Contains(invoiceNo));


                var invoiceVendorData = invoiceQuery.ToList();


                // ======================
                // 3️⃣ Merge into ViewModel
                // ======================
                var result =
                (
                    from w in WorkItemList
                    join i in invoiceVendorData
                        on new { w.PK_PROCESSID, w.INSTANCE_ID }
                        equals new { PK_PROCESSID = i.ProcessId, INSTANCE_ID = i.InstanceId }
                        into ij
                    from i in ij.DefaultIfEmpty()
                    select new TaskWorkItem
                    {
                        PK_TRANSID = w.PK_TRANSID,
                        PK_PROCESSID = w.PK_PROCESSID,
                        INSTANCE_ID = w.INSTANCE_ID,
                        EMP_NAME = w.EMP_NAME,
                        PROCESS_NAME = w.PROCESS_NAME,
                        STEP_NAME = w.STEP_NAME,
                        EMAILID = string.IsNullOrEmpty(w.EMAILID)
                                    ? null
                                    : CommonFunctions.Decrypt(w.EMAILID),

                        INVOICE_NO = i?.InvoiceNo,
                        INVOICE_DATE = i?.InvoiceDate,
                        BASIC_AMOUNT=i?.BasicAmount,
                        CGST_AMOUNT = i?.CgstAmount,
                        SGST_AMOUNT = i?.SgstAmount,
                        IGST_AMOUNT = i?.IgstAmount,
                        PO_AMOUNT = i?.PoAmount,
                        FK_VENDOR_ID = i?.VendorId,
                        VENDOR_NAME = i?.VendorName
                    }
                ).ToList();


                return result;




            }
            catch (Exception ex)
            {
                throw;
            }

        }




    }
}
