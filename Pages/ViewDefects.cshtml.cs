using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

public class ViewDefectsModel : PageModel
{
    public List<Defect> Defects = new();

    public class Defect
    {
        public int DefectId;
        public string Description;
        public string Status;
        public string SendingDate;
    }

    public void OnGet()
    {
        // Optional: Redirect if not logged in
        if (HttpContext.Session.GetInt32("UserAccountId") == null)
        {
            Response.Redirect("/Login");
            return;
        }

        string connStr = "server=localhost;port=3306;database=defect_tracking_system;user=root;password=root;";
        using var conn = new MySqlConnection(connStr);
        conn.Open();

        string query = "SELECT DefectId, Description, Status, SendingDate FROM tblDefectDetails";
        using var cmd = new MySqlCommand(query, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            Defects.Add(new Defect
            {
                DefectId = reader.GetInt32("DefectId"),
                Description = reader.GetString("Description"),
                Status = reader.GetString("Status"),
                SendingDate = reader.GetDateTime("SendingDate").ToString("yyyy-MM-dd")
            });
        }
    }
}
