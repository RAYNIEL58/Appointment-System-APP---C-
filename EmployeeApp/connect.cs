using MySql.Data.MySqlClient;

namespace EmployeeApp;

/// <summary>
/// MySQL connection using Properties.Settings (server, database, dbuser, dbpwd).
/// Edit values in Project Properties → Settings or in App.config / user config.
/// </summary>
public static class Connect
{
    public static MySqlConnection GetConnection()
    {
        var s = Properties.Settings.Default;
        var cs = $"server={s.server};port=3306;database={s.database};user={s.dbuser};password={s.dbpwd};";
        return new MySqlConnection(cs);
    }

    public static string GetConnectionString()
    {
        var s = Properties.Settings.Default;
        return $"server={s.server};port=3306;database={s.database};user={s.dbuser};password={s.dbpwd};";
    }

    /// <summary>
    /// Returns true if a user exists with the given username and password.
    /// </summary>
    public static bool ValidateUser(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return false;

        using var conn = GetConnection();
        conn.Open();
        using var cmd = new MySqlCommand(
            "SELECT 1 FROM users WHERE username = @user AND password = @pwd LIMIT 1",
            conn);
        cmd.Parameters.AddWithValue("@user", username.Trim());
        cmd.Parameters.AddWithValue("@pwd", password);
        using var reader = cmd.ExecuteReader();
        return reader.HasRows;
    }
}
