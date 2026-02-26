namespace Submission.API
{
    public static class DependecyInjection
    {
        public static IServiceCollection 
            
            
            AddApiServices(this IServiceCollection services, IConfiguration config)
        {
            services
                .AddMemoryCache()                            // Basic Caching 
                .AddHttpContextAccessor()                    // For accessing HTTP context
                .AddEndpointsApiExplorer()                    // Minimal API docs (Swagger)
                .AddSwaggerGen();                            // Swagger setup
                                                               //.AddJwtAuthentication(config)        // JWT Authentication
                                                               //.AddAuthorization();                        // Authorization configuration

            // http
            // talk - interface segragation
            //services
            //    .AddScoped<IClaimsProvider, HttpContextProvider>()
            //    .AddScoped<IRouteProvider, HttpContextProvider>()
            //    .AddScoped<HttpContextProvider>();

            //services.AddScoped<RequestContext>();

            //// authorization
            //services.AddScoped<IAuthorizationHandler, ArticleAccessAuthorizationHandler>();

            //// external services or modules
            //services.AddMongoFileStorageAsSingletone(config);

            //services.AddEmptyEmailService(config);
            ////services.AddSmtpEmailService(config);


            ////grpc Services
            //var grpcOptions = config.GetSectionByTypeName<GrpcServicesOptions>();
            //services.AddCodeFirstGrpcClient<IPersonService>(grpcOptions, "Person");
            //services.AddCodeFirstGrpcClient<IJournalService>(grpcOptions, "Journal");


            return services;
        }
    }
}
