using System.Security.Claims;
using BlogApp.Data.Abstract;
using BlogApp.Data.Concrete.EfCore;
using BlogApp.Entity;
using BlogApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUserRepository _userRepository;
        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
       
       //Kullanıcı giriş yapmamışsa login sayfasına yönlendirir. Giriş yapmışsa postların listelendiği sayfaya yönlendirir.
        public IActionResult Login()
        {
            if(User.Identity!.IsAuthenticated)
            {
                return RedirectToAction("Index","Posts");
            }
            return View();
        }


        //Iactionresult tarayıcıya bir sonuç döndürceğini söyler ama hangi tipte döndürececğini söylemez.
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            //Değerler gerekli boşlukları doldurmuş mu diye kontrol ediyoruz.
            if(ModelState.IsValid)
            {
                //Kullanıcı adı veya emaili bu olan ilk kullanıcıyı getir.Böyle bir kullanıcı yoksa kayıt işlemi devam edebilir.
                var user = await _userRepository.Users.FirstOrDefaultAsync(x => x.UserName == model.UserName || x.Email == model.Email);
                if(user == null)
                {
                    _userRepository.CreateUser(new User {
                        UserName  = model.UserName,
                        Name = model.Name,
                        Email = model.Email,
                        Password = model.Password,
                        Image = "avatar.jpg"
                    });
                    return RedirectToAction("Login");
                }
                else
                {
                    //Kullanıcıya hata mesajı döndürür.
                    ModelState.AddModelError("", "Username ya da Email kullanımda.");
                }
            }
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            //await işlem bitene kadar bekler. await ile birlikte async kullanılır. await ile birlikte async kullanmazsak hata alırız.
            //signoutasync ile kullanıcıyı çıkış yaptırıyoruz. CookieAuthenticationDefaults.AuthenticationScheme ile hangi authentication scheme kullanacağımızı söylüyoruz. 
            //signinasync ile kullanıcıyı giriş yaptırıyoruz.
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            //redirectToAction ile başka bir actiona yönlendirme yapıyoruz. Burda Login actionına yönlendiriyoruz.
            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if(ModelState.IsValid)  
            {
                var isUser = _userRepository.Users.FirstOrDefault(x => x.Email == model.Email && x.Password == model.Password);

                if(isUser != null)
                {
                    //Veritabanına tekrar gitmemek için claim kullanıyoruz.
                    //Önemli bilgileri claimde saklamıyoruz. Örn: şifre, kredi kartı numarası gibi. Claimde sakladığımız bilgiler kullanıcıya ait olmalı. Örn: kullanıcı adı, email, id gibi.
                    var userClaims = new List<Claim>();
                    
                    //Benzersiz numarası.
                    userClaims.Add(new Claim(ClaimTypes.NameIdentifier, isUser.UserId.ToString()));
                    //Kullanıcı adı
                    userClaims.Add(new Claim(ClaimTypes.Name, isUser.UserName ?? ""));
                    //Asıl adı
                    userClaims.Add(new Claim(ClaimTypes.GivenName, isUser.Name ?? ""));
                    //serbest bilgi alanı.    
                    userClaims.Add(new Claim(ClaimTypes.UserData, isUser.Image ?? ""));

                    if(isUser.Email == "info@sadikturan.com")
                    {
                        userClaims.Add(new Claim(ClaimTypes.Role, "admin"));
                    } 

                    //Bu kod sayesinde kullanıcıdan aldığımız bilgiler derli toplu şekilde olur.ClaimsIdentity sayesinde olur.
                    //
                    var claimsIdentity = new ClaimsIdentity(userClaims, CookieAuthenticationDefaults.AuthenticationScheme);

                    //Tarayıcı kapansa bile kartın çerezlerden silinmemesi sağlar.
                    //Tam olarak kalıcı değil ama 14 gün süresi var diyebiliriz.
                    var authProperties = new AuthenticationProperties 
                    {
                        IsPersistent = true
                    };

                    //yeni kart vermeden önce eski kartı siler. (SignOutAsync) 
                    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,//cookie tabanlı authentication kullanacağımızı söylüyoruz.
                        new ClaimsPrincipal(claimsIdentity),//kime ait olduğunu söylüyoruz.Bu kimliğe sahip kişiye.
                        authProperties);//Kalıcı bir şekilde

                    return RedirectToAction("Index","Posts");
                }
                else
                {
                    ModelState.AddModelError("", "Kullanıcı adı veya şifre yanlış");
                }
            } 
            
            return View(model);
        }

        public IActionResult Profile(string  username)
        {
            if(string.IsNullOrEmpty(username))
            {
                return NotFound();
            }
            var user = _userRepository
                        .Users
                        .Include(x => x.Posts)
                        .Include(x => x.Comments)
                        .ThenInclude(x => x.Post)
                        .FirstOrDefault(x => x.UserName == username);

            if(user == null)
            {
                return NotFound();
            }
            return View(user);
        }
       
    }
}