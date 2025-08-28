using AspCoreClass.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//	// 開發環境: 顯示詳細錯誤訊息
//	app.UseMigrationsEndPoint();
//}
//else
//{
	// 生產環境: 不顯示詳細錯誤訊息，但記錄錯誤
	app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
//}

// HTTP 要求管線 (暗管: 美觀)
app.UseHttpsRedirection(); // 瀏覽HTTP網址--自動重導至HTTPS網址
app.UseStaticFiles(); // 指定存放網站靜態文件的資料夾 (wwwroot)

app.UseRouting(); // 執行路由功能 (Routing/Rewriting: 隱藏重要資訊)

app.UseAuthorization(); // 啟用授權功能 (Authorization --> Authorize)

// 設定路由 (Routing: 路由功能的設定)
// controller: 控制器名稱(變數)
//actions: 動作名稱(變數)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
