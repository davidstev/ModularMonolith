namespace Submission.API.Endpoints
{
    public static class EndpointRegistration
    {
        public static IEndpointRouteBuilder MapAllEndpoints(this IEndpointRouteBuilder app)
        {
            var api = app.MapGroup("/api");

            CreateArticleEndpoint.Map(api);
            AssignAuthorEndpoint.Map(api);
            CreateAndAssignAuthorEndpoint.Map(api);

            return app;
        }
    }
}
