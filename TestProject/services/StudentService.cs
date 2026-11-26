namespace TestProject.services
{
    public class StudentService: IStudentService
    {
        private string _password = "123";
        public string GetStudentName()
        {
            return "Rabeya Akter lima";
        }

        public int GetStudentAge()
        {
            return 20;
        }
        public bool VerifyPassword(string password)
        {
            return password == _password;
        }

        public bool ChangePassword(string oldPassword, string newPassword)
        {
            if (oldPassword != _password || oldPassword == newPassword)
            {
                return false;
            }

            _password = newPassword;
            return true;
        }
    }
}

