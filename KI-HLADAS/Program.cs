using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using KI_HLADAS.Config;
using KI_HLADAS.HLT;
using KI_HLADAS.PLC;
using KI_HLADAS.Migration;
using KI_HLADAS.Repositories;
using KI_HLADAS.Services;

namespace KI_HLADAS
{
    internal static class Program
    {
        public static IServiceProvider Services { get; private set; }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();
            ConfigureServices(services);
            Services = services.BuildServiceProvider();

            StartServices();

            try
            {
                Application.Run(new Frm_MainFrame());
            }
            finally
            {
                Shutdown();
            }
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.Combine(baseDir, "Data");
            if (!Directory.Exists(dataDir)) Directory.CreateDirectory(dataDir);
            string dbPath = Path.Combine(baseDir, "KI-HLT_ADAS.mdb");

            // Config
            var appConfig = new AppConfig(Path.Combine(dataDir, "setting.ini"));
            appConfig.Load();
            var devConfig = new DevConfig(Path.Combine(dataDir, "dev.ini"));
            devConfig.Load();
            services.AddSingleton(appConfig);
            services.AddSingleton(devConfig);

            // Log
            var log = new FileLog();
            log.SetName("PGM");
            services.AddSingleton(log);

            // PLC
            var plcRead = new PLCRead();
            plcRead.Create(appConfig.PLC_IP, appConfig.PLC_PORT);
            var plcWrite = new PLCWrite(plcRead, appConfig);
            services.AddSingleton(plcRead);
            services.AddSingleton(plcWrite);
            services.AddSingleton(new PLCService(plcRead, plcWrite));
            services.AddSingleton(sp => new PLCSafety(plcRead, () => sp.GetService<TestThread>()));

            // SQLite → MDB 마이그레이션 (최초 1회)
            string sqlitePath = Path.Combine(baseDir, "KI-HLT_ADAS.db");
            SqliteMigrator.MigrateIfNeeded(sqlitePath,
                new CarModelRepository(dbPath),
                new HltResultRepository(dbPath),
                new AdasResultRepository(dbPath), log);

            // HLT
            var hlt = new HLTController(log);
            hlt.Initialize();
            services.AddSingleton(hlt);

            // Repositories
            services.AddSingleton(new HltResultRepository(dbPath));
            services.AddSingleton(new AdasResultRepository(dbPath));

            // Services
            services.AddSingleton<MeasurementJudge>();
            services.AddSingleton(sp =>
            {
                var cs = new ClientSocket();
                cs.ConnectServer(appConfig.SERVER_IP, appConfig.SERVER_PORT);
                return cs;
            });
            services.AddSingleton(sp => new ResultService(
                sp.GetService<HltResultRepository>(),
                sp.GetService<AdasResultRepository>(),
                sp.GetService<ClientSocket>()));

            // Sequence
            services.AddSingleton(sp => new TestThread(
                hlt,
                sp.GetService<PLCService>(),
                sp.GetService<PLCSafety>(),
                sp.GetService<ResultService>(),
                sp.GetService<MeasurementJudge>(),
                appConfig,
                log));
            services.AddSingleton(sp => new HLTMessagePublisher(
                hlt, log, () => sp.GetService<TestThread>()?.IsMeasuring ?? false));

            // Camera serial (AppConfig으로 이동 대상)
            services.AddSingleton(new CameraConfig
            {
                AlignCameraSN = "4108582524",
                MeasureCameraSN = "4108582525"
            });

        }

        private static void StartServices()
        {
            Services.GetService<TestThread>().StartThread();
            Services.GetService<HLTMessagePublisher>(); // 생성 시 이벤트 구독
        }

        private static void Shutdown()
        {
            var pub = Services.GetService<HLTMessagePublisher>();
            pub?.Unsubscribe();

            var tt = Services.GetService<TestThread>();
            tt?.StopThread();

            var safety = Services.GetService<PLCSafety>();
            safety?.Stop();

            var plc = Services.GetService<PLCRead>();
            plc?.Stop();

            var hlt = Services.GetService<HLTController>();
            hlt?.Dispose();
        }
    }

    /// <summary>카메라 시리얼 번호 (추후 AppConfig으로 통합 가능)</summary>
    public class CameraConfig
    {
        public string AlignCameraSN { get; set; }
        public string MeasureCameraSN { get; set; }
    }
}
