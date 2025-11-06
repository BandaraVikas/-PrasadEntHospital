using PrasadEndHospital.Common.Common;
using PrasadEntHospital.BusinessAccessLayer.Concerte;
using PrasadEntHospital.BusinessAccessLayer.Interface;
using PrasadEntHospital.DataAccessLayer.Concerte;
using PrasadEntHospital.DataAccessLayer.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//  Service Injection 
builder.Services.AddScoped<IRegisterBusinessService, RegisterBusiness>();


//Reposistory Injection
builder.Services.AddScoped<IRegisterReposistory, RegisterReposistory>();


// configure options if needed
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
