using System;
//using CorporateERP.Data;
//using CorporateERP.Models;
//using CorporateERP.Services;
//using CorporateERP.Services.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
//using CorporateERP.Repository.IRepository;
using CorporateERP.DataAccess.Data;
using CorporateERP.Core.src.Services;
using CorporateERP.Core.src.Interfaces.Repositories;
using CorporateERP.DataAccess.Repositories;
using CorporateERP.Core.src.CompanyGroupFeature;
using CorporateERP.Core.src.BranchFeature;
//using Erp.Core.CompanyGroupFeature;
//using CorporateERP.Repository.Core;
//using Erp.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



//DI
builder.Services.AddScoped<ICompanyGroupService, CompanyGroupService>();
builder.Services.AddScoped<ICompanyGroupRepository, CompanyGroupRepository>();


builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();

builder.Services.AddScoped<IBranchRepository, BranchRepository>();
builder.Services.AddScoped<IBranchService, BranchService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
