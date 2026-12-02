using BlazorApp1.Components.Models;
using BlazorApp1.Validation;
using Xunit;

namespace BlazorApp1.Tests;

public class FormValidatorTests
{
    // =====================================================
    // 1. LOGIN
    // =====================================================

    [Fact]
    public void ValidarLogin_ConCredencialesValidas_EsValido()
    {
        var res = FormValidator.ValidarLogin("admin", "admin");
        Assert.True(res.IsValid);
    }

    [Theory]
    [InlineData("", "admin", "Debe ingresar su usuario.")]
    [InlineData("ab", "admin", "3 y 50 caracteres")]
    [InlineData("user name", "admin", "sin espacios")]
    [InlineData("admin", "", "Debe ingresar su contraseña.")]
    [InlineData("admin", "123", "al menos 4 caracteres")]
    public void ValidarLogin_ConDatosInvalidos_RetornaError(string user, string pass, string esperado)
    {
        var res = FormValidator.ValidarLogin(user, pass);
        Assert.False(res.IsValid);
        Assert.Contains(res.Errors, e => e.Contains(esperado, StringComparison.OrdinalIgnoreCase));
    }

    // =====================================================
    // 2. RECUPERAR PASSWORD
    // =====================================================

    [Fact]
    public void ValidarRecuperarPassword_ConCorreoValido_EsValido()
    {
        var res = FormValidator.ValidarRecuperarPassword("alexander@labcontrol.pe");
        Assert.True(res.IsValid);
    }

    [Theory]
    [InlineData("", "Ingresa tu correo electrónico.")]
    [InlineData("correo-sin-arroba", "formato del correo")]
    [InlineData("usuario@dominio", "formato del correo")]
    public void ValidarRecuperarPassword_ConCorreoInvalido_RetornaError(string correo, string esperado)
    {
        var res = FormValidator.ValidarRecuperarPassword(correo);
        Assert.False(res.IsValid);
        Assert.Contains(res.Errors, e => e.Contains(esperado, StringComparison.OrdinalIgnoreCase));
    }

    // =====================================================
    // 3. RESTABLECER PASSWORD
    // =====================================================

    [Fact]
    public void ValidarRestablecerPassword_ConClavesValidasYCoincidentes_EsValido()
    {
        var res = FormValidator.ValidarRestablecerPassword("NuevaClave2026", "NuevaClave2026");
        Assert.True(res.IsValid);
    }

    [Theory]
    [InlineData("", "", "Ingresa una nueva contraseña.")]
    [InlineData("12345", "12345", "entre 6 y 100")]
    [InlineData("clave con espacios", "clave con espacios", "sin espacios")]
    [InlineData("ClaveValida1", "ClaveDistinta2", "no coinciden")]
    public void ValidarRestablecerPassword_ConDatosInvalidos_RetornaError(string pass, string conf, string esperado)
    {
        var res = FormValidator.ValidarRestablecerPassword(pass, conf);
        Assert.False(res.IsValid);
        Assert.Contains(res.Errors, e => e.Contains(esperado, StringComparison.OrdinalIgnoreCase));
    }

    // =====================================================
    // 4. INSTRUMENTO (ACTIVO)
    // =====================================================

    private static ActivoUi CrearInstrumentoValido() => new()
    {
        Codigo = "MAN-001",
        Nombre = "Manómetro Digital WIKA",
        TipoInstrumentoId = 1,
        GrupoId = 1,
        Estado = "OPERATIVO",
        Marca = "WIKA",
        Modelo = "CPG1500"
    };

    [Fact]
    public void ValidarInstrumento_ConDatosValidos_EsValido()
    {
        var res = FormValidator.ValidarInstrumento(CrearInstrumentoValido());
        Assert.True(res.IsValid);
    }

    [Fact]
    public void ValidarInstrumento_SinCodigoNiNombreNiCatalogos_RetornaMultiplesErrores()
    {
        var model = new ActivoUi { Codigo = "", Nombre = "", TipoInstrumentoId = 0, GrupoId = 0, Estado = "" };
        var res = FormValidator.ValidarInstrumento(model);

        Assert.False(res.IsValid);
        Assert.True(res.Errors.Count >= 5);
    }

    [Fact]
    public void ValidarInstrumento_ConCodigoConEspacios_RetornaError()
    {
        var model = CrearInstrumentoValido();
        model.Codigo = "MAN 001";

        var res = FormValidator.ValidarInstrumento(model);
        Assert.False(res.IsValid);
        Assert.Contains(res.Errors, e => e.Contains("letras, números", StringComparison.OrdinalIgnoreCase));
    }

    // =====================================================
    // 5. CALIBRACIÓN
    // =====================================================

    private static CalibracionUi CrearCalibracionValida() => new()
    {
        ActivoId = 1,
        LaboratorioId = 1,
        Resultado = "CONFORME",
        FechaEnvio = new DateTime(2026, 11, 1),
        FechaCalibracion = new DateTime(2026, 11, 5),
        FechaRetorno = new DateTime(2026, 11, 7),
        FechaVencimiento = new DateTime(2027, 11, 5),
        NumeroCertificado = "CERT-INACAL-2026-001"
    };

    [Fact]
    public void ValidarCalibracion_ConDatosValidos_EsValido()
    {
        var res = FormValidator.ValidarCalibracion(CrearCalibracionValida());
        Assert.True(res.IsValid);
    }

