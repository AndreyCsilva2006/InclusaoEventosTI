//using Microsoft.AspNetCore.SignalR;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Data.SqlClient;
//using System.Threading;
//using System.Threading.Tasks;

//public class HoraSqlService : BackgroundService
//{
//    private readonly ILogger<HoraSqlService> _logger;
//    private readonly IHubContext<HoraHub> _hub;
//    private readonly string _connectionString;

//    public HoraSqlService(ILogger<HoraSqlService> logger, IHubContext<HoraHub> hub)
//    {
//        _logger = logger;
//        _hub = hub;
//        _connectionString = "Server=EDERLIMA;Database=master;User Id=sa;Password=;";
//    }

//    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//    {
//        while (!stoppingToken.IsCancellationRequested)
//        {
//            try
//            {
//                using var conn = new SqlConnection(_connectionString);
//                await conn.OpenAsync(stoppingToken);

//                using var cmd = new SqlCommand("SELECT GETDATE()", conn);
//                var hora = await cmd.ExecuteScalarAsync(stoppingToken);

//                await _hub.Clients.All.SendAsync("AtualizarHora", hora?.ToString());
//            }
//            catch (Exception ex)
//            {
//                await _hub.Clients.All.SendAsync("ErroSql", ex.Message);
//            }

//            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
//        }
//    }
//}


