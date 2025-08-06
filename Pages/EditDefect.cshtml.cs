using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

public class EditDefectModel : PageModel
{
    [BindProperty] public int DefectId { get; set; }
    [BindProperty] public string Description { get; set; }
    [BindProperty] public string Status { get; set; }

    public string Message { get; set; }

    public void OnGet(int id)
    {
        string connStr = "server=localhost;port=3306;database=defect_tracking_system;user=root;password=root;";
        using var conn = new MySqlConnection(connStr);
        conn.Open();

        var cmd = new MySqlCommand("SELECT Description, Status FROM tblDefectDetails WHERE DefectId = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            DefectId = id;
            Description = reader.GetString("Description");
            Status = reader.GetString("Status");
        }
        else
        {
            Message = "Defect not found.";
        }
    }

    public void OnPost()
    {
        string connStr = "server=localhost;port=3306;database=defect_tracking_system;user=root;password=root;";
        using var conn = new MySqlConnection(connStr);
        conn.Open();

        var cmd = new MySqlCommand("UPDATE tblDefectDetails SET Status = @status WHERE DefectId = @id", conn);
        cmd.Parameters.AddWithValue("@status", Status);
        cmd.Parameters.AddWithValue("@id", DefectId);
        cmd.ExecuteNonQuery();

        Message = "Status updated successfully.";
    }
}
