using BusinessLogic;
using BusinessLogic.Authorization;
using BusinessLogic.Reports.Implements;
using Contracts.BusinessLogicContracts;
using Contracts.StorageContracts;
using DatabaseImplement.Implements;
using GPHRestAPI;
using Microsoft.AspNetCore.Authentication;
using Microsoft.OpenApi.Models;
using Serilog;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IFacStorage, FacStorage>();
builder.Services.AddTransient<IKafStorage, KafStorage>();
builder.Services.AddTransient<INapStorage, NapStorage>();
builder.Services.AddTransient<IGroupStorage, GroupStorage>();
builder.Services.AddTransient<ISubjectStorage, SubjectStorage>();
builder.Services.AddTransient<IGphStorage, GphStorage>();
builder.Services.AddTransient<IAktStorage, AktStorage>();
builder.Services.AddTransient<IMonthStorage, MonthStorage>();
builder.Services.AddTransient<IBuhStorage, BuhStorage>();
builder.Services.AddTransient<IWorkerStorage, WorkerStorage>();

builder.Services.AddTransient<IFacLogic, FacLogic>();
builder.Services.AddTransient<IKafLogic, KafLogic>();
builder.Services.AddTransient<INapLogic, NapLogic>();
builder.Services.AddTransient<IGroupLogic, GroupLogic>();
builder.Services.AddTransient<ISubjectLogic, SubjectLogic>();
builder.Services.AddTransient<IGphLogic, GphLogic>();
builder.Services.AddTransient<IAktLogic, AktLogic>();
builder.Services.AddTransient<IMonthLogic, MonthLogic>();
builder.Services.AddTransient<IBuhLogic, BuhLogic>();
builder.Services.AddTransient<IWorkerLogic, WorkerLogic>();
builder.Services.AddSingleton<ISessionService, SessionService>();

builder.Services.AddTransient<IReportLogic, ReportLogic>();
builder.Services.AddTransient<KafReportGenerator>();
builder.Services.AddTransient<NapReportGenerator>();
builder.Services.AddTransient<WorkerReportGenerator>();



builder.Services.AddScoped<IAuthService, AuthService>();

Log.Logger = new LoggerConfiguration()
	.ReadFrom.Configuration(builder.Configuration)
	.Enrich.FromLogContext()
	.WriteTo.Console() // чтобы видеть логи при запуске
	.CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddAuthentication("DefaultScheme")
	.AddScheme<AuthenticationSchemeOptions, DummyAuthHandler>("DefaultScheme", null);

builder.Services.AddAuthorization();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => { 
	c.SwaggerDoc("v1", new OpenApiInfo { Title = "GPHViewRestApi", Version = "v1" });
});

builder.Services.AddSwaggerGen(options =>
{
	options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Description = "Введите токен в формате: Bearer {token}",
		Name = "Authorization",
		In = ParameterLocation.Header,
		Type = SecuritySchemeType.ApiKey,
		Scheme = "Bearer"
	});

	options.AddSecurityRequirement(new OpenApiSecurityRequirement
	{
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference
				{
					Type = ReferenceType.SecurityScheme,
					Id = "Bearer"
				}
			},
			Array.Empty<string>()
		}
	});

});

var app = builder.Build();
app.UseRouting();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// сначала авторизация
app.UseAuthentication();
app.UseAuthorization();

// потом кастомный middleware
app.UseMiddleware<AuthMiddleware>();

app.MapControllers();



app.Run();
