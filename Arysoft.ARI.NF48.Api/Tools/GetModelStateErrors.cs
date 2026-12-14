using System.Collections.Generic;
using System.Linq;
using System.Web.Http.ModelBinding;

namespace Arysoft.ARI.NF48.Api.Tools
{
    public partial class Strings
    {
        /// <summary>
        /// Metodo que remplaza al anterior apoyado con IA
        /// </summary>
        /// <param name="modelState"></param>
        /// <returns></returns>
        public static string GetModelStateErrors(ModelStateDictionary modelState)
        {
            var messages = new List<string>();

            foreach (var entry in modelState)
            {
                // Las llaves vienen como "filters.Status" o "itemDto.Status"
                var field = entry.Key.Contains(".")
                    ? entry.Key.Substring(entry.Key.LastIndexOf('.') + 1)
                    : entry.Key;

                foreach (var error in entry.Value.Errors)
                {
                    if (!string.IsNullOrEmpty(error.ErrorMessage))
                    {
                        // Atributos de validación (ErrorMessage definido) o mensaje del binder
                        messages.Add(error.ErrorMessage);
                    }
                    else if (error.Exception != null)
                    {
                        // El binder / Json.NET no pudo convertir el valor
                        messages.Add(string.IsNullOrEmpty(field)
                            ? "The request body is not valid"
                            : $"The value for {field} is not valid");
                    }
                }
            }

            return string.Join(" | ", messages);
        } // GetModelStateErrors

        //public static string GetModelStateErrors(ModelStateDictionary modelState)
        //{
        //    var message = string.Join(" | ", modelState.Values
        //            .SelectMany(v => v.Errors)
        //            .Select(e => string.IsNullOrEmpty(e.ErrorMessage)
        //                ? e.Exception?.Message 
        //                : e.ErrorMessage));

        //    return message;
        //} // GetModelStateErrors
    }
}