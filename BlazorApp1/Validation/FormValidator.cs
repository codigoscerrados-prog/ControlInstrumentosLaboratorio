using System.Text.RegularExpressions;
using BlazorApp1.Components.Models;

namespace BlazorApp1.Validation;

public sealed class FormValidationResult
{
    public List<string> Errors { get; } = new();

    public bool IsValid => Errors.Count == 0;

    public string FirstError => Errors.FirstOrDefault() ?? "";

    public void AddError(string message)
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            Errors.Add(message);
        }
    }
}

public static partial class FormValidator
{
    private static readonly HashSet<string> EstadosActivoValidos = new(StringComparer.OrdinalIgnoreCase)
    {
        "OPERATIVO", "EN_CALIBRACION", "EN_MANTENIMIENTO", "FUERA_SERVICIO", "BAJA"
    };

    private static readonly HashSet<string> ResultadosCalibracionValidos = new(StringComparer.OrdinalIgnoreCase)
    {
        "PENDIENTE", "CONFORME", "NO_CONFORME"
    };

    private static readonly HashSet<string> EstadosGeneralesValidos = new(StringComparer.OrdinalIgnoreCase)
    {
        "ACTIVO", "INACTIVO"
    };

    private static readonly HashSet<string> RolesValidos = new(StringComparer.OrdinalIgnoreCase)
    {
        "ADMIN", "TECNICO", "CONSULTA"
    };

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled)]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"^[A-Za-z0-9\-_]+$", RegexOptions.Compiled)]
    private static partial Regex CodigoRegex();

    [GeneratedRegex(@"^[A-Za-z0-9._-]+$", RegexOptions.Compiled)]
    private static partial Regex UsernameRegex();

    [GeneratedRegex(@"^(10|15|17|20)\d{9}$", RegexOptions.Compiled)]
    private static partial Regex RucRegex();

    [GeneratedRegex(@"^[0-9+\-\s()]{6,30}$", RegexOptions.Compiled)]
    private static partial Regex TelefonoRegex();

    public static FormValidationResult ValidarLogin(string? username, string? password)
    {
        var result = new FormValidationResult();
        var user = (username ?? "").Trim();

        if (string.IsNullOrWhiteSpace(user))
        {
            result.AddError("Debe ingresar su usuario.");
        }
        else if (user.Length < 3 || user.Length > 50 || user.Contains(' '))
        {
            result.AddError("El usuario debe tener entre 3 y 50 caracteres sin espacios.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            result.AddError("Debe ingresar su contraseña.");
        }
        else if (password.Length < 4)
        {
            result.AddError("La contraseña debe tener al menos 4 caracteres.");
        }

        return result;
    }

    public static FormValidationResult ValidarRecuperarPassword(string? correo)
    {
        var result = new FormValidationResult();
        var email = (correo ?? "").Trim();

        if (string.IsNullOrWhiteSpace(email))
        {
            result.AddError("Ingresa tu correo electrónico.");
        }
        else if (email.Length > 100 || !EmailRegex().IsMatch(email))
        {
            result.AddError("El formato del correo electrónico no es válido.");
        }

        return result;
    }

    public static FormValidationResult ValidarRestablecerPassword(string? password, string? confirmacion)
    {
        var result = new FormValidationResult();

        if (string.IsNullOrWhiteSpace(password))
        {
            result.AddError("Ingresa una nueva contraseña.");
        }
        else if (password.Length < 6 || password.Length > 100 || password.Contains(' '))
        {
            result.AddError("La contraseña debe tener entre 6 y 100 caracteres sin espacios.");
        }

        if (password != confirmacion)
        {
            result.AddError("Las contraseñas no coinciden.");
        }

        return result;
    }

    public static FormValidationResult ValidarInstrumento(ActivoUi model)
    {
        var result = new FormValidationResult();

        var codigo = (model.Codigo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(codigo))
        {
            result.AddError("Debe ingresar el código del instrumento.");
        }
        else if (codigo.Length > 40 || !CodigoRegex().IsMatch(codigo))
        {
            result.AddError("El código solo permite letras, números, guiones y guion bajo (máx. 40 caracteres).");
        }

        var nombre = (model.Nombre ?? "").Trim();
        if (string.IsNullOrWhiteSpace(nombre))
        {
            result.AddError("Debe ingresar el nombre del instrumento.");
        }
        else if (nombre.Length < 2 || nombre.Length > 150)
        {
            result.AddError("El nombre debe tener entre 2 y 150 caracteres.");
        }

        if (model.TipoInstrumentoId <= 0)
        {
            result.AddError("Debe seleccionar un tipo de instrumento.");
        }

        if (model.GrupoId <= 0)
        {
            result.AddError("Debe seleccionar un grupo instrumental.");
        }

        if (string.IsNullOrWhiteSpace(model.Estado) || !EstadosActivoValidos.Contains(model.Estado))
        {
            result.AddError("Debe seleccionar un estado válido para el instrumento.");
        }

        ValidarLongitudOpcional(result, model.Marca, "La marca", 100);
        ValidarLongitudOpcional(result, model.Modelo, "El modelo", 100);
        ValidarLongitudOpcional(result, model.NumeroSerie, "El número de serie", 100);
        ValidarLongitudOpcional(result, model.Rango, "El rango", 100);
        ValidarLongitudOpcional(result, model.Resolucion, "La resolución", 100);
        ValidarLongitudOpcional(result, model.Ubicacion, "La ubicación", 150);
        ValidarLongitudOpcional(result, model.Observaciones, "Las observaciones", 500);

        return result;
    }

    public static FormValidationResult ValidarCalibracion(CalibracionUi model)
    {
        var result = new FormValidationResult();

        if (model.ActivoId <= 0)
        {
            result.AddError("Debe seleccionar un instrumento.");
        }

        if (model.LaboratorioId <= 0)
        {
            result.AddError("Debe seleccionar un laboratorio.");
        }

        if (string.IsNullOrWhiteSpace(model.Resultado) || !ResultadosCalibracionValidos.Contains(model.Resultado))
        {
            result.AddError("Debe seleccionar un resultado válido.");
        }

        if ((string.Equals(model.Resultado, "CONFORME", StringComparison.OrdinalIgnoreCase)
             || string.Equals(model.Resultado, "NO_CONFORME", StringComparison.OrdinalIgnoreCase))
            && !model.FechaCalibracion.HasValue)
        {
            result.AddError("Debe ingresar la fecha de calibración cuando el resultado es CONFORME o NO CONFORME.");
        }

        if (model.FechaEnvio.HasValue && model.FechaCalibracion.HasValue
            && model.FechaCalibracion.Value.Date < model.FechaEnvio.Value.Date)
        {
            result.AddError("La fecha de calibración no puede ser anterior a la fecha de envío.");
        }

        if (model.FechaCalibracion.HasValue && model.FechaRetorno.HasValue
            && model.FechaRetorno.Value.Date < model.FechaCalibracion.Value.Date)
        {
            result.AddError("La fecha de retorno no puede ser anterior a la fecha de calibración.");
        }

        if (model.FechaCalibracion.HasValue && model.FechaVencimiento.HasValue
            && model.FechaVencimiento.Value.Date <= model.FechaCalibracion.Value.Date)
        {
            result.AddError("La fecha de vencimiento debe ser posterior a la fecha de calibración.");
        }

        ValidarLongitudOpcional(result, model.NumeroCertificado, "El número de certificado", 100);
        ValidarLongitudOpcional(result, model.Observaciones, "Las observaciones", 500);

        return result;
    }

    public static FormValidationResult ValidarLaboratorio(LaboratorioCalibracionUi model)
    {
        var result = new FormValidationResult();

        var nombre = (model.Nombre ?? "").Trim();
        if (string.IsNullOrWhiteSpace(nombre))
        {
            result.AddError("Debe ingresar el nombre del laboratorio.");
        }
        else if (nombre.Length < 2 || nombre.Length > 150)
        {
            result.AddError("El nombre del laboratorio debe tener entre 2 y 150 caracteres.");
        }

        var ruc = (model.Ruc ?? "").Trim();
        if (!string.IsNullOrWhiteSpace(ruc) && !RucRegex().IsMatch(ruc))
        {
            result.AddError("El RUC debe tener 11 dígitos válidos (iniciando con 10, 15, 17 o 20).");
        }

        var correo = (model.Correo ?? "").Trim();
        if (!string.IsNullOrWhiteSpace(correo) && (correo.Length > 100 || !EmailRegex().IsMatch(correo)))
        {
            result.AddError("El correo del laboratorio no tiene un formato válido.");
        }

        var telefono = (model.Telefono ?? "").Trim();
        if (!string.IsNullOrWhiteSpace(telefono) && !TelefonoRegex().IsMatch(telefono))
        {
            result.AddError("El teléfono debe tener entre 6 y 30 caracteres numéricos válidos.");
        }

        ValidarLongitudOpcional(result, model.Direccion, "La dirección", 250);

        if (string.IsNullOrWhiteSpace(model.Estado) || !EstadosGeneralesValidos.Contains(model.Estado))
        {
            result.AddError("Debe seleccionar un estado válido (ACTIVO o INACTIVO).");
        }

        return result;
    }

    public static FormValidationResult ValidarGrupo(GrupoInstrumentalUi model)
    {
        var result = new FormValidationResult();

        var codigo = (model.Codigo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(codigo))
        {
            result.AddError("Debe ingresar el código del grupo.");
        }
        else if (codigo.Length > 20 || !CodigoRegex().IsMatch(codigo))
        {
            result.AddError("El código solo permite letras, números, guiones y guion bajo (máx. 20 caracteres).");
        }

        var nombre = (model.Nombre ?? "").Trim();
        if (string.IsNullOrWhiteSpace(nombre))
        {
            result.AddError("Debe ingresar el nombre del grupo.");
        }
        else if (nombre.Length < 2 || nombre.Length > 100)
        {
            result.AddError("El nombre del grupo debe tener entre 2 y 100 caracteres.");
        }

        ValidarLongitudOpcional(result, model.Descripcion, "La descripción", 250);

        return result;
    }

    public static FormValidationResult ValidarTipoInstrumento(TipoInstrumentoUi model)
    {
        var result = new FormValidationResult();

        var nombre = (model.Nombre ?? "").Trim();
        if (string.IsNullOrWhiteSpace(nombre))
        {
            result.AddError("Debe ingresar el nombre del tipo de instrumento.");
        }
        else if (nombre.Length < 2 || nombre.Length > 100)
        {
            result.AddError("El nombre del tipo debe tener entre 2 y 100 caracteres.");
        }

        ValidarLongitudOpcional(result, model.Descripcion, "La descripción", 250);

        return result;
    }

    public static FormValidationResult ValidarNuevoUsuario(RegistroUsuarioRequest model, string? confirmarPassword)
    {
        var result = new FormValidationResult();

        var username = (model.Username ?? "").Trim();
        if (string.IsNullOrWhiteSpace(username))
        {
            result.AddError("Debe ingresar el usuario.");
        }
        else if (username.Length < 3 || username.Length > 50 || !UsernameRegex().IsMatch(username))
        {
            result.AddError("El usuario debe tener entre 3 y 50 caracteres (letras, números, '.', '_' o '-').");
        }

        var correo = (model.Correo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(correo))
        {
            result.AddError("Debe ingresar el correo electrónico.");
        }
        else if (correo.Length > 100 || !EmailRegex().IsMatch(correo))
        {
            result.AddError("El correo electrónico no tiene un formato válido.");
        }

        var password = model.Password ?? "";
        if (string.IsNullOrWhiteSpace(password))
        {
            result.AddError("Debe ingresar la contraseña.");
        }
        else if (password.Length < 8 || password.Length > 100 || password.Contains(' '))
        {
            result.AddError("La contraseña debe tener entre 8 y 100 caracteres sin espacios.");
        }

        if (password != confirmarPassword)
        {
            result.AddError("Las contraseñas no coinciden.");
        }

        if (string.IsNullOrWhiteSpace(model.Rol) || !RolesValidos.Contains(model.Rol))
        {
            result.AddError("Debe seleccionar un rol válido.");
        }

        return result;
    }

    public static FormValidationResult ValidarEditarUsuario(JhiUserUi model, string? rol, string? estado)
    {
        var result = new FormValidationResult();

        var correo = (model.Email ?? "").Trim();
        if (string.IsNullOrWhiteSpace(correo))
        {
            result.AddError("Debe ingresar el correo electrónico.");
        }
        else if (correo.Length > 100 || !EmailRegex().IsMatch(correo))
        {
            result.AddError("El correo electrónico no tiene un formato válido.");
        }

        if (string.IsNullOrWhiteSpace(rol) || !RolesValidos.Contains(rol))
        {
            result.AddError("Debe seleccionar un rol válido.");
        }

        if (string.IsNullOrWhiteSpace(estado) || !EstadosGeneralesValidos.Contains(estado))
        {
            result.AddError("Debe seleccionar un estado válido.");
        }

        return result;
    }

    private static void ValidarLongitudOpcional(FormValidationResult result, string? valor, string campo, int maxLength)
    {
        if (!string.IsNullOrWhiteSpace(valor) && valor.Trim().Length > maxLength)
        {
            result.AddError($"{campo} no puede superar los {maxLength} caracteres.");
        }
    }
}
