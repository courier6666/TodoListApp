namespace TodoListApp.WebApp.Controllers;


/// <summary>
/// A static class for parameter validation in controller class.
/// </summary>
public static class ParamValidation
{
    /// <summary>
    /// Validates the parameters passed to the controller methods.
    /// </summary>
    /// <typeparam name="TModel">Model type.</typeparam>
    /// <param name="model">Model to be check whether it's null.</param>
    public static void ValidateModelNotNull<TModel>(TModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
    }
}
