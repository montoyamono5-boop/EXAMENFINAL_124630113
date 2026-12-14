using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.IdentityModel.Tokens;

namespace IncidenciasApi.Tests
{
    /// <summary>Levanta la API en memoria con una clave y una cuenta de prueba ficticias.</summary>
    public class ApiFactory : WebApplicationFactory<Program>
    {
        public const string Usuario = "tester";
        public const string Password = "Tester-Ficticio-1";
        public const string Secret = "clave-de-pruebas-ficticia-de-al-menos-32-caracteres!";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("JwtSettings:Secret", Secret);
            builder.UseSetting("CuentaPrueba:Usuario", Usuario);
            builder.UseSetting("CuentaPrueba:Password", Password);
        }
    }

    public class ApiTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;
        public ApiTests(ApiFactory factory) => _factory = factory;

        private record LoginResp(string Token, string TipoToken, DateTime ExpiraEn, string Usuario);
        private record IncidenciaResp(int Id, string Titulo, string Descripcion, string Estado);

        private async Task<HttpClient> ClienteConTokenAsync()
        {
            var cliente = _factory.CreateClient();
            var r = await cliente.PostAsJsonAsync("/api/auth/login", new { usuario = ApiFactory.Usuario, password = ApiFactory.Password });
            r.EnsureSuccessStatusCode();
            var login = await r.Content.ReadFromJsonAsync<LoginResp>();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
            return cliente;
        }

        // ---------------- Seguridad JWT ----------------

        [Fact]
        public async Task PeticionSinToken_Devuelve401()
        {
            var r = await _factory.CreateClient().GetAsync("/api/incidencias");
            Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode);
        }

        [Fact]
        public async Task TokenInvalido_Devuelve401()
        {
            var c = _factory.CreateClient();
            c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "token.falso.123");
            Assert.Equal(HttpStatusCode.Unauthorized, (await c.GetAsync("/api/incidencias")).StatusCode);
        }

        [Fact]
        public async Task TokenExpirado_Devuelve401ConCabecera()
        {
            var ahora = DateTime.UtcNow;
            var handler = new JwtSecurityTokenHandler();
            var token = handler.WriteToken(handler.CreateToken(new SecurityTokenDescriptor
            {
                Issuer = "IncidenciasApi",
                Audience = "IncidenciasApp",
                IssuedAt = ahora.AddHours(-2),
                NotBefore = ahora.AddHours(-2),
                Expires = ahora.AddHours(-1),
                Subject = new ClaimsIdentity(new[] { new Claim("sub", ApiFactory.Usuario) }),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ApiFactory.Secret)), SecurityAlgorithms.HmacSha256)
            }));

            var c = _factory.CreateClient();
            c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var r = await c.GetAsync("/api/incidencias");

            Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode);
            Assert.True(r.Headers.Contains("X-Token-Expired"));
        }

        [Fact]
        public async Task LoginIncorrecto_Devuelve401()
        {
            var r = await _factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { usuario = ApiFactory.Usuario, password = "mal" });
            Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode);
        }

        [Fact]
        public async Task LoginVacio_Devuelve400()
        {
            var r = await _factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { usuario = "", password = "" });
            Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        }

        [Fact]
        public async Task LoginCorrecto_DevuelveTokenConExpiracion()
        {
            var r = await _factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { usuario = ApiFactory.Usuario, password = ApiFactory.Password });
            Assert.Equal(HttpStatusCode.OK, r.StatusCode);
            var login = await r.Content.ReadFromJsonAsync<LoginResp>();
            Assert.Equal("Bearer", login!.TipoToken);
            Assert.True(login.ExpiraEn > DateTime.UtcNow);
            Assert.True(new JwtSecurityTokenHandler().ReadJwtToken(login.Token).ValidTo > DateTime.UtcNow);
        }

        // ---------------- Validación y CRUD ----------------

        [Fact]
        public async Task CrearSinTituloNiDescripcion_Devuelve400()
        {
            var c = await ClienteConTokenAsync();
            var r = await c.PostAsJsonAsync("/api/incidencias", new { titulo = "  ", descripcion = "" });
            Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        }

        [Fact]
        public async Task EstadoInvalido_Devuelve400()
        {
            var c = await ClienteConTokenAsync();
            var creada = await (await c.PostAsJsonAsync("/api/incidencias", new { titulo = "t", descripcion = "d" }))
                .Content.ReadFromJsonAsync<IncidenciaResp>();
            var r = await c.PatchAsJsonAsync($"/api/incidencias/{creada!.Id}/estado", new { estado = "Pendiente" });
            Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        }

        [Fact]
        public async Task CrudCompleto_DevuelveCodigosCorrectos()
        {
            var c = await ClienteConTokenAsync();

            var crear = await c.PostAsJsonAsync("/api/incidencias", new { titulo = "Teclado roto", descripcion = "Faltan teclas." });
            Assert.Equal(HttpStatusCode.Created, crear.StatusCode);
            Assert.NotNull(crear.Headers.Location);
            var creada = await crear.Content.ReadFromJsonAsync<IncidenciaResp>();
            Assert.Equal("Abierta", creada!.Estado);

            Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/api/incidencias")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await c.GetAsync($"/api/incidencias/{creada.Id}")).StatusCode);

            var put = await c.PutAsJsonAsync($"/api/incidencias/{creada.Id}", new { titulo = "Editada", descripcion = "Texto", estado = "Abierta" });
            Assert.Equal(HttpStatusCode.OK, put.StatusCode);

            var patch = await c.PatchAsJsonAsync($"/api/incidencias/{creada.Id}/estado", new { estado = "Resuelta" });
            Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
            Assert.Equal("Resuelta", (await patch.Content.ReadFromJsonAsync<IncidenciaResp>())!.Estado);

            Assert.Equal(HttpStatusCode.NoContent, (await c.DeleteAsync($"/api/incidencias/{creada.Id}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await c.GetAsync($"/api/incidencias/{creada.Id}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await c.DeleteAsync($"/api/incidencias/{creada.Id}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await c.PutAsJsonAsync($"/api/incidencias/{creada.Id}",
                new { titulo = "a", descripcion = "b", estado = "Abierta" })).StatusCode);
        }
    }
}
