using GrpcClient.IssueBoard;
using Microsoft.Extensions.Logging;
using Net10.Maui.Grpc.IssueBoard.ViewModels;
using Net10.Maui.Grpc.IssueBoard.Views;
using System.Net.Http;

namespace Net10.Maui.Grpc.IssueBoard
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug(); 
#endif

            // Register gRPC client with platform-specific server address
            string serverAddress;
#if WINDOWS
            // For Windows, use HTTP (not HTTPS) to avoid certificate issues during development
            serverAddress = "http://localhost:5008";
#elif ANDROID
            // For Android emulator, use special IP to access host machine
            // 10.0.2.2 is the special alias to the host loopback interface (127.0.0.1)
            // For physical device, replace with your PC's IP address (e.g., "http://192.168.1.9:5008")
            serverAddress = "http://10.0.2.2:5008";
            
            // 実機でテストする場合は、以下のコメントを解除してIPアドレスを設定してください
            // serverAddress = "http://192.168.1.9:5008";  // PCのIPアドレスに置き換える
#elif IOS
            // For iOS simulator, localhost works
            // For iOS physical device, use your PC's IP address
            
            // iOS実機の場合: WindowsマシンのIPアドレスを使用
            serverAddress = "http://192.168.1.9:5008";
            
            // iOSシミュレータの場合は、以下のコメントを解除してください
            // serverAddress = "http://localhost:5008";
#else
            serverAddress = "http://localhost:5008";
#endif
            builder.Services.AddSingleton(new IssueServiceClient(serverAddress));

            // Register ViewModels
            builder.Services.AddTransient<IssueListViewModel>();
            builder.Services.AddTransient<IssueDetailViewModel>();
            builder.Services.AddTransient<IssueEditViewModel>();
            builder.Services.AddTransient<IssueDeleteViewModel>();
            builder.Services.AddTransient<IssueCreateViewModel>();

            // Register Views
            builder.Services.AddTransient<IssueListPage>();
            builder.Services.AddTransient<IssueDetailPage>();
            builder.Services.AddTransient<IssueEditPage>();
            builder.Services.AddTransient<IssueDeletePage>();
            builder.Services.AddTransient<IssueCreatePage>();

            return builder.Build();
        }
    }
}
