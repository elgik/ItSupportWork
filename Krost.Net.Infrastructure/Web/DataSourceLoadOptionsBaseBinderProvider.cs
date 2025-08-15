using DevExtreme.AspNet.Data;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Krost.Net.Infrastructure.Web
{
    public class DataSourceLoadOptionsBaseBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            return context.Metadata.ModelType == typeof(DataSourceLoadOptionsBase)
                ? new DataSourceLoadOptionsBaseBinder()
                : null;
        }
    }
}
