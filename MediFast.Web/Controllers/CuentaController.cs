using MediFast.Web.Filters;
using MediFast.Web.Models;
using MediFast.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediFast.Web.Controllers;

public class CuentaController(IMediFastApiClient api) : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        // Mensaje de sesión vencida que deja el filtro
        ViewBag.Mensaje = HttpContext.Session.GetString("Mensaje");
        HttpContext.Session.Remove("Mensaje");
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var response = await api.PostAsync<LoginViewModel, LoginResponseModel>("api/auth/login", model);
        if (!response.Success || response.Data is null)
        {
            ModelState.AddModelError(string.Empty, response.Message);
            return View(model);
        }

        Response.Cookies.Append("MediFastToken", response.Data.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Expires = response.Data.ExpiraUtc
        });

        // Se carga la preferencia de texto ampliado del perfil
        HttpContext.Items[MediFastApiClient.TokenItemKey] = response.Data.Token;
        var perfil = await api.GetAsync<PerfilViewModel>("api/cuenta/perfil");
        HttpContext.Session.SetString("TextoAmpliado", perfil.Data?.PreferenciaTextoAmpliado == true ? "1" : "0");

        HttpContext.Session.SetString("UsuarioId", response.Data.UsuarioId.ToString());
        HttpContext.Session.SetString("TokenExpiraUtc", response.Data.ExpiraUtc.ToString("O"));
        HttpContext.Session.SetString("Nombre", response.Data.NombreCompleto);
        HttpContext.Session.SetString("Correo", response.Data.Correo);
        HttpContext.Session.SetString("Roles", string.Join(',', response.Data.Roles));
        if (response.Data.PacienteId.HasValue) HttpContext.Session.SetString("PacienteId", response.Data.PacienteId.Value.ToString());
        TempData["Mensaje"] = $"Bienvenido(a), {response.Data.NombreCompleto}.";

        if (response.Data.Roles.Contains("Administrador")) return RedirectToAction("Index", "Admin");
        if (response.Data.Roles.Contains("Medico")) return RedirectToAction("Index", "Medico");
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Registro() => View(new RegistroViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registro(RegistroViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var response = await api.PostAsync<RegistroViewModel, MensajeResponse>("api/auth/registro", model);
        if (!response.Success)
        {
            ModelState.AddModelError(string.Empty, response.Message);
            return View(model);
        }
        TempData["Mensaje"] = string.IsNullOrWhiteSpace(response.Message) ? "Su cuenta se creó correctamente. Ya puede iniciar sesión." : response.Message;
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Recuperar() => View(new RecuperacionViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Recuperar(RecuperacionViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var response = await api.PostAsync<RecuperacionViewModel, MensajeResponse>("api/auth/recuperacion", model);
        if (response.Success)
            ViewBag.Mensaje = response.Message;
        else
            ModelState.AddModelError(string.Empty, response.Message);
        return View(new RecuperacionViewModel());
    }

    [HttpGet]
    public IActionResult Restablecer(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            TempData["Error"] = "El enlace no es válido o ya expiró. Solicite uno nuevo.";
            return RedirectToAction(nameof(Recuperar));
        }
        return View(new RestablecerViewModel { Token = token });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restablecer(RestablecerViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var response = await api.PostAsync<RestablecerViewModel, MensajeResponse>("api/auth/restablecimiento", model);
        if (!response.Success)
        {
            ModelState.AddModelError(string.Empty, response.Message);
            return View(model);
        }
        TempData["Mensaje"] = response.Message;
        return RedirectToAction(nameof(Login));
    }

    [SessionAuthorize]
    [HttpGet]
    public IActionResult CambiarContrasena() => View(new CambiarContrasenaViewModel());

    [SessionAuthorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarContrasena(CambiarContrasenaViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var response = await api.PutAsync<CambiarContrasenaViewModel, MensajeResponse>("api/cuenta/contrasena", model);
        if (!response.Success)
        {
            ModelState.AddModelError(string.Empty, response.Message);
            return View(model);
        }
        // Después de cambiar la contraseña se vuelve a iniciar sesión
        Response.Cookies.Delete("MediFastToken");
        HttpContext.Session.Clear();
        TempData["Mensaje"] = "Su contraseña se actualizó. Inicie sesión con su nueva contraseña.";
        return RedirectToAction(nameof(Login));
    }

    [SessionAuthorize]
    [HttpGet]
    public async Task<IActionResult> Perfil()
    {
        var response = await api.GetAsync<PerfilViewModel>("api/cuenta/perfil");
        if (response.StatusCode == 401) return RedirectToAction(nameof(Login));
        if (!response.Success || response.Data is null)
        {
            TempData["Error"] = response.Message;
            return RedirectToAction("Index", "Home");
        }
        return View(response.Data);
    }

    [SessionAuthorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Perfil(PerfilViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var response = await api.PutAsync<PerfilViewModel, MensajeResponse>("api/cuenta/perfil", model);
        if (!response.Success)
        {
            ModelState.AddModelError(string.Empty, response.Message);
            return View(model);
        }
        HttpContext.Session.SetString("Nombre", $"{model.Nombre} {model.Apellidos}".Trim());
        HttpContext.Session.SetString("TextoAmpliado", model.PreferenciaTextoAmpliado ? "1" : "0");
        TempData["Mensaje"] = response.Message;
        return RedirectToAction(nameof(Perfil));
    }

    // Cerrar sesión no necesita token: si se cambia de http a https el token no coincide y daba error 400
    [HttpGet, HttpPost]
    [IgnoreAntiforgeryToken]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("MediFastToken");
        HttpContext.Session.Clear();
        TempData["Mensaje"] = "Cerró sesión correctamente.";
        return RedirectToAction(nameof(Login));
    }
}
