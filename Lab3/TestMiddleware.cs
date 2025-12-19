using Lab3.Models;

namespace Lab3
{
    public class TestMiddleware
    {
        private RequestDelegate nextDelegate;
        public TestMiddleware(RequestDelegate next)
        {
            nextDelegate = next;
        }
        public async Task Invoke(HttpContext context,
                DataContext dataContext)
        {
            if (context.Request.Path == "/test")
            {
                await context.Response.WriteAsync($"There are "
                    + dataContext.Pharmacies.Count() + " pharmacies\n");
                await context.Response.WriteAsync("There are "
                    + dataContext.Medicines.Count() + " medicines\n");
            }
            else
            {
                await nextDelegate(context);
            }
        }
    }
}
