using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace ClassLibraryCheckMaterials
{
    public class MaterialCheckResult
    {
        public bool IsOk => Errors.Count == 0;
        public List<string> Errors { get; set; } = new List<string>();
    }

    public class ServiceCheckRequest
    {
        public int ServiceId { get; set; }
        public int Quantity { get; set; }
        public string ServiceName { get; set; }
    }

    public class ClassMaterials
    {
        public static MaterialCheckResult CheckMaterialsForOrder(
            string connStr,
            List<ServiceCheckRequest> services)
        {
            var result = new MaterialCheckResult();
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                foreach (var req in services)
                    CheckServiceMaterials(conn, req, result);
            }
            return result;
        }

        private static void CheckServiceMaterials(SqlConnection conn, ServiceCheckRequest req, MaterialCheckResult result)
        {
            if (req.Quantity == 0) return;
            string sql = @"
                SELECT m.Наименование,
                       nm.Норма_расхода * @qty AS Требуется,
                       m.Количество_на_складе AS [В наличии]
                FROM Необходимые_материалы nm
                JOIN Материалы m ON nm.ID_Материала = m.ID_Материала
                WHERE nm.ID_Услуги = @svc AND m.Количество_на_складе < nm.Норма_расхода * @qty";
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@svc", req.ServiceId);
                cmd.Parameters.AddWithValue("@qty", req.Quantity);
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        result.Errors.Add($"{req.ServiceName}: {rdr["Наименование"]} требует {rdr["Требуется"]:F2}, есть {rdr["В наличии"]:F2}");
                    }
                }
            }
        }
    }
}
