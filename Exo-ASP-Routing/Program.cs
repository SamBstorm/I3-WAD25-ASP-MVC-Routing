namespace Exo_ASP_Routing
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name : "TableMultiplication",
                pattern: "Math/Table/{table}",
                defaults : new {
                    Controller = "Math",
                    Action = "Table"
                });

            /* Plus nécessaire car mise en place des RouteAttribute
             * 
             * app.MapControllerRoute(
                name: "Addition",
                pattern: "Math/Addition/{nb1}/{nb2}",
                defaults: new { 
                    Controller = "Math",
                    Action = "Addition"
                });

            app.MapControllerRoute(
                name:"MathPlus",
                pattern : "Math/{nb1}/plus/{nb2}",
                defaults: new { 
                    Controller = "Math",
                    Action = "Addition"
                });*/

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
