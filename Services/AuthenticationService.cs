using WebLogin.Models;

namespace WebLogin.Services
{

    public interface IAuthenticationService
    {
        UserModel ValidateUser(string usernameOrEmail, string password);
        void updateUserLogin(string username);

        void saveNewUser(UserModel user);
        UserModel GetLoggedUser(string username);
        void UpdateUserInformation(UserModel user);
    }
    public class AuthenticationService : IAuthenticationService
    {
        private readonly QueryDB _queryDB;
        public AuthenticationService(QueryDB queryDB)
        {
            _queryDB = queryDB;
        }

        public UserModel ValidateUser(string usernameOrEmail, string password)
        {
            return _queryDB.GetUser(usernameOrEmail, password);
        }

        public void updateUserLogin( string username )
        {
             _queryDB.UpdateUserLogin(username);
        }

        public void saveNewUser(UserModel user)
        {
            _queryDB.saveNewUSer(user);
        }

        public UserModel GetLoggedUser(string username)
        {
            return _queryDB.GetLoggedUser(username);
        }

        public void UpdateUserInformation(UserModel user)
        {
            _queryDB.UpdateUserInformation(user);
        }
    }
}
