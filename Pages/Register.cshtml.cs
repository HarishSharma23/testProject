using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

public class RegisterModel : PageModel
{
    [BindProperty] public string FirstName { get; set; }
    [BindProperty] public string LastName { get; set; }
    [BindProperty] public string Gender { get; set; }
    [BindProperty] public string Qualification { get; set; }
    [BindProperty] public DateTime DateOfJoining { get; set; }
    [BindProperty] public string Designation { get; set; }
    [BindProperty] public string Address { get; set; }
    [BindProperty] public string EmailId { get; set; }
    [BindProperty] public string ContactNo { get; set; }
    [BindProperty] public int RoleId { get; set; }

    [BindProperty] public string UserName { get; set; }
    [BindProperty] public string Password { get; set; }

    public string SuccessMessage { get; set; }

    public void OnPost()
    {
        string connStr = "server=localhost;port=3306;database=defect_tracking_system;user=root;password=root;";
        using var conn = new MySqlConnection(connStr);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO tblUsersAccountDetails 
            (FirstName, LastName, Gender, Qualification, DateOfJoining, Designation, Address, EmailId, ContactNo, RoleId)
            VALUES (@FirstName, @LastName, @Gender, @Qualification, @DateOfJoining, @Designation, @Address, @EmailId, @ContactNo, @RoleId)";
        
        cmd.Parameters.AddWithValue("@FirstName", FirstName);
        cmd.Parameters.AddWithValue("@LastName", LastName);
        cmd.Parameters.AddWithValue("@Gender", Gender);
        cmd.Parameters.AddWithValue("@Qualification", Qualification);
        cmd.Parameters.AddWithValue("@DateOfJoining", DateOfJoining);
        cmd.Parameters.AddWithValue("@Designation", Designation);
        cmd.Parameters.AddWithValue("@Address", Address);
        cmd.Parameters.AddWithValue("@EmailId", EmailId);
        cmd.Parameters.AddWithValue("@ContactNo", ContactNo);
        cmd.Parameters.AddWithValue("@RoleId", RoleId);
        cmd.ExecuteNonQuery();

        long newUserId = cmd.LastInsertedId;

        var loginCmd = conn.CreateCommand();
        loginCmd.CommandText = @"
            INSERT INTO tblUserLoginDetails 
            (UserName, UserAccountId, PassWord, HintQuestion, Answer, RoleId)
            VALUES (@UserName, @UserAccountId, @Password, 'Default Q', 'Default A', @RoleId)";
        
        loginCmd.Parameters.AddWithValue("@UserName", UserName);
        loginCmd.Parameters.AddWithValue("@UserAccountId", newUserId);
        loginCmd.Parameters.AddWithValue("@Password", Password);
        loginCmd.Parameters.AddWithValue("@RoleId", RoleId);
        loginCmd.ExecuteNonQuery();

        SuccessMessage = "User registered successfully!";
    }
}
