using System.Diagnostics;
using WebLogin.Models;
using Microsoft.AspNetCore.Mvc;
using WebLogin.Services;

namespace LoginTest.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
    
        private readonly IAuthenticationService _authenticationService;
        public HomeController(ILogger<HomeController> logger , IAuthenticationService authenticationService)
        {
            _logger = logger;

            _authenticationService = authenticationService;
        }


        [HttpGet]
        public IActionResult Index()
        {
            return View("Login");
        }
        [HttpGet]
        public IActionResult Logout()
        {
            TempData.Clear();
            return View("Login");
        }
        [HttpGet]
        public IActionResult Continue()
        {
            var userName = HttpContext.Session.GetString("UserName");
            var fullName = HttpContext.Session.GetString("FullName");
                   
            if (string.IsNullOrEmpty(userName))
                return RedirectToAction("Logout", "Home");

            var userData = _authenticationService.GetLoggedUser(userName);
            _logger.LogInformation("Landing page accessed by user : {username}", userData.Username);

            ViewBag.UserName = userData.Username;

            if (userData == null) return RedirectToAction("Logout", "Home");

            if (userData.ProfilePic != null)
            {

                var base64Pic = Convert.ToBase64String(userData.ProfilePic);
                ViewBag.ProfilePic = $"data:image/png;base64,{base64Pic}";
                _logger.LogInformation("Profile picture set for user: {username}", userData.Username);
            }
            else
            {
                _logger.LogInformation("Profile picture is null for user: {username}", userData.Username);
                ViewBag.ProfilePic = "/cut/user.png";

            }


            return View("DummyPage" , userData);
        }
       

        [HttpPost]
        public IActionResult Auth(UserModel model, string ActionType)
        {
            TempData["ShowDummy"] = true;

            if (ActionType == "Login")
            {
             
               var UserIsValid = _authenticationService.ValidateUser( model.UsernameOrEmail , model.Password);

                if (UserIsValid == null)
                {
                    TempData["ToastMessage"] = "INVALID CREDENTIALS";
                    return RedirectToAction("Index", "Home");
                }

                try
                {
                    //_authenticationService.updateUserLogin(UserIsValid.Username);

                }
                catch(Exception ex)
                {
                    _logger.LogInformation("FAILED TO HIT DB!!,   ex" );
                }

                _authenticationService.updateUserLogin(UserIsValid.Username);
                _logger.LogInformation(" {username} Logged in successfully ", UserIsValid.Username);
                
                HttpContext.Session.SetString("UserName", UserIsValid.Username);
                HttpContext.Session.SetString("FullName", UserIsValid.FullName);

              


                    TempData["ToastMessage"] = $"LOGIN SUCCESSFUL , WELCOME {model.Username}";


                return RedirectToAction("Continue");
            }   
            if(ActionType == "SignUp")
            {
                //dblogic to verify before saving and save userdetails
                try
                {
                    _authenticationService.saveNewUser(model);
                }
                catch(Exception e)
                {
                    Console.WriteLine("error saving new user");
                }
                

                TempData["ToastMessage"] = $"SIGNUP SUCCESSFUL";
                return View("Login");
            }
            if(ActionType == "Forgot")
            {
                TempData["ToastMessage"] = $"RESET LINK SENT TO {model.Email}";
                return RedirectToAction("Continue", "Home");
            }
            return RedirectToAction("Continue");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SwitchAccount(UserModel model)
        {
            _logger.LogInformation("SwitchAccount called with UsernameOrEmail: {usernameOrEmail}", model.UsernameOrEmail);
            var UserIsValid = _authenticationService.ValidateUser(model.UsernameOrEmail, model.Password);

            if(UserIsValid == null)
            {
                TempData["ToastMessage"] = "INVALID CREDENTIALS";
                return RedirectToAction("Logout", "Home");
            }
            else
            {
                _authenticationService.updateUserLogin(UserIsValid.Username);
                _logger.LogInformation(" {username} Logged in successfully ", UserIsValid.Username);

                HttpContext.Session.SetString("UserName", UserIsValid.Username);
                HttpContext.Session.SetString("FullName", UserIsValid.FullName);


                TempData["ToastMessage"] = $"LOGIN SUCCESSFUL , WELCOME {model.Username}";


                return RedirectToAction("Continue");
            }

        }

    }
}
