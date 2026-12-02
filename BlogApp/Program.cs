using BlogApp.Data.Abstract;
using BlogApp.Data.Concrete;
using BlogApp.Data.Concrete.EfCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

//program.cs dosyası uygulama çalıştığında çalışan ilk dosyadır. 
//Bütün parçaları bir araya getirip uygulamayı ayağa kaldırır.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<BlogContext>(options => { options.UseSqlite(builder.Configuration["ConnectionStrings:Sql_connection"]); });

//Birisi IPostRepository isterse ona EfPostRepository ver diyoruz.
builder.Services.AddScoped<IPostRepository, EfPostRepository>();
builder.Services.AddScoped<ITagRepository, EfTagRepository>();
builder.Services.AddScoped<ICommentRepository, EfCommentRepository>();
builder.Services.AddScoped<IUserRepository, EfUserRepository>();

//AddAuthentication ile uygulamaya cookie tabanlı authentication ekliyoruz.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options => {
    options.LoginPath = "/Users/Login";
});
//Giriş yapmamış kullanıcıyı login sayfasına yönlendirir. (LoginPath)

var app = builder.Build();

app.UseStaticFiles();

//Burdaki sıra önemlidir. Önce routing sonra authentication sonra authorization yapılmalıdır.
//Routing: url ile controller ve action eşleştirmesi yapar.
//Authentication: Kullanıcının kimliğini doğrular.
//Authorization: Kullanıcının yetkilerini kontrol eder.
app.UseRouting();
//Her istekte cookie yi oku ve kullanıcıyı doğrula. (Authentication)
app.UseAuthentication();
app.UseAuthorization();

//Dosya bu kodu görünce test verilirini veritabanına ekleyecek.
SeedData.TestVerileriniDoldur(app);

//MapControllerRoute ile url ile controller ve action eşleştirmesi yapıyoruz.
app.MapControllerRoute(
    name: "post_details",
    pattern: "posts/details/{url}",
    defaults: new {controller = "Posts", action = "Details" }
);

app.MapControllerRoute(
    name: "posts_by_tag",
    pattern: "posts/tag/{tag}",
    defaults: new {controller = "Posts", action = "Index" }
);

app.MapControllerRoute(
    name: "user_profile",
    pattern: "profile/{username}",
    defaults: new {controller = "Users", action = "Profile" }
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
