using PeliculasAPI_vs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// INICIO Servicios
// No importa el orden en que van los servicios, mienstras que sea dentro de la sección Servicios

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Habilita Output Caché
builder.Services.AddOutputCache(opciones =>
{
    opciones.DefaultExpirationTimeSpan = TimeSpan.FromSeconds(60); // Tiempo para que se refresque el Caché
});


// FIN Servicios
// IMPORTANTE: Los Services van ANTES del var app
var app = builder.Build();

// Comienzo de los middleware

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseOutputCache();

app.UseAuthorization();

app.MapControllers();

// Final de los middleware

// Para ejecutar la aplicación
app.Run();
