using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.Helpers;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Krost.Net.Infrastructure.Web
{
    public class DataSourceLoadOptionsBaseBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var loadOptions = new DataSourceLoadOptionsBase();
            DataSourceLoadOptionsParser.Parse(loadOptions, key => bindingContext.ValueProvider.GetValue(key).FirstOrDefault());

            bindingContext.Result = ModelBindingResult.Success(loadOptions);

            return Task.CompletedTask;
        }
    }
}
