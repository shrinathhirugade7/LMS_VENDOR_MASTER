using Helper.Data;
using Helper_Master.Interfaces.IMaster;
using Helper_Master.Interfaces.IMasters;
using Helper_Master.Interfaces.IPortal;
using Helper_Master.Interfaces.IProcess.IInvoiceSubmission;
using Helper_Master.Masters;
using Helper_Master.Portal;
using Helper_Master.Process.InvoiceSubmission;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Graph;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace TravelBookingMaster
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public IConfiguration Configuration { get; }
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddSignalR();

            services.AddDbContext<DataDbContext>(Options => Options.UseSqlServer(Configuration.GetConnectionString("DBConnection")));

            services.AddScoped<IAuthService, Authenticate>();
            services.AddScoped<IWorkItem, WorkItem>();
            services.AddScoped<IEmployee, EmployeeMaster>();
            services.AddScoped<IVendor, VendorMaster>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            services.AddScoped<IExportFileChecksum, ExportFileChecksum>();

            services.AddCors(options =>
            {
                options.AddPolicy("TravelCorsPolicy",
                    policy =>
                    {
                        policy.WithOrigins("https://localhost:7085")
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            SetupJWTServices(services);

        }
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors("TravelCorsPolicy");

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();

                // ✅ Test endpoint to send Adaptive Card
                endpoints.MapGet("/send-card", async context =>
                {
                    var azureAd = Configuration.GetSection("AzureAd");
                    var graphSettings = Configuration.GetSection("Graph");

                    // Setup Microsoft Graph client without Microsoft.Graph.Auth
                    var confidentialClient = ConfidentialClientApplicationBuilder
                        .Create(azureAd["ClientId"])
                        .WithTenantId(azureAd["TenantId"])
                        .WithClientSecret(azureAd["ClientSecret"])
                        .Build();

                    var scopes = new string[] { "https://graph.microsoft.com/.default" };
                    var authResult = await confidentialClient.AcquireTokenForClient(scopes).ExecuteAsync();

                    var graphClient = new GraphServiceClient(
                        new DelegateAuthenticationProvider(request =>
                        {
                            request.Headers.Authorization =
                                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authResult.AccessToken);
                            return Task.CompletedTask;
                        })
                    );

                    // Adaptive Card JSON
                    var adaptiveCardJson = @"
            {
              ""type"": ""AdaptiveCard"",
              ""version"": ""1.2"",
              ""body"": [
                { ""type"": ""TextBlock"", ""text"": ""Travel Request REQ123"", ""weight"": ""Bolder"" },
                { ""type"": ""TextBlock"", ""text"": ""Requested by: Umesh"", ""wrap"": true }
              ],
              ""actions"": [
                {
                  ""type"": ""Action.Http"",
                  ""title"": ""Approve ✅"",
                  ""method"": ""POST"",
                  ""url"": ""https://abc123.ngrok.io/api/Approval/Approve"",
                  ""headers"": [{ ""name"": ""Content-Type"", ""value"": ""application/json"" }],
                  ""body"": ""{ \""RequestNo\"": \""REQ123\"", \""ADID\"": \""UMESH\"", \""StepName\"": \""Admin\"", \""Token\"": \""abc123\"" }""
                }
              ]
            }";

                    // Create email message
                    var message = new Message
                    {
                        Subject = "Travel Request Approval",
                        Body = new ItemBody
                        {
                            ContentType = BodyType.Html,
                            Content = $@"
                        <html>
                            <body>
                                <p>Hello,</p>
                                <p>Please approve the travel request <b>REQ123</b>.</p>
                                <script type='application/adaptivecard+json'>
                                    {adaptiveCardJson}
                                </script>
                                <p>Thank you,<br>Travel Desk</p>
                            </body>
                        </html>"
                        },
                        ToRecipients = new List<Recipient>()
                {
                    new Recipient
                    {
                        EmailAddress = new EmailAddress { Address = "user@domain.com" }
                    }
                }
                    };

                    await graphClient.Users[graphSettings["SenderEmail"]]
                        .SendMail(message, true)
                        .Request()
                        .PostAsync();

                    await context.Response.WriteAsync("Adaptive Card sent!");
                });
            });
        }

        private void SetupJWTServices(IServiceCollection services)
        {
            string key = Configuration["Jwt:Key"] ?? "0";
            string issuer = Configuration["Jwt:Issuer"] ?? "0";

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = issuer,
                        ValidAudience = issuer,
                        ValidateLifetime = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                        LifetimeValidator = TokenLifetimeValidator.Validate
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                            {
                                context.Response.Headers.Add("Token-Expired", "true");
                            }
                            return Task.CompletedTask;
                        }
                    };
                });
        }
        public static class TokenLifetimeValidator
        {
            public static bool Validate(
                DateTime? notBefore,
                DateTime? expires,
                SecurityToken tokenToValidate,
                TokenValidationParameters @param)
            {
                return (expires != null && expires > DateTime.UtcNow);
            }
        }
    }
}
