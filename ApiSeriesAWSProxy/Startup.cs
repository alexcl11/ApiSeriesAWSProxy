using ApiSeriesAWSProxy.Data;
using ApiSeriesAWSProxy.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace ApiSeriesAWSProxy;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container
    public void ConfigureServices(IServiceCollection services)
    {
        string connectionString = this.Configuration.GetConnectionString("MySqlSeries");
        services.AddDbContext<SeriesContext>(options => options.UseMySQL(connectionString));
        services.AddTransient<RepositorySeries>();
        // ESTE TIPO DE APIS UTILIZAN UN PROXY, POR LO QUE TENEMOS QUE HABILITAR CORS
        services.AddCors(options =>
        {
            options.AddPolicy("Allow", x => x.AllowAnyOrigin());
        });
        services.AddOpenApi();
        services.AddControllers();
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseHttpsRedirection();
        app.UseCors(x => x.AllowAnyOrigin());
        app.UseRouting();
        
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapOpenApi();
            endpoints.MapScalarApiReference();
            endpoints.MapControllers();
            endpoints.MapGet("/", context =>
            {
                context.Response.Redirect("/Prod/scalar");
                return Task.CompletedTask;
            });
        });
    }
}