    [Fact]
    public void ValidarCalibracion_ConformeSinFechaCalibracion_RetornaError()
    {
        var model = CrearCalibracionValida();
        model.FechaCalibracion = null;

        var res = FormValidator.ValidarCalibracion(model);
        Assert.False(res.IsValid);
        Assert.Contains(res.Errors, e => e.Contains("fecha de calibración", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ValidarCalibracion_ConFechasIncoherentes_RetornaErroresCronologicos()
    {
        var model = CrearCalibracionValida();
        model.FechaEnvio = new DateTime(2026, 11, 10);
        model.FechaCalibracion = new DateTime(2026, 11, 5);   // antes de envío
        model.FechaRetorno = new DateTime(2026, 11, 1);       // antes de calibración
        model.FechaVencimiento = new DateTime(2026, 11, 5);   // igual a calibración

        var res = FormValidator.ValidarCalibracion(model);
        Assert.False(res.IsValid);
        Assert.Equal(3, res.Errors.Count);
    }

    // =====================================================
    // 6. LABORATORIO DE CALIBRACIÓN
    // =====================================================

    private static LaboratorioCalibracionUi CrearLaboratorioValido() => new()
    {
        Nombre = "INACAL - Dirección de Metrología",
        Ruc = "20131368417",
        Correo = "metrologia@inacal.gob.pe",
        Telefono = "01-6408820",
        Direccion = "Calle De la Prosa 104, San Borja",
        Estado = "ACTIVO"
    };

    [Fact]
    public void ValidarLaboratorio_ConDatosValidos_EsValido()
    {
        var res = FormValidator.ValidarLaboratorio(CrearLaboratorioValido());
        Assert.True(res.IsValid);
    }

    [Theory]
    [InlineData("12345", "11 dígitos")]
    [InlineData("99123456789", "11 dígitos")]
    [InlineData("2012345678A", "11 dígitos")]
    public void ValidarLaboratorio_ConRucInvalido_RetornaError(string ruc, string esperado)
    {
        var model = CrearLaboratorioValido();
        model.Ruc = ruc;

        var res = FormValidator.ValidarLaboratorio(model);
        Assert.False(res.IsValid);
        Assert.Contains(res.Errors, e => e.Contains(esperado, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ValidarLaboratorio_ConCorreoYTelefonoInvalidos_RetornaErrores()
    {
        var model = CrearLaboratorioValido();
        model.Correo = "correo-invalido";
        model.Telefono = "abc";

        var res = FormValidator.ValidarLaboratorio(model);
        Assert.False(res.IsValid);
        Assert.Equal(2, res.Errors.Count);
    }

    // =====================================================
    // 7. GRUPO INSTRUMENTAL
    // =====================================================

    [Fact]
    public void ValidarGrupo_ConDatosValidos_EsValido()
    {
        var model = new GrupoInstrumentalUi { Codigo = "GRP-B1", Nombre = "Banco de Pruebas 1" };
        var res = FormValidator.ValidarGrupo(model);
        Assert.True(res.IsValid);
    }

    [Fact]
    public void ValidarGrupo_SinCodigoONombreMuyCorto_RetornaErrores()
    {
        var model = new GrupoInstrumentalUi { Codigo = "GRP B1!", Nombre = "A" };
        var res = FormValidator.ValidarGrupo(model);
        Assert.False(res.IsValid);
        Assert.Equal(2, res.Errors.Count);
    }

    // =====================================================
    // 8. TIPO DE INSTRUMENTO
    // =====================================================

    [Fact]
    public void ValidarTipoInstrumento_ConDatosValidos_EsValido()
    {
        var model = new TipoInstrumentoUi { Nombre = "Manómetro", Descripcion = "Medición de presión" };
        var res = FormValidator.ValidarTipoInstrumento(model);
        Assert.True(res.IsValid);
    }

    [Fact]
    public void ValidarTipoInstrumento_SinNombre_RetornaError()
    {
        var model = new TipoInstrumentoUi { Nombre = "" };
        var res = FormValidator.ValidarTipoInstrumento(model);
        Assert.False(res.IsValid);
    }

    // =====================================================
    // 9. USUARIO (NUEVO Y EDITAR)
    // =====================================================

    [Fact]
    public void ValidarNuevoUsuario_ConDatosValidos_EsValido()
    {
        var req = new RegistroUsuarioRequest
        {
            Username = "john.flores",
            Correo = "john@labcontrol.pe",
            Password = "Password123",
            Rol = "TECNICO"
        };

        var res = FormValidator.ValidarNuevoUsuario(req, "Password123");
        Assert.True(res.IsValid);
    }

    [Fact]
    public void ValidarNuevoUsuario_ConClaveCortaYNoCoincidente_RetornaErrores()
    {
        var req = new RegistroUsuarioRequest
        {
            Username = "jo",
            Correo = "mal-correo",
            Password = "123",
            Rol = "ROL_INEXISTENTE"
        };

        var res = FormValidator.ValidarNuevoUsuario(req, "456");
        Assert.False(res.IsValid);
        Assert.Equal(5, res.Errors.Count);
    }

    [Fact]
    public void ValidarEditarUsuario_ConDatosValidos_EsValido()
    {
        var user = new JhiUserUi { Login = "john", Email = "john@labcontrol.pe" };
        var res = FormValidator.ValidarEditarUsuario(user, "TECNICO", "ACTIVO");
        Assert.True(res.IsValid);
    }

    [Fact]
    public void ValidarEditarUsuario_ConCorreoInvalido_RetornaError()
    {
        var user = new JhiUserUi { Login = "john", Email = "correo_malo" };
        var res = FormValidator.ValidarEditarUsuario(user, "TECNICO", "ACTIVO");
        Assert.False(res.IsValid);
    }
}
