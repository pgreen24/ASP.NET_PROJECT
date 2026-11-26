namespace TestProject.services
{
    public interface IStudentService
    {
        string GetStudentName();
        int GetStudentAge();
        bool VerifyPassword(string password);
        bool ChangePassword(string oldPassword, string newPassword);
    }
}
