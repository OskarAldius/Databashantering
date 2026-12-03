using System;
using System.Reflection;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Client.Helpers;
using Client.Shared;
using Client.ViewModels;
using Client.Views;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Client;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        collection.AddServices();

        collection.AddLogging();
        collection.AddAutoMapper(config =>
        {
            config.LicenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxODMwMzg0MDAwIiwiaWF0IjoiMTc5NjI4NTU1NyIsImFjY291bnRfaWQiOiIwMWEyM2FmMjhmMmY3MzIwYjQyNDNkOTcxMTQ2NzU2MSIsImN1c3RvbWVyX2lkIjoiMDFhMjNhZjI4ZjJmNzMyMGI0MjQzZDk3MTE0Njc1NjEiLCJzdWJfaWQiOiItIiwiZWRpdGlvbiI6IjAiLCJ0eXBlIjoiMiIsInRlcm1fZW5kIjoiMTgyNzc5MjAwMCJ9.u_lEJrhm_iDfrE5zzBbHhQl6AA37DMNHje-scm29fyEpyWFpyZqI09hKUTpk6oLewmuwP9BkUHvBSJq8eQnxcjWlqaXBpAlj9vLxdoa7Ve9VeSO7EZwX6zz3ewMg3lzekX4tHs-gw6pL9d04Jp7oM4qpxNuBiZNenGOM-28n5MfriHc3w7WIu6dp3PdG-VZrcsvQ6mhb38NA3eG_EJSt5OCyaLWgpT_a9qwGtKgGdTHEqN6rvmY33LICInnFNTwgxx2lzSQLCBff800Eoyxu7wUnoDLnMlRaJ10uX8nARzXO3WqmsIet1h_NVF0dmDU_x36XhkzkJPNAh1P--1N-Lw";
            config.AddProfile<MappingProfiles>();
        });

        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

        var connectionString = builder.Configuration.GetConnectionString("pgsql");

        collection.AddDbContext<RunStoreDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
            options.LogTo(Console.WriteLine, LogLevel.Information);
        });

        var serviceProvider = collection.BuildServiceProvider();
        var vm = serviceProvider.GetRequiredService<MainWindowViewModel>();

        // var context = serviceProvider.GetRequiredService<RunStoreDbContext>();

        // try
        // {
        //     context.Database.Migrate();
        //     SeedData.AddData(context);
        // }
        // catch (Exception ex)
        // {
        //     Console.WriteLine(ex.Message);
        //     throw;
        // }


        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow()
            {
                DataContext = vm
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}