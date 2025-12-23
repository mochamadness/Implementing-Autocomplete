using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Web.Services;

namespace AutoCompleteExcelDemo
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]
    public class CountyService : System.Web.Services.WebService
    {
        private static string[] _UsaCounties;
        private static object _lock = new object();

        [WebMethod]
        public string[] GetUsaCounties(string prefixText, int count)
        {
            EnsureCountiesLoaded();

            if (_UsaCounties == null || _UsaCounties.Length == 0)
                return new string[0];

            if (string.IsNullOrEmpty(prefixText))
                return new string[0];

            return _UsaCounties
                .Where(c => c.StartsWith(prefixText, StringComparison.OrdinalIgnoreCase))
                .Take(count)
                .ToArray();
        }

        private static void EnsureCountiesLoaded()
        {
            if (_UsaCounties != null && _UsaCounties.Length > 0)
                return;

            lock (_lock)
            {
                if (_UsaCounties != null && _UsaCounties.Length > 0)
                    return;

                List<string> list = new List<string>();

                string excelPath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/UsaCounties.xlsx");

                if (!System.IO.File.Exists(excelPath))
                {
                    throw new System.IO.FileNotFoundException($"Excel file not found at: {excelPath}");
                }

                string connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={excelPath};Extended Properties='Excel 12.0 Xml;HDR=YES;IMEX=1'";

                using (var conn = new OleDbConnection(connString))
                {
                    conn.Open();

                    using (var cmd = new OleDbCommand("SELECT [USACountyName] FROM [Sheet1$] WHERE [USACountyName] IS NOT NULL", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (!reader.IsDBNull(0))
                            {
                                string name = reader.GetString(0).Trim();
                                if (!string.IsNullOrEmpty(name))
                                    list.Add(name);
                            }
                        }
                    }
                }

                list.Sort(StringComparer.OrdinalIgnoreCase);
                _UsaCounties = list.ToArray();
            }
        }
    }
}