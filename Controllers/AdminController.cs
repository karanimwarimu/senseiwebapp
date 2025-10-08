using Microsoft.AspNetCore.Mvc;
using WebLogin.Models;
using WebLogin.Services;

namespace WebLogin.Controllers
{
    public class AdminController : Controller
    {
        private readonly ILogger<AdminController> _logger;
        private readonly QueryDB _queryDB;

        public AdminController(ILogger<AdminController> logger ,QueryDB queryDB )
        {
            _logger = logger;
            _queryDB = queryDB;
        }
        [HttpGet]
        public IActionResult ManageAcc()
        {

            var username = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Logout", "Home");

            var userData = _queryDB.GetLoggedUser(username);

            if (userData == null) return null;


            ViewBag.UserName = userData.Username;
            ViewBag.Email = userData.Email;
            ViewBag.FullName = userData.FullName;
            ViewBag.PhoneNumber = userData.Phone;
            ViewBag.AccountType = userData.AccountType;
            ViewBag.CompanyName = userData.CompanyName;
            ViewBag.Country = userData.Country;
            ViewBag.Role = userData.Role;
            ViewBag.Status = userData.Status == 1 ? "Active" : "Inactive";
            ViewBag.LastLogin = userData.LastLogin;
            ViewBag.DateCreated = userData.DateCreated;

            if (userData.ProfilePic != null && userData.ProfilePic.Length > 0)
            {
                var base64Pic = Convert.ToBase64String(userData.ProfilePic);
                ViewBag.ProfilePic = $"data:image/png;base64,{base64Pic}";
            }
            else
            {
                ViewBag.ProfilePic = "/cut/user.png";
            }
            var users = _queryDB.GetAllUsers();
            if (users == null || users.Count == 0)
            {
                _logger.LogWarning("No users found in the database.");
                return NotFound("No users found.");
            }
            else
            {
                _logger.LogInformation("Fetched {count} users from the database.", users.Count);
            }

                return View("ManageAccounts", userData);
        }
        [HttpGet]

        public IActionResult Dashboard()
        {
            return View("Home/DummyPage");
        }

        public IActionResult EditProfile()
        {
            var username = HttpContext.Session.GetString("UserName");
            _logger.LogInformation("EditProfile accessed by user: {username}", username);
            if (string.IsNullOrEmpty(username))           
                return RedirectToAction("Logout", "Home");

            var userData = _queryDB.GetLoggedUser(username);



            ViewBag.UserName = userData.Username;
            ViewBag.Email = userData.Email;
            ViewBag.FullName = userData.FullName;
            ViewBag.PhoneNumber = userData.Phone;
            ViewBag.AccountType = userData.AccountType;
            ViewBag.CompanyName = userData.CompanyName;
            ViewBag.Country = userData.Country;
            ViewBag.Role = userData.Role;
            ViewBag.Status = userData.Status == 1 ? "Active" : "Inactive";
            ViewBag.LastLogin = userData.LastLogin;
            ViewBag.DateCreated = userData.DateCreated;

            _logger.LogInformation("Fetched user data for: {username}", userData.Username );

            if (userData == null)  return null ;

            if (userData.ProfilePic != null && userData.ProfilePic.Length > 0)
            {
                var base64Pic = Convert.ToBase64String(userData.ProfilePic);
                ViewBag.ProfilePic = $"data:image/png;base64,{base64Pic}";
                _logger.LogInformation("Profile picture set for user: {userData.Username}", userData.Username);
            }
            else
            {
                _logger.LogInformation("Profile picture is null for user: {username}", userData.Username);
                ViewBag.ProfilePic = "/cut/user.png";
            }

                return View("EditProfile" , userData);
        }
        [HttpPost]
        
        public IActionResult SavePhoto(string photoData , string username )
        {
            if (string.IsNullOrEmpty(photoData))
            {
                _logger.LogWarning("No photo data received.");
                return RedirectToAction("EditProfile");
            }
            _logger.LogInformation("Received photo data of length: {length}", photoData?.Length ?? 0);
            //var username = HttpContext.Session.GetString("UserName");
           

            var user = _queryDB.GetLoggedUser(username);

            var base64Parts = photoData.Split(',');
            byte[] imageBytes = Convert.FromBase64String(base64Parts.Length > 1 ? base64Parts[1] : base64Parts[0]);

            user.ProfilePic = imageBytes;
            _queryDB.UpdateUserInformation(user);
            _logger.LogInformation("Profile picture updated for user: {username}", username);
            return RedirectToAction("EditProfile");  
        }

        [HttpPost]
        public IActionResult UpdateProfile(UserModel user)
        {
            _logger.LogInformation("UpdateProfile called for user: {username}", user.Username);
            var username = HttpContext.Session.GetString("UserName");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Logout", "Home");

            var existingUser = _queryDB.GetLoggedUser(username);

              existingUser.Phone = user.Phone ;
              existingUser.CompanyName = user.CompanyName;
                existingUser.FullName = user.FullName;
                existingUser.Country = user.Country;
                existingUser.Email = user.Email;

            try
            {
                _queryDB.UpdateUserInformation(existingUser);
                _logger.LogInformation("User information updated for: {username}", username);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user information for: {username}", username);
                // Handle error (e.g., show error message to user)
                return RedirectToAction("EditProfile");
            }
            return RedirectToAction("EditProfile");
        }

        [HttpGet]
        [Route("API/Admin/Users")]
        public IActionResult GetAllUsers()
        {
            var CurrentUserName = HttpContext.Session.GetString("UserName");
            try
            {
                var users = _queryDB.GetAllUsers();
                foreach (var user in users)
                {
                    _logger.LogInformation($"UserID: {user.UserID}, Username: {user.Username}, FullName: {user.FullName}");
                }
                int total = users.Count;
                _logger.LogInformation("USERS FOUND : {users} " ,total);
                if (users == null || users.Count == 0)
                {
                    _logger.LogWarning("No users found in the database.");
                    return NotFound("No users found.");
                }
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all users.");
                return StatusCode(500, "Internal server error");
            }

        }

        [HttpDelete]
        [Route("API/Admin/DeleteUser/{userID}")]
        public IActionResult DeleteUser(int userID)
        {
              _logger.LogInformation("Delete User called for userID: {userID}", userID);
            try
            {
              
                var user = _queryDB.GetUserById(userID);
                if (user == null)
                {
                    _logger.LogWarning("Delete failed. User {UserId} not found.", userID);
                    return NotFound(new { message = "User not found" });
                }
                else
                {
                    _logger.LogInformation("Attempting to delete user {UserId} : name : {username}", user.UserID ,user.Username);
                }

                _queryDB.DeleteUser(userID);
              
                return Ok(new { message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}.", userID);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

    }
    }

