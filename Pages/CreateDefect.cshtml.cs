using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

public class CreateDefectModel : PageModel
{
    [BindProperty] public int SoftwareId { get; set; }
    [BindProperty] public int ModuleId { get; set; }
    [BindProperty] public int DefectTypeId { get; set; }
    [BindProperty] public string Description { get; set; }

    public List<DropdownItem> Softwares = new();
    public List<DropdownItem> Modules = new();
    public List<DropdownItem> DefectTypes = new();

    public class DropdownItem
    {
        public int Id { get; set; }
        public string Title { get; set; }  // for software
        public string Name { get; set; }   // for module
        public string TypeName { get; set; } // for defect type
    }

    public void OnGet()
    {
        if (HttpContext.Session.GetInt32("UserAccountId") == null)
        {
            Response.Redirect("/Login");
            return;
        }

        LoadDropdowns();
    }

    public void OnPost()
    {
        if (HttpContext.Session.GetInt32("UserAccountId") == null)
        {
            Response.Redirect("/Login");
            return;
        }

        var userId = HttpContext.Session.GetInt32("UserAccountId");
        var userName = HttpContext.Session.GetString("UserName");

        string connStr = "server=localhost;port=3306;database=defect_tracking_system;user=root;password=root;";
        using var conn = new MySqlConnection(connStr);
        conn.Open();

        string softwareName = "", moduleName = "", defectTypeName = "";

        using (var cmd = new MySqlCommand("SELECT Title FROM tblSoftWareDetails WHERE SoftWareId=@id", conn))
        {
            cmd.Parameters.AddWithValue("@id", SoftwareId);
            softwareName = cmd.ExecuteScalar()?.ToString();
        }

        using (var cmd = new MySqlCommand("SELECT Name FROM tblModuleDetails WHERE ModuleId=@id", conn))
        {
            cmd.Parameters.AddWithValue("@id", ModuleId);
            moduleName = cmd.ExecuteScalar()?.ToString();
        }

        using (var cmd = new MySqlCommand("SELECT DefectTypeName FROM tblDefectTypes WHERE DefectTypeId=@id", conn))
        {
            cmd.Parameters.AddWithValue("@id", DefectTypeId);
            defectTypeName = cmd.ExecuteScalar()?.ToString();
        }

        var insertCmd = conn.CreateCommand();
        insertCmd.CommandText = @"
            INSERT INTO tblDefectDetails
            (UserAccountId, UserName, MailFrom, SoftWareId, ModuleId, ModuleName,
             Description, DefectTypeId, DefectTypeName, MailTo, RoleId, Status, SendingDate)
            VALUES (@userId, @userName, @mailFrom, @softwareId, @moduleId, @moduleName,
                    @desc, @defectTypeId, @defectTypeName, 'admin@mail.com', 1, 'Open', NOW())";

        insertCmd.Parameters.AddWithValue("@userId", userId);
        insertCmd.Parameters.AddWithValue("@userName", userName);
        insertCmd.Parameters.AddWithValue("@mailFrom", $"{userName}@mail.com");
        insertCmd.Parameters.AddWithValue("@softwareId", SoftwareId);
        insertCmd.Parameters.AddWithValue("@moduleId", ModuleId);
        insertCmd.Parameters.AddWithValue("@moduleName", moduleName);
        insertCmd.Parameters.AddWithValue("@desc", Description);
        insertCmd.Parameters.AddWithValue("@defectTypeId", DefectTypeId);
        insertCmd.Parameters.AddWithValue("@defectTypeName", defectTypeName);
        insertCmd.ExecuteNonQuery();

        LoadDropdowns(); // Refill dropdowns if returning to page
    }

    private void LoadDropdowns()
    {
        string connStr = "server=localhost;port=3306;database=defect_tracking_system;user=root;password=root;";
        using var conn = new MySqlConnection(connStr);
        conn.Open();

        using var softCmd = new MySqlCommand("SELECT SoftWareId, Title FROM tblSoftWareDetails", conn);
        using var softReader = softCmd.ExecuteReader();
        while (softReader.Read())
        {
            Softwares.Add(new DropdownItem { Id = softReader.GetInt32("SoftWareId"), Title = softReader.GetString("Title") });
        }

        softReader.Close();

        using var moduleCmd = new MySqlCommand("SELECT ModuleId, Name FROM tblModuleDetails", conn);
        using var moduleReader = moduleCmd.ExecuteReader();
        while (moduleReader.Read())
        {
            Modules.Add(new DropdownItem { Id = moduleReader.GetInt32("ModuleId"), Name = moduleReader.GetString("Name") });
        }

        moduleReader.Close();

        using var typeCmd = new MySqlCommand("SELECT DefectTypeId, DefectTypeName FROM tblDefectTypes", conn);
        using var typeReader = typeCmd.ExecuteReader();
        while (typeReader.Read())
        {
            DefectTypes.Add(new DropdownItem { Id = typeReader.GetInt32("DefectTypeId"), TypeName = typeReader.GetString("DefectTypeName") });
        }
    }
}
