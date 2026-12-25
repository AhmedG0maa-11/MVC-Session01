using MVC_Sesssion_01.CustomMiddelware;

namespace MVC_Sesssion_01
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            var app = builder.Build();
            //app.Use(async (context, next) =>
            //{
            //    Console.WriteLine("Hello");
            //    await next.Invoke(context);
            //    Console.WriteLine("Bey");
            //});

            app.UseMiddleware<RequestTimingMiddelware>();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "Shop",
                pattern: "shop/{id}",
                defaults: new
                {
                    Controller = "Product",
                    action = "GetProductById"
                }
                );


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
