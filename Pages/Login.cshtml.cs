using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using Microsoft.AspNetCore.Http;

public class LoginModel : PageModel
{
    [BindProperty] public string UserName { get; set; }
    [BindProperty] public string Password { get; set; }
    public string ErrorMessage { get; set; }

    public void OnPost()
    {
        string connStr = "server=localhost;port=3306;database=defect_tracking_system;user=root;password=root;";
        using var conn = new MySqlConnection(connStr);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT UserAccountId, RoleId FROM tblUserLoginDetails 
                            WHERE UserName = @username AND PassWord = @password";
        cmd.Parameters.AddWithValue("@username", UserName);
        cmd.Parameters.AddWithValue("@password", Password);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            // Login success
            HttpContext.Session.SetInt32("UserAccountId", reader.GetInt32("UserAccountId"));
            HttpContext.Session.SetInt32("RoleId", reader.GetInt32("RoleId"));
            HttpContext.Session.SetString("UserName", UserName);

            Response.Redirect("/CreateDefect");
        }
        else
        {
            ErrorMessage = "Invalid username or password";
        }
    }
}
