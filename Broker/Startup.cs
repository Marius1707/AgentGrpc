using Broker.Services;
using Broker.Services.Interfaces;

namespace Broker
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddGrpc();
            services.AddLogging(builder => builder.AddConsole());

            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });

            services.AddSingleton<IMessageStorageService, MessageStorageService>();
            services.AddSingleton<IConnectionStorageService, ConnectionStorageServices>();
            services.AddHostedService<SenderWorker>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();
            app.UseCors("AllowAll");

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGrpcService<PublisherService>();
                endpoints.MapGrpcService<SubscriberServices>();

                endpoints.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync("Broker gRPC server is running...");
                });
            });
        }
    }
}