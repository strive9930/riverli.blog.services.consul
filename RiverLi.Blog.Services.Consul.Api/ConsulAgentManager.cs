using System.Diagnostics;

namespace RiverLi.Blog.Services.Consul.Api;

/// <summary>
/// 管理 Consul Agent 进程的生命周期（随应用启动/停止）
/// </summary>
public sealed class ConsulAgentManager : IDisposable
{
    private Process? _process;
    private readonly ConsulAgentOptions _options;
    private readonly ILogger<ConsulAgentManager> _logger;

    public ConsulAgentManager(ConsulAgentOptions options, ILogger<ConsulAgentManager> logger)
    {
        _options = options;
        _logger = logger;
    }

    public void Start()
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("[ConsulAgent] 自动启动已禁用，跳过");
            return;
        }

        if (!File.Exists(_options.ExecutablePath))
        {
            _logger.LogWarning("[ConsulAgent] 未找到 consul: {Path}，跳过", _options.ExecutablePath);
            return;
        }

        if (IsPortInUse(_options.HttpPort))
        {
            _logger.LogInformation("[ConsulAgent] 端口 {Port} 已占用，跳过", _options.HttpPort);
            return;
        }

        try
        {
            var args = BuildArgs();
            _logger.LogInformation("[ConsulAgent] 启动: {Exe} {Args}", _options.ExecutablePath, args);

            _process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = _options.ExecutablePath,
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                },
                EnableRaisingEvents = true
            };

            var errorOutput = new List<string>();
            _process.OutputDataReceived += (_, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    _logger.LogDebug("[ConsulAgent] {Line}", e.Data);
            };
            _process.ErrorDataReceived += (_, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    errorOutput.Add(e.Data);
                    _logger.LogWarning("[ConsulAgent] {Line}", e.Data);
                }
            };

            _process.Start();
            _process.BeginOutputReadLine();
            _process.BeginErrorReadLine();

            // 检查进程是否立即退出
            Thread.Sleep(500);
            if (_process.HasExited)
            {
                _logger.LogError("[ConsulAgent] Consul Agent 启动后立即退出 (code={Code})，stderr: {Error}",
                    _process.ExitCode, string.Join("; ", errorOutput));
                return;
            }

            _logger.LogInformation("[ConsulAgent] Consul Agent 已启动 (PID={Pid})", _process.Id);
            WaitForConsulReady().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[ConsulAgent] 启动失败");
            Stop();
        }
    }

    private string BuildArgs()
    {
        if (string.IsNullOrWhiteSpace(_options.ConfigFile))
        {
            return $"agent -dev -bind=127.0.0.1 -client=0.0.0.0 -http-port={_options.HttpPort}";
        }

        // 优先按绝对路径查找，再按应用根目录查找
        var configFile = _options.ConfigFile;
        if (!Path.IsPathRooted(configFile))
        {
            var appBase = AppContext.BaseDirectory;
            var candidate = Path.Combine(appBase, configFile);
            if (File.Exists(candidate))
                configFile = candidate;
            else
                configFile = Path.GetFullPath(configFile);
        }

        if (!File.Exists(configFile))
            _logger.LogWarning("[ConsulAgent] 配置文件不存在: {Path}，consul 可能启动失败", configFile);

        return $"agent -config-file=\"{configFile}\"";
    }

    public void Stop()
    {
        if (_process is null || _process.HasExited)
            return;

        try
        {
            _logger.LogInformation("[ConsulAgent] 停止 Consul Agent (PID={Pid})...", _process.Id);
            _process.Kill(entireProcessTree: true);
            _process.WaitForExit(5000);
            _logger.LogInformation("[ConsulAgent] 已停止");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "[ConsulAgent] 停止时出错");
        }
    }

    public void Dispose()
    {
        Stop();
        _process?.Dispose();
        _process = null;
    }

    private async Task WaitForConsulReady()
    {
        using var http = new HttpClient();
        var url = $"http://localhost:{_options.HttpPort}/v1/status/leader";

        for (var i = 0; i < 30; i++)
        {
            if (_process?.HasExited == true)
            {
                _logger.LogError("[ConsulAgent] Consul Agent 已退出 (code={Code})，等待就绪失败", _process.ExitCode);
                return;
            }

            try
            {
                var response = await http.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("[ConsulAgent] 就绪 → http://localhost:{Port}/ui/", _options.HttpPort);
                    return;
                }
            }
            catch { }

            await Task.Delay(500);
        }

        _logger.LogWarning("[ConsulAgent] 等待就绪超时（15秒），请手动检查 http://localhost:{Port}", _options.HttpPort);
    }

    private static bool IsPortInUse(int port)
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            return http.GetAsync($"http://localhost:{port}/v1/status/leader").GetAwaiter().GetResult().IsSuccessStatusCode;
        }
        catch { return false; }
    }
}

public class ConsulAgentOptions
{
    public const string SectionName = "ConsulAgent";
    public bool Enabled { get; set; } = true;
    public string ExecutablePath { get; set; } = "consul.exe";
    public string? ConfigFile { get; set; }
    public int HttpPort { get; set; } = 8500;
}
